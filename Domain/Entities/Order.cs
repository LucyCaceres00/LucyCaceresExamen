namespace FoodTrack.Domain.Entities;

public enum EstadoOrden
{
    Creada,
    EnPreparacion,
    Lista,
    Entregada
}

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FoodTruckId { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public EstadoOrden Estado { get; set; } = EstadoOrden.Creada;
    public decimal Total => Items.Sum(i => i.Subtotal);
    public DateTime Timestamp { get; set; } = DateTime.Now;
}