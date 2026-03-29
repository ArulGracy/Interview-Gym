using ProIdentity.API.Extensions;
using ProIdentity.API.Filters;
using ProIdentity.API.Middleware;
using ProIdentity.Application.Interfaces.Services;
using ProIdentity.Application.Services;
using ProIdentity.Infrastructure;
using ProIdentity.Application.Mappings;
using FluentValidation;
using ProIdentity.Application.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add Services
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Application Services
builder.Services.AddScoped<ICandidateService, CandidateService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();

// AutoMapper
//builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);



// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CandidateValidator>();

// JWT
builder.Services.AddJwt(builder.Configuration);

var app = builder.Build();

// Middleware
app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
