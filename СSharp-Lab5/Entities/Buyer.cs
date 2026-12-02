namespace СSharp_Lab5.Entities;

public class Buyer : Entity
{
    public Buyer(int id, string name, int age, string address)
    {
        Id = id;
        Name = name;
        Age = age;
        Address = address;
    }

    public int Id { get; init; }
    public string Name { get; init; }
    public int Age { get; init; }
    public string Address { get; init; }

    public override string ToString()
    {
        return $"Покупатель №{Id} {Name}, {Age}, {Address}";
    }
}