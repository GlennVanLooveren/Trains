using MediatR;

namespace Trains.API.Domain;

public interface IEvent : INotification
{
	string EventType { get; }
	DateTime Timestamp { get; }
}
