using СSharp_Lab5.Contexts;
using СSharp_Lab5.Entities;

namespace СSharp_Lab5;

class Program
{
    static void Main(string[] args)
    {
        var context = new ExcelWorkbookContext(@"C:\Users\verew\OneDrive\Рабочий стол\LR5-var1.xlsx");
        context.LoadDatabase();
    }
}