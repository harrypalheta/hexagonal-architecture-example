using Application.Services;
using Domain.Dto;
using Domain.Entities;
using Domain.Enums;
using Domain.Ports.Repositories;
using Domain.Ports.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace ProposalService.Tests.Application;

public class ProposalServiceManagerTests
{
    private readonly Mock<IProposalRepository> _repositoryMock;
    private readonly Mock<IProposalProducer> _producerMock;
    private readonly ProposalServiceManager _service;

    public ProposalServiceManagerTests()
    {
        _repositoryMock = new Mock<IProposalRepository>();
        _producerMock = new Mock<IProposalProducer>();
        _service = new ProposalServiceManager(_repositoryMock.Object, _producerMock.Object);
    }

    [Fact]
    public async Task GetAllProposalsAsync_ShouldReturnAllProposals()
    {
        // Arrange
        var proposals = new List<Proposal>
        {
            new() { Id = 1, CustomerName = "João", CustomerCpf = "12345678901", CoverageValue = 1000 },
            new() { Id = 2, CustomerName = "Maria", CustomerCpf = "98765432101", CoverageValue = 2000 }
        };
        _repositoryMock.Setup(x => x.GetAllAsync()).ReturnsAsync(proposals);

        // Act
        var result = await _service.GetAllProposalsAsync();

        // Assert
        result.Should().HaveCount(2);
        _repositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetProposalByIdAsync_WithExistingId_ShouldReturnProposal()
    {
        // Arrange
        var proposal = new Proposal { Id = 1, CustomerName = "João", CustomerCpf = "12345678901" };
        _repositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(proposal);

        // Act
        var result = await _service.GetProposalByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
    }

    [Fact]
    public async Task GetProposalByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        // Arrange
        _repositoryMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Proposal?)null);

        // Act
        var result = await _service.GetProposalByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateProposalAsync_WithValidData_ShouldCreateWithUnderAnalysisStatus()
    {
        // Arrange
        var proposal = new Proposal
        {
            CustomerName = "João Silva",
            CustomerCpf = "12345678901",
            CoverageValue = 100000m
        };

        _repositoryMock.Setup(x => x.InsertAsync(It.IsAny<Proposal>()))
            .ReturnsAsync((Proposal p) => { p.Id = 1; return p; });

        // Act
        var result = await _service.CreateProposalAsync(proposal);

        // Assert
        result.Status.Should().Be(ProposalStatus.UnderAnalysis);
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        _repositoryMock.Verify(x => x.InsertAsync(It.IsAny<Proposal>()), Times.Once);
    }

    [Fact]
    public async Task CreateProposalAsync_WithInvalidData_ShouldThrowArgumentException()
    {
        // Arrange
        var proposal = new Proposal
        {
            CustomerName = "AB", // Too short
            CustomerCpf = "12345678901",
            CoverageValue = 100000m
        };

        // Act
        var act = async () => await _service.CreateProposalAsync(proposal);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
        _repositoryMock.Verify(x => x.InsertAsync(It.IsAny<Proposal>()), Times.Never);
    }

    [Fact]
    public async Task UpdateProposalStatusAsync_WhenApproved_ShouldSendEventToQueue()
    {
        // Arrange
        var proposal = new Proposal
        {
            Id = 1,
            CustomerName = "João Silva",
            CustomerCpf = "12345678901",
            CoverageValue = 100000m,
            Status = ProposalStatus.UnderAnalysis
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(proposal);
        _repositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Proposal>()))
            .ReturnsAsync((Proposal p) => p);

        // Act
        var result = await _service.UpdateProposalStatusAsync(1, ProposalStatus.Approved);

        // Assert
        result.Status.Should().Be(ProposalStatus.Approved);
        _producerMock.Verify(x => x.SendProposalApprovedEvent(It.Is<ProposalContractEventDto>(
            e => e.Id == 1 && e.StatusId == 2)), Times.Once);
    }

    [Fact]
    public async Task UpdateProposalStatusAsync_WhenRejected_ShouldNotSendEventToQueue()
    {
        // Arrange
        var proposal = new Proposal
        {
            Id = 1,
            CustomerName = "João Silva",
            CustomerCpf = "12345678901",
            CoverageValue = 100000m,
            Status = ProposalStatus.UnderAnalysis
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(proposal);
        _repositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Proposal>()))
            .ReturnsAsync((Proposal p) => p);

        // Act
        var result = await _service.UpdateProposalStatusAsync(1, ProposalStatus.Rejected);

        // Assert
        result.Status.Should().Be(ProposalStatus.Rejected);
        _producerMock.Verify(x => x.SendProposalApprovedEvent(It.IsAny<ProposalContractEventDto>()), Times.Never);
    }

    [Fact]
    public async Task UpdateProposalStatusAsync_WithNonExistingId_ShouldThrowArgumentException()
    {
        // Arrange
        _repositoryMock.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((Proposal?)null);

        // Act
        var act = async () => await _service.UpdateProposalStatusAsync(999, ProposalStatus.Approved);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*999*not found*");
    }
}
