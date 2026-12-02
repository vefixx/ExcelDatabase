using СSharp_Lab5.Contexts;
using СSharp_Lab5.Entities;

namespace СSharp_Lab5;

class Program
{
    static void Main(string[] args)
    {
        var context = new ExcelWorkbookContext(@"C:\Users\verew\OneDrive\Рабочий стол\LR5-var2.xlsx");
        context.LoadDatabase();
        
        var query1 = context.Animals
            .Where(a => a.Breed == "Овчарка")
            .ToList();

        foreach (var animal in query1)
        {
            Console.WriteLine(animal);
        }
    }
}