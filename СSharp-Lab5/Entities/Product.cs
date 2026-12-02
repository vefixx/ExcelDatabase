namespace СSharp_Lab5.Entities;

public class Product : Entity
{
    public Product(string article, int categoryId, string title, int purchasePrice, int sellingPrice, int possibleDiscount)
    {
        Article = article;
        CategoryId = categoryId;
        Title = title;
        PurchasePrice = purchasePrice;
        SellingPrice = sellingPrice;
        PossibleDiscount = possibleDiscount;
    }

    public string Article { get; init; }
    public int CategoryId { get; init; }
    public string Title { get; init; }
    public int PurchasePrice { get; init; }
    public int SellingPrice { get; init; }
    public int PossibleDiscount { get; init; }

    public override string ToString()
    {
        return
            $"Товар №{Article}, Категория: {CategoryId}, Наименование: {Title}, Цена закупки: {PurchasePrice}, Цена продажи: {SellingPrice}, Возможная скидка: {PossibleDiscount}";
    }
}