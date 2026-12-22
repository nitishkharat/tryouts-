

// using TFLInsurance.Interfaces;
// using TFLInsurance.Repositories;
// using TFLInsurance.Services;

// var builder = WebApplication.CreateBuilder(args);


// builder.Services.AddControllers();
// builder.Services.AddOpenApi();

// // Register Repository
// builder.Services.AddScoped<IAgentsRepository, AgentsRepository>();
// // Register Service
// builder.Services.AddScoped<IAgentsService, AgentsService>();

// builder.Services.AddScoped<IPolicyRepository, PolicyRepository>();
// builder.Services.AddScoped<IPolicyService, PolicyService>();

// builder.Services.AddScoped< PremiumRepository>();
// builder.Services.AddScoped<IPremiumService, PremiumService>();

// var app = builder.Build();

// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }

// app.UseHttpsRedirection();

// app.MapControllers();

// app.Run();




using TFLInsurance.Interfaces;
using TFLInsurance.Repositories;
using TFLInsurance.Services;

var builder = WebApplication.CreateBuilder(args);

// Register Controllers
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Register Agents Repository and Service
builder.Services.AddScoped<IAgentsRepository, AgentsRepository>();
builder.Services.AddScoped<IAgentsService, AgentsService>();

// Register Policy Repository and Service
builder.Services.AddScoped<IPolicyRepository, PolicyRepository>();
builder.Services.AddScoped<IPolicyService, PolicyService>();

// Register Premium Repository and Service
builder.Services.AddScoped<IpremiumRepository, PremiumRepository>();
builder.Services.AddScoped<IPremiumService, PremiumService>();


builder.Services.AddScoped<IClaimsRepository, ClaimsRepository>();
builder.Services.AddScoped<IClaimsService, ClaimsService>();


// Build application AFTER registrations
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();