using Application.Services;
using Domain.Dto;
using Domain.Entities;
using Domain.Enums;
using Domain.Ports.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace ContractService.Tests.Application;

public class ContractServiceManagerTests
{
    private readonly Mock<IContractRepository> _repositoryMock;
    private readonly ContractServiceManager _service;

    public ContractServiceManagerTests()
    {
        _repositoryMock = new Mock<IContractRepository>();
        _service = new ContractServiceManager(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllContracts()
    {
        // Arrange
        var contracts = new List<Contract>
        {
            new() { Id = 1, ProposalId = 1, Status = ContractStatus.Active },
            new() { Id = 2, ProposalId = 2, Status = ContractStatus.Active }
        };
        _repositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(contracts);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        _repositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnContract()
    {
        // Arrange
        var contract = new Contract { Id = 1, ProposalId = 1, Status = ContractStatus.Active };
        _repositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(contract);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        // Arrange
        _repositoryMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Contract?)null);

        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByProposalIdAsync_WithExistingProposalId_ShouldReturnContract()
    {
        // Arrange
        var contract = new Contract { Id = 1, ProposalId = 10, Status = ContractStatus.Active };
        _repositoryMock.Setup(x => x.GetByProposalIdAsync(10)).ReturnsAsync(contract);

        // Act
        var result = await _service.GetByProposalIdAsync(10);

        // Assert
        result.Should().NotBeNull();
        result!.ProposalId.Should().Be(10);
    }

    [Fact]
    public async Task CreateFromProposalAsync_WithNewProposal_ShouldCreateContract()
    {
        // Arrange
        var proposalEvent = new ProposalContractEventDto
        {
            Id = 1,
            StatusId = 2,
            ContractDate = DateTime.UtcNow
        };

        _repositoryMock.Setup(x => x.GetByProposalIdAsync(1)).ReturnsAsync((Contract?)null);
        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<Contract>()))
            .ReturnsAsync((Contract c) => { c.Id = 1; return c; });

        // Act
        var result = await _service.CreateFromProposalAsync(proposalEvent);

        // Assert
        result.Should().NotBeNull();
        result.ProposalId.Should().Be(1);
        result.Status.Should().Be(ContractStatus.Active);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Contract>()), Times.Once);
    }

    [Fact]
    public async Task CreateFromProposalAsync_WithExistingContract_ShouldReturnExistingContract()
    {
        // Arrange
        var existingContract = new Contract
        {
            Id = 1,
            ProposalId = 1,
            Status = ContractStatus.Active,
            ContractDate = DateTime.UtcNow.AddDays(-1)
        };

        var proposalEvent = new ProposalContractEventDto
        {
            Id = 1,
            StatusId = 2,
            ContractDate = DateTime.UtcNow
        };

        _repositoryMock.Setup(x => x.GetByProposalIdAsync(1)).ReturnsAsync(existingContract);

        // Act
        var result = await _service.CreateFromProposalAsync(proposalEvent);

        // Assert
        result.Should().Be(existingContract);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Contract>()), Times.Never);
    }

    [Fact]
    public async Task CancelAsync_WithExistingContract_ShouldUpdateStatusToCancelled()
    {
        // Arrange
        var contract = new Contract
        {
            Id = 1,
            ProposalId = 1,
            Status = ContractStatus.Active
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(contract);

        // Act
        await _service.CancelAsync(1);

        // Assert
        contract.Status.Should().Be(ContractStatus.Cancelled);
        _repositoryMock.Verify(x => x.UpdateAsync(It.Is<Contract>(c => c.Status == ContractStatus.Cancelled)), Times.Once);
    }

    [Fact]
    public async Task CancelAsync_WithNonExistingContract_ShouldThrowArgumentException()
    {
        // Arrange
        _repositoryMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Contract?)null);

        // Act
        var act = async () => await _service.CancelAsync(999);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*999*not found*");
    }
}
