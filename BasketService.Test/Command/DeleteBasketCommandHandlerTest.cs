using System.Threading;
using System.Threading.Tasks;
using BasketService.Application.Commands.DeleteBasket;
using BasketService.Repository;
using BasketService.Test.Mocks;
using MediatR;
using Moq;
using Shouldly;
using Xunit;

namespace BasketService.Test.Command
{
    public class DeleteBasketCommandHandlerTest
    {
        private readonly Mock<IBasketRepository> _mockRepo;

        public DeleteBasketCommandHandlerTest()
        {
            _mockRepo = MockBasketRepository.GetBasketRepository();
        }

        [Fact]
        public async Task DeleteBasket_ShouldCallRepositoryDeleteBasket()
        {
            var handler = new DeleteBasketCommandHandler(_mockRepo.Object);

            var result = await handler.Handle(new DeleteBasketCommand { BasketId = "first_Basket" }, CancellationToken.None);

            result.ShouldBe(Unit.Value);
            _mockRepo.Verify(x => x.DeleteBasket("first_Basket"), Times.Once);
        }
    }
}
