using JaTak.BusinessLogic.Services;
using JaTak.BusinessLogic.Services.Interfaces;
using JaTak.DataAccess.Connections;
using JaTak.DataAccess.Dao;
using JaTak.DataAccess.Dao.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

// Creates the application builder and loads configuration.
var builder = WebApplication.CreateBuilder(args);

// Retrieves the database connection string from the application configuration.
var connectionString = builder.Configuration
    .GetConnectionString("JaTakDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'JaTakDatabase' was not found.");

// Registers the SQL connection factory as a singleton.
builder.Services.AddSingleton(
    new SqlConnectionFactory(connectionString));

// Registers DAO with scoped lifetimes.
builder.Services.AddScoped<IOfferDao, OfferDao>();
builder.Services.AddScoped<IJaTakUserDao, JaTakUserDao>();
builder.Services.AddScoped<IReservationDao, ReservationDao>();
builder.Services.AddScoped<ICategoryDao, CategoryDao>();

// Registers services with scoped lifetimes.
builder.Services.AddScoped<IOfferService, OfferService>();
builder.Services.AddScoped<IJaTakUserService, JaTakUserService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// Registers services for API documentation and Swagger.
builder.Services.AddEndpointsApiExplorer();

// Registers services for API documentation and Swagger.
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.ParameterLocation.Header,
        Description = "Enter your Keycloak access token."
    });

    options.AddSecurityRequirement(document =>
        new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
            [new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
        });
});

// Configures JWT authentication using Keycloak.
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "http://localhost:8080/realms/JaTak";
        options.Audience = "jatak-api";

        options.MapInboundClaims = false;

        options.RequireHttpsMetadata = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "http://localhost:8080/realms/JaTak",

            ValidateAudience = true,
            ValidAudience = "jatak-api",

            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };
    });

// Registers authorization services.
builder.Services.AddAuthorization();

// Registers controllers for handling HTTP requests.
builder.Services.AddControllers();

// Registers OpenAPI documentation.
builder.Services.AddOpenApi();

// Builds the application.
var app = builder.Build();

// Enables Swagger and Swagger UI in the development environment.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

// Redirects HTTP requests to HTTPS.
app.UseHttpsRedirection();

// Serves static files such as product images from the wwwroot folder.
app.UseStaticFiles();

// Validates incoming authentication tokens.
app.UseAuthentication();

// Handles authorization requirements.
app.UseAuthorization();

// Maps controller endpoints to the request pipeline.
app.MapControllers();

// Starts the application.
app.Run();

