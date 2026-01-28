namespace Domain.Entities;

public class Contract
{
    public int Id { get; set; }
    public int ProposalId { get; set; }
    public DateTime ContractDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
