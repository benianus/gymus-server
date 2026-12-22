namespace gymus_server.GymusApp.Store.Models;

public class UpdateProductEntity
{
    public string? ProductName { get; init; }
    public int? Quantity { get; init; }
    public decimal? Price { get; init; }
    public string? ProductImage { get; init; }
    public string? ProductDescription { get; init; }
}