using Domain.Dto;
using Domain.Ports.Services;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Infra.RabbitMqConsumer.Services;

public class ProposalContractConsumer : IConsumer<ProposalContractEventDto>
{
    private readonly IContractService _contractService;
    private readonly ILogger<ProposalContractConsumer> _logger;

    public ProposalContractConsumer(IContractService contractService, ILogger<ProposalContractConsumer> logger)
    {
        _contractService = contractService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ProposalContractEventDto> context)
    {
        var proposalEvent = context.Message;

        _logger.LogInformation("Received proposal contract event: ProposalId={ProposalId}, StatusId={StatusId}, ContractDate={ContractDate}",
            proposalEvent.Id, proposalEvent.StatusId, proposalEvent.ContractDate);

        if (proposalEvent.StatusId != 2)
        {
            _logger.LogInformation("Proposal {ProposalId} status is {StatusId}, not Approved (2). Skipping contract creation.",
                proposalEvent.Id, proposalEvent.StatusId);
            return;
        }

        try
        {
            var contract = await _contractService.CreateFromProposalAsync(proposalEvent);
            _logger.LogInformation("Contract created successfully: ContractId={ContractId}, ProposalId={ProposalId}",
                contract.Id, contract.ProposalId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating contract for ProposalId={ProposalId}", proposalEvent.Id);
            throw;
        }
    }
}
