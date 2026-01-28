using Domain.Entities;

namespace Domain.Ports.Repositories;

public interface IContractRepository
{
    Task<Contract?> GetByIdAsync(int id);
    Task<Contract?> GetByProposalIdAsync(int proposalId);
    Task<IEnumerable<Contract>> GetAllAsync();
    Task<Contract> AddAsync(Contract contract);
    Task UpdateAsync(Contract contract);
}
