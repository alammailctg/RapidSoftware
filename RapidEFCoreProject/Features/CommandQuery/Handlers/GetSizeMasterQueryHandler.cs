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
    public class GetSizeMasterQueryHandler : IRequestHandler<GetBySizeMasterQuery, GetSizeMasterResponse>
    {
        private readonly ISizeMasterRepository _sizeRepository;
        private readonly IMapper _mapper;
        public GetSizeMasterQueryHandler(ISizeMasterRepository sizeRepository, IMapper mapper)
        {
            _sizeRepository = sizeRepository;
            _mapper = mapper;
        }
        public async Task<GetSizeMasterResponse> Handle(GetBySizeMasterQuery request, CancellationToken cancellationToken)
        {
            GetSizeMasterResponse response = new();

            SizeMaster? sizeMaster = await _sizeRepository.GetByIdAsync(request.Id);

            if (sizeMaster == null)
                return new GetSizeMasterResponse(); // Empty response instead of null


            response.SizeMaster = sizeMaster.ConvertToView<SizeMaster, SizeMasterView>(_mapper);

            return response;
        }
    }
}
