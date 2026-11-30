using System;
using CentralPress.API.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CentralPress.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Public unauthenticated health check endpoint.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(HealthStatusViewModel), StatusCodes.Status200OK)]
    public ActionResult<HealthStatusViewModel> Get()
    {
        return Ok(new HealthStatusViewModel
        {
            Status = "Healthy",
            Service = "CentralPress.API",
            TimestampUtc = DateTime.UtcNow
        });
    }
}
