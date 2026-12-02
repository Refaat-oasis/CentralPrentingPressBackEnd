using System.Collections.Generic;

namespace CentralPress.API.ViewModels;

public class MoqaysatDetailedReportViewModel
{
    public MoqaysatDetailedTotalsViewModel Totals { get; set; } = new();
    public List<MoqaysaDetailedItemViewModel> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalPages { get; set; } = 1;
}
