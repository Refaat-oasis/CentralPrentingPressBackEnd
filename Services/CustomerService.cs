using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CentralPress.API.Data;
using CentralPress.API.DTOs;
using CentralPress.API.Entities;
using CentralPress.API.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CentralPress.API.Services;

public class CustomerService : ICustomerService
{
    private static readonly SemaphoreSlim _accountLock = new(1, 1);
    private readonly ApplicationDbContext _context;

    public CustomerService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CustomerViewModel>> GetAllCustomersAsync(bool activeOnly = false, CancellationToken ct = default)
    {
        var list = await BuildBaseCustomerQuery(activeOnly, null, null)
            .OrderBy(c => c.CustomerNameAr)
            .ToListAsync(ct);

        return list.Select(MapToCustomerViewModel).ToList();
    }

    public async Task<PagedResultViewModel<CustomerViewModel>> GetPagedCustomersAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        bool? isActive = null,
        int? accountId = null,
        bool activeOnly = false,
        CancellationToken ct = default)
    {
        int safePage = Math.Max(1, page);
        int safePageSize = Math.Clamp(pageSize, 1, 200);

        var baseQuery = BuildBaseCustomerQuery(activeOnly, accountId, search);
        int activeCount = await baseQuery.CountAsync(c => c.IsActive, ct);
        int inactiveCount = await baseQuery.CountAsync(c => !c.IsActive, ct);

        var filtered = isActive.HasValue ? baseQuery.Where(c => c.IsActive == isActive.Value) : baseQuery;
        int totalCount = isActive.HasValue ? (isActive.Value ? activeCount : inactiveCount) : activeCount + inactiveCount;

        var list = await filtered
            .OrderBy(c => c.CustomerNameAr)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToListAsync(ct);

        return PagedResultViewModel<CustomerViewModel>.Create(list.Select(MapToCustomerViewModel).ToList(), totalCount, safePage, safePageSize, activeCount, inactiveCount);
    }

    private IQueryable<Customer> BuildBaseCustomerQuery(bool activeOnly, int? accountId, string? search)
    {
        var query = _context.Customers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(c => c.Account)
            .Where(c => !c.IsDeleted)
            .AsQueryable();

        if (activeOnly) query = query.Where(c => c.IsActive);
        if (accountId.HasValue) query = query.Where(c => c.AccountId == accountId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string trimmed = search.Trim();
            query = query.Where(c =>
                c.CustomerNameAr.Contains(trimmed) ||
                (c.Phone != null && c.Phone.Contains(trimmed)) ||
                (c.Email != null && c.Email.Contains(trimmed)) ||
                (c.Account != null && (c.Account.AccountNameAr.Contains(trimmed) || c.Account.AccountCode.Contains(trimmed))));
        }

        return query;
    }

    public async Task<CustomerViewModel?> GetCustomerByIdAsync(int id, CancellationToken ct = default)
    {
        var customer = await _context.Customers
            .IgnoreQueryFilters()
            .Include(c => c.Account)
            .FirstOrDefaultAsync(c => c.CustomerId == id && !c.IsDeleted, ct);

        return customer == null ? null : MapToCustomerViewModel(customer);
    }

    public async Task<CustomerViewModel> CreateCustomerAsync(CustomerDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.CustomerNameAr))
            throw new ArgumentException("يرجى كتابة اسم الجهة الطالبة / العميل", nameof(dto.CustomerNameAr));

        var accountExists = await _context.Accounts.AnyAsync(a => a.AccountId == dto.AccountId, ct);
        if (!accountExists)
            throw new InvalidOperationException("الحساب المختار غير صحيح أو غير موجود");

        var customer = new Customer
        {
            CustomerNameAr = dto.CustomerNameAr.Trim(),
            AccountId = dto.AccountId,
            Phone = dto.Phone?.Trim(),
            Email = dto.Email?.Trim(),
            Address = dto.Address?.Trim(),
            Notes = dto.Notes?.Trim(),
            IsActive = true
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(ct);

        await _context.Entry(customer).Reference(c => c.Account).LoadAsync(ct);

        return MapToCustomerViewModel(customer);
    }

    public async Task<CustomerViewModel?> UpdateCustomerAsync(int id, CustomerDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var customer = await _context.Customers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.CustomerId == id && !c.IsDeleted, ct);
        if (customer == null) return null;

        if (string.IsNullOrWhiteSpace(dto.CustomerNameAr))
            throw new ArgumentException("يرجى كتابة اسم الجهة الطالبة / العميل", nameof(dto.CustomerNameAr));

        var accountExists = await _context.Accounts.AnyAsync(a => a.AccountId == dto.AccountId && a.IsActive && !a.IsDeleted, ct);
        if (!accountExists)
            throw new InvalidOperationException("الحساب المختار غير صحيح أو معطل");

        customer.CustomerNameAr = dto.CustomerNameAr.Trim();
        customer.AccountId = dto.AccountId;
        customer.Phone = dto.Phone?.Trim();
        customer.Email = dto.Email?.Trim();
        customer.Address = dto.Address?.Trim();
        customer.Notes = dto.Notes?.Trim();

        await _context.SaveChangesAsync(ct);
        await _context.Entry(customer).Reference(c => c.Account).LoadAsync(ct);

        return MapToCustomerViewModel(customer);
    }

    public async Task<bool> ToggleCustomerActiveAsync(int id, CancellationToken ct = default)
    {
        var customer = await _context.Customers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.CustomerId == id && !c.IsDeleted, ct);
        if (customer == null) return false;

        customer.IsActive = !customer.IsActive;
        await _context.SaveChangesAsync(ct);
        return customer.IsActive;
    }

    public async Task<bool> DeleteCustomerAsync(int id, CancellationToken ct = default)
    {
        var customer = await _context.Customers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.CustomerId == id && !c.IsDeleted, ct);
        if (customer == null) return false;

        decimal unpaidMoqaysat = await _context.Moqaysat
            .AsNoTracking()
            .Where(m => m.CustomerId == id && m.IsActive && !m.IsPaid && m.FinalGrandTotal > 0m)
            .SumAsync(m => (decimal?)m.FinalGrandTotal, ct) ?? 0m;

        decimal unpaidTasweyat = await _context.Tasweyat
            .AsNoTracking()
            .Where(t => t.CustomerId == id && t.IsActive && !t.IsPaid && t.SettlementGrandTotal > 0m)
            .SumAsync(t => (decimal?)t.SettlementGrandTotal, ct) ?? 0m;

        decimal unpaidShares = await _context.MoqaysaAccountShares
            .AsNoTracking()
            .Where(s => s.Moqaysa != null && s.Moqaysa.CustomerId == id && s.Moqaysa.IsActive && !s.IsPaid && s.AllocatedAmount > 0m)
            .SumAsync(s => (decimal?)s.AllocatedAmount, ct) ?? 0m;

        decimal unpaidAmount = Math.Max(unpaidMoqaysat, Math.Max(unpaidTasweyat, unpaidShares));
        if (unpaidAmount > 0m)
        {
            throw new InvalidOperationException($"لا يمكن مسح الجهة الطالبة لوجود مستحقات مالية غير مسددة بقيمة {unpaidAmount:N2} ج.م.");
        }

        customer.IsDeleted = true;
        customer.IsActive = false;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<List<AccountViewModel>> GetAllAccountsAsync(bool activeOnly = false, CancellationToken ct = default)
    {
        var list = await BuildBaseAccountQuery(activeOnly, null)
            .OrderBy(a => a.AccountId)
            .ToListAsync(ct);

        return list.Select(MapToAccountViewModel).ToList();
    }

    public async Task<PagedResultViewModel<AccountViewModel>> GetPagedAccountsAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        bool? isActive = null,
        bool includeInactive = false,
        CancellationToken ct = default)
    {
        int safePage = Math.Max(1, page);
        int safePageSize = Math.Clamp(pageSize, 1, 200);

        var baseQuery = BuildBaseAccountQuery(!includeInactive, search);
        int activeCount = await baseQuery.CountAsync(a => a.IsActive, ct);
        int inactiveCount = await baseQuery.CountAsync(a => !a.IsActive, ct);

        var filtered = isActive.HasValue ? baseQuery.Where(a => a.IsActive == isActive.Value) : baseQuery;
        int totalCount = isActive.HasValue ? (isActive.Value ? activeCount : inactiveCount) : activeCount + inactiveCount;

        var list = await filtered
            .OrderBy(a => a.AccountId)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToListAsync(ct);

        return PagedResultViewModel<AccountViewModel>.Create(list.Select(MapToAccountViewModel).ToList(), totalCount, safePage, safePageSize, activeCount, inactiveCount);
    }

    private IQueryable<AccountEntity> BuildBaseAccountQuery(bool activeOnly, string? search)
    {
        var query = _context.Accounts
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(a => !a.IsDeleted)
            .AsQueryable();

        if (activeOnly) query = query.Where(a => a.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string trimmed = search.Trim();
            query = query.Where(a =>
                a.AccountNameAr.Contains(trimmed) ||
                a.AccountCode.Contains(trimmed) ||
                (a.DebitHeaderTextAr != null && a.DebitHeaderTextAr.Contains(trimmed)));
        }

        return query;
    }

    public async Task<AccountViewModel?> GetAccountByIdAsync(int id, CancellationToken ct = default)
    {
        var account = await _context.Accounts
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.AccountId == id && !a.IsDeleted, ct);
        return account == null ? null : MapToAccountViewModel(account);
    }

    public async Task<AccountViewModel> CreateAccountAsync(AccountSaveDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.AccountNameAr))
            throw new ArgumentException("يرجى إدخال اسم الحساب المحاسبي", nameof(dto.AccountNameAr));

        await _accountLock.WaitAsync(ct);
        try
        {
            if (!string.IsNullOrWhiteSpace(dto.AccountCode))
            {
                var trimmedCode = dto.AccountCode.Trim();
                var codeExists = await _context.Accounts
                    .IgnoreQueryFilters()
                    .AnyAsync(a => a.AccountCode == trimmedCode, ct);
                if (codeExists)
                    throw new InvalidOperationException($"كود الحساب المحاسبي '{trimmedCode}' مستخدم بالفعل");
            }

            if (_context.Database.IsRelational())
            {
                var strategy = _context.Database.CreateExecutionStrategy();
                return await strategy.ExecuteAsync(async () =>
                {
                    await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

                    var account = await GenerateAndSaveAccountInternalAsync(dto, ct);

                    await transaction.CommitAsync(ct);
                    return account;
                });
            }
            else
            {
                return await GenerateAndSaveAccountInternalAsync(dto, ct);
            }
        }
        finally
        {
            _accountLock.Release();
        }
    }

    private async Task<AccountViewModel> GenerateAndSaveAccountInternalAsync(AccountSaveDto dto, CancellationToken ct)
    {
        int currentMaxId = await _context.Accounts
            .IgnoreQueryFilters()
            .MaxAsync(a => (int?)a.AccountId, ct) ?? 0;

        int nextId = currentMaxId + 1;
        string accountCode = string.IsNullOrWhiteSpace(dto.AccountCode)
            ? $"ACC-{nextId}"
            : dto.AccountCode.Trim();

        while (await _context.Accounts.IgnoreQueryFilters().AnyAsync(a => a.AccountCode == accountCode, ct))
        {
            nextId++;
            accountCode = $"ACC-{nextId}";
        }

        var account = new AccountEntity
        {
            AccountId = nextId,
            AccountCode = accountCode,
            AccountNameAr = dto.AccountNameAr.Trim(),
            DebitHeaderTextAr = FormatDebitHeaderText(dto.DebitHeaderTextAr, dto.AccountNameAr),
            IsActive = true
        };

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync(ct);

        return MapToAccountViewModel(account);
    }

    public async Task<AccountViewModel?> UpdateAccountAsync(int id, AccountSaveDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var account = await _context.Accounts
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.AccountId == id && !a.IsDeleted, ct);
        if (account == null) return null;

        if (string.IsNullOrWhiteSpace(dto.AccountNameAr))
            throw new ArgumentException("يرجى إدخال اسم الحساب المحاسبي", nameof(dto.AccountNameAr));

        if (!string.IsNullOrWhiteSpace(dto.AccountCode))
        {
            var trimmedCode = dto.AccountCode.Trim();
            var codeExists = await _context.Accounts
                .IgnoreQueryFilters()
                .AnyAsync(a => a.AccountCode == trimmedCode && a.AccountId != id, ct);
            if (codeExists)
                throw new InvalidOperationException($"كود الحساب المحاسبي '{trimmedCode}' مستخدم بالفعل");
            account.AccountCode = trimmedCode;
        }

        account.AccountNameAr = dto.AccountNameAr.Trim();
        if (!string.IsNullOrWhiteSpace(dto.DebitHeaderTextAr))
            account.DebitHeaderTextAr = FormatDebitHeaderText(dto.DebitHeaderTextAr, dto.AccountNameAr);

        await _context.SaveChangesAsync(ct);
        return MapToAccountViewModel(account);
    }

    private static string FormatDebitHeaderText(string? text, string fallbackName)
    {
        var raw = string.IsNullOrWhiteSpace(text) ? fallbackName : text.Trim();
        var cleaned = System.Text.RegularExpressions.Regex.Replace(raw, @"^من\s*حـ?\s*[\/\\:]\s*", "").Trim();
        return $"من حـ / {cleaned}";
    }

    public async Task<bool> ToggleAccountActiveAsync(int id, CancellationToken ct = default)
    {
        var account = await _context.Accounts
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.AccountId == id && !a.IsDeleted, ct);
        if (account == null) return false;

        account.IsActive = !account.IsActive;
        await _context.SaveChangesAsync(ct);
        return account.IsActive;
    }

    public async Task<bool> DeleteAccountAsync(int id, CancellationToken ct = default)
    {
        var account = await _context.Accounts
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(a => a.AccountId == id && !a.IsDeleted, ct);
        if (account == null) return false;

        decimal unpaidShares = await _context.MoqaysaAccountShares
            .AsNoTracking()
            .Where(s => s.AccountId == id && s.Moqaysa != null && s.Moqaysa.IsActive && !s.IsPaid && s.AllocatedAmount > 0m)
            .SumAsync(s => (decimal?)s.AllocatedAmount, ct) ?? 0m;

        decimal unpaidLegacyMoqaysat = await _context.Moqaysat
            .AsNoTracking()
            .Where(m => m.Customer != null && m.Customer.AccountId == id && m.IsActive && !m.IsPaid && !m.AccountShares.Any() && m.FinalGrandTotal > 0m)
            .SumAsync(m => (decimal?)m.FinalGrandTotal, ct) ?? 0m;

        decimal unpaidTasweyat = await _context.Tasweyat
            .AsNoTracking()
            .Where(t => t.AccountId == id && t.IsActive && !t.IsPaid && t.SettlementGrandTotal > 0m)
            .SumAsync(t => (decimal?)t.SettlementGrandTotal, ct) ?? 0m;

        decimal unpaidAmount = Math.Max(unpaidShares + unpaidLegacyMoqaysat, unpaidTasweyat);
        if (unpaidAmount > 0m)
        {
            throw new InvalidOperationException($"لا يمكن مسح الحساب المحاسبي لوجود مستحقات مالية غير مسددة بقيمة {unpaidAmount:N2} ج.م.");
        }

        account.IsDeleted = true;
        account.IsActive = false;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    private static CustomerViewModel MapToCustomerViewModel(Customer c) => new()
    {
        CustomerId = c.CustomerId,
        CustomerNameAr = c.CustomerNameAr,
        AccountId = c.AccountId,
        AccountCode = c.Account?.AccountCode,
        AccountNameAr = c.Account?.AccountNameAr ?? "غير محدد",
        DebitHeaderTextAr = c.Account?.DebitHeaderTextAr ?? "",
        Phone = c.Phone,
        Email = c.Email,
        Address = c.Address,
        Notes = c.Notes,
        IsActive = c.IsActive
    };

    private static AccountViewModel MapToAccountViewModel(AccountEntity a) => new()
    {
        AccountId = a.AccountId,
        AccountCode = a.AccountCode,
        AccountNameAr = a.AccountNameAr,
        DebitHeaderTextAr = a.DebitHeaderTextAr,
        IsActive = a.IsActive
    };
}
