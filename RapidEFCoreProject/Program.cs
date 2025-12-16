using Microsoft.EntityFrameworkCore;
using RapidEFCoreProject.Features.AutoMappings;
using RapidEFCoreProject.Features.CommandQuery.Commands;
using RapidEFCoreProject.Features.DataAccess;
using RapidEFCoreProject.Features.DataAccess.Repositories;
using RapidEFCoreProject.Features.DataAccess.RepositoryInterface;
using RapidEFCoreProject.Features.WolverineComandQuery.WolverineHandlers;
using System.Reflection;
using Wolverine;
using Wolverine.Http;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<RapidEFCoreDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RappidEFCoreConnectionString")));

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
});

//wolverine registration
builder.Services.AddWolverine(opts =>
{
    opts.Discovery.IncludeAssembly(typeof(CreatePurchaseOrderHandler).Assembly);
    opts.Discovery.IncludeAssembly(typeof(UpdatePurchaseOrderHandler).Assembly);
});



builder.Services.AddWolverineHttp();

builder.Services.AddControllers();

builder.Services.AddScoped<ILanguageRepository, LanguageRepository>();
builder.Services.AddScoped<IStatusTypeRepository, StatusTypeRepository>();
builder.Services.AddScoped<ISizeMasterRepository, SizeMasterRepository>();
builder.Services.AddScoped<ISizeHistoryRepository, SizeHistoryRepository>();
builder.Services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
builder.Services.AddScoped<IPurchaseOrderHistoryRepository, PurchaseOrderHistoryRepository>();
builder.Services.AddScoped<IPurchaseOrderDetailRepository, PurchaseOrderDetailRepository>();
builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<IUnitRepository, UnitRepository>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
//Auto mapping
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<SizeMasterMapping>());

//builder.Services.Scan(scan => scan
//    .FromAssemblyOf<SizeMasterRepository>()
//    .AddClasses(classes => classes
//        .Where(t => t.Name.EndsWith("Repository")))
//    .AsImplementedInterfaces()
//    .WithScopedLifetime()
//);


//MiddleWare
var app = builder.Build();
app.UseDeveloperExceptionPage();
app.UseRouting();
app.UseCors("AllowSpecificOrigin");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapWolverineEndpoints();
app.Run();

