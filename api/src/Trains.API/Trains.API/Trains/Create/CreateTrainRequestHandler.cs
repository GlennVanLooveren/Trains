using MediatR;
using Trains.API.Domain;
using Trains.API.Infra;

namespace Trains.API.Trains.Create;

public record CreateTrainCommand(string Name) : IRequest<string>;

public class CreateTrainCommandHandler : IRequestHandler<CreateTrainCommand, string>
{
	private readonly TrainEventRepository _repo;
	private readonly IEventPublisher _publisher;

	public CreateTrainCommandHandler(TrainEventRepository trainRepository, IEventPublisher pub)
	{
		_repo = trainRepository;
		_publisher = pub;
	}

	public async Task<string> Handle(CreateTrainCommand command, CancellationToken cancellationToken)
	{
		var id = Guid.NewGuid().ToString();
		var train = Train.Create(id, command.Name);

		var events = await _repo.Save(train, train.Version);
		
		foreach(IEvent e in events)
		{
			await _publisher.Publish(e);
		}

		return id;
	}
}