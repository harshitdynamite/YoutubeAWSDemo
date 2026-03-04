using Amazon.Extensions.NETCore.Setup;
using Amazon.S3;
using S3Demo;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

AWSOptions aWSOptions = builder.Configuration.GetAWSOptions();
builder.Services.AddDefaultAWSOptions(aWSOptions);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAWSService<IAmazonS3>();
builder.Services.AddScoped<S3Service>();    


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();

}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
