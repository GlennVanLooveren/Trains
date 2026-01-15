using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
namespace Trains.API.Infra;

public class StateStore
{
	private readonly IAmazonDynamoDB _ddb;
	private const string TableName = "TrainState";
	public StateStore(IAmazonDynamoDB ddb) { _ddb = ddb; }
	public async Task SaveAsync(string pk, Dictionary<string, AttributeValue> obj)
	{
		obj.Add("PK", new AttributeValue { S = pk });
		await _ddb.PutItemAsync(TableName, obj);
	}

	public async Task<Dictionary<string, AttributeValue>> GetById(string pk)
	{
		var request = new QueryRequest
		{
			TableName = TableName,
			KeyConditionExpression = "PK = :pk",
			ExpressionAttributeValues = new Dictionary<string, AttributeValue> { [":pk"] = new() { S = pk }, },
			ScanIndexForward = true
		}; 
		var response = await _ddb.QueryAsync(request); 
		if (response.Items.Count == 0) return []; 
		return response.Items[0];
	}
}