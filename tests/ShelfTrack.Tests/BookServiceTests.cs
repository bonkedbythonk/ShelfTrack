using ShelfTrack.Application.Services;
using ShelfTrack.Domain;
using ShelfTrack.Tests.Fakes;
using Xunit;

namespace ShelfTrack.Tests;

public class BookServiceTests
{
    [Fact]
    public async Task AddAsync_TitleAndAuthor_SavesBookForAccount()
    {
        // Arrange
        var bookRepository = new FakeBookRepository();
        var bookService = new BookService(bookRepository);

        // Act
        bool result = await bookService.AddAsync(1, " Testboek ", "Test Auteur", 320, null, null);

        // Assert
        Assert.True(result);
        Assert.Single(bookRepository.Books);
        Assert.Equal("Testboek", bookRepository.Books[0].Title);
        Assert.Equal(1, bookRepository.Books[0].AccountId);
        Assert.Single(bookRepository.Books[0].ReadingProgress);
        Assert.Equal(ReadingStatus.NotStarted, bookRepository.Books[0].ReadingProgress.First().Status);
    }
    
    [Fact]
    public async Task AddAsync_EmptyTitle_ReturnsFalse()
    {
        // Arrange
        var bookRepository = new FakeBookRepository();
        var bookService = new BookService(bookRepository);

        // Act
        bool result = await bookService.AddAsync(1, " ", "Test Auteur", 320, null, null);

        // Assert
        Assert.False(result);
        Assert.Empty(bookRepository.Books);
    }

    [Fact]
    public async Task AddAsync_EmptyAuthor_ReturnsFalse()
    {
        // Arrange
        var bookRepository = new FakeBookRepository();
        var bookService = new BookService(bookRepository);
        
        // Act
        bool result = await bookService.AddAsync(1, "Testboek", " ", 320, null, null);
        
        // Assert
        Assert.False(result);
        Assert.Empty(bookRepository.Books);
    }
    
    [Fact]
    public async Task UpdatePageAsync_OwnBook_UpdatesPage()
    {
        var bookRepository = new FakeBookRepository();
        var bookService = new BookService(bookRepository);
        await bookService.AddAsync(1, "Testboek", "Test Auteur", 300, null, null);

        bool result = await bookService.UpdatePageAsync(1, 0, 120);

        Assert.True(result);
        Assert.Equal(120, bookRepository.Books[0].ReadingProgress.First().CurrentPage);
    }
    
    [Fact]
    public async Task UpdatePageAsync_OtherAccountsBook_ReturnsFalse()
    {
        var bookRepository = new FakeBookRepository();
        var bookService = new BookService(bookRepository);
        await bookService.AddAsync(1, "Testboek", "Test Auteur", 300, null, null);

        bool result = await bookService.UpdatePageAsync(2, 0, 120);

        Assert.False(result);
        Assert.Equal(0, bookRepository.Books[0].ReadingProgress.First().CurrentPage);
    }
    
    [Fact]
    public async Task DeleteAsync_OwnBook_RemovesBook()
    {
        var bookRepository = new FakeBookRepository();
        var bookService = new BookService(bookRepository);
        await bookService.AddAsync(1, "Testboek", "Test Auteur", 300, null, null);
        var bookId = bookRepository.Books[0].Id;

        var result = await bookService.DeleteAsync(1, bookId);

        Assert.True(result);
        Assert.Empty(bookRepository.Books);
    }

    [Fact]
    public async Task DeleteAsync_OtherAccountsBook_ReturnsFalse()
    {
        var bookRepository = new FakeBookRepository();
        var bookService = new BookService(bookRepository);
        await bookService.AddAsync(1, "Testboek", "Test Auteur", 300, null, null);
        var bookId = bookRepository.Books[0].Id;
        
        var result = await bookService.DeleteAsync(2, bookId);

        Assert.False(result);
        Assert.Single(bookRepository.Books);
    }
}