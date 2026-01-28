using Domain.Entities;
using Domain.Enums;

namespace Domain.Ports.Services;

public interface IProposalService
{
    Task<IEnumerable<Proposal>> GetAllProposalsAsync();
    Task<Proposal?> GetProposalByIdAsync(int id);
    Task<Proposal> CreateProposalAsync(Proposal proposal);
    Task<Proposal> UpdateProposalStatusAsync(int id, ProposalStatus status);
}
