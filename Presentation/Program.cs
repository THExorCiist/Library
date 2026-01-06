using Application.Common.Mapping;
using Application.Features.BookFeatures.Commands.CreateBook;
using Application.Serialization;
using Application.Interfaces;
using Application.Serialization;
using Domain.Interfaces;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Persistance.Context;
using Persistance.Repositories;
using Persistance.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

#region Services

// Controllers + DateOnly JSON support
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter());
    });

// Swagger / OpenAPI
builder.Services.AddOpenApi("v1");

// Swagger DateOnly support
builder.Services.AddSwaggerGen(c =>
{
    c.MapType<DateOnly>(() => new OpenApiSchema
    {
        Type = JsonSchemaType.String,
        Format = "date"
    });
});

// MediatR
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<CreateBookCommandHandler>();
});

// Mapster
var mapsterConfig = MappingRegistrar.RegisterAll();
builder.Services.AddSingleton(mapsterConfig);
builder.Services.AddScoped<IMapper, ServiceMapper>();

// Repositories
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBorrowRepository, BorrowRepository>();

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// DbContext
var connectionString = builder.Configuration.GetConnectionString("LibraryConnection");
builder.Services.AddDbContext<LibraryContext>(options =>
{
    options.UseSqlServer(connectionString);
});



#endregion

var app = builder.Build();

#region Middleware

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Library API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();
