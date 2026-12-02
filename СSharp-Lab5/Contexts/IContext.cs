namespace СSharp_Lab5.Contexts;

public interface IContext
{
    void LoadDatabase();
    void SaveChanges();
}