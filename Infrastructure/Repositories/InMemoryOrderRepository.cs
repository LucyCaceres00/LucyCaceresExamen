using FoodTrack.Domain.Entities;
using FoodTrack.Domain.Repositories;

namespace FoodTrack.Infrastructure.Repositories;

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<Order> _data = new();

    public void Add(Order order) => _data.Add(order);

    public Order GetById(Guid id) => _data.FirstOrDefault(o => o.Id == id);

    public IEnumerable<Order> GetByFoodTruck(Guid foodTruckId)
        => _data.Where(o => o.FoodTruckId == foodTruckId);

    public void Update(Order order)
    {
        var index = _data.FindIndex(o => o.Id == order.Id);

        if (index != -1)
            _data[index] = order;
    }
}
