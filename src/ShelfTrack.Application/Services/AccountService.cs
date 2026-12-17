using ShelfTrack.Application.Interfaces;
using ShelfTrack.Domain;

namespace ShelfTrack.Application.Services;

public class AccountService(IAccountRepository accountRepository, IPasswordHasher passwordHasher)
{
    public async Task<bool> RegisterAsync(string email, string password)
    {
        string normalizedEmail = email.Trim().ToLower();

        if (await accountRepository.AccountExistsAsync(normalizedEmail))
        {
            return false;
        }
        
        var account = new Account
        {
            Email = normalizedEmail,
            PasswordHash = passwordHasher.Hash(password)
        };
        await accountRepository.AddAsync(account);
        return true;
    }
    
    public async Task<Account?> LoginAsync(string email, string password)
    {
        string normalizedEmail = email.Trim().ToLower();
        var account = await accountRepository.GetByEmailAsync(normalizedEmail);
        
        if (account == null || !passwordHasher.Verify(password, account.PasswordHash))
        {
            return null;
        }
        
        return account;
    }
}