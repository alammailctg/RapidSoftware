using MediatR;
using RapidEFCoreProject.Features.CommandQuery.Commands;
using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.DomainModel;
using System.Drawing;

namespace RapidEFCoreProject.Features.CommandQuery.Handlers
{
    public class CreateSizeCommandHandler : IRequestHandler<CreateSizeCommand, int>
    {
        private readonly ILanguageRepository _languageRepository;
        private readonly IStatusTypeRepository _statusTypeRepository;
        private readonly ISizeMasterRepository _sizeRepository;
        private readonly IUnitOfWork _unitOfWork;
        public CreateSizeCommandHandler(ILanguageRepository languageRepository, IStatusTypeRepository statusTypeRepository, ISizeMasterRepository sizeRepository, IUnitOfWork unitOfWork)
        {
            _languageRepository = languageRepository;
            _statusTypeRepository = statusTypeRepository;
            _sizeRepository = sizeRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<int> Handle(CreateSizeCommand request, CancellationToken cancellationToken)
        {
            var language = await _languageRepository.GetByIdAsync(request.LanguageId);
            if (language == null)
                throw new InvalidOperationException($"Language {request.LanguageId} not found.");

            var statusType = await _statusTypeRepository.GetByIdAsync(request.StatusTypeId);
            if (statusType == null)
                throw new InvalidOperationException($"StatusType {request.StatusTypeId} not found.");

            var size = new SizeMaster(
                request.LanguageId,
                request.StatusTypeId,
                request.Code,
                request.Name,
                request.IsDefault,
                request.IsDraft
            );

           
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

            await _sizeRepository.AddAsync(size);
            await _unitOfWork.SaveAsync(cancellationToken);

            return size.Id;
        }
    }
}
