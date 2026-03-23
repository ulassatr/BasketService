using System.Threading;
using System.Threading.Tasks;
using BasketService.Application.Configuration.Commands;
using BasketService.Repository;
using MediatR;

namespace BasketService.Application.Commands.DeleteBasket
{
    public class DeleteBasketCommandHandler : ICommandHandler<DeleteBasketCommand, Unit>
    {
        private readonly IBasketRepository _basketRepository;

        public DeleteBasketCommandHandler(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }

        public async Task<Unit> Handle(DeleteBasketCommand command, CancellationToken cancellationToken)
        {
            await _basketRepository.DeleteBasket(command.BasketId);

            return Unit.Value;
        }
    }
}
