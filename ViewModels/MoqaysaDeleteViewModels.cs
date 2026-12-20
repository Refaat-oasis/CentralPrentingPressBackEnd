using System.Collections.Generic;

namespace CentralPress.API.ViewModels;

public class MoqaysaDeleteImpactViewModel
{
    public int MoqaysaId { get; set; }
    public string JobOrderNumber { get; set; } = string.Empty;
    public bool CanDelete { get; set; } = true;
    public string? BlockedReason { get; set; }
    public int LinkedTasweyatCount { get; set; }
    public int CascadeDeletedTasweyatCount { get; set; }
    public int RecalculatedTasweyatCount { get; set; }
    public List<string> CascadeDeletedSettlementNumbers { get; set; } = new();
    public List<string> RecalculatedSettlementNumbers { get; set; } = new();
}

public class MoqaysaDeleteResultViewModel
{
    public int DeletedMoqaysaId { get; set; }
    public List<int> DeletedTasweyaIds { get; set; } = new();
    public List<int> RecalculatedTasweyaIds { get; set; } = new();
}
