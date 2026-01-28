using Domain.Entities;
using Domain.Ports.Repositories;
using Infra.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Infra.Data.Repositories;

public class ProposalRepository : IProposalRepository
{
    private readonly ProposalContext _context;

    public ProposalRepository(ProposalContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Proposal>> GetAllAsync()
    {
        return await _context.Proposals.AsNoTracking().ToListAsync();
    }

    public async Task<Proposal?> GetByIdAsync(int id)
    {
        return await _context.Proposals.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Proposal> InsertAsync(Proposal proposal)
    {
        await _context.Proposals.AddAsync(proposal);
        await _context.SaveChangesAsync();
        return proposal;
    }

    public async Task<Proposal> UpdateAsync(Proposal proposal)
    {
        var proposalFromDb = await _context.Proposals.FirstOrDefaultAsync(p => p.Id == proposal.Id);

        if (proposalFromDb == null)
            throw new Exception("Proposal not found");

        _context.Entry(proposalFromDb).CurrentValues.SetValues(proposal);
        await _context.SaveChangesAsync();

        return proposal;
    }

    public async Task DeleteAsync(int id)
    {
        var proposal = await _context.Proposals.FirstOrDefaultAsync(p => p.Id == id);

        if (proposal == null)
            throw new Exception("Proposal not found");

        _context.Proposals.Remove(proposal);
        await _context.SaveChangesAsync();
    }
}
