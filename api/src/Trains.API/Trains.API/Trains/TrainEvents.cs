using Trains.API.Domain;

namespace Trains.API.Trains;

public interface ITrainEvent : IEvent;

public record TrainCreated(string TrainId, string Name) : ITrainEvent	
{
	public string EventType => "TrainCreated";
	public DateTime Timestamp => DateTime.UtcNow;
}