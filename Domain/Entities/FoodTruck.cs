namespace FoodTrack.Domain.Entities;

public class FoodTruck
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; }
    public string UbicacionActual { get; set; }
}
