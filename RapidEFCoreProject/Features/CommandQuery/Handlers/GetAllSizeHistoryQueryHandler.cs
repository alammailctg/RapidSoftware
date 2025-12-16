using AutoMapper;
using MediatR;
using RapidEFCoreProject.Features.AutoMappings;
using RapidEFCoreProject.Features.CommandQuery.Queries;
using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel;
using RapidEFCoreProject.Features.Messagings;
using RapidEFCoreProject.Features.ViewModels;

namespace RapidEFCoreProject.Features.CommandQuery.Handlers
{
    public class GetAllSizeHistoryQueryHandler : IRequestHandler<GetAllSizeHistoryQuery, GetAllSizeHistoryResponse>
    {
        private readonly ISizeHistoryRepository _sizeHistoryRepository;
        private readonly IMapper _mapper;
        public GetAllSizeHistoryQueryHandler(ISizeHistoryRepository sizeHistoryRepository, IMapper mapper)
        {
            _sizeHistoryRepository = sizeHistoryRepository;
            _mapper = mapper;
        }

        public async Task<GetAllSizeHistoryResponse> Handle(GetAllSizeHistoryQuery request,  CancellationToken cancellationToken)
        {
            IEnumerable<SizeHistory>? sizeHistories =  await _sizeHistoryRepository.FindAllAsync();

            var sizeHistoryViews = sizeHistories != null ? sizeHistories.ConvertToViews<SizeHistory, SizeHistoryView>(_mapper).ToList()
                    : new List<SizeHistoryView>();

            return new GetAllSizeHistoryResponse
            {
                SizeHistories = sizeHistoryViews
            };
        }

    }
}
