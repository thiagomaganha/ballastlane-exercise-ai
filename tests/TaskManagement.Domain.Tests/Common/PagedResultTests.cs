using FluentAssertions;
using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Tests.Common;

public sealed class PagedResultTests
{
    [Theory]
    [InlineData(10, 3, 4)]
    [InlineData(20, 20, 1)]
    [InlineData(21, 20, 2)]
    [InlineData(0, 10, 0)]
    public void TotalPages_CalculatesCorrectly(int totalCount, int pageSize, int expectedPages)
    {
        var result = new PagedResult<int>([], totalCount, 1, pageSize);
        result.TotalPages.Should().Be(expectedPages);
    }

    [Theory]
    [InlineData(1, 3, true)]
    [InlineData(3, 3, false)]
    [InlineData(2, 3, true)]
    public void HasNextPage_ReflectsWhetherMorePagesExist(int page, int totalPages, bool expected)
    {
        var totalCount = totalPages * 10;
        var result = new PagedResult<int>([], totalCount, page, 10);
        result.HasNextPage.Should().Be(expected);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(3, true)]
    public void HasPreviousPage_ReflectsWhetherPreviousPagesExist(int page, bool expected)
    {
        var result = new PagedResult<int>([], 100, page, 10);
        result.HasPreviousPage.Should().Be(expected);
    }

    [Fact]
    public void Items_ArePreservedAsProvided()
    {
        var items = new List<int> { 1, 2, 3 };
        var result = new PagedResult<int>(items, 3, 1, 10);
        result.Items.Should().BeEquivalentTo(items);
    }
}
