using ShelfTrack.Application.Services;
using ShelfTrack.Domain;
using ShelfTrack.Tests.Fakes;

namespace ShelfTrack.Tests;

public class ShelfServiceTests
{
    [Fact]
    public async Task CreateShelfAsync_NewName_AddsShelf()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var fakeBookRepository = new FakeBookRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId = 1;
        string shelfName = "Favorieten";

        // Act
        bool result = await shelfService.CreateShelfAsync(accountId, shelfName);

        // Assert
        Assert.True(result);
        Assert.Single(fakeShelfRepository.Shelves);
        Assert.Equal(shelfName, fakeShelfRepository.Shelves[0].Name);
    }

    [Fact]
    public async Task CreateShelfAsync_EmptyName_ReturnsFalse()
    {
        // Arrange
        var fakeBookRepository = new FakeBookRepository();
        var fakeShelfRepository = new FakeShelfRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId = 1;
        string shelfName = " ";

        // Act
        bool result = await shelfService.CreateShelfAsync(accountId, shelfName);

        // Assert
        Assert.False(result);
        Assert.Empty(fakeShelfRepository.Shelves);
    }

    [Fact]
    public async Task CreateShelfAsync_NameWithSpaces_SavesTrimmedName()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var fakeBookRepository = new FakeBookRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId = 1;
        string shelfName = "  Favorieten  ";

        // Act
        bool result = await shelfService.CreateShelfAsync(accountId, shelfName);

        // Assert
        Assert.True(result);
        Assert.Single(fakeShelfRepository.Shelves);
        Assert.Equal("Favorieten", fakeShelfRepository.Shelves[0].Name);
    }

    [Fact]
    public async Task CreateShelfAsync_DuplicateName_ReturnsFalse()
    {
        // Arrange
        var fakeBookRepository = new FakeBookRepository();
        var fakeShelfRepository = new FakeShelfRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId = 1;
        string shelfName = "Favorieten";
        string secondShelfName = "favorieten";

        // Act
        await shelfService.CreateShelfAsync(accountId, shelfName);
        bool result = await shelfService.CreateShelfAsync(accountId, secondShelfName);

        // Assert
        Assert.False(result);
        Assert.Single(fakeShelfRepository.Shelves);
    }

    [Fact]
    public async Task CreateShelfAsync_SameNameOtherAccount_ReturnsTrue()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var fakeBookRepository = new FakeBookRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId1 = 1;
        int accountId2 = 2;
        string shelfName = "Favorieten";

        // Act
        bool result1 = await shelfService.CreateShelfAsync(accountId1, shelfName);
        bool result2 = await shelfService.CreateShelfAsync(accountId2, shelfName);

        // Assert
        Assert.True(result1);
        Assert.True(result2);
        Assert.Equal(2, fakeShelfRepository.Shelves.Count);
    }

    [Fact]
    public async Task AddBookToShelfAsync_ExistingBookAndShelf_AddsBookToShelf()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var fakeBookRepository = new FakeBookRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId = 1;
        fakeShelfRepository.Shelves.Add(new Shelf { Id = 1, AccountId = accountId, Name = "Favorieten" });
        await fakeBookRepository.AddAsync(new Book
            { Id = 1, AccountId = accountId, Title = "Testboek", Author = "Test Auteur" });

        // Act
        bool result = await shelfService.AddBookToShelfAsync(accountId, 1, 1);

        // Assert
        Assert.True(result);
        Assert.Single(fakeShelfRepository.Shelves[0].Books);
        Assert.Equal("Testboek", fakeShelfRepository.Shelves[0].Books.First().Title);
        Assert.Equal("Test Auteur", fakeShelfRepository.Shelves[0].Books.First().Author);
    }

    [Fact]
    public async Task AddBookToShelfAsync_BookAlreadyOnShelf_ReturnsFalse()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var fakeBookRepository = new FakeBookRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId = 1;
        fakeShelfRepository.Shelves.Add(new Shelf { Id = 1, AccountId = accountId, Name = "Favorieten" });
        await fakeBookRepository.AddAsync(new Book
            { Id = 1, AccountId = accountId, Title = "Testboek", Author = "Test Auteur" });
        await shelfService.AddBookToShelfAsync(accountId, 1, 1);

        // Act
        bool result = await shelfService.AddBookToShelfAsync(accountId, 1, 1);

        // Assert
        Assert.False(result);
        Assert.Single(fakeShelfRepository.Shelves[0].Books);
    }

    [Fact]
    public async Task AddBookToShelfAsync_BookDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var fakeBookRepository = new FakeBookRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId = 1;
        fakeShelfRepository.Shelves.Add(new Shelf { Id = 1, AccountId = accountId, Name = "Favorieten" });

        // Act
        bool result = await shelfService.AddBookToShelfAsync(accountId, 1, 1);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task AddBookToShelfAsync_BookOfOtherAccount_ReturnsFalse()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var fakeBookRepository = new FakeBookRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId1 = 1;
        int accountId2 = 2;
        fakeShelfRepository.Shelves.Add(new Shelf { Id = 1, AccountId = accountId1, Name = "Favorieten" });
        await fakeBookRepository.AddAsync(new Book
            { Id = 1, AccountId = accountId2, Title = "Testboek", Author = "Test Auteur" });

        // Act
        bool result = await shelfService.AddBookToShelfAsync(accountId1, 1, 1);

        // Assert
        Assert.False(result);
        Assert.Empty(fakeShelfRepository.Shelves[0].Books);
    }

    [Fact]
    public async Task RemoveBookFromShelfAsync_BookOnShelf_RemovesBookFromShelf()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var fakeBookRepository = new FakeBookRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId = 1;
        var shelf = new Shelf { Id = 1, AccountId = accountId, Name = "Favorieten" };
        var book = new Book { Id = 1, AccountId = accountId, Title = "Testboek", Author = "Test Auteur" };
        shelf.Books.Add(book);
        fakeShelfRepository.Shelves.Add(shelf);
        await fakeBookRepository.AddAsync(book);

        // Act
        bool result = await shelfService.RemoveBookFromShelfAsync(accountId, 1, 1);

        // Assert
        Assert.True(result);
        Assert.Empty(fakeShelfRepository.Shelves[0].Books);
        Assert.Single(fakeBookRepository.Books);
    }

    [Fact]
    public async Task RemoveBookFromShelfAsync_BookNotOnShelf_ReturnsFalse()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var fakeBookRepository = new FakeBookRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId = 1;
        var shelf = new Shelf { Id = 1, AccountId = accountId, Name = "Favorieten" };
        fakeShelfRepository.Shelves.Add(shelf);

        // Act
        bool result = await shelfService.RemoveBookFromShelfAsync(accountId, 1, 1);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task RemoveBookFromShelfAsync_ShelfDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var fakeBookRepository = new FakeBookRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId = 1;

        // Act
        bool result = await shelfService.RemoveBookFromShelfAsync(accountId, 1, 1);

        // Assert
        Assert.False(result);
    }
    
    [Fact]
    public async Task DeleteShelfAsync_ExistingShelf_RemovesShelf()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var fakeBookRepository = new FakeBookRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId = 1;
        var shelf = new Shelf { Id = 1, AccountId = accountId, Name = "Favorieten" };
        fakeShelfRepository.Shelves.Add(shelf);

        // Act
        bool result = await shelfService.DeleteShelfAsync(accountId, 1);

        // Assert
        Assert.True(result);
        Assert.Empty(fakeShelfRepository.Shelves);
    }
    
    [Fact]
    public async Task DeleteShelfAsync_ShelfOfOtherAccount_ReturnsFalse()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var fakeBookRepository = new FakeBookRepository();
        var shelfService = new ShelfService(fakeShelfRepository, fakeBookRepository);
        int accountId1 = 1;
        int accountId2 = 2;
        var shelf = new Shelf { Id = 1, AccountId = accountId2, Name = "Favorieten" };
        fakeShelfRepository.Shelves.Add(shelf);

        // Act
        bool result = await shelfService.DeleteShelfAsync(accountId1, 1);

        // Assert
        Assert.False(result);
        Assert.Single(fakeShelfRepository.Shelves);
    }
}
