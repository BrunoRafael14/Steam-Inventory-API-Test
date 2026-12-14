using System.Net.Http.Json;
using Back_Tests.Dtos;

using var httpCliente = new HttpClient();

var inventario = await httpCliente.GetFromJsonAsync<InventarioDto>("https://steamcommunity.com/inventory/76561199579378305/730/2/2?l=brazilian");

foreach (var item in inventario?.Assets ?? [])
{
    var descricao = inventario?.Descriptions?.FirstOrDefault(d =>
            d.ClassId == item.ClassId &&
            d.InstanceId == item.InstanceId
        );

    Console.WriteLine($"Asset ID: {item.AssetId}");
    Console.WriteLine($"Nome: {descricao?.Name ?? "Desconhecido"}");
    Console.WriteLine($"Tipo: {descricao?.Type ?? "Desconhecido"}");
    Console.WriteLine($"Negociável: {descricao?.Tradable}");
    Console.WriteLine($"Vendável: {descricao?.Marketable}");
    Console.WriteLine($"--------------------------------------");
}
