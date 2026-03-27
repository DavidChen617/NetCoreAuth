namespace NetCoreAuth.Domain.Aggregates.Auth;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Token { get; private set; } = string.Empty;
    public bool IsRevoked { get; private set; }
    public DateTime ExpiresAt { get; private set; }

    private RefreshToken() { }

    public static RefreshToken Create(Guid userId, string token, DateTime expiresAt)
    {
        return new () 
        {
            UserId = userId, Token = token, IsRevoked = false, ExpiresAt = expiresAt,
        };
    }

    public void RevokeToken()
    {
        IsRevoked = true;
    }
}
