using FoodTrack.Domain.Entities;
using FoodTrack.Domain.Services;
using FoodTrack.Infrastructure.Repositories;
using System;

var orderRepo = new InMemoryOrderRepository();
var logRepo = new InMemoryEventLogRepository();
var truckRepo = new InMemoryFoodTruckRepository();

var service = new OrderService(orderRepo, logRepo);

var foodTruck = new FoodTruck
{
    Nombre = "Taco Loco",
    UbicacionActual = "Centro"
};
truckRepo.Add(foodTruck);

var orden = service.CrearOrden(foodTruck.Id, new()
{
    new OrderItem { Nombre = "Taco", Precio = 45, Cantidad = 2 },
    new OrderItem { Nombre = "Refresco", Precio = 30, Cantidad = 1 }
});

Console.WriteLine("Total: " + orden.Total);

service.CambiarEstado(orden.Id, EstadoOrden.EnPreparacion);
service.CambiarEstado(orden.Id, EstadoOrden.Lista);

foreach (var log in logRepo.GetByOrder(orden.Id))
{
    Console.WriteLine($"{log.EstadoAnterior} -> {log.EstadoNuevo} ({log.Fecha})");
}
