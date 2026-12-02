namespace СSharp_Lab5.Entities;

public class Animal : Entity
{
    public Animal(int id, string type, string breed)
    {
        Id = id;
        Type = type;
        Breed = breed;
    }

    public int Id { get; init; }
    public string Type { get; init; }
    public string Breed { get; init; }

    public override string ToString()
    {
        return $"Животное №{Id}, {Type}, {Breed}";
    }
}