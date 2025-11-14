using FoodTrack.Domain.Entities;

namespace FoodTrack.Domain.Repositories;

public interface IEventLogRepository
{
    void Add(EventLog log);
    IEnumerable<EventLog> GetByOrder(Guid orderId);
}
