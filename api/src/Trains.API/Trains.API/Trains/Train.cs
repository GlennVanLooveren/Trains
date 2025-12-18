using Trains.API.Domain;

namespace Trains.API.Trains;

public sealed class Train : AggregateRoot
{
	public string Id { get; private set; }
	public string Name { get; private set; }

	private Train() { }

	public static Train Create(string id, string name)
	{
		var train = new Train();
		train.Apply(new TrainCreated(id, name));
		return train;
	}

	public static Train Rehydrate(List<IEvent> events)
	{
		var train = new Train();
		train.Replay(events);
		return train;
	}

	protected override void When(IEvent @event)
	{
		switch (@event)
		{
			case TrainCreated e:
				Name = e.Name;
				Id = e.TrainId;
				break;
			default:
				break;
		}
	}
}
