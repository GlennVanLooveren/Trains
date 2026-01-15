using Amazon.DynamoDBv2;
using Amazon.Runtime;
using MediatR;
using Trains.API.Infra;
using Trains.API.Trains;
using Trains.API.Trains.Create;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMediatR(cfg =>
{
	cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

var dynamoDbConfig = new AmazonDynamoDBConfig
{
	ServiceURL = "http://localhost:3131",
	UseHttp = true
};

// You need to provide dummy credentials when using local DynamoDB
var credentials = new BasicAWSCredentials("fakeMyKeyId", "fakeSecretAccessKey");

builder.Services.AddSingleton<IAmazonDynamoDB>(_ => new AmazonDynamoDBClient(credentials, dynamoDbConfig));
builder.Services.AddTransient<EventStore>();
builder.Services.AddTransient<StateStore>();
builder.Services.AddTransient<EventSerializer>();
builder.Services.AddTransient<TrainEventRepository>();
builder.Services.AddScoped<IEventPublisher, MediatrPublisher>();
builder.Services.AddTransient<TrainStateRepository>();
builder.Services.AddTransient<TrainProjector>();


var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.MapPost("/api/trains", (IMediator _med) =>
{
	return _med.Send(new CreateTrainCommand("my first train"));
});

app.Run();
