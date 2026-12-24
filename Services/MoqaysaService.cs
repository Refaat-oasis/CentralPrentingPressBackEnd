using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CentralPress.API.Data;
using CentralPress.API.DTOs;
using CentralPress.API.Entities;
using CentralPress.API.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CentralPress.API.Services;

public class MoqaysaService : IMoqaysaService
{
    private readonly ApplicationDbContext _context;
    private readonly MoqaysaCalculationService _calculationService;
    private readonly WordExportService _wordExportService;
    private readonly PdfExportService _pdfExportService;
    private readonly CentralPress.API.Documents.DocumentService _documentService;
    private readonly ITafqeetService _tafqeetService;
    private readonly IAuditLogService? _auditLogService;

    public MoqaysaService(
        ApplicationDbContext context,
        MoqaysaCalculationService calculationService,
        WordExportService wordExportService,
        PdfExportService pdfExportService,
        CentralPress.API.Documents.DocumentService documentService,
        ITafqeetService? tafqeetService = null,
        IAuditLogService? auditLogService = null)
    {
        _context = context;
        _calculationService = calculationService;
        _wordExportService = wordExportService;
        _pdfExportService = pdfExportService;
        _documentService = documentService;
        _tafqeetService = tafqeetService ?? new TafqeetService();
        _auditLogService = auditLogService;
    }

    public static decimal ParseQuantity(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return 1.0m;
        var cleanText = text.Replace(",", "").Replace("،", "").Replace("٬", "");
        var normalized = new string(cleanText.Select(c => c >= '٠' && c <= '٩' ? (char)('0' + (c - '٠')) : c).ToArray());
        var match = Regex.Match(normalized, @"\d+(\.\d+)?");
        if (match.Success && decimal.TryParse(match.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var qty) && qty > 0)
        {
            return qty;
        }
        return 1.0m;
    }

    public async Task<MoqaysaCalculationResultViewModel> CalculatePreviewAsync(MoqaysaSaveDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var calc = await PerformCalculationInternalAsync(dto, ct);

        return new MoqaysaCalculationResultViewModel
        {
            RawMaterials = calc.RawMaterials,
            MaterialProcessingPercent = calc.MaterialProcessingPercent,
            MaterialProcessingFee = calc.MaterialProcessingFee,
            FilmsProcessingFee = calc.FilmsProcessingFee,
            TotalMaterials = calc.TotalMaterials,
            TotalWorkerWages = calc.TotalWorkerWages,
            TotalMachineCosts = calc.TotalMachineCosts,
            SubTotal1 = calc.SubTotal1,
            ApplyAdminExpenses = calc.ApplyAdminExpenses,
            AdminExpensesPercent = calc.AdminExpensesPercent,
            AdminExpenses = calc.AdminExpenses,
            TotalExpenses = calc.TotalExpenses,
            ApplyMarkup = calc.ApplyMarkup,
            SelectedMarkupPercent = calc.SelectedMarkupPercent,
            MarkupAmount = calc.MarkupAmount,
            TotalAfterMarkup = calc.TotalAfterMarkup,
            MinistryOfFinancePercent = calc.MinistryOfFinancePercent,
            MinistryOfFinanceFee = calc.MinistryOfFinanceFee,
            WorkersFundPercent = calc.WorkersFundPercent,
            WorkersFundBaseMode = calc.WorkersFundBaseMode,
            WorkersSyndicateFund = calc.WorkersSyndicateFund,
            SubTotal2 = calc.SubTotal2,
            ApplyOther = calc.ApplyOther,
            OtherPercent = calc.OtherPercent,
            OtherAmount = calc.OtherAmount,
            SubTotal3 = calc.SubTotal3,
            ApplyVat = calc.ApplyVat,
            VatPercent = calc.VatPercent,
            VatAmount = calc.VatAmount,
            FinalGrandTotal = calc.FinalGrandTotal,
            ParsedQuantity = calc.ParsedQuantity,
            UnitPriceBeforeVat = calc.UnitPriceBeforeVat,
            FinalUnitPrice = calc.FinalUnitPrice,
            TafqeetArabicText = calc.TafqeetArabicText
        };
    }

    public async Task<List<MoqaysaSummaryViewModel>> GetAllAsync(
        int? customerId = null,
        string? jobOrderNumber = null,
        bool? isIncludedInTasweya = null,
        bool? isPaid = null,
        bool activeOnly = false,
        CancellationToken ct = default)
    {
        var query = BuildBaseMoqaysaQuery(customerId, jobOrderNumber, isIncludedInTasweya, isPaid, activeOnly, null);
        var list = await query
            .AsSplitQuery()
            .OrderByDescending(m => m.MoqaysaId)
            .ToListAsync(ct);

        return await MapMoqaysaSummariesAsync(list, ct);
    }

    public async Task<PagedResultViewModel<MoqaysaSummaryViewModel>> GetPagedAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        bool? isActive = null,
        int? customerId = null,
        string? jobOrderNumber = null,
        bool? isIncludedInTasweya = null,
        bool? isPaid = null,
        bool activeOnly = false,
        CancellationToken ct = default)
    {
        int safePage = Math.Max(1, page);
        int safePageSize = Math.Clamp(pageSize, 1, 200);

        var baseQuery = BuildBaseMoqaysaQuery(customerId, jobOrderNumber, isIncludedInTasweya, isPaid, activeOnly, search);
        int activeCount = await baseQuery.CountAsync(m => m.IsActive, ct);
        int inactiveCount = await baseQuery.CountAsync(m => !m.IsActive, ct);

        var filteredQuery = isActive.HasValue
            ? baseQuery.Where(m => m.IsActive == isActive.Value)
            : baseQuery;

        int totalCount = isActive.HasValue
            ? (isActive.Value ? activeCount : inactiveCount)
            : activeCount + inactiveCount;

        var list = await filteredQuery
            .AsSplitQuery()
            .OrderByDescending(m => m.MoqaysaId)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToListAsync(ct);

        var items = await MapMoqaysaSummariesAsync(list, ct);
        return PagedResultViewModel<MoqaysaSummaryViewModel>.Create(items, totalCount, safePage, safePageSize, activeCount, inactiveCount);
    }

    private IQueryable<Moqaysa> BuildBaseMoqaysaQuery(
        int? customerId,
        string? jobOrderNumber,
        bool? isIncludedInTasweya,
        bool? isPaid,
        bool activeOnly,
        string? search)
    {
        var query = _context.Moqaysat
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(m => m.Customer)
                .ThenInclude(c => c!.Account)
            .Include(m => m.AccountShares)
                .ThenInclude(s => s.Account)
            .AsQueryable();

        if (customerId.HasValue) query = query.Where(m => m.CustomerId == customerId.Value);
        if (!string.IsNullOrWhiteSpace(jobOrderNumber)) query = query.Where(m => m.JobOrderNumber.Contains(jobOrderNumber));
        if (isIncludedInTasweya.HasValue) query = query.Where(m => m.IsIncludedInTasweya == isIncludedInTasweya.Value);
        if (isPaid.HasValue) query = query.Where(m => m.IsPaid == isPaid.Value);
        if (activeOnly) query = query.Where(m => m.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string trimmed = search.Trim();
            string ascii = Helpers.ArabicDigits.NormalizeToAscii(trimmed);
            query = query.Where(m =>
                m.JobOrderNumber.Contains(trimmed) ||
                m.JobOrderNumber.Contains(ascii) ||
                (m.Customer != null && m.Customer.CustomerNameAr.Contains(trimmed)) ||
                (m.RequiredQuantityText != null && m.RequiredQuantityText.Contains(trimmed)));
        }

        return query;
    }

    private async Task<List<MoqaysaSummaryViewModel>> MapMoqaysaSummariesAsync(List<Moqaysa> list, CancellationToken ct)
    {
        if (list.Count == 0) return new List<MoqaysaSummaryViewModel>();

        var moqaysaIds = list.Select(m => m.MoqaysaId).ToList();
        var activeLinks = await _context.TasweyaMoqaysaLinks
            .AsNoTracking()
            .Where(l => moqaysaIds.Contains(l.MoqaysaId) && l.Tasweya != null && l.Tasweya.IsActive)
            .Select(l => new
            {
                l.MoqaysaId,
                l.Tasweya!.AccountId,
                l.TasweyaId,
                l.Tasweya.SettlementNumber
            })
            .ToListAsync(ct);

        var linkLookup = activeLinks
            .GroupBy(x => (x.MoqaysaId, x.AccountId))
            .ToDictionary(g => g.Key, g => g.First());

        return list.Select(m =>
        {
            var shareVms = m.AccountShares.Select(s =>
            {
                linkLookup.TryGetValue((m.MoqaysaId, s.AccountId), out var activeLink);
                return new MoqaysaAccountShareViewModel
                {
                    ShareId = s.ShareId,
                    AccountId = s.AccountId,
                    AccountNameAr = s.Account?.AccountNameAr ?? string.Empty,
                    DebitHeaderTextAr = s.Account?.DebitHeaderTextAr ?? string.Empty,
                    SharePercentage = s.SharePercentage,
                    AllocatedAmount = s.AllocatedAmount,
                    IsIncludedInTasweya = s.IsIncludedInTasweya,
                    IsPaid = s.IsPaid,
                    PaidAtUtc = s.PaidAtUtc,
                    TasweyaId = activeLink?.TasweyaId,
                    SettlementNumber = activeLink?.SettlementNumber
                };
            }).ToList();

            string summaryText = shareVms.Count > 0
                ? string.Join(" ، ", shareVms.Select(s => $"{s.AccountNameAr} ({CentralPress.API.Helpers.ArabicDigits.FormatCompactDecimal(s.SharePercentage)}%)"))
                : string.Empty;

            bool isPartialTasweya = shareVms.Any(s => s.IsIncludedInTasweya) && !m.IsIncludedInTasweya;
            bool isPartialPaid = shareVms.Any(s => s.IsPaid) && !m.IsPaid;

            return new MoqaysaSummaryViewModel
            {
                MoqaysaId = m.MoqaysaId,
                JobOrderNumber = m.JobOrderNumber,
                CustomerId = m.CustomerId,
                CustomerName = m.Customer?.CustomerNameAr ?? "غير محدد",
                AccountCode = m.Customer?.Account?.AccountCode ?? "",
                RequiredQuantityText = m.RequiredQuantityText,
                RawMaterials = m.RawMaterials,
                TotalMaterials = m.TotalMaterials,
                TotalWorkerWages = m.TotalWorkerWages,
                TotalMachineCosts = m.TotalMachineCosts,
                SubTotal1 = m.SubTotal1,
                AdminExpenses = m.AdminExpenses,
                MarkupAmount = m.MarkupAmount,
                MinistryOfFinanceFee = m.MinistryOfFinanceFee,
                WorkersSyndicateFund = m.WorkersSyndicateFund,
                SubTotal2 = m.SubTotal2,
                ApplyOther = m.ApplyOther,
                OtherAmount = m.OtherAmount,
                SubTotal3 = m.SubTotal3,
                FinalGrandTotal = m.FinalGrandTotal,
                SelectedMaterialProcessingPercent = m.SelectedMaterialProcessingPercent,
                SelectedAdminExpensesPercent = m.SelectedAdminExpensesPercent,
                SelectedMarkupPercent = m.SelectedMarkupPercent,
                SelectedMinistryOfFinancePercent = m.SelectedMinistryOfFinancePercent,
                SelectedWorkersFundPercent = m.SelectedWorkersFundPercent,
                SelectedOtherPercent = m.SelectedOtherPercent,
                SelectedVatPercent = m.SelectedVatPercent,
                ApplyVat = m.ApplyVat,
                VatAmount = m.VatAmount,
                IsIncludedInTasweya = m.IsIncludedInTasweya,
                IsPartiallyIncludedInTasweya = isPartialTasweya,
                IsPaid = m.IsPaid,
                IsPartiallyPaid = isPartialPaid,
                IsActive = m.IsActive,
                CreatedAtUtc = m.CreatedAtUtc,
                AccountShares = shareVms,
                PayingAccountsSummaryText = summaryText
            };
        }).ToList();
    }

    public async Task<MoqaysaDetailViewModel?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var m = await _context.Moqaysat
            .IgnoreQueryFilters()
            .Include(x => x.Customer)
                .ThenInclude(c => c!.Account)
            .Include(x => x.MaterialItems)
            .Include(x => x.MachineryItems)
                .ThenInclude(mi => mi.Machinery)
            .Include(x => x.AccountShares)
                .ThenInclude(s => s.Account)
            .FirstOrDefaultAsync(x => x.MoqaysaId == id, ct);

        return m == null ? null : MapToDetailViewModel(m);
    }

    public async Task<MoqaysaDetailViewModel> CreateAsync(MoqaysaSaveDto dto, string? userId, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.JobOrderNumber))
        {
            dto.JobOrderNumber = CentralPress.API.Helpers.ArabicDigits.ToArabic($"{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(100, 999)}");
        }

        var customer = await _context.Customers
            .IgnoreQueryFilters()
            .Include(c => c.Account)
            .FirstOrDefaultAsync(c => c.CustomerId == dto.CustomerId, ct);
        if (customer == null)
            throw new InvalidOperationException("الجهة الطالبة غير موجودة");
        if (!customer.IsActive)
            throw new InvalidOperationException($"لا يمكن استخدام الجهة الطالبة ({customer.CustomerNameAr}) لأنها معطلة حالياً");

        await ValidateMaterialsActiveAsync(dto.MaterialItems, ct);

        // Validate machinery active & maintenance status (MED-11)
        await ValidateMachineriesOperationalAsync(dto.MachineryItems, ct);

        var calc = await PerformCalculationInternalAsync(dto, ct);

        var moqaysa = new Moqaysa
        {
            JobOrderNumber = dto.JobOrderNumber.Trim(),
            CustomerId = dto.CustomerId,
            RequiredQuantityText = dto.RequiredQuantityText?.Trim() ?? "",
            SpecificationsText = dto.SpecificationsText?.Trim() ?? "",

            RawMaterials = calc.RawMaterials,
            SelectedMaterialProcessingPercent = calc.MaterialProcessingPercent,
            MaterialProcessingFee = calc.MaterialProcessingFee,
            FilmsProcessingFee = calc.FilmsProcessingFee,
            TotalMaterials = calc.TotalMaterials,
            TotalWorkerWages = calc.TotalWorkerWages,
            TotalMachineCosts = calc.TotalMachineCosts,
            SubTotal1 = calc.SubTotal1,
            ApplyAdminExpenses = calc.ApplyAdminExpenses,
            SelectedAdminExpensesPercent = calc.AdminExpensesPercent,
            AdminExpenses = calc.AdminExpenses,
            TotalExpenses = calc.TotalExpenses,
            ApplyMarkup = calc.ApplyMarkup,
            SelectedMarkupPercent = calc.SelectedMarkupPercent,
            MarkupAmount = calc.MarkupAmount,
            TotalAfterMarkup = calc.TotalAfterMarkup,
            SelectedMinistryOfFinancePercent = calc.MinistryOfFinancePercent,
            MinistryOfFinanceFee = calc.MinistryOfFinanceFee,
            SelectedWorkersFundPercent = calc.WorkersFundPercent,
            WorkersSyndicateFund = calc.WorkersSyndicateFund,
            SubTotal2 = calc.SubTotal2,
            ApplyOther = calc.ApplyOther,
            SelectedOtherPercent = calc.OtherPercent,
            OtherAmount = calc.OtherAmount,
            SubTotal3 = calc.SubTotal3,
            ApplyVat = calc.ApplyVat,
            SelectedVatPercent = calc.VatPercent,
            VatAmount = calc.VatAmount,
            FinalGrandTotal = calc.FinalGrandTotal,

            IsIncludedInTasweya = false,
            IsPaid = false,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = userId,
            IsActive = true
        };

        foreach (var mat in dto.MaterialItems)
        {
            decimal total = MoqaysaCalculationService.Round2(mat.Quantity * mat.UnitPrice);
            moqaysa.MaterialItems.Add(new MoqaysaMaterialItem
            {
                MaterialId = mat.MaterialId,
                MaterialNameSnapshot = mat.MaterialNameSnapshot?.Trim() ?? "خامة",
                Quantity = mat.Quantity,
                UnitPrice = mat.UnitPrice,
                TotalPrice = total
            });
        }

        foreach (var mac in dto.MachineryItems)
        {
            decimal workerHours = mac.Hours;
            decimal machineHours = mac.MachineHours ?? mac.Hours;
            decimal wCost = MoqaysaCalculationService.Round2(workerHours * mac.WorkerHourlyRateSnapshot);
            decimal mCost = MoqaysaCalculationService.Round2(machineHours * mac.MachineHourlyRateSnapshot);

            moqaysa.MachineryItems.Add(new MoqaysaMachineryItem
            {
                MachineryId = mac.MachineryId,
                MachineryNameSnapshot = mac.MachineryNameSnapshot?.Trim() ?? "آلة",
                Hours = workerHours,
                MachineHours = machineHours,
                WorkerHourlyRateSnapshot = mac.WorkerHourlyRateSnapshot,
                TotalWorkerWages = wCost,
                MachineHourlyRateSnapshot = mac.MachineHourlyRateSnapshot,
                TotalMachineOperatingCost = mCost
            });
        }

        await AssignAccountSharesAsync(moqaysa, dto.AccountShares, customer.AccountId, ct);

        _context.Moqaysat.Add(moqaysa);
        await _context.SaveChangesAsync(ct);

        await _context.Entry(moqaysa).Reference(m => m.Customer).Query().Include(c => c.Account).LoadAsync(ct);
        await _context.Entry(moqaysa).Collection(m => m.AccountShares).Query().Include(s => s.Account).LoadAsync(ct);
        return MapToDetailViewModel(moqaysa);
    }

    public async Task<MoqaysaDetailViewModel?> UpdateAsync(int id, MoqaysaSaveDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var moqaysa = await _context.Moqaysat
            .IgnoreQueryFilters()
            .Include(m => m.Customer)
                .ThenInclude(c => c!.Account)
            .Include(m => m.MaterialItems)
            .Include(m => m.MachineryItems)
            .Include(m => m.AccountShares)
            .FirstOrDefaultAsync(m => m.MoqaysaId == id, ct);

        if (moqaysa == null) return null;

        if (!moqaysa.IsActive)
            throw new InvalidOperationException("لا يمكن تعديل مقايسة معطلة؛ يرجى إعادة تفعيلها أولاً.");

        if (moqaysa.IsIncludedInTasweya || moqaysa.AccountShares.Any(s => s.IsIncludedInTasweya))
            throw new InvalidOperationException("لا يمكن تعديل المقايسة لأنها مُدرجة بالفعل (أو إحدى حصصها المالية مُدرجة) في كشف تسوية / مطالبة رسمية");

        var customer = await _context.Customers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.CustomerId == dto.CustomerId, ct);
        if (customer == null)
            throw new InvalidOperationException("الجهة الطالبة غير موجودة");
        if (!customer.IsActive)
            throw new InvalidOperationException($"لا يمكن استخدام الجهة الطالبة ({customer.CustomerNameAr}) لأنها معطلة حالياً");

        await ValidateMaterialsActiveAsync(dto.MaterialItems, ct);

        // Validate machinery active & maintenance status (MED-11)
        await ValidateMachineriesOperationalAsync(dto.MachineryItems, ct);

        var calc = await PerformCalculationInternalAsync(dto, ct);

        if (!string.IsNullOrWhiteSpace(dto.JobOrderNumber))
        {
            moqaysa.JobOrderNumber = dto.JobOrderNumber.Trim();
        }
        moqaysa.CustomerId = dto.CustomerId;
        moqaysa.RequiredQuantityText = dto.RequiredQuantityText?.Trim() ?? "";
        moqaysa.SpecificationsText = dto.SpecificationsText?.Trim() ?? "";

        moqaysa.RawMaterials = calc.RawMaterials;
        moqaysa.SelectedMaterialProcessingPercent = calc.MaterialProcessingPercent;
        moqaysa.MaterialProcessingFee = calc.MaterialProcessingFee;
        moqaysa.FilmsProcessingFee = calc.FilmsProcessingFee;
        moqaysa.TotalMaterials = calc.TotalMaterials;
        moqaysa.TotalWorkerWages = calc.TotalWorkerWages;
        moqaysa.TotalMachineCosts = calc.TotalMachineCosts;
        moqaysa.SubTotal1 = calc.SubTotal1;
        moqaysa.ApplyAdminExpenses = calc.ApplyAdminExpenses;
        moqaysa.SelectedAdminExpensesPercent = calc.AdminExpensesPercent;
        moqaysa.AdminExpenses = calc.AdminExpenses;
        moqaysa.TotalExpenses = calc.TotalExpenses;
        moqaysa.ApplyMarkup = calc.ApplyMarkup;
        moqaysa.SelectedMarkupPercent = calc.SelectedMarkupPercent;
        moqaysa.MarkupAmount = calc.MarkupAmount;
        moqaysa.TotalAfterMarkup = calc.TotalAfterMarkup;
        moqaysa.SelectedMinistryOfFinancePercent = calc.MinistryOfFinancePercent;
        moqaysa.MinistryOfFinanceFee = calc.MinistryOfFinanceFee;
        moqaysa.SelectedWorkersFundPercent = calc.WorkersFundPercent;
        moqaysa.WorkersSyndicateFund = calc.WorkersSyndicateFund;
        moqaysa.SubTotal2 = calc.SubTotal2;
        moqaysa.ApplyOther = calc.ApplyOther;
        moqaysa.SelectedOtherPercent = calc.OtherPercent;
        moqaysa.OtherAmount = calc.OtherAmount;
        moqaysa.SubTotal3 = calc.SubTotal3;
        moqaysa.ApplyVat = calc.ApplyVat;
        moqaysa.SelectedVatPercent = calc.VatPercent;
        moqaysa.VatAmount = calc.VatAmount;
        moqaysa.FinalGrandTotal = calc.FinalGrandTotal;

        _context.MoqaysaMaterialItems.RemoveRange(moqaysa.MaterialItems);
        _context.MoqaysaMachineryItems.RemoveRange(moqaysa.MachineryItems);
        _context.MoqaysaAccountShares.RemoveRange(moqaysa.AccountShares);

        foreach (var mat in dto.MaterialItems)
        {
            decimal total = MoqaysaCalculationService.Round2(mat.Quantity * mat.UnitPrice);
            moqaysa.MaterialItems.Add(new MoqaysaMaterialItem
            {
                MaterialId = mat.MaterialId,
                MaterialNameSnapshot = mat.MaterialNameSnapshot?.Trim() ?? "خامة",
                Quantity = mat.Quantity,
                UnitPrice = mat.UnitPrice,
                TotalPrice = total
            });
        }

        foreach (var mac in dto.MachineryItems)
        {
            decimal workerHours = mac.Hours;
            decimal machineHours = mac.MachineHours ?? mac.Hours;
            decimal wCost = MoqaysaCalculationService.Round2(workerHours * mac.WorkerHourlyRateSnapshot);
            decimal mCost = MoqaysaCalculationService.Round2(machineHours * mac.MachineHourlyRateSnapshot);

            moqaysa.MachineryItems.Add(new MoqaysaMachineryItem
            {
                MachineryId = mac.MachineryId,
                MachineryNameSnapshot = mac.MachineryNameSnapshot?.Trim() ?? "آلة",
                Hours = workerHours,
                MachineHours = machineHours,
                WorkerHourlyRateSnapshot = mac.WorkerHourlyRateSnapshot,
                TotalWorkerWages = wCost,
                MachineHourlyRateSnapshot = mac.MachineHourlyRateSnapshot,
                TotalMachineOperatingCost = mCost
            });
        }

        int defaultAccountId = moqaysa.Customer?.AccountId ?? 0;
        if (defaultAccountId == 0)
        {
            var cust = await _context.Customers.FindAsync(new object[] { moqaysa.CustomerId }, ct);
            defaultAccountId = cust?.AccountId ?? 0;
        }

        await AssignAccountSharesAsync(moqaysa, dto.AccountShares, defaultAccountId, ct);

        await _context.SaveChangesAsync(ct);

        // Reload AccountShares with Account navigation for mapping
        await _context.Entry(moqaysa).Collection(m => m.AccountShares).Query().Include(s => s.Account).LoadAsync(ct);
        return MapToDetailViewModel(moqaysa);
    }

    private async Task AssignAccountSharesAsync(
        Moqaysa moqaysa,
        List<MoqaysaAccountShareDto>? shares,
        int defaultAccountId,
        CancellationToken ct)
    {
        if (shares != null && shares.Count > 0)
        {
            if (shares.Any(s => s.SharePercentage <= 0m || s.SharePercentage > 100m))
                throw new InvalidOperationException("يجب أن تكون نسبة كل حساب دافع أكبر من ٠% ولا تتجاوز ١٠٠%.");

            var requestedIds = shares.Select(s => s.AccountId).ToList();
            if (requestedIds.Distinct().Count() != requestedIds.Count)
                throw new InvalidOperationException("لا يمكن تكرار نفس الحساب المحاسبي الدافع ضمن المقايسة الواحدة.");

            decimal totalPct = shares.Sum(s => s.SharePercentage);
            if (Math.Abs(totalPct - 100m) > 0.01m)
                throw new InvalidOperationException($"مجموع نسب الحسابات الدافعة يجب أن يساوي ١٠٠%. المجموع الحالي: {CentralPress.API.Helpers.ArabicDigits.FormatCompactDecimal(totalPct)}%");

            var existingCount = await _context.Accounts
                .CountAsync(a => a.IsActive && requestedIds.Contains(a.AccountId), ct);
            if (existingCount != requestedIds.Count)
                throw new InvalidOperationException("أحد الحسابات المحاسبية المحددة غير موجود أو معطل.");

            foreach (var share in shares)
            {
                moqaysa.AccountShares.Add(new MoqaysaAccountShare
                {
                    AccountId = share.AccountId,
                    SharePercentage = share.SharePercentage,
                    AllocatedAmount = MoqaysaCalculationService.Round2(moqaysa.FinalGrandTotal * (share.SharePercentage / 100m))
                });
            }
        }
        else if (defaultAccountId > 0)
        {
            moqaysa.AccountShares.Add(new MoqaysaAccountShare
            {
                AccountId = defaultAccountId,
                SharePercentage = 100.00m,
                AllocatedAmount = moqaysa.FinalGrandTotal
            });
        }
    }

    private sealed record MoqaysaDeletePlan(
        Moqaysa Moqaysa,
        List<Tasweya> ActiveLinkedTasweyat,
        List<Tasweya> CascadeDeleteTasweyat,
        List<Tasweya> RecalculateTasweyat,
        Dictionary<int, List<Moqaysa>> RemainingByTasweyaId,
        bool CanDelete,
        string? BlockedReason);

    private async Task<MoqaysaDeletePlan?> BuildDeletePlanAsync(int id, CancellationToken ct)
    {
        var moqaysa = await _context.Moqaysat
            .IgnoreQueryFilters()
            .Include(m => m.AccountShares)
            .Include(m => m.TasweyaLinks)
            .FirstOrDefaultAsync(m => m.MoqaysaId == id, ct);

        if (moqaysa == null || !moqaysa.IsActive)
            return null;

        var linkedTasweyaIds = moqaysa.TasweyaLinks
            .Select(l => l.TasweyaId)
            .Distinct()
            .ToList();

        var activeLinkedTasweyat = linkedTasweyaIds.Count == 0
            ? new List<Tasweya>()
            : await _context.Tasweyat
                .IgnoreQueryFilters()
                .Include(t => t.MoqaysaLinks)
                    .ThenInclude(ml => ml.Moqaysa)
                        .ThenInclude(m => m!.Customer)
                .Include(t => t.MoqaysaLinks)
                    .ThenInclude(ml => ml.Moqaysa)
                        .ThenInclude(m => m!.AccountShares)
                .Include(t => t.PaymentOrderLinks)
                    .ThenInclude(pl => pl.PaymentOrder)
                .Where(t => linkedTasweyaIds.Contains(t.TasweyaId) && t.IsActive)
                .ToListAsync(ct);

        string? blockedReason = null;
        var paidTasweya = activeLinkedTasweyat.FirstOrDefault(t => t.IsPaid);
        if (paidTasweya != null)
        {
            blockedReason = $"لا يمكن مسح المقايسة لأنها مدرجة في كشف التسوية المسدد ({paidTasweya.SettlementNumber})؛ يرجى مسح أمر الدفع المرتبط أولاً.";
        }
        else
        {
            var poTasweya = activeLinkedTasweyat.FirstOrDefault(t =>
                t.PaymentOrderLinks.Any(pl => pl.IsActive && pl.PaymentOrder != null && pl.PaymentOrder.IsActive));
            if (poTasweya != null)
            {
                blockedReason = $"لا يمكن مسح المقايسة لأنها مدرجة في كشف التسوية ({poTasweya.SettlementNumber}) المرتبط بأمر دفع نشط؛ يرجى مسح أمر الدفع أولاً.";
            }
        }

        var cascadeDeleteTasweyat = new List<Tasweya>();
        var recalculateTasweyat = new List<Tasweya>();
        var remainingByTasweyaId = new Dictionary<int, List<Moqaysa>>();

        foreach (var tasweya in activeLinkedTasweyat)
        {
            var remaining = tasweya.MoqaysaLinks
                .Where(ml => ml.MoqaysaId != id && ml.Moqaysa != null && ml.Moqaysa.IsActive)
                .Select(ml => ml.Moqaysa!)
                .GroupBy(m => m.MoqaysaId)
                .Select(g => g.First())
                .ToList();

            remainingByTasweyaId[tasweya.TasweyaId] = remaining;
            if (remaining.Count == 0)
                cascadeDeleteTasweyat.Add(tasweya);
            else
                recalculateTasweyat.Add(tasweya);
        }

        return new MoqaysaDeletePlan(
            moqaysa,
            activeLinkedTasweyat,
            cascadeDeleteTasweyat,
            recalculateTasweyat,
            remainingByTasweyaId,
            blockedReason == null,
            blockedReason);
    }

    public async Task<MoqaysaDeleteImpactViewModel?> GetDeleteImpactAsync(int id, CancellationToken ct = default)
    {
        var plan = await BuildDeletePlanAsync(id, ct);
        if (plan == null)
            return null;

        return new MoqaysaDeleteImpactViewModel
        {
            MoqaysaId = plan.Moqaysa.MoqaysaId,
            JobOrderNumber = plan.Moqaysa.JobOrderNumber,
            CanDelete = plan.CanDelete,
            BlockedReason = plan.BlockedReason,
            LinkedTasweyatCount = plan.ActiveLinkedTasweyat.Count,
            CascadeDeletedTasweyatCount = plan.CascadeDeleteTasweyat.Count,
            RecalculatedTasweyatCount = plan.RecalculateTasweyat.Count,
            CascadeDeletedSettlementNumbers = plan.CascadeDeleteTasweyat
                .Select(t => t.SettlementNumber)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList(),
            RecalculatedSettlementNumbers = plan.RecalculateTasweyat
                .Select(t => t.SettlementNumber)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList()
        };
    }

    public async Task<(bool Success, string Message, MoqaysaDeleteResultViewModel? Result)> DeleteAsync(
        int id,
        string? userId = null,
        CancellationToken ct = default)
    {
        var plan = await BuildDeletePlanAsync(id, ct);
        if (plan == null)
            return (false, "المقايسة غير موجودة أو تم مسحها بالفعل", null);

        if (!plan.CanDelete)
            return (false, plan.BlockedReason ?? "لا يمكن مسح هذه المقايسة حالياً", null);

        var allRemainingMoqaysaIds = plan.RemainingByTasweyaId.Values
            .SelectMany(list => list.Select(m => m.MoqaysaId))
            .Distinct()
            .ToList();

        var otherActiveLinksLookup = allRemainingMoqaysaIds.Count == 0
            ? new List<TasweyaMoqaysaLink>()
            : await _context.TasweyaMoqaysaLinks
                .IgnoreQueryFilters()
                .Include(l => l.Tasweya)
                .Where(l => allRemainingMoqaysaIds.Contains(l.MoqaysaId)
                            && l.Tasweya != null
                            && l.Tasweya.IsActive)
                .ToListAsync(ct);

        var deletedTasweyaIds = plan.CascadeDeleteTasweyat.Select(t => t.TasweyaId).ToList();
        var recalculatedTasweyaIds = plan.RecalculateTasweyat.Select(t => t.TasweyaId).ToList();

        void ApplySoftDelete()
        {
            foreach (var t in plan.CascadeDeleteTasweyat)
            {
                _context.TasweyaMoqaysaLinks.RemoveRange(t.MoqaysaLinks);
                t.IsActive = false;
            }

            foreach (var t in plan.RecalculateTasweyat)
            {
                var remaining = plan.RemainingByTasweyaId[t.TasweyaId];
                var linksToDeleted = t.MoqaysaLinks.Where(ml => ml.MoqaysaId == id).ToList();
                if (linksToDeleted.Count > 0)
                    _context.TasweyaMoqaysaLinks.RemoveRange(linksToDeleted);

                var itemsWithShare = new List<(Moqaysa Moqaysa, decimal SharePercentage)>();
                var remainingAccountIds = new List<int>();

                foreach (var rem in remaining)
                {
                    if (rem.AccountShares.Count == 0)
                    {
                        itemsWithShare.Add((rem, 100m));
                        if (rem.Customer != null && rem.Customer.AccountId > 0)
                            remainingAccountIds.Add(rem.Customer.AccountId);
                        continue;
                    }

                    var otherAccs = otherActiveLinksLookup
                        .Where(l => l.MoqaysaId == rem.MoqaysaId && l.TasweyaId != t.TasweyaId && l.Tasweya != null)
                        .Select(l => l.Tasweya!.AccountId)
                        .ToHashSet();

                    var coveredShares = rem.AccountShares
                        .Where(s => s.SharePercentage > 0m && !otherAccs.Contains(s.AccountId))
                        .ToList();

                    decimal pct = coveredShares.Sum(s => s.SharePercentage);
                    if (pct <= 0m)
                    {
                        var match = rem.AccountShares.FirstOrDefault(s => s.AccountId == t.AccountId);
                        if (match != null && match.SharePercentage > 0m)
                        {
                            pct = match.SharePercentage;
                            remainingAccountIds.Add(match.AccountId);
                        }
                        else
                        {
                            pct = 100m;
                        }
                    }
                    else
                    {
                        remainingAccountIds.AddRange(coveredShares.Select(s => s.AccountId));
                    }

                    if (Math.Abs(pct - 100m) <= 0.05m)
                        pct = 100m;

                    itemsWithShare.Add((rem, pct));
                }

                var totals = TasweyaService.CalculateTotals(itemsWithShare, overrideMarkupPercent: null);
                t.TotalMaterialsSum = totals.TotalMaterialsSum;
                t.TotalWorkerWagesSum = totals.TotalWorkerWagesSum;
                t.TotalMachineCostsSum = totals.TotalMachineCostsSum;
                t.AdminExpensesSum = totals.AdminExpensesSum;
                t.MarkupAmountSum = totals.MarkupAmountSum;
                t.MinistryOfFinanceSum = totals.MinistryOfFinanceSum;
                t.WorkersFundSum = totals.WorkersFundSum;
                t.OtherAmountSum = totals.OtherAmountSum;
                t.RevenuesTotal = totals.RevenuesTotal;
                t.VatTotal = totals.VatTotal;
                t.SettlementGrandTotal = totals.SettlementGrandTotal;
                t.TotalAmountInWordsAr = _tafqeetService.ToWords(totals.SettlementGrandTotal);
                t.JobOrderNumbersText = string.Join(" , ",
                    remaining.Select(r => r.JobOrderNumber).Where(j => !string.IsNullOrWhiteSpace(j)).Distinct());

                var distinctRemainingAccounts = remainingAccountIds.Where(a => a > 0).Distinct().ToList();
                if (distinctRemainingAccounts.Count > 0 && !distinctRemainingAccounts.Contains(t.AccountId))
                    t.AccountId = distinctRemainingAccounts[0];
            }

            plan.Moqaysa.IsIncludedInTasweya = false;
            foreach (var share in plan.Moqaysa.AccountShares)
                share.IsIncludedInTasweya = false;

            // Remove any leftover links on inactive Tasweyat or current links cleanly
            var activeTasweyaIdSet = plan.ActiveLinkedTasweyat.Select(x => x.TasweyaId).ToHashSet();
            var handledLinks = plan.Moqaysa.TasweyaLinks.Where(l => activeTasweyaIdSet.Contains(l.TasweyaId)).ToList();
            if (handledLinks.Count > 0)
                _context.TasweyaMoqaysaLinks.RemoveRange(handledLinks);

            plan.Moqaysa.IsActive = false;
        }

        if (_context.Database.IsRelational())
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
                ApplySoftDelete();
                await _context.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            });
        }
        else
        {
            ApplySoftDelete();
            await _context.SaveChangesAsync(ct);
        }

        if (_auditLogService != null)
        {
            await _auditLogService.LogStatusTransitionAsync(
                moduleName: "MOQAYSA",
                entityName: "Moqaysa",
                recordId: id.ToString(),
                actionType: "MoqaysaSoftDeleted",
                oldValues: new { IsActive = true, plan.Moqaysa.JobOrderNumber },
                newValues: new
                {
                    IsActive = false,
                    DeletedTasweyaIds = deletedTasweyaIds,
                    RecalculatedTasweyaIds = recalculatedTasweyaIds
                },
                userId: userId,
                ct: ct);
        }

        string msg = deletedTasweyaIds.Count > 0 && recalculatedTasweyaIds.Count > 0
            ? "تم مسح المقايسة ومسح كشوف التسوية الوحيدة وإعادة حساب كشوف التسوية المتبقية بنجاح"
            : deletedTasweyaIds.Count > 0
                ? "تم مسح المقايسة ومسح كشف التسوية المرتبط بها بنجاح"
                : recalculatedTasweyaIds.Count > 0
                    ? "تم مسح المقايسة وإعادة حساب كشف التسوية المرتبط للمقايسات المتبقية بنجاح"
                    : "تم مسح المقايسة بنجاح";

        return (true, msg, new MoqaysaDeleteResultViewModel
        {
            DeletedMoqaysaId = id,
            DeletedTasweyaIds = deletedTasweyaIds,
            RecalculatedTasweyaIds = recalculatedTasweyaIds
        });
    }

    public async Task<bool> ToggleActiveAsync(int id, CancellationToken ct = default)
    {
        var item = await _context.Moqaysat.IgnoreQueryFilters().FirstOrDefaultAsync(m => m.MoqaysaId == id, ct);
        if (item == null) return false;

        if (item.IsActive)
        {
            var (success, message, _) = await DeleteAsync(id, null, ct);
            if (!success)
                throw new InvalidOperationException(message);
            return false;
        }

        item.IsActive = true;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<byte[]?> ExportWordAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var doc = await _documentService.RenderMoqaysaAsync(id, CentralPress.API.Documents.DocFormat.Docx, ct);
            return doc.Bytes;
        }
        catch (KeyNotFoundException)
        {
            return null;
        }
    }

    public async Task<byte[]?> ExportPdfAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var doc = await _documentService.RenderMoqaysaAsync(id, CentralPress.API.Documents.DocFormat.Pdf, ct);
            return doc.Bytes;
        }
        catch (KeyNotFoundException)
        {
            return null;
        }
    }

    private async Task<MoqaysaCalculationResult> PerformCalculationInternalAsync(MoqaysaSaveDto dto, CancellationToken ct)
    {
        decimal rawMaterialsSum = dto.MaterialItems.Sum(m => MoqaysaCalculationService.Round2(m.Quantity * m.UnitPrice));
        decimal totalWorkerWages = dto.MachineryItems.Sum(m => MoqaysaCalculationService.Round2(m.Hours * m.WorkerHourlyRateSnapshot));
        decimal totalMachineCosts = dto.MachineryItems.Sum(m =>
        {
            decimal machineHours = m.MachineHours ?? m.Hours;
            return MoqaysaCalculationService.Round2(machineHours * m.MachineHourlyRateSnapshot);
        });

        var configs = await _context.CostingFormulaConfigs.Where(c => c.IsActive).ToListAsync(ct);
        var matProcCfg = configs.FirstOrDefault(c => c.FieldKey == "MATERIAL_PROCESSING");
        var adminExpCfg = configs.FirstOrDefault(c => c.FieldKey == "ADMIN_EXPENSES");
        var mofCfg = configs.FirstOrDefault(c => c.FieldKey == "MINISTRY_OF_FINANCE");
        var workersCfg = configs.FirstOrDefault(c => c.FieldKey == "WORKERS_FUND");
        var otherCfg = configs.FirstOrDefault(c => c.FieldKey == "OTHER");
        var vatCfg = configs.FirstOrDefault(c => c.FieldKey == "VAT");

        decimal parsedQuantity = ParseQuantity(dto.RequiredQuantityText);

        var input = new MoqaysaCalculationInput
        {
            RawMaterials = rawMaterialsSum,
            FilmsProcessingFee = dto.FilmsProcessingFee,
            TotalWorkerWages = totalWorkerWages,
            TotalMachineCosts = totalMachineCosts,

            ApplyAdminExpenses = dto.ApplyAdminExpenses,
            ApplyMarkup = dto.ApplyMarkup,
            SelectedMarkupPercent = dto.SelectedMarkupPercent,
            ApplyOther = dto.ApplyOther,
            ApplyVat = dto.ApplyVat,

            MaterialProcessingPercent = dto.SelectedMaterialProcessingPercent ?? matProcCfg?.DefaultPercentage ?? 5.5m,
            AdminExpensesPercent = dto.SelectedAdminExpensesPercent ?? adminExpCfg?.DefaultPercentage ?? 8.5m,
            MinistryOfFinancePercent = dto.SelectedMinistryOfFinancePercent ?? mofCfg?.DefaultPercentage ?? 15.0m,
            WorkersFundPercent = dto.SelectedWorkersFundPercent ?? workersCfg?.DefaultPercentage ?? 10.0m,
            WorkersFundBaseMode = workersCfg?.WorkersFundBaseMode ?? "DiffTotalMinusMaterials",
            OtherPercent = dto.SelectedOtherPercent ?? otherCfg?.DefaultPercentage ?? 10.0m,
            VatPercent = dto.SelectedVatPercent ?? vatCfg?.DefaultPercentage ?? 14.0m,

            Quantity = parsedQuantity
        };

        return _calculationService.Calculate(input);
    }

    private async Task ValidateMaterialsActiveAsync(List<MaterialItemInputDto> materialItems, CancellationToken ct)
    {
        var linkedMaterialIds = materialItems
            .Where(m => m.MaterialId.HasValue && m.MaterialId.Value > 0)
            .Select(m => m.MaterialId!.Value)
            .Distinct()
            .ToList();

        if (linkedMaterialIds.Count == 0) return;

        var materials = await _context.Materials
            .IgnoreQueryFilters()
            .Where(m => linkedMaterialIds.Contains(m.MaterialId))
            .ToListAsync(ct);

        foreach (var matId in linkedMaterialIds)
        {
            var mat = materials.FirstOrDefault(m => m.MaterialId == matId);
            if (mat == null)
                throw new InvalidOperationException($"الخامة برقم ({matId}) غير موجودة.");
            if (!mat.IsActive)
                throw new InvalidOperationException($"لا يمكن استخدام الخامة '{mat.MaterialNameAr}' لأنها معطلة حالياً.");
        }
    }

    private async Task ValidateMachineriesOperationalAsync(List<MachineryItemInputDto> machineryItems, CancellationToken ct)
    {
        var scheduled = machineryItems
            .Where(m => m.Hours > 0m || (m.MachineHours.HasValue && m.MachineHours.Value > 0m))
            .ToList();

        if (scheduled.Count == 0) return;

        var macIds = scheduled.Select(m => m.MachineryId).Distinct().ToList();
        var machineries = await _context.Machineries
            .IgnoreQueryFilters()
            .Where(m => macIds.Contains(m.MachineryId))
            .ToListAsync(ct);

        foreach (var item in scheduled)
        {
            var mac = machineries.FirstOrDefault(m => m.MachineryId == item.MachineryId);
            if (mac == null)
                throw new InvalidOperationException($"الماكينة / بند العمالة برقم ({item.MachineryId}) غير موجود.");
            if (!mac.IsActive)
                throw new InvalidOperationException(
                    $"لا يمكن استخدام '{mac.MachineryNameAr}' لأنها معطلة حالياً.");
            if (string.Equals(mac.MaintenanceStatus, "UnderMaintenance", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(mac.MaintenanceStatus, "OutOfService", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"لا يمكن جدولة ساعات تشغيل على الآلة '{mac.MachineryNameAr}' لأن حالتها الحالية: {mac.MaintenanceStatus}");
            }
        }
    }

    private static MoqaysaDetailViewModel MapToDetailViewModel(Moqaysa m)
    {
        decimal parsedQuantity = ParseQuantity(m.RequiredQuantityText);
        decimal unitPriceBeforeVat = parsedQuantity > 0 ? MoqaysaCalculationService.Round4(m.SubTotal3 / parsedQuantity) : 0m;
        decimal finalUnitPrice = parsedQuantity > 0 ? MoqaysaCalculationService.Round4(m.FinalGrandTotal / parsedQuantity) : 0m;

        return new MoqaysaDetailViewModel
        {
            MoqaysaId = m.MoqaysaId,
            JobOrderNumber = m.JobOrderNumber,
            CustomerId = m.CustomerId,
            CustomerName = m.Customer?.CustomerNameAr,
            AccountCode = m.Customer?.Account?.AccountCode,
            Customer = m.Customer != null ? new CustomerViewModel
            {
                CustomerId = m.Customer.CustomerId,
                CustomerNameAr = m.Customer.CustomerNameAr,
                AccountId = m.Customer.AccountId,
                AccountCode = m.Customer.Account?.AccountCode,
                AccountNameAr = m.Customer.Account?.AccountNameAr ?? string.Empty,
                DebitHeaderTextAr = m.Customer.Account?.DebitHeaderTextAr,
                Phone = m.Customer.Phone,
                Email = m.Customer.Email,
                Address = m.Customer.Address,
                Notes = m.Customer.Notes,
                IsActive = m.Customer.IsActive
            } : null,
            RequiredQuantityText = m.RequiredQuantityText,
            SpecificationsText = m.SpecificationsText,
            RawMaterials = m.RawMaterials,
            MaterialProcessingPercent = m.SelectedMaterialProcessingPercent,
            MaterialProcessingFee = m.MaterialProcessingFee,
            FilmsProcessingFee = m.FilmsProcessingFee,
            TotalMaterials = m.TotalMaterials,
            TotalWorkerWages = m.TotalWorkerWages,
            TotalMachineCosts = m.TotalMachineCosts,
            SubTotal1 = m.SubTotal1,
            ApplyAdminExpenses = m.ApplyAdminExpenses,
            AdminExpensesPercent = m.SelectedAdminExpensesPercent,
            AdminExpenses = m.AdminExpenses,
            TotalExpenses = m.TotalExpenses,
            ApplyMarkup = m.ApplyMarkup,
            SelectedMarkupPercent = m.SelectedMarkupPercent,
            MarkupAmount = m.MarkupAmount,
            TotalAfterMarkup = m.TotalAfterMarkup,
            MinistryOfFinancePercent = m.SelectedMinistryOfFinancePercent,
            MinistryOfFinanceFee = m.MinistryOfFinanceFee,
            WorkersFundPercent = m.SelectedWorkersFundPercent,
            WorkersSyndicateFund = m.WorkersSyndicateFund,
            SubTotal2 = m.SubTotal2,
            ApplyOther = m.ApplyOther,
            OtherPercent = m.SelectedOtherPercent,
            OtherAmount = m.OtherAmount,
            SubTotal3 = m.SubTotal3,
            ApplyVat = m.ApplyVat,
            VatPercent = m.SelectedVatPercent,
            VatAmount = m.VatAmount,
            FinalGrandTotal = m.FinalGrandTotal,
            ParsedQuantity = parsedQuantity,
            UnitPriceBeforeVat = unitPriceBeforeVat,
            FinalUnitPrice = finalUnitPrice,
            IsIncludedInTasweya = m.IsIncludedInTasweya,
            IsPaid = m.IsPaid,
            IsActive = m.IsActive,
            CreatedAtUtc = m.CreatedAtUtc,
            CreatedByUserId = m.CreatedByUserId,
            MaterialItems = m.MaterialItems.Select(mat => new MoqaysaMaterialItemViewModel
            {
                ItemId = mat.ItemId,
                MoqaysaId = mat.MoqaysaId,
                MaterialId = mat.MaterialId,
                MaterialNameSnapshot = mat.MaterialNameSnapshot,
                Quantity = mat.Quantity,
                UnitPrice = mat.UnitPrice,
                TotalPrice = mat.TotalPrice
            }).ToList(),
            MachineryItems = m.MachineryItems
                .OrderBy(mac => mac.Machinery != null ? mac.Machinery.DisplayOrder : int.MaxValue)
                .ThenBy(mac => mac.MachineryId)
                .Select(mac => new MoqaysaMachineryItemViewModel
                {
                    ItemId = mac.OperationId,
                    MoqaysaId = mac.MoqaysaId,
                    MachineryId = mac.MachineryId,
                    MachineryNameSnapshot = mac.MachineryNameSnapshot,
                    Hours = mac.Hours,
                    MachineHours = mac.MachineHours > 0m
                        ? mac.MachineHours
                        : (mac.TotalMachineOperatingCost > 0m
                            ? (mac.MachineHourlyRateSnapshot > 0m
                                ? Math.Round(mac.TotalMachineOperatingCost / mac.MachineHourlyRateSnapshot, 2, MidpointRounding.AwayFromZero)
                                : mac.Hours)
                            : 0m),
                    WorkerHourlyRateSnapshot = mac.WorkerHourlyRateSnapshot,
                    TotalWorkerWages = mac.TotalWorkerWages,
                    MachineHourlyRateSnapshot = mac.MachineHourlyRateSnapshot,
                    TotalMachineOperatingCost = mac.TotalMachineOperatingCost
                }).ToList(),
            AccountShares = m.AccountShares.Select(s => new MoqaysaAccountShareViewModel
            {
                ShareId = s.ShareId,
                AccountId = s.AccountId,
                AccountNameAr = s.Account?.AccountNameAr ?? string.Empty,
                DebitHeaderTextAr = s.Account?.DebitHeaderTextAr ?? string.Empty,
                SharePercentage = s.SharePercentage,
                AllocatedAmount = s.AllocatedAmount,
                IsIncludedInTasweya = s.IsIncludedInTasweya,
                IsPaid = s.IsPaid,
                PaidAtUtc = s.PaidAtUtc
            }).ToList()
        };
    }
}
