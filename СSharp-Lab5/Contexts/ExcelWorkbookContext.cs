using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using СSharp_Lab5.Entities;
using СSharp_Lab5.Enums;

namespace СSharp_Lab5.Contexts;

public class ExcelWorkbookContext : IContext
{
    private string _path;

    public ExcelWorkbookContext(string path)
    {
        _path = path;

        ProductTransportInfos = new DbSet<ProductTransportInfo>();
        Products = new DbSet<Product>();
        Categories = new DbSet<Category>();
        Shops = new DbSet<Shop>();
    }
    
    public DbSet<ProductTransportInfo> ProductTransportInfos { get; init; }
    public DbSet<Product> Products { get; init; }
    public DbSet<Category> Categories { get; init; }
    public DbSet<Shop> Shops { get; init; }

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
        List<ProductTransportInfo> deleted = ProductTransportInfos
            .Where(e => e.State == EntityState.Deleted)
            .ToList();

        if (deleted.Count > 0)
        {
            HashSet<int> keysToDelete = new HashSet<int>(deleted.Select(e => e.OperationId));
            List<int> rowsToDelete = new List<int>();

            int lastRowNum = sheet.LastRowUsed().RowNumber();
            for (int row = 2; row <= lastRowNum; row++)
            {
                if (int.TryParse(sheet.Cell(row, 1).GetFormattedString(), out int key)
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

        List<ProductTransportInfo> added = ProductTransportInfos
            .Where(e => e.State == EntityState.Added)
            .ToList();

        if (added.Count == 0)
        {
            return;
        }

        HashSet<int> existingKeys = new HashSet<int>();
        int lastRow = sheet.LastRowUsed().RowNumber();

        for (int row = 2; row <= lastRow; row++)
        {
            if (int.TryParse(sheet.Cell(row, 1).GetFormattedString(), out int key))
            {
                existingKeys.Add(key);
            }
        }

        int nextRow = lastRow + 1;

        foreach (ProductTransportInfo entity in added)
        {
            if (!existingKeys.Add(entity.OperationId))
            {
                throw new InvalidOperationException($"Дубликат ключа ProductTransportInfo.OperationId = {entity.OperationId}");
            }

            sheet.Cell(nextRow, 1).Value = entity.OperationId;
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
        List<Product> deleted = Products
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

        List<Product> added = Products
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
        List<Category> deleted = Categories
            .Where(e => e.State == EntityState.Deleted)
            .ToList();

        if (deleted.Count > 0)
        {
            HashSet<int> keysToDelete = new HashSet<int>(deleted.Select(e => e.Id));
            List<int> rowsToDelete = new List<int>();

            int lastRowNum = sheet.LastRowUsed().RowNumber();
            for (int row = 2; row <= lastRowNum; row++)
            {
                if (int.TryParse(sheet.Cell(row, 1).GetFormattedString(), out int key)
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

        List<Category> added = Categories
            .Where(e => e.State == EntityState.Added)
            .ToList();
        if (added.Count == 0) return;

        HashSet<int> existingKeys = new HashSet<int>();
        int lastRow = sheet.LastRowUsed().RowNumber();

        for (int row = 2; row <= lastRow; row++)
        {
            if (int.TryParse(sheet.Cell(row, 1).GetFormattedString(), out int key))
            {
                existingKeys.Add(key);
            }
        }

        int nextRow = lastRow + 1;

        foreach (Category entity in added)
        {
            if (!existingKeys.Add(entity.Id))
            {
                throw new InvalidOperationException($"Дубликат ключа Category.OperationId = {entity.Id}");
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
        List<Shop> deleted = Shops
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

        List<Shop> added = Shops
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
                throw new InvalidOperationException($"Дубликат ключа Shop.OperationId = {entity.Id}");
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

        List<Product> productsList = new List<Product>();

        string article;
        string title;
        int categoryId;
        int purchasePrice;
        int sellingPrice;
        int possibleDiscount;

        for (int row = 2; row <= lastRowNum; row++)
        {
            article = sheet.Cell(row, 1).GetString();

            if (!int.TryParse(sheet.Cell(row, 2).GetFormattedString(), out categoryId))
            {
                continue;
            }

            title = sheet.Cell(row, 3).GetString();

            if (!int.TryParse(sheet.Cell(row, 4).GetFormattedString(), out purchasePrice))
            {
                continue;
            }

            if (!int.TryParse(sheet.Cell(row, 5).GetFormattedString(), out sellingPrice))
            {
                continue;
            }

            string rawDiscount = sheet.Cell(row, 6).GetFormattedString()
                .Replace("%", "")
                .Trim();

            if (!int.TryParse(rawDiscount, out possibleDiscount))
            {
                continue;
            }

            if (possibleDiscount > 100)
            {
                continue;
            }

            productsList.Add(new Product(article, categoryId, title,
                purchasePrice, sellingPrice, possibleDiscount));
        }
        
        Products.Load(productsList);
    }

    private void LoadCategories(IXLWorksheet sheet)
    {
        int lastRowNum = sheet.LastRowUsed().RowNumber();

        List<Category> categoriesList = new List<Category>();

        int id;
        string name;
        string ageRestriction;

        for (int row = 2; row <= lastRowNum; row++)
        {
            if (!int.TryParse(sheet.Cell(row, 1).GetFormattedString(), out id))
            {
                continue;
            }

            name = sheet.Cell(row, 2).GetString();
            ageRestriction = sheet.Cell(row, 3).GetString();

            categoriesList.Add(new Category(id, name, ageRestriction));
        }

        Categories.Load(categoriesList);
    }

    private void LoadShops(IXLWorksheet sheet)
    {
        int lastRowNum = sheet.LastRowUsed().RowNumber();

        List<Shop> shopsList = new List<Shop>();

        string id;
        string district;
        string street;

        for (int row = 2; row <= lastRowNum; row++)
        {
            id = sheet.Cell(row, 1).GetString();
            district = sheet.Cell(row, 2).GetString();
            street = sheet.Cell(row, 3).GetString();

            shopsList.Add(new Shop(id, district, street));
        }

        Shops.Load(shopsList);
    }

    private void LoadProductTransportInfos(IXLWorksheet sheet)
    {
        int lastRowNum = sheet.LastRowUsed().RowNumber();

        List<ProductTransportInfo> productTransportInfosList = new List<ProductTransportInfo>();
        
        int id;
        DateTime dateTime;
        string shopId;
        string article;
        string operationType;
        int count;
        string hasDiscountCardStatus;

        for (int row = 2; row <= lastRowNum; row++)
        {
            if (!int.TryParse(sheet.Cell(row, 1).GetFormattedString(), out id))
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

            if (!int.TryParse(sheet.Cell(row, 6).GetFormattedString(), out count))
            {
                continue;
            }

            hasDiscountCardStatus = sheet.Cell(row, 7).GetString();

            ProductTransportInfo info = new ProductTransportInfo(id, dateTime, shopId, article,
                operationType, count, hasDiscountCardStatus);

            productTransportInfosList.Add(info);
        }
        
        ProductTransportInfos.Load(productTransportInfosList);
    }
}