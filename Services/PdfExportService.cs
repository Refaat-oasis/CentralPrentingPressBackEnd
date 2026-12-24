using System;
using System.IO;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CentralPress.API.Entities;
using CentralPress.API.Helpers;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CentralPress.API.Services;

public class PdfExportService
{
    static PdfExportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;

        // Register embedded / local Arabic TrueType fonts if present in Assets or Fonts folder
        string[] fontFolders = [
            Path.Combine(AppContext.BaseDirectory, "Fonts"),
            Path.Combine(AppContext.BaseDirectory, "Assets")
        ];

        foreach (var dir in fontFolders)
        {
            if (Directory.Exists(dir))
            {
                foreach (var file in Directory.GetFiles(dir, "*.ttf"))
                {
                    try
                    {
                        using var stream = File.OpenRead(file);
                        FontManager.RegisterFont(stream);
                    }
                    catch { }
                }
            }
        }
    }

    private static byte[]? _logoBytes;
    private static byte[]? GetUniversityLogoBytes()
    {
        if (_logoBytes != null) return _logoBytes;

        string[] possiblePaths = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "assets", "assiut-univ-logo.png"),
            Path.Combine(Directory.GetCurrentDirectory(), "assets", "assiut-univ-logo.png"),
            Path.Combine(Directory.GetCurrentDirectory(), "CentralPrentingPressBackEnd", "assets", "assiut-univ-logo.png"),
            Path.Combine(Directory.GetCurrentDirectory(), "..", "CentralPrentingPressFrontEnd", "src", "assets", "assiut-univ-logo.png")
        };

        foreach (var path in possiblePaths)
        {
            if (File.Exists(path))
            {
                try
                {
                    _logoBytes = File.ReadAllBytes(path);
                    return _logoBytes;
                }
                catch { }
            }
        }
        return null;
    }

    public byte[] ExportMoqaysaToPdf(Moqaysa m)
    {
        decimal qty = MoqaysaService.ParseQuantity(m.RequiredQuantityText);
        decimal unitPriceBeforeVat = qty > 0m
            ? MoqaysaCalculationService.Round4(m.SubTotal3 / qty)
            : MoqaysaCalculationService.Round4(m.SubTotal3);

        string tlvBase64 = ArabicTlvQrHelper.GenerateTlvBase64(
            "مطبعة جامعة أسيوط المركزية",
            "AU-GEA-CN-FRM-001",
            m.CreatedAtUtc,
            m.FinalGrandTotal,
            m.VatAmount);

        var materials = (m.MaterialItems ?? new List<MoqaysaMaterialItem>()).ToList();
        var rawMachineries = (m.MachineryItems ?? new List<MoqaysaMachineryItem>()).ToList();
        var machineries = NormalizeMachineryRows(rawMachineries);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(0.6f, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.ContentFromRightToLeft();
                page.DefaultTextStyle(x => x.FontFamily("Cairo", "Tahoma", "Segoe UI", "Arial").FontSize(8).FontColor(Colors.Black));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        // Right: University Logo, Title & Customer (matches official reference photo)
                        row.RelativeItem(2).AlignRight().Column(c =>
                        {
                            var logo = GetUniversityLogoBytes();
                            if (logo != null)
                            {
                                c.Item().PaddingBottom(2).MaxHeight(36).MaxWidth(36).Image(logo);
                            }
                            c.Item().Text("جامعة أسيوط").Bold().FontSize(10);
                            c.Item().Text("مطبعة الجامعة المركزية").Bold().FontSize(11);
                            c.Item().Text($"الجهة الطالبة: {ArabicDigits.ToArabicPreservingTechnical(m.Customer?.CustomerNameAr ?? "غير محدد")}").FontSize(8.5f);
                            if (!string.IsNullOrWhiteSpace(m.SpecificationsText))
                            {
                                c.Item().Text($"المواصفات: {ArabicDigits.ToArabicPreservingTechnical(m.SpecificationsText)}").FontSize(7.5f);
                            }
                        });

                        // Center: Job Order Number and Quantity
                        row.RelativeItem(3).AlignCenter().Column(c =>
                        {
                            c.Item().Text($"مقايسة لإذن تشغيل رقم ( {ArabicDigits.ToArabicPreservingTechnical(m.JobOrderNumber)} )").Bold().FontSize(12).Underline();
                            c.Item().PaddingTop(2).Text($"الكمية المطلوبة: {ArabicDigits.ToArabicPreservingTechnical(m.RequiredQuantityText)} (سعر النسخة: {ArabicDigits.FormatDecimal(unitPriceBeforeVat, 4)} ج.م)").Bold().FontSize(8.5f);
                        });

                        // Left: Press Seal / ISO Box with TLV Verification
                        row.RelativeItem(2).AlignLeft().Column(c =>
                        {
                            c.Item().Border(1).BorderColor(Colors.Black).Padding(3).Column(box =>
                            {
                                box.Item().AlignCenter().Text("A.U.P - مطبعة جامعة أسيوط").Bold().FontSize(7.5f);
                                box.Item().AlignCenter().Text("نظام الجودة والاعتماد").FontSize(6.5f);
                                box.Item().AlignCenter().Text("AU-GEA-CN-FRM-001").FontSize(6f);
                                box.Item().PaddingTop(1).AlignCenter().Text($"رمز التحقق (TLV): {(tlvBase64.Length > 16 ? tlvBase64[..16] + "..." : tlvBase64)}").FontSize(5.5f);
                            });
                        });
                    });

                    col.Item().PaddingVertical(4).LineHorizontal(0.5f);
                });

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        // Right side: Elements & Calculation Cascade (7 columns = 8 sub-columns)
                        columns.RelativeColumn(3.6f); // Elements Name
                        columns.RelativeColumn(1.0f); // Hours
                        columns.RelativeColumn(0.9f); // Hourly Piaster
                        columns.RelativeColumn(1.3f); // Hourly Pound
                        columns.RelativeColumn(0.9f); // Partial Piaster
                        columns.RelativeColumn(1.4f); // Partial Pound
                        columns.RelativeColumn(0.9f); // Total Piaster
                        columns.RelativeColumn(1.4f); // Total Pound


                        // Left side: Materials (6 columns = 6 sub-columns)
                        columns.RelativeColumn(3.6f); // Material Name
                        columns.RelativeColumn(1.1f); // Quantity
                        columns.RelativeColumn(0.9f); // Unit Price Piaster
                        columns.RelativeColumn(1.3f); // Unit Price Pound
                        columns.RelativeColumn(0.9f); // Total Piaster
                        columns.RelativeColumn(1.4f); // Total Pound

                    });

                    // Master Header 1
                    table.Header(header =>
                    {
                        // Right Half: Elements & Machinery (8 cols)
                        header.Cell().RowSpan(3).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().AlignMiddle().Text("عناصر المقايسة").Bold().FontSize(8);
                        header.Cell().RowSpan(3).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().AlignMiddle().Text("الوقت\nبالساعة").Bold().FontSize(7);
                        header.Cell().ColumnSpan(2).RowSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().AlignMiddle().Text("قيمة الساعة").Bold().FontSize(7.5f);
                        header.Cell().ColumnSpan(4).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().AlignMiddle().Text("القيمة").Bold().FontSize(8);

                        // Left Half: Materials (6 cols)
                        header.Cell().ColumnSpan(6).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().AlignMiddle().Text("الخامــــــــــــات").Bold().FontSize(8);

                        // Header Row 2
                        header.Cell().ColumnSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().AlignMiddle().Text("جزئي").Bold().FontSize(7.5f);
                        header.Cell().ColumnSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().AlignMiddle().Text("كلي").Bold().FontSize(7.5f);

                        header.Cell().RowSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().AlignMiddle().Text("إسم الصنف").Bold().FontSize(7.5f);
                        header.Cell().RowSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().AlignMiddle().Text("الكمية").Bold().FontSize(7.5f);
                        header.Cell().ColumnSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().AlignMiddle().Text("ثمن الوحدة").Bold().FontSize(7.5f);
                        header.Cell().ColumnSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().AlignMiddle().Text("الجملة").Bold().FontSize(7.5f);

                        // Header Row 3 (Pound / Piaster headers)
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("ق").Bold().FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("جنيه").Bold().FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("ق").Bold().FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("جنيه").Bold().FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("ق").Bold().FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("جنيه").Bold().FontSize(7);

                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("ق").Bold().FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("جنيه").Bold().FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("ق").Bold().FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("جنيه").Bold().FontSize(7);
                    });

                    // Helper to render a material cell block on left (4 sub-columns: Name, Qty, UnitPrice, Total)
                    void RenderMaterialCells(MoqaysaMaterialItem? mat)
                    {
                        table.Cell().Border(0.5f).Padding(1).AlignRight().Text(ArabicDigits.ToArabicPreservingTechnical(mat?.MaterialNameSnapshot ?? "")).FontSize(7);
                        table.Cell().Border(0.5f).Padding(1).AlignCenter().Text(mat != null && mat.Quantity > 0 ? ArabicDigits.FormatCompactDecimal(mat.Quantity) : "").FontSize(7);
                        RenderPoundPiaster(table, mat?.UnitPrice ?? 0, blankIfZero: true);
                        RenderPoundPiaster(table, mat?.TotalPrice ?? 0, blankIfZero: true);
                    }

                    // Row 0: أجور عمال Category Header
                    table.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignRight().Text("أجور عمال :").Bold();
                    table.Cell().Border(0.5f).Padding(1).Text("");
                    RenderEmptyCells(table, 6);

                    var mat0 = 0 < materials.Count ? materials[0] : null;
                    RenderMaterialCells(mat0);

                    // Worker Wages Rows (Dynamic for all machines, minimum 11 to preserve form baseline)
                    int macCount = Math.Max(11, machineries.Count); // blank form rows pad the baseline; names come only from the system
                    for (int i = 0; i < macCount; i++)
                    {
                        var mac = i < machineries.Count ? machineries[i] : null;
                        var mat = (i + 1) < materials.Count ? materials[i + 1] : null;
                        bool hasWorker = mac != null && (mac.Hours > 0 || mac.TotalWorkerWages > 0);

                        // Right: Worker wages (Hours in Time, Rate in Hourly, Wages in جزئي, كلي left empty per Image 1)
                        table.Cell().Border(0.5f).Padding(1).AlignRight().Text(ArabicDigits.ToArabicPreservingTechnical(mac?.MachineryNameSnapshot ?? "")).FontSize(7);
                        table.Cell().Border(0.5f).Padding(1).AlignCenter().Text(mac != null && mac.Hours > 0 ? ArabicDigits.FormatCompactDecimal(mac.Hours) : "").FontSize(7);
                        RenderPoundPiaster(table, hasWorker ? mac!.WorkerHourlyRateSnapshot : 0m, blankIfZero: true);
                        RenderPoundPiaster(table, hasWorker ? mac!.TotalWorkerWages : 0m, blankIfZero: true);
                        RenderEmptyCells(table, 2);

                        // Left: Material (always preserve 6-column vertical borders)
                        RenderMaterialCells(mat);
                    }

                    // Subtotal Worker Wages Row (placed in كلي per Image 1, Time & جزئي blank)
                    table.Cell().Border(0.5f).Background(Colors.Grey.Lighten4).Padding(1).AlignRight().Text("جملة أجور العمال").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.TotalWorkerWages, isBold: true, blankIfZero: m.TotalWorkerWages <= 0m);

                    // Material row after worker subtotal (index 12 for 11 standard machines)
                    int workerSubMatIdx = macCount + 1;
                    var matWorkerSub = workerSubMatIdx < materials.Count ? materials[workerSubMatIdx] : null;
                    RenderMaterialCells(matWorkerSub);

                    // Machine Operating Subheader: مصاريف الآلات
                    table.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignRight().Text("مصاريف الآلات :").Bold();
                    table.Cell().Border(0.5f).Padding(1).Text("");
                    RenderEmptyCells(table, 6);

                    int machHeaderMatIdx = macCount + 2;
                    var matMachHeader = machHeaderMatIdx < materials.Count ? materials[machHeaderMatIdx] : null;
                    RenderMaterialCells(matMachHeader);

                    // Machine Operating Rows (Dynamic for all machines, minimum 11)
                    int maxMainMaterialsCount = macCount * 2 + 2;
                    for (int i = 0; i < macCount; i++)
                    {
                        var mac = i < machineries.Count ? machineries[i] : null;
                        int matIdx = macCount + 3 + i;
                        var mat = matIdx < materials.Count ? materials[matIdx] : null;

                        // Right: Machine Operating (Hours in Time, Rate in Hourly, Cost in جزئي, كلي left empty per Image 1)
                        decimal mHours = mac != null ? (mac.MachineHours > 0 ? mac.MachineHours : mac.Hours) : 0m;
                        bool hasMachine = mac != null && (mHours > 0 || mac.TotalMachineOperatingCost > 0);
                        table.Cell().Border(0.5f).Padding(1).AlignRight().Text(ArabicDigits.ToArabicPreservingTechnical(mac?.MachineryNameSnapshot ?? "")).FontSize(7);
                        table.Cell().Border(0.5f).Padding(1).AlignCenter().Text(mHours > 0 ? ArabicDigits.FormatCompactDecimal(mHours) : "").FontSize(7);
                        RenderPoundPiaster(table, hasMachine ? mac!.MachineHourlyRateSnapshot : 0m, blankIfZero: true);
                        RenderPoundPiaster(table, hasMachine ? mac!.TotalMachineOperatingCost : 0m, blankIfZero: true);
                        RenderEmptyCells(table, 2);

                        // Left: Material (overflow notice only on final row when > 24 materials; otherwise 6-col grid)
                        if (i == macCount - 1 && materials.Count > Math.Max(24, maxMainMaterialsCount))
                        {
                            table.Cell().ColumnSpan(6).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(1).AlignCenter()
                                .Text($"يوجد {ArabicDigits.FormatInteger(materials.Count - maxMainMaterialsCount, grouping: false)} خامة إضافية مبيّنة بالملحق (ص ٢)").Bold().FontSize(7);
                        }
                        else
                        {
                            RenderMaterialCells(mat);
                        }
                    }

                    // Subtotal Machine Costs Row
                    // Right: جملة م . الآلات (in كلي per Image 1, Time & جزئي blank)
                    table.Cell().Border(0.5f).Background(Colors.Grey.Lighten4).Padding(1).AlignRight().Text("جملة م . الآلات").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.TotalMachineCosts, isBold: true, blankIfZero: m.TotalMachineCosts <= 0m);

                    // Left: Materials Box Row 1: الجملة :
                    table.Cell().ColumnSpan(2).Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignRight().Text("الجملة :").Bold();
                    RenderEmptyCells(table, 2);
                    RenderPoundPiaster(table, m.RawMaterials, isBold: true, blankIfZero: m.RawMaterials <= 0m);

                    // Financial Cascade 1: الخامات
                    // Right: الخامات (in جزئي per Image 1)
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("الخامات :").Bold();
                    RenderEmptyCells(table, 3);
                    RenderPoundPiaster(table, m.RawMaterials, blankIfZero: m.RawMaterials <= 0m);
                    RenderEmptyCells(table, 2);

                    // Left: Materials Box Row 2: المرتجع :
                    table.Cell().ColumnSpan(2).Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignRight().Text("المرتجع :").Bold();
                    RenderEmptyCells(table, 2);
                    RenderEmptyCells(table, 2);

                    // Financial Cascade 2: م. تشغيل الخامات (in جزئي per Image 1)
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("م. تشغيل الخامات").Bold();
                    RenderEmptyCells(table, 3);
                    RenderPoundPiaster(table, m.MaterialProcessingFee, blankIfZero: m.MaterialProcessingFee <= 0m);
                    RenderEmptyCells(table, 2);

                    // Left: Materials Box Row 3: صافي الجملة :
                    table.Cell().ColumnSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(1).AlignRight().Text("صافي الجملة :").Bold();
                    RenderEmptyCells(table, 2);
                    RenderPoundPiaster(table, m.RawMaterials, isBold: true, blankIfZero: m.RawMaterials <= 0m);

                    // Financial Cascade 3: م. تشغيل الأفلام (in جزئي per Image 1)
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("م. تشغيل الأفلام").Bold();
                    RenderEmptyCells(table, 3);
                    RenderPoundPiaster(table, m.FilmsProcessingFee, blankIfZero: m.FilmsProcessingFee <= 0m);
                    RenderEmptyCells(table, 2);

                    // Left: blank cutout covering all remaining cascade lines dynamically (CRIT-09 / HIGH-17)
                    bool renderVat = m.ApplyVat || m.VatAmount > 0m;
                    uint cascadeRowSpan = renderVat ? 13u : 12u;
                    table.Cell().ColumnSpan(6).RowSpan(cascadeRowSpan).Border(0.5f).Text("");

                    // ALL Waterfall Rows from جملة الخامات down to سعر الوحدة go in كلي (Cols 7 & 8) per Reference Image 1
                    // Cascade 4: جملة الخامات
                    table.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignRight().Text("جملة الخامات").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.TotalMaterials, isBold: true);

                    // Cascade 5: الإجمالي (١)
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("الإجمالي (١)").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.SubTotal1, isBold: true);

                    // Cascade 6: مصروفات إدارية (moved to كلي per Image 1)
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("مصروفات إدارية").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.AdminExpenses, showDashIfZero: !m.ApplyAdminExpenses);

                    // Cascade 7: إجمالي المصروفات
                    table.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignRight().Text("إجمالي المصروفات").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.TotalExpenses, isBold: true);

                    // Cascade 8: النسبة (moved to كلي per Image 1)
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("النسبة").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.MarkupAmount, showDashIfZero: !m.ApplyMarkup);

                    // Cascade 9: الجملة
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("الجملة").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.TotalAfterMarkup, isBold: true);

                    // Cascade 10: وزارة المالية (moved to كلي per Image 1)
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("وزارة المالية").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.MinistryOfFinanceFee);

                    // Cascade 11: ص.ت.العاملين (moved to كلي per Image 1)
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("ص.ت.العاملين").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.WorkersSyndicateFund);

                    // Cascade 12: الإجمالي (٢)
                    table.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignRight().Text("الإجمالي (٢)").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.SubTotal2, isBold: true);

                    // Cascade 13: أخرى (moved to كلي per Image 1)
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("أخرى").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.OtherAmount, showDashIfZero: !m.ApplyOther);

                    // Cascade 14: إجمالي (٣)
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("إجمالي (٣)").Bold();
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.SubTotal3, isBold: true);

                    // Cascade 14.5: ضريبة القيمة المضافة (١٤%) - moved to كلي per Image 1
                    if (renderVat)
                    {
                        table.Cell().Border(0.5f).Padding(1).AlignRight().Text("ض. القيمة المضافة (١٤%)").Bold();
                        RenderEmptyCells(table, 5);
                        RenderPoundPiaster(table, m.VatAmount);
                    }

                    // Cascade 15: القيمة الإجمالية النهائية
                    table.Cell().Border(0.5f).Background(Colors.Grey.Lighten3).Padding(2).AlignRight().Text("القيمة الإجمالية النهائية").Bold().FontSize(8.5f);
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, m.FinalGrandTotal, isBold: true);

                    // Cascade 16: سعر الوحدة
                    table.Cell().Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignRight().Text("سعر الوحدة").Bold().FontSize(8.5f);
                    RenderEmptyCells(table, 5);
                    RenderPoundPiaster(table, unitPriceBeforeVat, isBold: true, showDashIfZero: true);
                });

                page.Footer().Column(col =>
                {
                    col.Item().PaddingTop(12).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().Text("المختص\n....................").Bold().FontSize(8.5f);
                        row.RelativeItem().AlignCenter().Text("رئيس وحدة التكاليف\n....................").Bold().FontSize(8.5f);
                        row.RelativeItem().AlignCenter().Text("مدير عام إدارة المطبعة\n....................").Bold().FontSize(8.5f);
                    });
                });
            });

            // MED-06: 2-Tier Material Overflow Strategy (Annex Page)
            if (materials.Count > 24)
            {
                container.Page(annex =>
                {
                    annex.Size(PageSizes.A4);
                    annex.Margin(0.8f, Unit.Centimetre);
                    annex.PageColor(Colors.White);
                    annex.ContentFromRightToLeft();
                    annex.DefaultTextStyle(x => x.FontFamily("Cairo", "Tahoma", "Segoe UI", "Arial").FontSize(8).FontColor(Colors.Black));

                    annex.Header().Column(col =>
                    {
                        col.Item().Row(r =>
                        {
                            r.RelativeItem().AlignRight().Text("جامعة أسيوط - مطبعة الجامعة المركزية").Bold().FontSize(10);
                            r.RelativeItem().AlignCenter().Text($"ملحق تفصيلي لخامات مقايسة رقم ( {ArabicDigits.ToArabicPreservingTechnical(m.JobOrderNumber)} )").Bold().FontSize(12).Underline();
                            r.RelativeItem().AlignLeft().Text($"الجهة: {ArabicDigits.ToArabicPreservingTechnical(m.Customer?.CustomerNameAr ?? "—")}").FontSize(8.5f);
                        });
                        col.Item().PaddingTop(3).LineHorizontal(0.5f);
                    });

                    annex.Content().PaddingTop(6).Table(tbl =>
                    {
                        tbl.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(25); // م
                            cols.RelativeColumn(5);  // إسم الصنف
                            cols.RelativeColumn(2);  // الكمية
                            cols.RelativeColumn(2);  // سعر الوحدة
                            cols.RelativeColumn(2);  // الإجمالي
                        });

                        tbl.Header(h =>
                        {
                            h.Cell().Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().Text("م").Bold();
                            h.Cell().Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().Text("إسم الصنف / الخامة").Bold();
                            h.Cell().Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().Text("الكمية").Bold();
                            h.Cell().Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().Text("سعر الوحدة").Bold();
                            h.Cell().Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().Text("الإجمالي").Bold();
                        });

                        int idx = 1;
                        foreach (var mat in materials)
                        {
                            tbl.Cell().Border(0.5f).Padding(2).AlignCenter().Text(ArabicDigits.FormatInteger(idx, grouping: false));
                            tbl.Cell().Border(0.5f).Padding(2).AlignRight().Text(ArabicDigits.ToArabicPreservingTechnical(mat.MaterialNameSnapshot ?? "—"));
                            tbl.Cell().Border(0.5f).Padding(2).AlignCenter().Text(ArabicDigits.FormatCompactDecimal(mat.Quantity));
                            tbl.Cell().Border(0.5f).Padding(2).AlignCenter().Text(ArabicDigits.FormatDecimal(mat.UnitPrice));
                            tbl.Cell().Border(0.5f).Padding(2).AlignCenter().Text(ArabicDigits.FormatDecimal(mat.TotalPrice));
                            idx++;
                        }

                        tbl.Cell().ColumnSpan(4).Border(0.5f).Background(Colors.Grey.Lighten3).Padding(3).AlignRight().Text("إجمالي قيمة كافة الخامات:").Bold();
                        tbl.Cell().Border(0.5f).Background(Colors.Grey.Lighten3).Padding(3).AlignCenter().Text($"{ArabicDigits.FormatDecimal(m.RawMaterials)} ج.م").Bold();
                    });

                    annex.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("صفحة ملحق الخامات - اعتماد مدير التكاليف: .........................").FontSize(8);
                    });
                });
            }
        });

        return document.GeneratePdf();
    }

    private static decimal ParseQuantity(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return 0m;
        var clean = ArabicDigits.NormalizeToAscii(text).Replace(",", "").Trim();
        var match = System.Text.RegularExpressions.Regex.Match(clean, @"\d+(\.\d+)?");
        if (match.Success && decimal.TryParse(match.Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var qty))
        {
            return qty;
        }
        return 0m;
    }

    /// <summary>
    /// Machinery & labour rows come strictly from the system's machinery catalog snapshot saved
    /// with the moqaysa (kept in catalog order); nothing is hard-coded or filtered out.
    /// </summary>
    public static List<MoqaysaMachineryItem> NormalizeMachineryRows(List<MoqaysaMachineryItem> rawMachineries) =>
        rawMachineries.ToList();

    private static void RenderPoundPiaster(TableDescriptor table, decimal amount, bool isBold = false, bool showDashIfZero = false, bool blankIfZero = false)
    {
        bool isZero = Math.Abs(amount) < 0.001m;
        if (isZero)
        {
            if (blankIfZero)
            {
                table.Cell().Border(0.5f).Padding(1).Text("");
                table.Cell().Border(0.5f).Padding(1).Text("");
                return;
            }
            if (showDashIfZero)
            {
                table.Cell().Border(0.5f).Padding(1).AlignCenter().Text("-").FontSize(7);
                table.Cell().Border(0.5f).Padding(1).AlignCenter().Text("-").FontSize(7);
                return;
            }
        }

        long totalPiasters = (long)Math.Round(Math.Abs(amount) * 100m, MidpointRounding.AwayFromZero);
        long p = totalPiasters / 100L;
        long pi = totalPiasters % 100L;

        string piText = (pi == 0 && p > 0) ? "-" : ArabicDigits.FormatPiasters((int)pi);
        var cPi = table.Cell().Border(0.5f).Padding(1).AlignCenter().Text(piText).FontSize(7);
        if (isBold) cPi.Bold();

        var cP = table.Cell().Border(0.5f).Padding(1).AlignCenter().Text(ArabicDigits.FormatInteger(p)).FontSize(7);
        if (isBold) cP.Bold();
    }

    private static void RenderEmptyCells(TableDescriptor table, int count)
    {
        for (int i = 0; i < count; i++)
        {
            table.Cell().Border(0.5f).Padding(1).Text("");
        }
    }

    private static void RenderEmptyDashes(TableDescriptor table, int count)
    {
        for (int i = 0; i < count; i++)
        {
            table.Cell().Border(0.5f).Padding(1).AlignCenter().Text("-");
        }
    }

    public byte[] ExportTasweyaToPdf(Tasweya t)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.0f, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.ContentFromRightToLeft();
                page.DefaultTextStyle(x => x.FontFamily("Cairo", "Tahoma", "Segoe UI", "Arial").FontSize(8).FontColor(Colors.Black));

                page.Header().Column(col =>
                {
                    col.Item().Row(r =>
                    {
                        r.RelativeItem().AlignRight().Column(c =>
                        {
                            var logo = GetUniversityLogoBytes();
                            if (logo != null)
                            {
                                c.Item().PaddingBottom(2).MaxHeight(36).MaxWidth(36).Image(logo);
                            }
                            c.Item().Text("جامعة أسيوط").Bold().FontSize(9);
                            c.Item().Text("مطبعة الجامعة المركزية").Bold().FontSize(9);
                        });

                        r.RelativeItem(2).AlignCenter().Column(c =>
                        {
                            c.Item().Text("صندوق مطبعة جامعة أسيوط").Bold().FontSize(11);
                            c.Item().Text("كشف تسوية").Bold().FontSize(15).Underline();
                        });

                        r.RelativeItem().AlignLeft().Column(c =>
                        {
                            c.Item().Text($"رقم التسوية: {ArabicDigits.ToArabicPreservingTechnical(t.SettlementNumber)}").Bold();
                            c.Item().Text($"بتاريخ: {ArabicDigits.FormatDate(t.SettlementDate, "yyyy/MM/dd")}").Bold();
                            c.Item().Text($"مطالبة رقم: {ArabicDigits.ToArabicPreservingTechnical(t.ClaimNumber)}").Bold();
                        });
                    });
                    col.Item().PaddingTop(2).LineHorizontal(0.5f);
                });

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        // Right: اجمالى (قرش, جنيه)
                        columns.RelativeColumn(0.9f);
                        columns.RelativeColumn(1.4f);
                        // Right: أفرادى (قرش, جنيه)
                        columns.RelativeColumn(0.9f);
                        columns.RelativeColumn(1.4f);

                        // Center: البيان
                        columns.RelativeColumn(5.0f);

                        // Inner Left: اجمالى (قرش, جنيه)
                        columns.RelativeColumn(0.9f);
                        columns.RelativeColumn(1.4f);
                        // Far Left: أفرادى (قرش, جنيه)
                        columns.RelativeColumn(0.9f);
                        columns.RelativeColumn(1.4f);
                    });

                    // Master Header 1
                    table.Header(header =>
                    {
                        header.Cell().ColumnSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().Text("اجمالى").Bold();
                        header.Cell().ColumnSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().Text("أفرادى").Bold();
                        header.Cell().RowSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().AlignMiddle().Text("البيــــــــــــــــــــان").Bold();
                        header.Cell().ColumnSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().Text("اجمالى").Bold();
                        header.Cell().ColumnSpan(2).Border(0.5f).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().Text("أفرادى").Bold();

                        // Header Row 2
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("قرش").FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("جنيه").FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("قرش").FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("جنيه").FontSize(7);

                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("قرش").FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("جنيه").FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("قرش").FontSize(7);
                        header.Cell().Border(0.5f).Background(Colors.Grey.Lighten5).Padding(1).AlignCenter().Text("جنيه").FontSize(7);
                    });

                    // Determine if single account (Tasweya1.doc) or multi-account (Tasweya2.doc)
                    var sharesAcrossMoqaysat = t.MoqaysaLinks?
                        .Where(ml => ml.Moqaysa != null && ml.Moqaysa.AccountShares != null && ml.Moqaysa.AccountShares.Any())
                        .GroupBy(ml => ml.MoqaysaId)
                        .Select(g => g.First())
                        .SelectMany(ml => ml.Moqaysa!.AccountShares)
                        .GroupBy(s => s.AccountId)
                        .Select(g =>
                        {
                            var first = g.First();
                            var accName = first.Account?.AccountNameAr ?? (first.AccountId == t.AccountId ? (t.Account?.AccountNameAr ?? "غير محدد") : $"حساب #{first.AccountId}");
                            var totalAllocated = g.Sum(x => x.AllocatedAmount);
                            return (Name: accName, Amount: totalAllocated > 0 ? totalAllocated : t.SettlementGrandTotal);
                        }).ToList() ?? new List<(string Name, decimal Amount)>();

                    bool isMultiAccount = sharesAcrossMoqaysat.Count > 1;
                    if (isMultiAccount)
                    {
                        decimal sharesSum = sharesAcrossMoqaysat.Sum(s => s.Amount);
                        if (sharesSum != t.SettlementGrandTotal && sharesSum > 0m)
                        {
                            var last = sharesAcrossMoqaysat[^1];
                            sharesAcrossMoqaysat[^1] = (last.Name, Math.Round(last.Amount + (t.SettlementGrandTotal - sharesSum), 2, MidpointRounding.AwayFromZero));
                        }
                    }

                    if (isMultiAccount)
                    {
                        // Tasweya2: من مذكورين then individual accounts with allocated shares in Right أفرادى
                        RenderEmptyCells(table, 4);
                        table.Cell().Border(0.5f).Padding(1).AlignRight().Text("من مذكورين").Bold().Underline();
                        RenderEmptyCells(table, 4);

                        foreach (var share in sharesAcrossMoqaysat)
                        {
                            RenderEmptyCells(table, 2);
                            RenderPoundPiaster(table, share.Amount, isBold: true);
                            table.Cell().Border(0.5f).Padding(1).AlignRight().Text($"    من حـ / {share.Name}").Bold();
                            RenderEmptyCells(table, 4);
                        }
                    }
                    else
                    {
                        // Tasweya1: Single account directly in Right أفرادى
                        RenderEmptyCells(table, 2);
                        RenderPoundPiaster(table, t.SettlementGrandTotal, isBold: true);
                        table.Cell().Border(0.5f).Padding(1).AlignRight().Text(t.Account?.DebitHeaderTextAr ?? "من حـ / الإدارة العامة").Bold().Underline();
                        RenderEmptyCells(table, 4);
                    }

                    // Line 2: إذن تشغيل رقم + Debit Sum under Right اجمالى (per Image 2 & Tasweya1/2.doc)
                    RenderPoundPiaster(table, t.SettlementGrandTotal, isBold: true);
                    table.Cell().Border(0.5f).Padding(1).AlignCenter().Text("ـــــ").FontSize(7);
                    table.Cell().Border(0.5f).Padding(1).AlignCenter().Text("ــــــــ").FontSize(7);
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text($"إذن تشغيل رقم : {ArabicDigits.ToArabicPreservingTechnical(t.JobOrderNumbersText)}");
                    RenderEmptyCells(table, 4);

                    // Line 3: الجهة
                    RenderEmptyCells(table, 4);
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text($"الجهة : {ArabicDigits.ToArabicPreservingTechnical(t.Customer?.CustomerNameAr)}");
                    RenderEmptyCells(table, 4);

                    // Line 4: مطالبة رقم
                    RenderEmptyCells(table, 4);
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text($"مطالبة رقم : {ArabicDigits.ToArabicPreservingTechnical(t.ClaimNumber)}");
                    RenderEmptyCells(table, 4);

                    // Line 5: إلى مذكورين
                    RenderEmptyCells(table, 4);
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("إلى مذكورين").Bold().Underline();
                    RenderEmptyCells(table, 4);

                    // Line 6: حـ / الإيرادات (placed in FAR LEFT أفرادى Cols 8 & 9 per Image 2)
                    RenderEmptyCells(table, 4);
                    table.Cell().Border(0.5f).Padding(1).AlignRight().Text("حـ / الإيرادات").Bold().Underline();
                    RenderEmptyCells(table, 2);
                    RenderPoundPiaster(table, t.RevenuesTotal, isBold: true);

                    // Line 7: حـ / القيمة المضافة (if > 0, placed in FAR LEFT أفرادى Cols 8 & 9 per Image 2)
                    if (t.VatTotal > 0)
                    {
                        RenderEmptyCells(table, 4);
                        table.Cell().Border(0.5f).Padding(1).AlignRight().Text("حـ / القيمة المضافة").Bold().Underline();
                        RenderEmptyCells(table, 2);
                        RenderPoundPiaster(table, t.VatTotal, isBold: true);
                    }

                    void RenderTasweyaSubRow(string label, decimal amount)
                    {
                        RenderEmptyCells(table, 4);
                        table.Cell().Border(0.5f).Padding(1).AlignRight().Text($"    {label}");
                        // Inner Left اجمالى (Cols 6 & 7) per Image 2
                        RenderPoundPiaster(table, amount);
                        RenderEmptyCells(table, 2);
                    }

                    RenderTasweyaSubRow("خامـــــــات", t.TotalMaterialsSum);
                    RenderTasweyaSubRow("أجور عمال", t.TotalWorkerWagesSum);
                    RenderTasweyaSubRow("م . الآلات", t.TotalMachineCostsSum);
                    if (t.AdminExpensesSum > 0) RenderTasweyaSubRow("م . إدارية", t.AdminExpensesSum);
                    if (t.MarkupAmountSum > 0) RenderTasweyaSubRow("النسبة المضافة", t.MarkupAmountSum);
                    if (t.MinistryOfFinanceSum > 0) RenderTasweyaSubRow("وزارة المالية", t.MinistryOfFinanceSum);
                    if (t.WorkersFundSum > 0) RenderTasweyaSubRow("ص. ت. العاملين", t.WorkersFundSum);
                    if (t.OtherAmountSum > 0) RenderTasweyaSubRow("أخرى", t.OtherAmountSum);

                    // Revenue Breakdown Subtotal Row in Inner Left اجمالى (Cols 6 & 7) per Image 2
                    RenderEmptyCells(table, 4);
                    table.Cell().Border(0.5f).Padding(1).AlignLeft().Text("إجمالي بنود الإيرادات").Bold().FontSize(7);
                    RenderPoundPiaster(table, t.RevenuesTotal, isBold: true);
                    RenderEmptyCells(table, 2);

                    // Master Balanced Total Row (Far Right اجمالى Cols 1 & 2 AND Far Left أفرادى Cols 8 & 9)
                    string cleanWords = ArabicTafqeetService.StripLeadingPrefix(t.TotalAmountInWordsAr);
                    RenderPoundPiaster(table, t.SettlementGrandTotal, isBold: true);
                    RenderEmptyCells(table, 2);
                    table.Cell().Border(1).Background(Colors.Grey.Lighten4).Padding(2).AlignRight().Text($"فقط وقدره: {cleanWords}").Bold().FontSize(7.5f);
                    RenderEmptyCells(table, 2);
                    RenderPoundPiaster(table, t.SettlementGrandTotal, isBold: true);
                });

                page.Footer().Column(col =>
                {
                    col.Item().PaddingTop(15).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().Text("المراجع\n....................").Bold();
                        row.RelativeItem().AlignCenter().Text("رئيس الشئون المالية والإدارية\n....................").Bold();
                        row.RelativeItem().AlignCenter().Text("المراقب المالي\n....................").Bold();
                    });
                });
            });
        });

        return document.GeneratePdf();
    }

    public byte[] ExportPaymentOrderToPdf(PaymentOrder p)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.2f, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.ContentFromRightToLeft();
                page.DefaultTextStyle(x => x.FontFamily("Cairo", "Tahoma", "Segoe UI", "Arial").FontSize(9).FontColor(Colors.Black));

                string poTlv = ArabicTlvQrHelper.GenerateTlvBase64(
                    "مطبعة جامعة أسيوط المركزية",
                    p.PaymentOrderNumber ?? "AU-GEA-CN-FRM-002",
                    p.PaymentDate.ToDateTime(TimeOnly.MinValue),
                    p.TotalPaidAmount,
                    0m);

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        // Right: Assiut Univ
                        row.RelativeItem(1).AlignCenter().Column(c =>
                        {
                            c.Item().AlignCenter().Text("جامعة أسيوط").Bold().FontSize(12);
                            c.Item().AlignCenter().Text("AU-GEA-CN-FRM-002").FontSize(7).FontColor(Colors.Grey.Darken1);
                        });

                        // Center: Title + Subtitle + Status Badge
                        row.RelativeItem(2.5f).AlignCenter().Column(c =>
                        {
                            c.Item().AlignCenter().Text("أمر دفع واعتماد سداد رسمي").Bold().FontSize(16).Underline();
                            c.Item().PaddingTop(2).AlignCenter().Text("مطبعة جامعة أسيوط المركزية").Bold().FontSize(11);
                            c.Item().PaddingTop(4).AlignCenter().Border(1).PaddingHorizontal(8).PaddingVertical(2).Text($"حالة السداد : {(p.IsConfirmed ? "مسدد ومعتمد رسمياً" : "مسودة غير مسددة")}").Bold().FontSize(8);
                        });

                        // Left: AUP Press Box
                        row.RelativeItem(1).AlignCenter().Column(c =>
                        {
                            c.Item().AlignCenter().Text("صندوق المطبعة").Bold().FontSize(12);
                            c.Item().AlignCenter().Text("A.U.P - المركزية").FontSize(7).FontColor(Colors.Grey.Darken1);
                            c.Item().AlignCenter().Text($"TLV: {(poTlv.Length > 12 ? poTlv[..12] + "..." : poTlv)}").FontSize(5.5f);
                        });
                    });

                    col.Item().PaddingTop(6).LineHorizontal(1.5f);
                });

                page.Content().PaddingTop(8).Column(col =>
                {
                    // Metadata Box
                    col.Item().Border(1).Background(Colors.Grey.Lighten5).Padding(6).Column(meta =>
                    {
                        meta.Item().Row(r =>
                        {
                            r.RelativeItem().Text(t =>
                            {
                                t.Span("رقم أمر الدفع : ").Bold();
                                t.Span(ArabicDigits.ToArabicPreservingTechnical(p.PaymentOrderNumber ?? "—")).Bold().Underline();
                            });

                            r.RelativeItem().Text(t =>
                            {
                                t.Span("تاريخ أمر الدفع : ").Bold();
                                t.Span(ArabicDigits.FormatDate(p.PaymentDate, "yyyy-MM-dd"));
                            });
                        });

                        meta.Item().PaddingTop(4).Row(r =>
                        {
                            r.RelativeItem().Text(t =>
                            {
                                t.Span("الحساب المدين : ").Bold();
                                t.Span(p.Account?.AccountNameAr ?? "—");
                            });

                            var custName = p.Customer?.CustomerNameAr ?? (p.TasweyaLinks.FirstOrDefault()?.Tasweya?.Customer?.CustomerNameAr ?? "كشوف تسوية متعددة");
                            r.RelativeItem().Text(t =>
                            {
                                t.Span("الجهة / العميل : ").Bold();
                                t.Span(custName);
                            });
                        });

                        if (!string.IsNullOrWhiteSpace(p.Notes))
                        {
                            meta.Item().PaddingTop(4).Text(t =>
                            {
                                t.Span("ملاحظات : ").Bold();
                                t.Span(p.Notes);
                            });
                        }
                    });

                    // Linked Settlements Table
                    col.Item().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(0.7f); // م
                            columns.RelativeColumn(2.2f); // رقم التسوية
                            columns.RelativeColumn(2.2f); // رقم المطالبة
                            columns.RelativeColumn(4.5f); // الجهة الطالبة
                            columns.RelativeColumn(1.0f); // قرش
                            columns.RelativeColumn(1.6f); // جنيه
                        });

                        table.Header(header =>
                        {
                            header.Cell().RowSpan(2).Border(1).Background(Colors.Grey.Lighten4).Padding(3).AlignCenter().AlignMiddle().Text("م").Bold().FontSize(9);
                            header.Cell().RowSpan(2).Border(1).Background(Colors.Grey.Lighten4).Padding(3).AlignCenter().AlignMiddle().Text("رقم التسوية").Bold().FontSize(9);
                            header.Cell().RowSpan(2).Border(1).Background(Colors.Grey.Lighten4).Padding(3).AlignCenter().AlignMiddle().Text("رقم المطالبة").Bold().FontSize(9);
                            header.Cell().RowSpan(2).Border(1).Background(Colors.Grey.Lighten4).Padding(3).AlignCenter().AlignMiddle().Text("الجهة الطالبة").Bold().FontSize(9);
                            header.Cell().ColumnSpan(2).Border(1).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().Text("المبلغ المسدد").Bold().FontSize(9);

                            header.Cell().Border(1).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().Text("قرش").Bold().FontSize(8);
                            header.Cell().Border(1).Background(Colors.Grey.Lighten4).Padding(2).AlignCenter().Text("جنيه").Bold().FontSize(8);
                        });

                        int idx = 1;
                        foreach (var link in p.TasweyaLinks)
                        {
                            long linkTotalPiasters = (long)Math.Round(Math.Abs(link.SnapshotTasweyaAmount) * 100m, MidpointRounding.AwayFromZero);
                            long pVal = linkTotalPiasters / 100L;
                            int piVal = (int)(linkTotalPiasters % 100L);

                            table.Cell().Border(1).Padding(3).AlignCenter().Text(ArabicDigits.FormatInteger(idx, grouping: false)).FontSize(9);
                            table.Cell().Border(1).Padding(3).AlignCenter().Text(ArabicDigits.ToArabicPreservingTechnical(link.Tasweya?.SettlementNumber ?? "—")).Bold().FontSize(9);
                            table.Cell().Border(1).Padding(3).AlignCenter().Text(ArabicDigits.ToArabicPreservingTechnical(link.Tasweya?.ClaimNumber ?? "—")).FontSize(9);
                            table.Cell().Border(1).Padding(3).AlignRight().PaddingRight(4).Text(ArabicDigits.ToArabicPreservingTechnical(link.Tasweya?.Customer?.CustomerNameAr ?? "—")).FontSize(9);
                            table.Cell().Border(1).Padding(3).AlignCenter().Text(ArabicDigits.FormatPiasters(piVal)).FontSize(9);
                            table.Cell().Border(1).Padding(3).AlignCenter().Text(ArabicDigits.FormatInteger(pVal)).FontSize(9);

                            idx++;
                        }

                        // Total Row
                        long orderTotalPiasters = (long)Math.Round(Math.Abs(p.TotalPaidAmount) * 100m, MidpointRounding.AwayFromZero);
                        long totP = orderTotalPiasters / 100L;
                        int totPi = (int)(orderTotalPiasters % 100L);

                        table.Cell().ColumnSpan(4).Border(1.5f).Background(Colors.Grey.Lighten3).Padding(4).AlignRight().PaddingRight(6).Text("إجمالي المبلغ المسدد بأمر الدفع :").Bold().FontSize(10);
                        table.Cell().Border(1.5f).Background(Colors.Grey.Lighten3).Padding(4).AlignCenter().Text(ArabicDigits.FormatPiasters(totPi)).Bold().FontSize(10);
                        table.Cell().Border(1.5f).Background(Colors.Grey.Lighten3).Padding(4).AlignCenter().Text(ArabicDigits.FormatInteger(totP)).Bold().FontSize(10);
                    });

                    // Tafqeet Box
                    col.Item().PaddingTop(12).Border(1.5f).Padding(6).AlignCenter().Text(p.TotalAmountInWordsAr ?? "").Bold().FontSize(11);
                });

                page.Footer().Column(col =>
                {
                    col.Item().PaddingTop(20).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().Text("المحاسب المسؤول\n\n...................................").Bold();
                        row.RelativeItem().AlignCenter().Text("مدير إدارة الحسابات\n\n...................................").Bold();
                        row.RelativeItem().AlignCenter().Text("اعتماد المراقب المالي\n\n...................................").Bold();
                    });
                });
            });
        });

        return document.GeneratePdf();
    }
}
