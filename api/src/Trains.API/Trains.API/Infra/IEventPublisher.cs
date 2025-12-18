using MediatR;
using Trains.API.Domain;

namespace Trains.API.Infra;

public interface IEventPublisher
{
	Task Publish(IEvent @event);
}

public class MediatrPublisher : IEventPublisher
{
	private readonly IMediator _mediator;

	public MediatrPublisher(IMediator mediator)
	{
		_mediator = mediator;
	}

	public Task Publish(IEvent @event)
	{
		return _mediator.Publish(@event);
	}
}
