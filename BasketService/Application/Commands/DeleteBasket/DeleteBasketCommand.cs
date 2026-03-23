using System;
using BasketService.Application.Configuration.Commands;
using MediatR;

namespace BasketService.Application.Commands.DeleteBasket
{
    public class DeleteBasketCommand : ICommand<Unit>
    {
        public string BasketId { get; set; }
        public Guid Id { get; }
    }
}
