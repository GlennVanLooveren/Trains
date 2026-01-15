namespace Trains.API.Trains;

public sealed class TrainProjector
{
	public TrainState Apply(TrainState? oldState, ITrainEvent @event)
	{
		if (oldState == null && !(@event is TrainCreated))
			throw new ArgumentException();
		else if (oldState == null)
			oldState = new TrainState();
		return @event switch
		{
			TrainCreated e => new TrainState { Id = e.TrainId, Name = e.Name },
			_ => oldState
		};
	}
}
