using FoodTrack.Domain.Entities;

namespace FoodTrack.Domain.Repositories;

public interface IFoodTruckRepository
{
    void Add(FoodTruck truck);
    FoodTruck GetById(Guid id);
    IEnumerable<FoodTruck> GetAll();
}
