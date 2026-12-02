namespace СSharp_Lab5.Entities;

public class Shop : Entity
{
    public Shop(string id, string district, string street)
    {
        Id = id;
        District = district;
        Street = street;
    }

    public string Id { get; init; }
    public string District { get; init; }
    public string Street { get; init; }

    public override string ToString()
    {
        return $"Магазин №{Id}, Район: {District}, Улица: {Street}";
    }
}