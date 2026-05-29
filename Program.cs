using ProdottiApi.Middleware;
using ProdottiApi.Services;
using ProdottiApi.Models;
using Serilog;
using System.Text.Json;
using System.Text.Json.Serialization;
using Asp.Versioning;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IProdottoService,
    ProdottoService>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions
            .PropertyNamingPolicy =
            JsonNamingPolicy.CamelCase;

        opt.JsonSerializerOptions
            .DefaultIgnoreCondition =
            JsonIgnoreCondition
            .WhenWritingNull;
    });
    
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "ProdottiApi",
        Version = "v1",
        Description = "Versione stabile"
    });
    c.SwaggerDoc("v2", new()
    {
        Title = "ProdottiApi",
        Version = "v2",
        Description = "Formato esteso"
    });

    var xmlFile = $"{System.Reflection
        .Assembly.GetExecutingAssembly()
        .GetName().Name}.xml";
    c.IncludeXmlComments(Path.Combine(
        AppContext.BaseDirectory, xmlFile));

        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Description = "JWT Authorization. " +
            "Inserisci: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    c.AddSecurityRequirement(document => new() 
    { 
        [new OpenApiSecuritySchemeReference("Bearer", document)] = [] 
    });

});

builder.Services
    .AddOptions<ApiSettings>()
    .BindConfiguration("ApiSettings")
    .ValidateDataAnnotations()
    .ValidateOnStart(); // fallisce subito se invalido


builder.Services.AddApiVersioning(opt =>
{
    opt.DefaultApiVersion =
        new ApiVersion(1, 0);
    opt.AssumeDefaultVersionWhenUnspecified
        = true;
    opt.ReportApiVersions = true;
    opt.ApiVersionReader =
        ApiVersionReader.Combine(
            new UrlSegmentApiVersionReader(),
            new HeaderApiVersionReader(
                "X-Api-Version"));
}).AddApiExplorer(opt =>
{
    opt.GroupNameFormat = "'v'VVV";
    opt.SubstituteApiVersionInUrl = true;
});

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("FrontendPolicy",
        policy => policy
            .WithOrigins(
                "http://localhost:3000")
            .WithMethods(
                "GET", "POST",
                "PUT", "DELETE")
            .WithHeaders(
                "Content-Type",
                "Authorization")
            .WithExposedHeaders(
                "X-Pagination"));
});


builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(opt =>
{
    opt.TokenValidationParameters = new()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                builder.Configuration["Jwt:Key"]!)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("AdminOnly", p =>
        p.RequireRole("Admin"));

    opt.AddPolicy("ITDepartment", p =>
        p.RequireClaim("department", "IT"));

    opt.AddPolicy("ITAdmin", p =>
        p.RequireRole("Admin")
         .RequireClaim("department", "IT"));

    opt.AddPolicy("ManagerOrAdmin", p =>
        p.RequireRole("Admin", "Manager"));
});



builder.Host.UseSerilog((context, config) =>
    config.ReadFrom.Configuration(
        context.Configuration));




var app = builder.Build();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();
app.UseSerilogRequestLogging();
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    // Swagger UI con dropdown
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "v1 — Stabile");
        c.SwaggerEndpoint(
            "/swagger/v2/swagger.json",
            "v2 — Esteso");
    });

}


app.UseAuthentication();
app.UseAuthorization();


app.UseHttpsRedirection();

app.UseCors("FrontendPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
