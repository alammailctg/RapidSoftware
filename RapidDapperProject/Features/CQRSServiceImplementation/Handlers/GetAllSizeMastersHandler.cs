using Dapper;
using MediatR;
using Microsoft.Data.SqlClient;
using RapidDapperProject.Features.CQRSServiceImplementation.Queries;
using RapidDapperProject.Features.DataAccess;
using RapidDapperProject.Features.DTOs;

namespace RapidDapperProject.Features.CQRSServiceImplementation.Handlers
{
    public class GetAllSizeMastersHandler : DapperBaseConnection, IRequestHandler<GetAllSizeMastersQuery, List<SizeMasterDto>>
    {
        public GetAllSizeMastersHandler(IConfiguration configuration) : base(configuration) { }

        public async Task<List<SizeMasterDto>> Handle(GetAllSizeMastersQuery request, CancellationToken cancellationToken)
        {
            using var connection = (SqlConnection)CreateConnection();
            await connection.OpenAsync(cancellationToken);

            var sql = @"
            SELECT TOP (@PageSize) 
                   sm.Id,
                   sm.LanguageId,
                   l.Name AS LanguageName,
                   sm.StatusTypeId,
                   st.Name AS StatusTypeName,
                   sm.Code,
                   sm.Name,
                   sm.IsDefault,
                   sm.IsDraft,

                   sh.Id AS HistoryId,
                   sh.SizeId,
                   sh.ActionTypeId,
                   sh.ExportTypeId,
                   sh.ExportTo,
                   sh.SourceURL,
                   sh.Code AS HistoryCode,
                   sh.Name AS HistoryName,
                   sh.IsDefault AS HistoryIsDefault,
                   sh.IsDraft AS HistoryIsDraft,
                   sh.Browser,
                   sh.Location,
                   sh.DeviceIP,
                   sh.LocationURL,
                   sh.DeviceName,
                   sh.Latitude,
                   sh.Longitude,
                   sh.ActionBy,
                   sh.ActionAt
            FROM SizesMasters sm
            INNER JOIN Languages l ON l.Id = sm.LanguageId
            INNER JOIN StatusTypes st ON st.Id = sm.StatusTypeId
            LEFT JOIN SizeHistories sh 
                ON sh.Id = (
                    SELECT TOP 1 Id
                    FROM SizeHistories
                    WHERE SizeId = sm.Id
                    ORDER BY ActionAt DESC
                )
            WHERE (@LastId IS NULL OR sm.Id > @LastId)
            ORDER BY sm.Id ASC;";


            var sizeMasters = await connection.QueryAsync<SizeMasterDto, SizeHistoryDto, SizeMasterDto>(
                sql,
                (sm, sh) =>
                {
                    sm.History = sh;
                    return sm;
                },
                new { LastId = request.LastId, PageSize = request.PageSize },
                splitOn: "HistoryId"
            );

            return sizeMasters.ToList();
        }
    }
}
