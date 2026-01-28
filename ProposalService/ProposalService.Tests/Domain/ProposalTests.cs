using Domain.Entities;
using Domain.Enums;
using FluentAssertions;
using Xunit;

namespace ProposalService.Tests.Domain;

public class ProposalTests
{
    [Fact]
    public void Validate_WithValidData_ShouldNotThrowException()
    {
        // Arrange
        var proposal = new Proposal
        {
            CustomerName = "João Silva",
            CustomerCpf = "12345678901",
            CoverageValue = 100000m,
            Status = ProposalStatus.UnderAnalysis
        };

        // Act
        var act = () => proposal.Validate();

        // Assert
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("AB")]
    public void Validate_WithInvalidCustomerName_ShouldThrowArgumentException(string? customerName)
    {
        // Arrange
        var proposal = new Proposal
        {
            CustomerName = customerName,
            CustomerCpf = "12345678901",
            CoverageValue = 100000m
        };

        // Act
        var act = () => proposal.Validate();

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*CustomerName*");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1234567890")]
    [InlineData("123456789012")]
    public void Validate_WithInvalidCpfLength_ShouldThrowArgumentException(string? cpf)
    {
        // Arrange
        var proposal = new Proposal
        {
            CustomerName = "João Silva",
            CustomerCpf = cpf,
            CoverageValue = 100000m
        };

        // Act
        var act = () => proposal.Validate();

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*CustomerCpf*");
    }

    [Theory]
    [InlineData("1234567890A")]
    [InlineData("123.456.789")]
    [InlineData("123-456-789")]
    [InlineData("abcdefghijk")]
    public void Validate_WithNonNumericCpf_ShouldThrowArgumentException(string cpf)
    {
        // Arrange
        var proposal = new Proposal
        {
            CustomerName = "João Silva",
            CustomerCpf = cpf,
            CoverageValue = 100000m
        };

        // Act
        var act = () => proposal.Validate();

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*CustomerCpf*digits*");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_WithInvalidCoverageValue_ShouldThrowArgumentException(decimal coverageValue)
    {
        // Arrange
        var proposal = new Proposal
        {
            CustomerName = "João Silva",
            CustomerCpf = "12345678901",
            CoverageValue = coverageValue
        };

        // Act
        var act = () => proposal.Validate();

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*CoverageValue*");
    }

    [Fact]
    public void Validate_WithMinimumValidCoverageValue_ShouldNotThrowException()
    {
        // Arrange
        var proposal = new Proposal
        {
            CustomerName = "João Silva",
            CustomerCpf = "12345678901",
            CoverageValue = 0.01m
        };

        // Act
        var act = () => proposal.Validate();

        // Assert
        act.Should().NotThrow();
    }
}
