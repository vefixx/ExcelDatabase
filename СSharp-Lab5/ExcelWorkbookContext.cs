using ClosedXML.Excel;
using СSharp_Lab5.Entities;
using СSharp_Lab5.Enums;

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

    public void SaveChanges()
    {
        using (XLWorkbook workbook = new XLWorkbook(_path))
        {
            SaveProductTransportInfos(workbook.Worksheet(1));
            SaveProducts(workbook.Worksheet(2));
            SaveCategories(workbook.Worksheet(3));
            SaveShops(workbook.Worksheet(4));

            workbook.Save();
        }
    }

    private void SaveProductTransportInfos(IXLWorksheet sheet)
    {
        List<ProductTransportInfo> deleted = _productTransportInfos
            .Where(e => e.State == EntityState.Deleted)
            .ToList();

        if (deleted.Count > 0)
        {
            HashSet<uint> keysToDelete = new HashSet<uint>(deleted.Select(e => e.Id));
            List<int> rowsToDelete = new List<int>();

            int lastRowNum = sheet.LastRowUsed().RowNumber();
            for (int row = 2; row <= lastRowNum; row++)
            {
                if (uint.TryParse(sheet.Cell(row, 1).GetFormattedString(), out uint key)
                    && keysToDelete.Contains(key))
                {
                    rowsToDelete.Add(row);
                }
            }

            foreach (int row in rowsToDelete.OrderByDescending(r => r))
            {
                sheet.Row(row).Delete();
            }

            foreach (ProductTransportInfo entity in deleted)
            {
                entity.State = EntityState.Unchanged;
            }
        }

        List<ProductTransportInfo> added = _productTransportInfos
            .Where(e => e.State == EntityState.Added)
            .ToList();

        if (added.Count == 0)
        {
            return;
        }

        HashSet<uint> existingKeys = new HashSet<uint>();
        int lastRow = sheet.LastRowUsed().RowNumber();

        for (int row = 2; row <= lastRow; row++)
        {
            if (uint.TryParse(sheet.Cell(row, 1).GetFormattedString(), out uint key))
            {
                existingKeys.Add(key);
            }
        }

        int nextRow = lastRow + 1;

        foreach (ProductTransportInfo entity in added)
        {
            if (!existingKeys.Add(entity.Id))
            {
                throw new InvalidOperationException($"Дубликат ключа ProductTransportInfo.Id = {entity.Id}");
            }

            sheet.Cell(nextRow, 1).Value = entity.Id;
            sheet.Cell(nextRow, 2).Value = entity.DateTime;
            sheet.Cell(nextRow, 3).Value = entity.ShopId;
            sheet.Cell(nextRow, 4).Value = entity.Article;
            sheet.Cell(nextRow, 5).Value = entity.OperationType;
            sheet.Cell(nextRow, 6).Value = entity.Count;
            sheet.Cell(nextRow, 7).Value = entity.HasDiscountCardStatus.ToString();

            nextRow++;
            entity.State = EntityState.Unchanged;
        }
    }

    private void SaveProducts(IXLWorksheet sheet)
    {
        List<Product> deleted = _products
            .Where(e => e.State == EntityState.Deleted)
            .ToList();

        if (deleted.Count > 0)
        {
            HashSet<string> keysToDelete = new HashSet<string>(
                deleted.Select(e => e.Article));
            List<int> rowsToDelete = new List<int>();

            int lastRowNum = sheet.LastRowUsed().RowNumber();
            for (int row = 2; row <= lastRowNum; row++)
            {
                string key = sheet.Cell(row, 1).GetString();
                if (!string.IsNullOrWhiteSpace(key) && keysToDelete.Contains(key))
                {
                    rowsToDelete.Add(row);
                }
            }

            foreach (int row in rowsToDelete.OrderByDescending(r => r))
            {
                sheet.Row(row).Delete();
            }

            foreach (var entity in deleted)
            {
                entity.State = EntityState.Unchanged;
            }
        }

        List<Product> added = _products
            .Where(e => e.State == EntityState.Added)
            .ToList();
        if (added.Count == 0) return;

        HashSet<string> existingKeys = new HashSet<string>();
        int lastRow = sheet.LastRowUsed().RowNumber();

        for (int row = 2; row <= lastRow; row++)
        {
            string key = sheet.Cell(row, 1).GetString();
            if (!string.IsNullOrWhiteSpace(key))
            {
                existingKeys.Add(key);
            }
        }

        int nextRow = lastRow + 1;

        foreach (Product entity in added)
        {
            if (!existingKeys.Add(entity.Article))
            {
                throw new InvalidOperationException($"Дубликат ключа Product.Article = {entity.Article}");
            }

            sheet.Cell(nextRow, 1).Value = entity.Article;
            sheet.Cell(nextRow, 2).Value = entity.CategoryId;
            sheet.Cell(nextRow, 3).Value = entity.Title;
            sheet.Cell(nextRow, 4).Value = entity.PurchasePrice;
            sheet.Cell(nextRow, 5).Value = entity.SellingPrice;
            sheet.Cell(nextRow, 6).Value = entity.PossibleDiscount;

            nextRow++;
            entity.State = EntityState.Unchanged;
        }
    }

    private void SaveCategories(IXLWorksheet sheet)
    {
        List<Category> deleted = _categories
            .Where(e => e.State == EntityState.Deleted)
            .ToList();

        if (deleted.Count > 0)
        {
            HashSet<uint> keysToDelete = new HashSet<uint>(deleted.Select(e => e.Id));
            List<int> rowsToDelete = new List<int>();

            int lastRowNum = sheet.LastRowUsed().RowNumber();
            for (int row = 2; row <= lastRowNum; row++)
            {
                if (uint.TryParse(sheet.Cell(row, 1).GetFormattedString(), out uint key)
                    && keysToDelete.Contains(key))
                {
                    rowsToDelete.Add(row);
                }
            }

            foreach (int row in rowsToDelete.OrderByDescending(r => r))
            {
                sheet.Row(row).Delete();
            }

            foreach (Category entity in deleted)
            {
                entity.State = EntityState.Unchanged;
            }
        }

        List<Category> added = _categories
            .Where(e => e.State == EntityState.Added)
            .ToList();
        if (added.Count == 0) return;

        HashSet<uint> existingKeys = new HashSet<uint>();
        int lastRow = sheet.LastRowUsed().RowNumber();

        for (int row = 2; row <= lastRow; row++)
        {
            if (uint.TryParse(sheet.Cell(row, 1).GetFormattedString(), out uint key))
            {
                existingKeys.Add(key);
            }
        }

        int nextRow = lastRow + 1;

        foreach (Category entity in added)
        {
            if (!existingKeys.Add(entity.Id))
            {
                throw new InvalidOperationException($"Дубликат ключа Category.Id = {entity.Id}");
            }

            sheet.Cell(nextRow, 1).Value = entity.Id;
            sheet.Cell(nextRow, 2).Value = entity.Name;
            sheet.Cell(nextRow, 3).Value = entity.AgeRestriction;

            nextRow++;
            entity.State = EntityState.Unchanged;
        }
    }

    private void SaveShops(IXLWorksheet sheet)
    {
        List<Shop> deleted = _shops
            .Where(e => e.State == EntityState.Deleted)
            .ToList();

        if (deleted.Count > 0)
        {
            HashSet<string> keysToDelete = new HashSet<string>(
                deleted.Select(e => e.Id));
            List<int> rowsToDelete = new List<int>();

            int lastRowNum = sheet.LastRowUsed().RowNumber();
            for (int row = 2; row <= lastRowNum; row++)
            {
                string key = sheet.Cell(row, 1).GetString();
                if (!string.IsNullOrWhiteSpace(key) && keysToDelete.Contains(key))
                {
                    rowsToDelete.Add(row);
                }
            }

            foreach (int row in rowsToDelete.OrderByDescending(r => r))
            {
                sheet.Row(row).Delete();
            }

            foreach (Shop entity in deleted)
            {
                entity.State = EntityState.Unchanged;
            }
        }

        List<Shop> added = _shops
            .Where(e => e.State == EntityState.Added)
            .ToList();
        if (added.Count == 0) return;

        HashSet<string> existingKeys = new HashSet<string>();
        int lastRow = sheet.LastRowUsed().RowNumber();

        for (int row = 2; row <= lastRow; row++)
        {
            string key = sheet.Cell(row, 1).GetString();
            if (!string.IsNullOrWhiteSpace(key))
            {
                existingKeys.Add(key);
            }
        }

        int nextRow = lastRow + 1;

        foreach (Shop entity in added)
        {
            if (!existingKeys.Add(entity.Id))
            {
                throw new InvalidOperationException($"Дубликат ключа Shop.Id = {entity.Id}");
            }

            sheet.Cell(nextRow, 1).Value = entity.Id;
            sheet.Cell(nextRow, 2).Value = entity.District;
            sheet.Cell(nextRow, 3).Value = entity.Street;

            nextRow++;
            entity.State = EntityState.Unchanged;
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

            ProductTransportInfo info = new ProductTransportInfo(id, dateTime, shopId, article,
                operationType, count, hasDiscountCardStatus);

            _productTransportInfos.Add(info);
        }
    }
}