namespace СSharp_Lab5.Entities;

public class Sale : Entity
{
    public Sale(int saleId, int animalId, int buyerId, DateTime date, int price)
    {
        SaleId = saleId;
        AnimalId = animalId;
        BuyerId = buyerId;
        Date = date;
        Price = price;
    }

    public int SaleId { get; init; }
    public int AnimalId { get; init; }
    public int BuyerId { get; init; }
    public DateTime Date { get; init; }
    public int Price { get; init; }

    public override string ToString()
    {
        return $"Продажа №{SaleId}, Животное №{AnimalId}, Покупатель №{BuyerId}, Дата: {Date}, Цена: {Price}";
    }
}