using NetCoreAuth.Domain.ValueObject;

namespace NetCoreAuth.Domain.Aggregates.User;

public class User: BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public Email Email { get; private set; }                                                                                  
    public DateTime? UpdatedAt { get; private set; }
    public Role Role { get; private set; }
    private User() { }

    public static User Create(string email, string name)                                                                                       
    {
        return new ()                                                                                                                        
        {   
            Email = Email.Create(email),
            Name = name,
            Role = Role.User
        };                                                                                                                                     
    } 
}

public enum Role                                                                                                                
{                                                                                                                               
    User,                                                                                                                       
    Admin                                                                                                                       
} 
