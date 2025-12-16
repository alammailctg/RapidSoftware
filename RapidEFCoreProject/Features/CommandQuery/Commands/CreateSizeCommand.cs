using MediatR;
using RapidEFCoreProject.Features.Messagings;

namespace RapidEFCoreProject.Features.CommandQuery.Commands
{
    public record CreateSizeCommand(
     int LanguageId,
     int StatusTypeId,
     string Code,
     string Name,
     bool IsDefault,
     bool IsDraft,
     List<SizeHistoryRequest> Histories
 ) : IRequest<int>;

}
