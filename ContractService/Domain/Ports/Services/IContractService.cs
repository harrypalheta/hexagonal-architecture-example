using Domain.Dto;
using Domain.Entities;

namespace Domain.Ports.Services;

public interface IContractService
{
    Task<Contract?> GetByIdAsync(int id);
    Task<Contract?> GetByProposalIdAsync(int proposalId);
    Task<IEnumerable<Contract>> GetAllAsync();
    Task<Contract> CreateFromProposalAsync(ProposalContractEventDto proposalEvent);
    Task CancelAsync(int id);
}
