using System;

namespace Domain.Entities;

public abstract class Entity
{
    public int Id { get; set; }
    public abstract string DisplayInfo();
}
