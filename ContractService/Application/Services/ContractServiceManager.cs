using Domain.Dto;
using Domain.Entities;
using Domain.Enums;
using Domain.Ports.Repositories;
using Domain.Ports.Services;

namespace Application.Services;

public class ContractServiceManager : IContractService
{
    private readonly IContractRepository _contractRepository;

    public ContractServiceManager(IContractRepository contractRepository)
    {
        _contractRepository = contractRepository;
    }

    public async Task<Contract?> GetByIdAsync(int id)
    {
        return await _contractRepository.GetByIdAsync(id);
    }

    public async Task<Contract?> GetByProposalIdAsync(int proposalId)
    {
        return await _contractRepository.GetByProposalIdAsync(proposalId);
    }

    public async Task<IEnumerable<Contract>> GetAllAsync()
    {
        return await _contractRepository.GetAllAsync();
    }

    public async Task<Contract> CreateFromProposalAsync(ProposalContractEventDto proposalEvent)
    {
        // Check if contract already exists for this proposal
        var existingContract = await _contractRepository.GetByProposalIdAsync(proposalEvent.Id);
        if (existingContract != null)
        {
            return existingContract;
        }

        var contract = new Contract
        {
            ProposalId = proposalEvent.Id,
            ContractDate = proposalEvent.ContractDate,
            Status = ContractStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        contract.Validate();
        return await _contractRepository.AddAsync(contract);
    }

    public async Task CancelAsync(int id)
    {
        var contract = await _contractRepository.GetByIdAsync(id);
        if (contract == null)
            throw new ArgumentException($"Contract with id {id} not found");

        contract.Status = ContractStatus.Cancelled;
        await _contractRepository.UpdateAsync(contract);
    }
}
