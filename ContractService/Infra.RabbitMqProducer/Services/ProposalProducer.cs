using Domain.Dto;
using Domain.Ports.Services;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Infra.RabbitMqProducer.Services;

public class ProposalProducer : IProposalProducer
{
    private readonly IBus _bus;
    private readonly ILogger<ProposalProducer> _logger;

    public ProposalProducer(IBus bus, ILogger<ProposalProducer> logger)
    {
        _bus = bus;
        _logger = logger;
    }

    public async Task SendProposalApprovedEvent(ProposalContractEventDto proposalEvent)
    {
        try
        {
            _logger.LogInformation("Sending proposal to queue...");
            var endpoint = await _bus.GetSendEndpoint(new Uri("queue:proposal-queue"));
            await endpoint.Send(proposalEvent);

            _logger.LogInformation("Proposal {ProposalId} sent to queue proposal-queue", proposalEvent.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send proposal {ProposalId} to queue", proposalEvent.Id);
            throw;
        }
    }
}
