using Domain.Enums;

namespace Domain.Entities;

public class Contract
{
    public int Id { get; set; }
    public int ProposalId { get; set; }
    public DateTime ContractDate { get; set; }
    public ContractStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public void Validate()
    {
        if (ProposalId <= 0)
            throw new ArgumentException("ProposalId must be greater than zero");
    }
}
