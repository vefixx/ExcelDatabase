
namespace СSharp_Lab5.Entities;

public class ProductTransportInfo : Entity
{
    public ProductTransportInfo(int operationId, DateTime dateTime, string shopId, string article, string operationType, int count, string hasDiscountCardStatus)
    {
        OperationId = operationId;
        DateTime = dateTime;
        ShopId = shopId;
        Article = article;
        OperationType = operationType;
        Count = count;
        HasDiscountCardStatus = hasDiscountCardStatus;
    }

    public int OperationId { get; init; }
    public DateTime DateTime { get; init; }
    public string ShopId { get; init; }
    public string Article { get; init; }
    public string OperationType { get; init; }
    public int Count { get; init; }
    public string HasDiscountCardStatus { get; init; }

    public override string ToString()
    {
        return
            $"Движение товара №{OperationId}, Дата: {DateTime}, ID магазина: {ShopId}, Артикул: {Article}, Тип операции: {OperationType}, Кол-во упаковок шт.: {Count}, Наличие карты клиента: {HasDiscountCardStatus}";
    }
}