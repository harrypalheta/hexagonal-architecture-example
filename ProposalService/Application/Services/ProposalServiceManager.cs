using Domain.Dto;
using Domain.Entities;
using Domain.Enums;
using Domain.Ports.Repositories;
using Domain.Ports.Services;

namespace Application.Services;

public class ProposalServiceManager : IProposalService
{
    private readonly IProposalRepository _proposalRepository;
    private readonly IProposalProducer _proposalProducer;

    public ProposalServiceManager(IProposalRepository proposalRepository, IProposalProducer proposalProducer)
    {
        _proposalRepository = proposalRepository;
        _proposalProducer = proposalProducer;
    }

    public async Task<IEnumerable<Proposal>> GetAllProposalsAsync()
    {
        return await _proposalRepository.GetAllAsync();
    }

    public async Task<Proposal?> GetProposalByIdAsync(int id)
    {
        return await _proposalRepository.GetByIdAsync(id);
    }

    public async Task<Proposal> CreateProposalAsync(Proposal proposal)
    {
        proposal.Validate();
        proposal.Status = ProposalStatus.UnderAnalysis;
        proposal.CreatedAt = DateTime.UtcNow;

        return await _proposalRepository.InsertAsync(proposal);
    }

    public async Task<Proposal> UpdateProposalStatusAsync(int id, ProposalStatus status)
    {
        var proposal = await _proposalRepository.GetByIdAsync(id);

        if (proposal == null)
            throw new ArgumentException($"Proposal with id {id} not found");

        proposal.Status = status;
        var updatedProposal = await _proposalRepository.UpdateAsync(proposal);

        if (status == ProposalStatus.Approved)
        {
            var eventDto = new ProposalContractEventDto
            {
                Id = updatedProposal.Id,
                StatusId = (int)updatedProposal.Status,
                ContractDate = DateTime.UtcNow
            };

            await _proposalProducer.SendProposalApprovedEvent(eventDto);
        }

        return updatedProposal;
    }
}
