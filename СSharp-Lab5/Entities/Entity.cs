using СSharp_Lab5.Enums;

namespace СSharp_Lab5.Entities;

public class Entity
{
    public EntityState State { get; set; }

    public Entity()
    {
        State = EntityState.Unchanged;
    }
}