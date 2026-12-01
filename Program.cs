#pragma warning disable OPENAI001

using OpenAI;
using OpenAI.Responses;
using System.ClientModel;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();
string apiKey = builder.Configuration["AzureAI:ApiKey"];
string endpoint = builder.Configuration["AzureAI:Endpoint"];

OpenAIClient client = new OpenAIClient(
    new ApiKeyCredential(apiKey),
    new OpenAIClientOptions
    {
        Endpoint = new Uri(endpoint)
    });

    //Now We have to create response for prompt Engineering 

    ResponsesClient responsesClient = client.GetResponsesClient();
    builder.Services.AddSingleton(responsesClient);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.MapControllers();


app.Run();