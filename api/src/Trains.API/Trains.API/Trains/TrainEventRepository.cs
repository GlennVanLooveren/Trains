using Trains.API.Domain;
using Trains.API.Infra;

namespace Trains.API.Trains;

public sealed class TrainEventRepository
{
	private readonly EventStore _store;

	public TrainEventRepository(EventStore store)
	{
		_store = store;
	}

	private string ToPartitionKey(string id) => $"TRAIN#{id}";

	public async Task<Train> LoadTrain(string id)
	{
		var pk = ToPartitionKey(id);
		var events = await _store.LoadEvents(pk);

		if (!events.Any())
			throw new ArgumentException(id);

		var train = Train.Rehydrate(events);
		
		return train;
	}

	public async Task<IReadOnlyCollection<IEvent>> Save(Train train, int expectedVersion)
	{
		var pk = ToPartitionKey(train.Id);
		var events = train.UncommittedEvents.ToList();
		await _store.AppendEvents(pk, expectedVersion, events);
		train.ClearUncommittedEvents();
		return events;
	}
}
