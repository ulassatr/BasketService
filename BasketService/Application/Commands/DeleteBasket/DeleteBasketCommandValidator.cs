using FluentValidation;

namespace BasketService.Application.Commands.DeleteBasket
{
    public class DeleteBasketCommandValidator : AbstractValidator<DeleteBasketCommand>
    {
        public DeleteBasketCommandValidator()
        {
            RuleFor(x => x.BasketId).NotEmpty();
        }
    }
}
