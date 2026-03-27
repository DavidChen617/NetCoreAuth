namespace NetCoreAuth.Domain.Aggregates.Auth;

public class UserAuthProvider : BaseEntity
{
    public Guid UserId { get; private set; }
    public Provider Provider { get; private set; }
    public string? ProviderUserId { get; private set; }
    public string? PasswordHash { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private UserAuthProvider() { }

    public static UserAuthProvider Create(Guid userId, Provider provider, string? passwordHash = null, string? providerUserId =  null)
    {
        if(string.IsNullOrWhiteSpace(providerUserId)&& string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentNullException($"{nameof(passwordHash)} and {nameof(providerUserId)} cannot be empty at the same time!");
        
        return new() 
        {
            UserId = userId, Provider = provider, PasswordHash = passwordHash, ProviderUserId = providerUserId,
        };
    }

    public void Update(string passwordHash)
    {
        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }
}

public enum Provider
{
    Local,
    Google,
    Line
}
