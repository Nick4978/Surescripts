using Microsoft.AspNetCore.Mvc;
using Surescript.DrugDatabase.Models;
using Surescript.DrugDatabase.Services;

[ApiController]
[Route("api/[controller]")]
public class DrugLookupController : ControllerBase
{
    private readonly IElsevierDrugService _drugService;

    /// <summary>
    /// Initializes a new instance of the <see cref="DrugLookupController"/> class.
    /// </summary>
    /// <param name="drugService">The database service provider.</param>
    /// <param name="auth">The auth service for ensuring authorization to the endpoints.</param>
    public DrugLookupController(IElsevierDrugService drugService)
    {
        _drugService = drugService;
    }

    [HttpGet("{name}")]
    public async Task<ActionResult<DrugInfoResponse>> GetDrug(string name)
        => Ok(await _drugService.GetDrugAsync(name));

    [HttpGet("{drugId}/interactions")]
    public async Task<ActionResult<IEnumerable<string>>> GetInteractions(string drugId)
        => Ok(await _drugService.GetDrugInteractionsAsync(drugId));

    [HttpGet("patient/{patientId}/allergies")]
    public async Task<ActionResult<IEnumerable<string>>> GetAllergies(string patientId)
        => Ok(await _drugService.GetDrugAllergiesAsync(patientId));
}