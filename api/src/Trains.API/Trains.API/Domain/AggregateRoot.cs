namespace Trains.API.Domain;

public abstract class AggregateRoot
{
	private readonly List<IEvent> _uncommittedEvents = new();

	public IReadOnlyCollection<IEvent> UncommittedEvents => _uncommittedEvents;

	public int Version { get; protected set; }

	protected void Apply(IEvent @event)
	{
		When(@event);
		_uncommittedEvents.Add(@event);
		Version++;
	}

	public void Replay(IEnumerable<IEvent> history)
	{
		foreach (var e in history)
		{
			When(e);
			Version++;
		}
	}

	public void ClearUncommittedEvents()
	{
		_uncommittedEvents.Clear();
	}

	protected abstract void When(IEvent @event);
}
