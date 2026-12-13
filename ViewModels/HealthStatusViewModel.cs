using System;

namespace CentralPress.API.ViewModels;

/// <summary>
/// Represents the public health check status returned by the API.
/// </summary>
public class HealthStatusViewModel
{
    public string Status { get; set; } = "Healthy";
    public string Service { get; set; } = "CentralPress.API";
    public DateTime TimestampUtc { get; set; }
}
