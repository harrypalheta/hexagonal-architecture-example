using Domain.Dto;

namespace Domain.Ports.Services;

public interface IProposalProducer
{
    Task SendProposalApprovedEvent(ProposalContractEventDto proposalEvent);
}
