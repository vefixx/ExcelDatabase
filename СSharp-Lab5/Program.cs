using СSharp_Lab5.Contexts;
using СSharp_Lab5.Entities;

namespace СSharp_Lab5;

class Program
{
    static void Main(string[] args)
    {
        var context = new ExcelWorkbookContext(@"C:\Users\verew\OneDrive\Рабочий стол\LR5-var2.xlsx");
        context.LoadDatabase();
        
        
        // // Найти все товары, цена продажи которых больше 1000
        // List<Product> query1 = context.Products
        //     .Where(p => p.SellingPrice > 1000)
        //     .ToList();
        //
        // foreach (Product product in query1)
        // {
        //     Console.WriteLine(product);
        // }
        //
        //
        // Найти количество товаров в категории "Куклы"
        // var query2 = context.Products
        //     .Join(context.Categories,
        //         p => p.CategoryId,
        //         c => c.Id,
        //         (p, c) => new { p, c })
        //     .Count(x => x.c.Name == "Куклы");
        
        // Console.WriteLine($"Количество товаров: {query2}");
        
        
        
        
    }
}