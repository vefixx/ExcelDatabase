using ClosedXML.Excel;
using СSharp_Lab5.Entities;
using СSharp_Lab5.Enums;

namespace СSharp_Lab5.Contexts;

public class ExcelWorkbookContext : IContext
{
    private string _path;

    public ExcelWorkbookContext(string path)
    {
        _path = path;

        Animals = new DbSet<Animal>();
        Buyers = new DbSet<Buyer>();
        Sales = new DbSet<Sale>();
    }

    public DbSet<Animal> Animals { get; init; }
    public DbSet<Buyer> Buyers { get; init; }
    public DbSet<Sale> Sales { get; init; }

    public void LoadDatabase()
    {
        using (XLWorkbook workbook = new XLWorkbook(_path))
        {
            LoadAnimals(workbook.Worksheet(1));
            LoadBuyers(workbook.Worksheet(2));
            LoadSales(workbook.Worksheet(3));
        }
    }

    public void SaveChanges()
    {
        using (XLWorkbook workbook = new XLWorkbook(_path))
        {
            SaveAnimals(workbook.Worksheet(1));
            SaveBuyers(workbook.Worksheet(2));
            SaveSales(workbook.Worksheet(3));

            workbook.Save();
        }
    }


    private void SaveAnimals(IXLWorksheet sheet)
    {
        List<Animal> deleted = Animals
            .Where(e => e.State == EntityState.Deleted)
            .ToList();

        if (deleted.Count > 0)
        {
            HashSet<int> keysToDelete = new HashSet<int>(
                deleted.Select(e => e.Id));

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

            foreach (Animal entity in deleted)
            {
                entity.State = EntityState.Unchanged;
            }
        }

        List<Animal> added = Animals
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

        foreach (Animal entity in added)
        {
            if (!existingKeys.Add(entity.Id))
            {
                throw new InvalidOperationException($"Дубликат ключа Animal.Id = {entity.Id}");
            }

            sheet.Cell(nextRow, 1).Value = entity.Id;
            sheet.Cell(nextRow, 2).Value = entity.Type;
            sheet.Cell(nextRow, 3).Value = entity.Breed;

            nextRow++;
            entity.State = EntityState.Unchanged;
        }
    }

    private void LoadAnimals(IXLWorksheet sheet)
    {
        int lastRowNum = sheet.LastRowUsed().RowNumber();

        List<Animal> animalsList = new List<Animal>();

        int id;
        string type;
        string breed;

        for (int row = 2; row <= lastRowNum; row++)
        {
            if (!int.TryParse(sheet.Cell(row, 1).GetFormattedString(), out id))
            {
                continue;
            }

            type = sheet.Cell(row, 2).GetString();
            breed = sheet.Cell(row, 3).GetString();

            animalsList.Add(new Animal(id, type, breed));
        }

        Animals.Load(animalsList);
    }


    private void SaveBuyers(IXLWorksheet sheet)
    {
        List<Buyer> deleted = Buyers
            .Where(e => e.State == EntityState.Deleted)
            .ToList();

        if (deleted.Count > 0)
        {
            HashSet<int> keysToDelete = new HashSet<int>(
                deleted.Select(e => e.Id));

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

            foreach (Buyer entity in deleted)
            {
                entity.State = EntityState.Unchanged;
            }
        }

        List<Buyer> added = Buyers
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

        foreach (Buyer entity in added)
        {
            if (!existingKeys.Add(entity.Id))
            {
                throw new InvalidOperationException($"Дубликат ключа Buyer.Id = {entity.Id}");
            }

            sheet.Cell(nextRow, 1).Value = entity.Id;
            sheet.Cell(nextRow, 2).Value = entity.Name;
            sheet.Cell(nextRow, 3).Value = entity.Age;
            sheet.Cell(nextRow, 4).Value = entity.Address;

            nextRow++;
            entity.State = EntityState.Unchanged;
        }
    }

    private void LoadBuyers(IXLWorksheet sheet)
    {
        int lastRowNum = sheet.LastRowUsed().RowNumber();

        List<Buyer> buyersList = new List<Buyer>();

        int id;
        string name;
        int age;
        string address;

        for (int row = 2; row <= lastRowNum; row++)
        {
            if (!int.TryParse(sheet.Cell(row, 1).GetFormattedString(), out id))
            {
                continue;
            }

            name = sheet.Cell(row, 2).GetString();

            if (!int.TryParse(sheet.Cell(row, 3).GetFormattedString(), out age))
            {
                continue;
            }

            address = sheet.Cell(row, 4).GetString();

            buyersList.Add(new Buyer(id, name, age, address));
        }

        Buyers.Load(buyersList);
    }


    private void SaveSales(IXLWorksheet sheet)
    {
        List<Sale> deleted = Sales
            .Where(e => e.State == EntityState.Deleted)
            .ToList();

        if (deleted.Count > 0)
        {
            HashSet<int> keysToDelete = new HashSet<int>(
                deleted.Select(e => e.SaleId));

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

            foreach (Sale entity in deleted)
            {
                entity.State = EntityState.Unchanged;
            }
        }

        List<Sale> added = Sales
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

        foreach (Sale entity in added)
        {
            if (!existingKeys.Add(entity.SaleId))
            {
                throw new InvalidOperationException($"Дубликат ключа Sale.SaleId = {entity.SaleId}");
            }

            sheet.Cell(nextRow, 1).Value = entity.SaleId;
            sheet.Cell(nextRow, 2).Value = entity.AnimalId;
            sheet.Cell(nextRow, 3).Value = entity.BuyerId;
            sheet.Cell(nextRow, 4).Value = entity.Date;
            sheet.Cell(nextRow, 5).Value = entity.Price;

            nextRow++;
            entity.State = EntityState.Unchanged;
        }
    }

    private void LoadSales(IXLWorksheet sheet)
    {
        int lastRowNum = sheet.LastRowUsed().RowNumber();

        List<Sale> salesList = new List<Sale>();

        int saleId;
        int animalId;
        int buyerId;
        DateTime date;
        int price;

        for (int row = 2; row <= lastRowNum; row++)
        {
            if (!int.TryParse(sheet.Cell(row, 1).GetFormattedString(), out saleId))
            {
                Console.WriteLine(1);
                continue;
            }

            if (!int.TryParse(sheet.Cell(row, 2).GetFormattedString(), out animalId))
            {
                Console.WriteLine(2);
                continue;
            }

            if (!int.TryParse(sheet.Cell(row, 3).GetFormattedString(), out buyerId))
            {
                Console.WriteLine(3);
                continue;
            }

            date = sheet.Cell(row, 4).GetDateTime();
            
            string rawPrice = sheet.Cell(row, 5).GetFormattedString()
                .Replace("р.", "")
                .Replace(" ", "")
                .Replace(" ", "")
                .Trim();

            if (!int.TryParse(rawPrice, out price))
            {
                Console.WriteLine(4);
                continue;
            }

            salesList.Add(new Sale(saleId, animalId, buyerId, date, price));
        }

        Sales.Load(salesList);
    }
}