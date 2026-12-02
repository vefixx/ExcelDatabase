using ClosedXML.Excel;
using СSharp_Lab5.Entities;

namespace СSharp_Lab5;

public class ExcelWorkbookContext
{
    private string _path;

    private readonly DbSet<ProductTransportInfo> _productTransportInfos;
    private readonly DbSet<Product> _products;
    private readonly DbSet<Category> _categories;
    private readonly DbSet<Shop> _shops;

    public ExcelWorkbookContext(string path)
    {
        _path = path;

        _productTransportInfos = new DbSet<ProductTransportInfo>();
        _products = new DbSet<Product>();
        _categories = new DbSet<Category>();
        _shops = new DbSet<Shop>();
    }

    public void LoadDatabase()
    {
        using (XLWorkbook workbook = new XLWorkbook(_path))
        {
            LoadProductTransportInfos(workbook.Worksheet(1));
            LoadProducts(workbook.Worksheet(2));
            LoadCategories(workbook.Worksheet(3));
            LoadShops(workbook.Worksheet(4));
        }
    }

    private void LoadProducts(IXLWorksheet sheet)
    {
        int lastRowNum = sheet.LastRowUsed().RowNumber();

        string article;
        string title;
        uint categoryId;
        uint purchasePrice;
        uint sellingPrice;
        uint possibleDiscount;

        for (int row = 2; row <= lastRowNum; row++)
        {
            article = sheet.Cell(row, 1).GetString();

            if (!uint.TryParse(sheet.Cell(row, 2).GetFormattedString(), out categoryId))
            {
                continue;
            }

            title = sheet.Cell(row, 3).GetString();

            if (!uint.TryParse(sheet.Cell(row, 4).GetFormattedString(), out purchasePrice))
            {
                continue;
            }

            if (!uint.TryParse(sheet.Cell(row, 5).GetFormattedString(), out sellingPrice))
            {
                continue;
            }

            string rawDiscount = sheet.Cell(row, 6).GetFormattedString()
                .Replace("%", "")
                .Trim();

            if (!uint.TryParse(rawDiscount, out possibleDiscount))
            {
                continue;
            }

            if (possibleDiscount > 100)
            {
                continue;
            }

            _products.Add(new Product(article, categoryId, title,
                purchasePrice, sellingPrice, possibleDiscount));
        }
    }

    private void LoadCategories(IXLWorksheet sheet)
    {
        int lastRowNum = sheet.LastRowUsed().RowNumber();

        uint id;
        string name;
        string ageRestriction;

        for (int row = 2; row <= lastRowNum; row++)
        {
            if (!uint.TryParse(sheet.Cell(row, 1).GetFormattedString(), out id))
            {
                continue;
            }

            name = sheet.Cell(row, 2).GetString();
            ageRestriction = sheet.Cell(row, 3).GetString();

            _categories.Add(new Category(id, name, ageRestriction));
        }
    }

    private void LoadShops(IXLWorksheet sheet)
    {
        int lastRowNum = sheet.LastRowUsed().RowNumber();

        string id;
        string district;
        string street;

        for (int row = 2; row <= lastRowNum; row++)
        {
            id = sheet.Cell(row, 1).GetString();
            district = sheet.Cell(row, 2).GetString();
            street = sheet.Cell(row, 3).GetString();

            _shops.Add(new Shop(id, district, street));
        }
    }

    private void LoadProductTransportInfos(IXLWorksheet sheet)
    {
        int lastRowNum = sheet.LastRowUsed().RowNumber();

        uint id;
        DateTime dateTime;
        string shopId;
        string article;
        string operationType;
        uint count;
        string hasDiscountCardStatus;

        for (int row = 2; row <= lastRowNum; row++)
        {
            if (!uint.TryParse(sheet.Cell(row, 1).GetFormattedString(), out id))
            {
                continue;
            }

            if (!DateTime.TryParse(sheet.Cell(row, 2).GetFormattedString(), out dateTime))
            {
                continue;
            }

            shopId = sheet.Cell(row, 3).GetString();
            article = sheet.Cell(row, 4).GetString();
            operationType = sheet.Cell(row, 5).GetString();

            if (!uint.TryParse(sheet.Cell(row, 6).GetFormattedString(), out count))
            {
                continue;
            }

            hasDiscountCardStatus = sheet.Cell(row, 7).GetString();

            var info = new ProductTransportInfo(id, dateTime, shopId, article,
                operationType, count, hasDiscountCardStatus);

            _productTransportInfos.Add(info);
        }
    }
    
    
}