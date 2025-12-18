using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using System.Text.Json;

namespace Trains.API.Infra;

public class StateStore
{
	private readonly IAmazonDynamoDB _ddb;
	private const string TableName = "TrainState";

	public StateStore(IAmazonDynamoDB ddb)
	{
		_ddb = ddb;
	}

	public Task SaveTrainAsync(string trainId, int version)
	{
		// call savestateasync with a train here I guess
		return SaveStateAsync(trainId, version, new { });
	}

	public async Task SaveStateAsync<T>(string trainId, int version, T state)
	{
		//TODO fix this shit
		var json = JsonSerializer.Serialize(state);

		var item = new Dictionary<string, AttributeValue>
		{
			["PK"] = new AttributeValue { S = $"TRAIN#{trainId}" },
			["Type"] = new AttributeValue { S = "Train" },
			["SnapshotVersion"] = new AttributeValue { N = version.ToString() },
			["State"] = new AttributeValue { S = json }
		};

		await _ddb.PutItemAsync(new PutItemRequest
		{
			TableName = TableName,
			Item = item
		});
	}
}