using MediatR;
using RapidEFCoreProject.Features.CommandQuery.Commands;
using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;

namespace RapidEFCoreProject.Features.CommandQuery.Handlers
{
    public class UpdateSizeCommandHandler : IRequestHandler<UpdateSizeCommand, int>
    {
        private readonly ILanguageRepository _languageRepository;
        private readonly IStatusTypeRepository _statusTypeRepository;
        private readonly ISizeMasterRepository _sizeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateSizeCommandHandler(
            ILanguageRepository languageRepository,
            IStatusTypeRepository statusTypeRepository,
            ISizeMasterRepository sizeRepository,
            IUnitOfWork unitOfWork)
        {
            _languageRepository = languageRepository;
            _statusTypeRepository = statusTypeRepository;
            _sizeRepository = sizeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(UpdateSizeCommand request, CancellationToken cancellationToken)
        {
            var size = await _sizeRepository.GetByIdAsync(request.Id);
            if (size == null)
                throw new InvalidOperationException($"SizeMaster {request.Id} not found.");

            var language = await _languageRepository.GetByIdAsync(request.LanguageId);
            if (language == null)
                throw new InvalidOperationException($"Language {request.LanguageId} not found.");

            var statusType = await _statusTypeRepository.GetByIdAsync(request.StatusTypeId);
            if (statusType == null)
                throw new InvalidOperationException($"StatusType {request.StatusTypeId} not found.");

            
            size.LanguageId = request.LanguageId;
            size.StatusTypeId = request.StatusTypeId;
            size.Code = request.Code;
            size.Name = request.Name;
            size.IsDefault = request.IsDefault;
            size.IsDraft = request.IsDraft;

            
            foreach (var history in request.Histories)
            {
                size.AddSizeHistory(
                    actionTypeId: history.ActionTypeId,
                    actionBy: history.ActionBy,
                    browser: history.Browser,
                    location: history.Location,
                    deviceIP: history.DeviceIP,
                    deviceName: history.DeviceName,
                    locationUrl: history.LocationUrl,
                    latitude: history.Latitude,
                    longitude: history.Longitude,
                    exportTypeId: history.ExportTypeId,
                    exportTo: history.ExportTo,
                    sourceURL: history.SourceURL
                );
            }

            await _sizeRepository.UpdateAsync(size); 
            await _unitOfWork.SaveAsync(cancellationToken);

            return size.Id;
        }
    }
}
