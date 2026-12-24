namespace SovereignStore.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    private User() { }
    public User(string email, string passwordHash, string role, DateTime createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("User email is required", nameof(email));
        }

        if(string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password is required", nameof(passwordHash));
        }

        Id = Guid.NewGuid();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash.Trim();
        Role = string.IsNullOrWhiteSpace(role) ? "Customer" : role.Trim();
        CreatedAtUtc = createdAtUtc == default ? DateTime.UtcNow : createdAtUtc;
    }
}
