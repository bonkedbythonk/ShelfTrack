using ShelfTrack.Domain;
using Xunit;

namespace ShelfTrack.Tests;

public class ReadingProgressTests
{
    [Fact]
    public void NewProgress_IsNotStarted()
    {
        var progress = new ReadingProgress();

        Assert.Equal(ReadingStatus.NotStarted, progress.Status);
        Assert.Equal(0, progress.CurrentPage);
        Assert.Null(progress.StartDate);
    }

    [Fact]
    public void UpdatePage_ValidPage_SetsPageAndInProgress()
    {
        var progress = new ReadingProgress();

        progress.UpdatePage(120, 300);

        Assert.Equal(120, progress.CurrentPage);
        Assert.Equal(ReadingStatus.InProgress, progress.Status);
        Assert.NotNull(progress.StartDate);
    }

    [Fact]
    public void UpdatePage_PageAbovePageCount_ThrowsAndKeepsOldPage()
    {
        var progress = new ReadingProgress();
        progress.UpdatePage(50, 300);

        Assert.Throws<ArgumentException>(() => progress.UpdatePage(301, 300));
        Assert.Equal(50, progress.CurrentPage);
    }
    
    [Fact]
    public void UpdatePage_LastPage_SetsCompleted()
    {
        var progress = new ReadingProgress();

        progress.UpdatePage(300, 300);

        Assert.Equal(300, progress.CurrentPage);
        Assert.Equal(ReadingStatus.Completed, progress.Status);
    }
    
    [Fact]
    public void MarkAsCompleted_SetsCompletedAndLastPage()
    {
        var progress = new ReadingProgress();

        progress.MarkAsCompleted(300);

        Assert.Equal(300, progress.CurrentPage);
        Assert.Equal(ReadingStatus.Completed, progress.Status);
        Assert.NotNull(progress.StartDate);
    }
}