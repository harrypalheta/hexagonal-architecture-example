using Domain.Entities;
using Domain.Ports.Services;
using Microsoft.AspNetCore.Mvc;

namespace contract_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly IContractService _contractService;

    public ContractsController(IContractService contractService)
    {
        _contractService = contractService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Contract>>> GetAll()
    {
        var contracts = await _contractService.GetAllAsync();
        return Ok(contracts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Contract>> GetById(int id)
    {
        var contract = await _contractService.GetByIdAsync(id);
        if (contract == null)
            return NotFound();

        return Ok(contract);
    }

    [HttpGet("proposal/{proposalId}")]
    public async Task<ActionResult<Contract>> GetByProposalId(int proposalId)
    {
        var contract = await _contractService.GetByProposalIdAsync(proposalId);
        if (contract == null)
            return NotFound();

        return Ok(contract);
    }

    [HttpPatch("{id}/cancel")]
    public async Task<ActionResult> Cancel(int id)
    {
        try
        {
            await _contractService.CancelAsync(id);
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
