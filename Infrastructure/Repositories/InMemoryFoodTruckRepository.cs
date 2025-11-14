using FoodTrack.Domain.Entities;
using FoodTrack.Domain.Repositories;

namespace FoodTrack.Infrastructure.Repositories;

public class InMemoryFoodTruckRepository : IFoodTruckRepository
{
    private readonly List<FoodTruck> _data = new();

    public void Add(FoodTruck truck) => _data.Add(truck);

    public FoodTruck GetById(Guid id) => _data.FirstOrDefault(t => t.Id == id);

    public IEnumerable<FoodTruck> GetAll() => _data;
}
