using Domain.Entities;
using Domain.Enums;
using Domain.Ports.Services;
using Microsoft.AspNetCore.Mvc;

namespace proposal_api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProposalsController : ControllerBase
{
    private readonly IProposalService _proposalService;

    public ProposalsController(IProposalService proposalService)
    {
        _proposalService = proposalService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Proposal>>> GetAll()
    {
        try
        {
            return Ok(await _proposalService.GetAllProposalsAsync());
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Proposal>> GetById([FromRoute] int id)
    {
        try
        {
            var proposal = await _proposalService.GetProposalByIdAsync(id);

            if (proposal == null)
                return NotFound();

            return Ok(proposal);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Proposal>> Create([FromBody] CreateProposalRequest request)
    {
        try
        {
            var proposal = new Proposal
            {
                CustomerName = request.CustomerName,
                CustomerCpf = request.CustomerCpf,
                CoverageValue = request.CoverageValue
            };

            var createdProposal = await _proposalService.CreateProposalAsync(proposal);

            return CreatedAtAction(nameof(GetById), new { id = createdProposal.Id }, createdProposal);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<Proposal>> UpdateStatus([FromRoute] int id, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            var updatedProposal = await _proposalService.UpdateProposalStatusAsync(id, request.Status);
            return Ok(updatedProposal);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

public class CreateProposalRequest
{
    public string? CustomerName { get; set; }
    public string? CustomerCpf { get; set; }
    public decimal CoverageValue { get; set; }
}

public class UpdateStatusRequest
{
    public ProposalStatus Status { get; set; }
}
