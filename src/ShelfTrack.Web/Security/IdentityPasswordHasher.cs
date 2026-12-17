using Microsoft.AspNetCore.Identity;
using ShelfTrack.Application.Interfaces;
using ShelfTrack.Domain;

namespace ShelfTrack.Web.Security;

public class IdentityPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<Account> _hasher = new();

    public string Hash(string password)
    {
        return _hasher.HashPassword(new Account(), password);
    }
    
    public bool Verify(string password, string hash)
    {
        var result = _hasher.VerifyHashedPassword(new Account(), hash, password);
        return result != PasswordVerificationResult.Failed;    }
}