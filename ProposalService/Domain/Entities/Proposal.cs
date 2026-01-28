using Domain.Enums;

namespace Domain.Entities;

public class Proposal
{
    public int Id { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerCpf { get; set; }
    public decimal CoverageValue { get; set; }
    public ProposalStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(CustomerName) || CustomerName.Length < 3)
            throw new ArgumentException("CustomerName must have at least 3 characters");

        if (string.IsNullOrWhiteSpace(CustomerCpf) || CustomerCpf.Length != 11 || !CustomerCpf.All(char.IsDigit))
            throw new ArgumentException("CustomerCpf must have exactly 11 digits (numbers only)");

        if (CoverageValue <= 0)
            throw new ArgumentException("CoverageValue must be greater than zero");
    }
}
