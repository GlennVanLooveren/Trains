namespace Trains.API.Trains;

public sealed class TrainProjector
{
	public TrainState Apply(TrainState oldState, ITrainEvent @event)
	{
		switch (@event)
		{
			case TrainCreated e:
				return new TrainState { Id = e.TrainId, Name = e.Name };
			default:
				return oldState;
		}
	}
}
