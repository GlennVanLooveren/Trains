using System.Text.Json;
using Trains.API.Domain;
using Trains.API.Trains;

namespace Trains.API.Infra;

public class EventSerializer
{
	public IEvent Deserialize(string json, string eventType, DateTime ts)
	{
		switch (eventType)
		{
			case "TrainCreated":
				return JsonSerializer.Deserialize<TrainCreated>(json)!;
			default:
				throw new NotImplementedException();
		}
	}

	public string Serialize(IEvent evt)
	{
		switch (evt)
		{
			case TrainCreated e:
				return JsonSerializer.Serialize(e);
			default:
				throw new NotImplementedException();
		}
	}
}
