using Domain.Entities;
using Domain.Ports.Repositories;
using Infra.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Infra.Data.Repositories;

public class ContractRepository : IContractRepository
{
    private readonly ContractContext _context;

    public ContractRepository(ContractContext context)
    {
        _context = context;
    }

    public async Task<Contract?> GetByIdAsync(int id)
    {
        return await _context.Contracts.FindAsync(id);
    }

    public async Task<Contract?> GetByProposalIdAsync(int proposalId)
    {
        return await _context.Contracts.FirstOrDefaultAsync(c => c.ProposalId == proposalId);
    }

    public async Task<IEnumerable<Contract>> GetAllAsync()
    {
        return await _context.Contracts.ToListAsync();
    }

    public async Task<Contract> AddAsync(Contract contract)
    {
        _context.Contracts.Add(contract);
        await _context.SaveChangesAsync();
        return contract;
    }

    public async Task UpdateAsync(Contract contract)
    {
        _context.Contracts.Update(contract);
        await _context.SaveChangesAsync();
    }
}
