using Dapper;
using MediatR;
using Microsoft.Data.SqlClient;
using RapidDapperProject.Features.CQRSServiceImplementation.Command;
using RapidDapperProject.Features.DataAccess;

namespace RapidDapperProject.Features.CQRSServiceImplementation.Handlers
{

    public class CreateSizeMasterHandler : DapperBaseConnection, IRequestHandler<CreateSizeMasterCommand, int>
    {
        public CreateSizeMasterHandler(IConfiguration configuration) : base(configuration) { }

        public async Task<int> Handle(CreateSizeMasterCommand request, CancellationToken cancellationToken)
        {
            using var connection = (SqlConnection)CreateConnection();
            await connection.OpenAsync(cancellationToken);
            using var transaction = connection.BeginTransaction();

            try
            {
                // ✅ Insert SizeMaster
                var sizeId = await connection.QuerySingleAsync<int>(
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

                        // from SizeMaster
                        request.Code,
                        request.Name,
                        request.IsDefault,
                        request.IsDraft,

                        // from History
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

                transaction.Commit();
                return sizeId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}












//public class CreateSizeMasterHandler : DapperBaseConnection, IRequestHandler<CreateSizeMasterCommand, int>
//{
//    public CreateSizeMasterHandler(IConfiguration configuration) : base(configuration) { }

//    public async Task<int> Handle(CreateSizeMasterCommand request, CancellationToken cancellationToken)
//    {
//        using var connection = (SqlConnection)CreateConnection();
//        await connection.OpenAsync(cancellationToken);
//        using var transaction = connection.BeginTransaction();

//        try
//        {
//            // ✅ Insert SizesMasters
//            var sizeId = await connection.QuerySingleAsync<int>(
//                @"INSERT INTO SizesMasters
//                  (
//                      LanguageId,
//                      StatusTypeId,
//                      Code,
//                      Name,
//                      IsDefault,
//                      IsDraft
//                  )
//                  VALUES
//                  (
//                      @LanguageId,
//                      @StatusTypeId,
//                      @Code,
//                      @Name,
//                      @IsDefault,
//                      @IsDraft
//                  );
//                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
//                new
//                {
//                    request.LanguageId,
//                    request.StatusTypeId,
//                    request.Code,
//                    request.Name,
//                    request.IsDefault,
//                    request.IsDraft
//                },
//                transaction
//            );

//            // ✅ Insert SizeHistories
//            if (request.Histories != null && request.Histories.Count > 0)
//            {
//                const string historySql = @"
//                INSERT INTO SizeHistories
//                (
//                    SizeId,
//                    ActionTypeId,
//                    ExportTypeId,
//                    ExportTo,
//                    SourceURL,
//                    Code,
//                    Name,
//                    IsDefault,
//                    IsDraft,
//                    Browser,
//                    Location,
//                    DeviceIP,
//                    LocationURL,
//                    DeviceName,
//                    Latitude,
//                    Longitude,
//                    ActionBy,
//                    ActionAt
//                )
//                VALUES
//                (
//                    @SizeId,
//                    @ActionTypeId,
//                    @ExportTypeId,
//                    @ExportTo,
//                    @SourceURL,
//                    @Code,
//                    @Name,
//                    @IsDefault,
//                    @IsDraft,
//                    @Browser,
//                    @Location,
//                    @DeviceIP,
//                    @LocationURL,
//                    @DeviceName,
//                    @Latitude,
//                    @Longitude,
//                    @ActionBy,
//                    @ActionAt
//                );";

//                foreach (var h in request.Histories)
//                {
//                    await connection.ExecuteAsync(
//                        historySql,
//                        new
//                        {
//                            SizeId = sizeId,

//                            // ✅ Common fields ALWAYS from SizeMaster
//                            Code = request.Code,
//                            Name = request.Name,
//                            IsDefault = request.IsDefault,
//                            IsDraft = request.IsDraft,

//                            // ✅ History-specific fields
//                            h.ActionTypeId,
//                            h.ExportTypeId,
//                            h.ExportTo,
//                            h.SourceURL,
//                            h.Browser,
//                            h.Location,
//                            h.DeviceIP,
//                            h.LocationURL,
//                            h.DeviceName,
//                            h.Latitude,
//                            h.Longitude,
//                            h.ActionBy,
//                            ActionAt = DateTime.UtcNow
//                        },
//                        transaction
//                    );
//                }
//            }

//            transaction.Commit();
//            return sizeId;
//        }
//        catch
//        {
//            transaction.Rollback();
//            throw;
//        }
//    }
//}