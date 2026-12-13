using ShelfTrack.Application.Services;
using ShelfTrack.Tests.Fakes;

namespace ShelfTrack.Tests;

public class ShelfServiceTests
{
    [Fact]
    public async Task CreateShelfAsync_NewName_AddsShelf()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var shelfService = new ShelfService(fakeShelfRepository);
        int readerId = 1;
        string shelfName = "Favorieten";

        // Act
        bool result = await shelfService.CreateShelfAsync(readerId, shelfName);

        // Assert
        Assert.True(result);
        Assert.Single(fakeShelfRepository.Shelves);
        Assert.Equal(shelfName, fakeShelfRepository.Shelves[0].Name);
    }
    
    [Fact]
    public async Task CreateShelfAsync_EmptyName_ReturnsFalse()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var shelfService = new ShelfService(fakeShelfRepository);
        int readerId = 1;
        string shelfName = " ";

        // Act
        bool result = await shelfService.CreateShelfAsync(readerId, shelfName);

        // Assert
        Assert.False(result);
        Assert.Empty(fakeShelfRepository.Shelves);
    }
    
    [Fact]
    public async Task CreateShelfAsync_NameWithSpaces_SavesTrimmedName()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var shelfService = new ShelfService(fakeShelfRepository);
        int readerId = 1;
        string shelfName = "  Favorieten  ";

        // Act
        bool result = await shelfService.CreateShelfAsync(readerId, shelfName);

        // Assert
        Assert.True(result);
        Assert.Single(fakeShelfRepository.Shelves);
        Assert.Equal("Favorieten", fakeShelfRepository.Shelves[0].Name);
    }
    
    [Fact]
    public async Task CreateShelfAsync_DuplicateName_ReturnsFalse()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var shelfService = new ShelfService(fakeShelfRepository);
        int readerId = 1;
        string shelfName = "Favorieten";
        string secondShelfName = "favorieten";
        
        // Act
        await shelfService.CreateShelfAsync(readerId, shelfName);
        bool result = await shelfService.CreateShelfAsync(readerId, secondShelfName);
        
        // Assert
        Assert.False(result);
        Assert.Single(fakeShelfRepository.Shelves);
    }
    
    [Fact]
    public async Task CreateShelfAsync_SameNameOtherReader_ReturnsTrue()
    {
        // Arrange
        var fakeShelfRepository = new FakeShelfRepository();
        var shelfService = new ShelfService(fakeShelfRepository);
        int readerId1 = 1;
        int readerId2 = 2;
        string shelfName = "Favorieten";
        
        // Act
        bool result1 = await shelfService.CreateShelfAsync(readerId1, shelfName);
        bool result2 = await shelfService.CreateShelfAsync(readerId2, shelfName);
        
        // Assert
        Assert.True(result1);
        Assert.True(result2);
        Assert.Equal(2, fakeShelfRepository.Shelves.Count);
    }
}