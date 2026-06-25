using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using CriptoGrid_BackfillWorker.Services;
using DataIngest_CoinGecko.Models;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddUserSecrets<Worker>(optional: true)
    .AddEnvironmentVariables();

// HttpClient 
builder.Services.AddHttpClient("CoinGecko", (sp, client) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var apiKey = config.GetValue<string>("CoinGecko:ApiKey");

    client.DefaultRequestHeaders.Add("User-Agent", "CriptoGrid");

    if (!string.IsNullOrEmpty(apiKey))
        client.DefaultRequestHeaders.Add("x-cg-demo-api-key", apiKey);
});

// MongoDB
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var connectionString = config.GetValue<string>("CriptoGridDatabase:ConnectionString");

    if (string.IsNullOrEmpty(connectionString))
        throw new InvalidOperationException("ConnectionString do MongoDB não encontrada em CriptoGridDatabase.");

    return new MongoClient(connectionString);
});

builder.Services.AddSingleton(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    var config = sp.GetRequiredService<IConfiguration>();
    var dbName = config.GetValue<string>("CriptoGridDatabase:DataBaseName") ?? "CriptoGrid";

    return client.GetDatabase(dbName);
});

// Serviços do backfill
builder.Services.AddSingleton<BackfillService>();
builder.Services.AddHostedService<CriptoGrid_BackfillWorker.Runner.Worker>();

var host = builder.Build();
host.Run();