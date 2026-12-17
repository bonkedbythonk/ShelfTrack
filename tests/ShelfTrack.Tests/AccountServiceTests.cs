using ShelfTrack.Application.Services;
using ShelfTrack.Tests.Fakes;
using ShelfTrack.Domain;
using Xunit;

namespace ShelfTrack.Tests;

public class AccountServiceTests
{
    [Fact]
    public async Task RegisterAsync_NewEmail_SavesAccountWithHashedPassword()
    {
        // Arrange
        var accountRepository = new FakeAccountRepository();
        var passwordHasher = new FakePasswordHasher();
        var accountService = new AccountService(accountRepository, passwordHasher);
        
        // Act
        bool result = await accountService.RegisterAsync("Test@Example.com ", "password123");
        
        // Assert
        Assert.True(result);
        Assert.Single(accountRepository.Accounts);
        Assert.Equal("test@example.com", accountRepository.Accounts[0].Email);
        Assert.Equal("hash-from-password123", accountRepository.Accounts[0].PasswordHash);
    }

    [Fact]
    public async Task RegisterAsync_ExistingEmail_ReturnsFalse()
    {
        //Arrange
        var passwordHasher = new FakePasswordHasher();
        var accountRepository = new FakeAccountRepository();
        var accountService = new AccountService(accountRepository, passwordHasher);
        
        accountRepository.Accounts.Add(new Account
        {
            Email = "test@example.com",
            PasswordHash = "hash-from-password123"
        });

        //Act
        bool result = await accountService.RegisterAsync("test@example.com", "password123");

        //Assert
        Assert.False(result);
        Assert.Single(accountRepository.Accounts);    
    }
    
    [Fact]
    public async Task LoginAsync_CorrectCredentials_ReturnsAccount()
    {
        // Arrange
        var passwordHasher = new FakePasswordHasher();
        var accountRepository = new FakeAccountRepository();
        var accountService = new AccountService(accountRepository, passwordHasher);

        var account = new Account
        {
            Email = "test@example.com",
            PasswordHash = "hash-from-password123"
        };
        accountRepository.Accounts.Add(account);

        // Act
        var result = await accountService.LoginAsync("test@example.com", "password123");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("test@example.com", result.Email);
    }
    
    [Fact]
    public async Task LoginAsync_IncorrectPassword_ReturnsNull()
    {
        // Arrange
        var passwordHasher = new FakePasswordHasher();
        var accountRepository = new FakeAccountRepository();
        var accountService = new AccountService(accountRepository, passwordHasher);
        
        var account = new Account
        {
            Email = "test@example.com",
            PasswordHash = "hash-from-password123"
        };
        accountRepository.Accounts.Add(account);
        
        // Act
        var result = await accountService.LoginAsync("test@example.com", "wrongpassword");
        
        // Assert
        Assert.Null(result);
    }
    
    [Fact]
    public async Task LoginAsync_NonExistentEmail_ReturnsNull()
    {
        // Arrange
        var passwordHasher = new FakePasswordHasher();
        var accountRepository = new FakeAccountRepository();
        var accountService = new AccountService(accountRepository, passwordHasher);
        
        // Act
        var result = await accountService.LoginAsync("nonexistent@example.com", "password123");
        
        // Assert
        Assert.Null(result);
    }
}