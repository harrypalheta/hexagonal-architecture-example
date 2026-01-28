using Domain.Dto;
using Domain.Entities;
using Domain.Enums;
using Domain.Ports.Services;
using FluentAssertions;
using Infra.RabbitMqConsumer.Services;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ContractService.Tests.Infrastructure;

public class ProposalContractConsumerTests
{
    private readonly Mock<IContractService> _contractServiceMock;
    private readonly Mock<ILogger<ProposalContractConsumer>> _loggerMock;
    private readonly ProposalContractConsumer _consumer;

    public ProposalContractConsumerTests()
    {
        _contractServiceMock = new Mock<IContractService>();
        _loggerMock = new Mock<ILogger<ProposalContractConsumer>>();
        _consumer = new ProposalContractConsumer(_contractServiceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Consume_WithApprovedStatus_ShouldCreateContract()
    {
        // Arrange
        var proposalEvent = new ProposalContractEventDto
        {
            Id = 1,
            StatusId = 2, // Approved
            ContractDate = DateTime.UtcNow
        };

        var expectedContract = new Contract
        {
            Id = 1,
            ProposalId = 1,
            Status = ContractStatus.Active
        };

        _contractServiceMock.Setup(x => x.CreateFromProposalAsync(It.IsAny<ProposalContractEventDto>()))
            .ReturnsAsync(expectedContract);

        var contextMock = new Mock<ConsumeContext<ProposalContractEventDto>>();
        contextMock.Setup(x => x.Message).Returns(proposalEvent);

        // Act
        await _consumer.Consume(contextMock.Object);

        // Assert
        _contractServiceMock.Verify(x => x.CreateFromProposalAsync(
            It.Is<ProposalContractEventDto>(e => e.Id == 1 && e.StatusId == 2)), Times.Once);
    }

    [Theory]
    [InlineData(1)] // UnderAnalysis
    [InlineData(3)] // Rejected
    public async Task Consume_WithNonApprovedStatus_ShouldNotCreateContract(int statusId)
    {
        // Arrange
        var proposalEvent = new ProposalContractEventDto
        {
            Id = 1,
            StatusId = statusId,
            ContractDate = DateTime.UtcNow
        };

        var contextMock = new Mock<ConsumeContext<ProposalContractEventDto>>();
        contextMock.Setup(x => x.Message).Returns(proposalEvent);

        // Act
        await _consumer.Consume(contextMock.Object);

        // Assert
        _contractServiceMock.Verify(x => x.CreateFromProposalAsync(It.IsAny<ProposalContractEventDto>()), Times.Never);
    }

    [Fact]
    public async Task Consume_WhenServiceThrowsException_ShouldRethrow()
    {
        // Arrange
        var proposalEvent = new ProposalContractEventDto
        {
            Id = 1,
            StatusId = 2, // Approved
            ContractDate = DateTime.UtcNow
        };

        _contractServiceMock.Setup(x => x.CreateFromProposalAsync(It.IsAny<ProposalContractEventDto>()))
            .ThrowsAsync(new Exception("Database error"));

        var contextMock = new Mock<ConsumeContext<ProposalContractEventDto>>();
        contextMock.Setup(x => x.Message).Returns(proposalEvent);

        // Act
        var act = async () => await _consumer.Consume(contextMock.Object);

        // Assert
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Database error");
    }
}
