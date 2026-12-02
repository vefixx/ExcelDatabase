namespace СSharp_Lab5.Entities;

public class Category : Entity
{
    public Category(int id, string name, string ageRestriction)
    {
        Id = id;
        Name = name;
        AgeRestriction = ageRestriction;
    }

    public int Id { get; init; }
    public string Name { get; init; }
    public string AgeRestriction { get; init; }

    public override string ToString()
    {
        return $"Категория №{Id} \"{Name}\", ограничение: {AgeRestriction}";
    }
}