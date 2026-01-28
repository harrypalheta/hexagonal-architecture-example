using Domain.Entities;
using Domain.Enums;
using FluentAssertions;
using Xunit;

namespace ContractService.Tests.Domain;

public class ContractTests
{
    [Fact]
    public void Validate_WithValidProposalId_ShouldNotThrowException()
    {
        // Arrange
        var contract = new Contract
        {
            ProposalId = 1,
            ContractDate = DateTime.UtcNow,
            Status = ContractStatus.Active
        };

        // Act
        var act = () => contract.Validate();

        // Assert
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_WithInvalidProposalId_ShouldThrowArgumentException(int proposalId)
    {
        // Arrange
        var contract = new Contract
        {
            ProposalId = proposalId,
            ContractDate = DateTime.UtcNow,
            Status = ContractStatus.Active
        };

        // Act
        var act = () => contract.Validate();

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*ProposalId*");
    }

    [Fact]
    public void Contract_ShouldHaveCorrectStatusValues()
    {
        // Assert
        ((int)ContractStatus.Active).Should().Be(1);
        ((int)ContractStatus.Cancelled).Should().Be(2);
    }
}
