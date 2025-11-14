using FoodTrack.Domain.Entities;

namespace FoodTrack.Domain.Repositories;

public interface IOrderRepository
{
    void Add(Order order);
    Order GetById(Guid id);
    IEnumerable<Order> GetByFoodTruck(Guid foodTruckId);
    void Update(Order order);
}
