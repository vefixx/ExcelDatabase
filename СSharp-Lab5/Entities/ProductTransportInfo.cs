
namespace СSharp_Lab5.Entities;

public class ProductTransportInfo : Entity
{
    public ProductTransportInfo(int id, DateTime dateTime, string shopId, string article, string operationType, int count, string hasDiscountCardStatus)
    {
        Id = id;
        DateTime = dateTime;
        ShopId = shopId;
        Article = article;
        OperationType = operationType;
        Count = count;
        HasDiscountCardStatus = hasDiscountCardStatus;
    }

    public int Id { get; init; }
    public DateTime DateTime { get; init; }
    public string ShopId { get; init; }
    public string Article { get; init; }
    public string OperationType { get; init; }
    public int Count { get; init; }
    public string HasDiscountCardStatus { get; init; }

    public override string ToString()
    {
        return
            $"Движение товара №{Id}, Дата: {DateTime}, ID магазина: {ShopId}, Артикул: {Article}, Тип операции: {OperationType}, Кол-во упаковок шт.: {Count}, Наличие карты клиента: {HasDiscountCardStatus}";
    }
}