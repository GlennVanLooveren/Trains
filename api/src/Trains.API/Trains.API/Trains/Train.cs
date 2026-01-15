using Trains.API.Domain;

namespace Trains.API.Trains;

public sealed class Train : AggregateRoot
{
	public string Id { get; private set; }
	public string Name { get; private set; }

	private Train()
	{
		Version = 0;
	}

	public static Train Create(string id, string name)
	{
		var train = new Train();
		train.Apply(new TrainCreated(id, name));
		return train;
	}

	public static Train Rehydrate(IEnumerable<IEvent> events)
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
				if (Id != null)
					throw new InvalidOperationException("you can't do that...");
				Name = e.Name;
				Id = e.TrainId;
				break;
			default:
				throw new InvalidOperationException($"Unhandled event of type {@event.GetType().Name}");
		}
	}
}
