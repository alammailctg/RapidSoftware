using Dapper;
using MediatR;
using Microsoft.Data.SqlClient;
using RapidDapperProject.Features.DataAccess;
using RapidDapperProject.Features.DTOs;

namespace RapidDapperProject.Features.CQRSServiceImplementation.Queries
{
    public class GetAllSizeMastersQuery : IRequest<List<SizeMasterDto>>
    {
        public int? LastId { get; set; } // for keyset pagination
        public int PageSize { get; set; } = 20;
    }
}
