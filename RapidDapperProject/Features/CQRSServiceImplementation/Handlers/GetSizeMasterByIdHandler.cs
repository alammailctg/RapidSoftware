using Dapper;
using MediatR;
using Microsoft.Data.SqlClient;
using RapidDapperProject.Features.CQRSServiceImplementation.Queries;
using RapidDapperProject.Features.DataAccess;
using RapidDapperProject.Features.DTOs;

namespace RapidDapperProject.Features.CQRSServiceImplementation.Handlers
{
    public class GetSizeMasterByIdHandler : DapperBaseConnection, IRequestHandler<GetSizeMasterByIdQuery, SizeMasterDto>
    {
        public GetSizeMasterByIdHandler(IConfiguration configuration) : base(configuration) { }

        public async Task<SizeMasterDto> Handle(GetSizeMasterByIdQuery request, CancellationToken cancellationToken)
        {
            using var connection = (SqlConnection)CreateConnection();
            await connection.OpenAsync(cancellationToken);

            // Get SizeMaster
            var sizeMaster = await connection.QuerySingleOrDefaultAsync<SizeMasterDto>(
                @"SELECT Id, LanguageId, StatusTypeId, Code, Name, IsDefault, IsDraft
              FROM SizesMasters
              WHERE Id = @Id;",
                new { Id = request.Id }
            );

            if (sizeMaster == null)
                return null;

            var history = await connection.QuerySingleOrDefaultAsync<SizeHistoryDto>(
                @"SELECT TOP 1 Id, SizeId, ActionTypeId, ExportTypeId, ExportTo, SourceURL,
                     Code, Name, IsDefault, IsDraft, Browser, Location, DeviceIP,
                     LocationURL, DeviceName, Latitude, Longitude, ActionBy, ActionAt
              FROM SizeHistories
              WHERE SizeId = @SizeId
              ORDER BY ActionAt DESC;",
                new { SizeId = request.Id }
            );

            sizeMaster.History = history;
            return sizeMaster;
        }
    }

}
