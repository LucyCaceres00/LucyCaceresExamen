namespace FoodTrack.Domain.Entities;

public class OrderItem
{
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }

    public decimal Subtotal => Precio * Cantidad;
}