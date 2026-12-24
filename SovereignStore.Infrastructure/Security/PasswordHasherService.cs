
using Microsoft.AspNetCore.Identity;
using SovereignStore.Application.Common.Interfaces;
using SovereignStore.Domain.Entities;

namespace SovereignStore.Infrastructure.Security;


public class PasswordHasherService : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Password is required.", nameof(password));
        }

        // Dummy instance is fine because PasswordHasher<User> only uses it as a generic salt/version tag.
        var dummyUser = CreatePlaceholderUser("temp-hash");
        return _hasher.HashPassword(dummyUser, password);
    }

    public bool Verify(string password, string hash)
    { 
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
        {
            return false;
        }

        var dummyUser = CreatePlaceholderUser(hash);
        var result = _hasher.VerifyHashedPassword(dummyUser, hash, password);

        return result is PasswordVerificationResult.Success
            or PasswordVerificationResult.SuccessRehashNeeded;

    }

    private static User CreatePlaceholderUser(string hash)
    {
        return new User("placeholder@local.invalid", hash, "Customer", DateTime.UtcNow);
    }

}
