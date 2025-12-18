using MediatR;

namespace Trains.API.Trains;

public class TrainEventListener<TEvent> : INotificationHandler<TEvent> where TEvent : ITrainEvent
{
	public async Task Handle(TEvent notification, CancellationToken cancellationToken)
	{

		return;
	}
}
