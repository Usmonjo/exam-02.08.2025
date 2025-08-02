using System;

namespace Domain.Entities;

public class Customer : Entity
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public override string DisplayInfo()
    {
        return $"Name : {Name} \n Email : {Email} \n Phone Nember : {Phone}";
    }
    
}
