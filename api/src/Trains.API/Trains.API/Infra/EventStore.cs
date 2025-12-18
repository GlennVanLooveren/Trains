using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using System.Data;
using Trains.API.Domain;

namespace Trains.API.Infra;

public class EventStore
{
	private readonly IAmazonDynamoDB _ddb;
	private readonly EventSerializer _serializer;
	private const string TableName = "TrainEventStore";

	public EventStore(IAmazonDynamoDB ddb, EventSerializer serializer)
	{
		_ddb = ddb;
		_serializer = serializer;
	}

	public async Task<List<IEvent>> LoadEvents(string pk, int fromVersion = 0)
	{
		var request = new QueryRequest
		{
			TableName = TableName,
			KeyConditionExpression = "PK = :pk AND SK > :fromVersion",
			ExpressionAttributeValues = new Dictionary<string, AttributeValue>
			{
				[":pk"] = new() { S = pk },
				[":fromVersion"] = new() { N = fromVersion.ToString() }
			},
			ScanIndexForward = true
		};

		var response = await _ddb.QueryAsync(request);

		return response.Items.Select(item =>
				{
					var eventType = item["EventType"].S;
					var payload = item["Payload"].S;
					var timestamp = DateTime.Parse(item["Timestamp"].S);

					return _serializer.Deserialize(payload,	eventType, timestamp);
				}).ToList();
	}

	public async Task AppendEvents(string pk, int expectedVersion, IReadOnlyCollection<IEvent> events)
	{
		if (events.Count == 0)
			return;

		var transactItems = new List<TransactWriteItem>();
		var version = expectedVersion;

		foreach (var evt in events)
		{
			version++;
			var json = _serializer.Serialize(evt);
			var item = new Dictionary<string, AttributeValue>
			{
				["PK"] = new() { S = $"{pk}" },
				["SK"] = new() { S = $"{version:00000000}" },
				["EventType"] = new() { S = evt.EventType },
				["Timestamp"] = new() { S = evt.Timestamp.ToString("O") },
				["Payload"] = new() { S = json }
			};

			transactItems.Add(new TransactWriteItem
			{
				Put = new Put
				{
					TableName = TableName,
					Item = item,
					ConditionExpression = "attribute_not_exists(PK) AND attribute_not_exists(SK)"
				}
			});
		}

		try
		{
			await _ddb.TransactWriteItemsAsync(new TransactWriteItemsRequest
			{
				TransactItems = transactItems
			});
		}
		catch (TransactionCanceledException ex)
		{
			//TODO: the version didnt match so we need to handle that properly
			Console.WriteLine($"you fucked up\n{ex}");
			throw;
		}
	}
}