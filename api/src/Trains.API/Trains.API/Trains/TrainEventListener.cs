using MediatR;

namespace Trains.API.Trains;

public class TrainEventListener<TEvent> : INotificationHandler<TEvent> where TEvent : ITrainEvent
{
	private readonly TrainStateRepository _repo;
	private readonly TrainProjector _projector;
	public TrainEventListener(TrainStateRepository repo, TrainProjector projector)
	{
		_repo = repo;
		_projector = projector;
	}

	public async Task Handle(TEvent notification, CancellationToken cancellationToken)
	{
		// fetch the current state
		var oldState = await _repo.GetState(notification.TrainId);
		// project new state
		var newState = _projector.Apply(oldState, notification);
		// save new state
		await _repo.SaveState(newState);
	}
}
