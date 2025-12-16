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
    public class GetAllSizeMasterQueryHandler : IRequestHandler<GetAllSizeMasterQuery, GetAllSizeMasterResponse>
    {
        private readonly ISizeMasterRepository _sizeRepository;
        private readonly IMapper _mapper;

        public GetAllSizeMasterQueryHandler(ISizeMasterRepository sizeRepository, IMapper mapper)
        {
            _sizeRepository = sizeRepository;
            _mapper = mapper;
        }

        public async Task<GetAllSizeMasterResponse> Handle(GetAllSizeMasterQuery request, CancellationToken cancellationToken)
        {
             
            IEnumerable<SizeMaster>? sizeMasters = await _sizeRepository.FindAllAsync();

            var sizeMasterViews = sizeMasters != null
                                  ? sizeMasters.ConvertToViews<SizeMaster, SizeMasterView>(_mapper).ToList()
                                  : new List<SizeMasterView>();

            return new GetAllSizeMasterResponse
            {
                SizeMasters = sizeMasterViews
            };
        }
    }

}
