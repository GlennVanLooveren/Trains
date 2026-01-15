using Amazon.DynamoDBv2.Model;
using Trains.API.Infra;

namespace Trains.API.Trains;

public class TrainStateRepository
{
	private readonly StateStore _store;
	public TrainStateRepository(StateStore store)
	{
		_store = store;
	}
	public async Task<TrainState?> GetState(string id)
	{
		var pk = GetPkFromId(id);
		var response =  await _store.GetById(pk);
		if (response.Count == 0) return null;
		return new TrainState 
		{ 
			Id = GetIdFromPk(response["pk"].S),
			Name = response["name"].S,
		};
	}

	public async Task SaveState(TrainState state)
	{
		var pk = GetPkFromId(state.Id);
		var item = new Dictionary<string, AttributeValue> 
		{ 
			["Name"] = new AttributeValue { S = state.Name } 
		};
		await _store.SaveAsync(pk, item);
	}

	private string GetPkFromId(string id) => $"TRAIN#{id}";
	private string GetIdFromPk(string pk) => pk.Split("#")[1];
}
