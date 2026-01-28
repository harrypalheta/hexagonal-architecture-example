using Domain.Entities;

namespace Domain.Ports.Repositories;

public interface IProposalRepository
{
    Task<IEnumerable<Proposal>> GetAllAsync();
    Task<Proposal?> GetByIdAsync(int id);
    Task<Proposal> InsertAsync(Proposal proposal);
    Task<Proposal> UpdateAsync(Proposal proposal);
    Task DeleteAsync(int id);
}
