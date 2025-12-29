using CleanArch.Template.Domain.Todos;
using Xunit;

namespace CleanArch.Template.Domain.Tests;

public sealed class TodoItemTests
{
    [Fact]
    public void Create_WithEmptyTitle_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => new TodoItem(" ", Guid.NewGuid(), DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Create_WithShortTitle_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => new TodoItem("ab", Guid.NewGuid(), DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Create_WithLongTitle_ShouldThrow()
    {
        var longTitle = new string('a', 101);
        Assert.Throws<ArgumentException>(() => new TodoItem(longTitle, Guid.NewGuid(), DateTimeOffset.UtcNow));
    }

    [Fact]
    public void MarkDone_ShouldSetFlag()
    {
        var item = new TodoItem("test", Guid.NewGuid(), DateTimeOffset.UtcNow);
        item.MarkDone();
        Assert.True(item.IsDone);
    }
}
