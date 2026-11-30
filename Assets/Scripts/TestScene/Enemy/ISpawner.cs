using System.Collections.Generic;

public interface ISpawner 
{
    IReadOnlyList<EntityBase> Enemies { get; }
}
