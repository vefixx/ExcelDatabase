namespace СSharp_Lab5.Entities;

public class Product : Entity
{
    public Product(string article, uint categoryId, string title, uint purchasePrice, uint sellingPrice, uint possibleDiscount)
    {
        Article = article;
        CategoryId = categoryId;
        Title = title;
        PurchasePrice = purchasePrice;
        SellingPrice = sellingPrice;
        PossibleDiscount = possibleDiscount;
    }

    public string Article { get; init; }
    public uint CategoryId { get; init; }
    public string Title { get; init; }
    public uint PurchasePrice { get; init; }
    public uint SellingPrice { get; init; }
    public uint PossibleDiscount { get; init; }

    public override string ToString()
    {
        return
            $"Товар №{Article}, Категория: {CategoryId}, Наименование: {Title}, Цена закупки: {PurchasePrice}, Цена продажи: {SellingPrice}, Возможная скидка: {PossibleDiscount}";
    }
}