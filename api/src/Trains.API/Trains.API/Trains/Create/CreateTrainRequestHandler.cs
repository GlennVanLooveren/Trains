using MediatR;
using Trains.API.Domain;
using Trains.API.Infra;

namespace Trains.API.Trains.Create;

public record CreateTrainCommand(string Name) : IRequest<string>;

public class CreateTrainCommandHandler : IRequestHandler<CreateTrainCommand, string>
{
	private readonly TrainEventRepository _repo;
	private readonly IEventPublisher _publisher;

	public CreateTrainCommandHandler(TrainEventRepository trainRepository, IMediator mediator, IEventPublisher pub)
	{
		_repo = trainRepository;
		_publisher = pub;
	}

	async Task<string> IRequestHandler<CreateTrainCommand, string>.Handle(CreateTrainCommand command, CancellationToken cancellationToken)
	{
		var id = Guid.NewGuid().ToString();
		var train = Train.Create(id, command.Name);

		await _repo.Save(train, 0);
		
		foreach(IEvent e in train.UncommittedEvents)
		{
			await _publisher.Publish(e);
		}

		train.ClearUncommittedEvents();
		return id;
	}
}