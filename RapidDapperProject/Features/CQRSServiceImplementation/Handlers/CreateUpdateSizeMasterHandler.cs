using Dapper;
using MediatR;
using Microsoft.Data.SqlClient;
using RapidDapperProject.Features.CQRSServiceImplementation.Command;
using RapidDapperProject.Features.DataAccess;

namespace RapidDapperProject.Features.CQRSServiceImplementation.Handlers
{
    public class CreateUpdateSizeMasterHandler : DapperBaseConnection, IRequestHandler<CreateUpdateSizeMasterCommand, int>
    {
        public CreateUpdateSizeMasterHandler(IConfiguration configuration) : base(configuration) { }

        public async Task<int> Handle(CreateUpdateSizeMasterCommand request, CancellationToken cancellationToken)
        {
            using var connection = (SqlConnection)CreateConnection();
            await connection.OpenAsync(cancellationToken);
            using var transaction = connection.BeginTransaction();

            try
            {
                int sizeId;
                bool isCreate = request.Id == 0;

                if (isCreate)
                {
                    sizeId = await connection.QuerySingleAsync<int>(
                        @"INSERT INTO SizesMasters
                      (
                          LanguageId,
                          StatusTypeId,
                          Code,
                          Name,
                          IsDefault,
                          IsDraft
                      )
                      VALUES
                      (
                          @LanguageId,
                          @StatusTypeId,
                          @Code,
                          @Name,
                          @IsDefault,
                          @IsDraft
                      );
                      SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        request,
                        transaction
                    );

                    await InsertHistory(connection, transaction, sizeId, request);
                }
                else
                {
                    await connection.ExecuteAsync(
                        @"UPDATE SizesMasters
                      SET
                          LanguageId   = @LanguageId,
                          StatusTypeId = @StatusTypeId,
                          Code         = @Code,
                          Name         = @Name,
                          IsDefault    = @IsDefault,
                          IsDraft      = @IsDraft
                      WHERE Id = @Id;",
                        request,
                        transaction
                    );

                    sizeId = request.Id;

                    await connection.ExecuteAsync(
                        @"UPDATE SizeHistories
                      SET
                          ActionTypeId = @ActionTypeId,
                          ExportTypeId = @ExportTypeId,
                          ExportTo     = @ExportTo,
                          SourceURL    = @SourceURL,
                          Code         = @Code,
                          Name         = @Name,
                          IsDefault    = @IsDefault,
                          IsDraft      = @IsDraft,
                          Browser      = @Browser,
                          Location     = @Location,
                          DeviceIP     = @DeviceIP,
                          LocationURL  = @LocationURL,
                          DeviceName   = @DeviceName,
                          Latitude     = @Latitude,
                          Longitude    = @Longitude,
                          ActionBy     = @ActionBy,
                          ActionAt     = @ActionAt
                      WHERE Id = 
                      (
                          SELECT TOP 1 Id
                          FROM SizeHistories
                          WHERE SizeId = @SizeId
                          ORDER BY ActionAt DESC
                      );",
                        new
                        {
                            SizeId = sizeId,
                            request.Code,
                            request.Name,
                            request.IsDefault,
                            request.IsDraft,

                            request.History.ActionTypeId,
                            request.History.ExportTypeId,
                            request.History.ExportTo,
                            request.History.SourceURL,
                            request.History.Browser,
                            request.History.Location,
                            request.History.DeviceIP,
                            request.History.LocationURL,
                            request.History.DeviceName,
                            request.History.Latitude,
                            request.History.Longitude,
                            request.History.ActionBy,

                            ActionAt = DateTime.UtcNow
                        },
                        transaction
                    );
                }

                transaction.Commit();
                return sizeId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private async Task InsertHistory(SqlConnection connection, SqlTransaction transaction, int sizeId, CreateUpdateSizeMasterCommand request)
        {
            const string historySql = @"
            INSERT INTO SizeHistories
            (
                SizeId,
                ActionTypeId,
                ExportTypeId,
                ExportTo,
                SourceURL,
                Code,
                Name,
                IsDefault,
                IsDraft,
                Browser,
                Location,
                DeviceIP,
                LocationURL,
                DeviceName,
                Latitude,
                Longitude,
                ActionBy,
                ActionAt
            )
            VALUES
            (
                @SizeId,
                @ActionTypeId,
                @ExportTypeId,
                @ExportTo,
                @SourceURL,
                @Code,
                @Name,
                @IsDefault,
                @IsDraft,
                @Browser,
                @Location,
                @DeviceIP,
                @LocationURL,
                @DeviceName,
                @Latitude,
                @Longitude,
                @ActionBy,
                @ActionAt
            );";

            await connection.ExecuteAsync(
                historySql,
                new
                {
                    SizeId = sizeId,

                    request.Code,
                    request.Name,
                    request.IsDefault,
                    request.IsDraft,

                    request.History.ActionTypeId,
                    request.History.ExportTypeId,
                    request.History.ExportTo,
                    request.History.SourceURL,
                    request.History.Browser,
                    request.History.Location,
                    request.History.DeviceIP,
                    request.History.LocationURL,
                    request.History.DeviceName,
                    request.History.Latitude,
                    request.History.Longitude,
                    request.History.ActionBy,

                    ActionAt = DateTime.UtcNow
                },
                transaction
            );
        }
    }


}
