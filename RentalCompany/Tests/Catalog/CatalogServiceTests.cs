using Core;
using Core.Catalog;
using Tests.Fakes;
using Xunit;

namespace Tests.Catalog;

public sealed class CatalogServiceTests
{
    private readonly FakeCatalogRepository repository = new();

    private CatalogService CreateService(bool isAdmin = true) => new(repository, new FakeUserAccess(isAdmin));

    [Fact]
    public async Task AddCategory_TrimsNameAndSavesIt()
    {
        await CreateService().AddCategoryAsync("  Kosiarki  ");

        Assert.Equal("Kosiarki", repository.AddedCategoryName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddCategory_WithEmptyName_Throws(string name)
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().AddCategoryAsync(name));
        Assert.Null(repository.AddedCategoryName);
    }

    [Fact]
    public async Task AddCategory_WhenCategoryExists_Throws()
    {
        repository.Result = false;

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().AddCategoryAsync("Kosiarki"));

        Assert.Equal("Kategoria o tej nazwie już istnieje.", error.Message);
    }

    [Fact]
    public async Task AddCategory_WhenUserIsNotAdmin_Throws()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => CreateService(isAdmin: false).AddCategoryAsync("Kosiarki"));
        Assert.Null(repository.AddedCategoryName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(10.555)]
    [InlineData(100_000.01)]
    public async Task AddModel_WithInvalidPrice_Throws(decimal dailyRate)
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().AddModelAsync("HRX 476", "Honda", dailyRate, null, 1));
        Assert.False(repository.ModelAdded);
    }

    [Fact]
    public async Task AddModel_WithBlankDescription_SavesNull()
    {
        await CreateService().AddModelAsync("HRX 476", "Honda", 80.50m, "   ", 1);

        Assert.True(repository.ModelAdded);
        Assert.Null(repository.AddedModelDescription);
        Assert.Equal(80.50m, repository.AddedModelDailyRate);
    }

    [Fact]
    public async Task AddModel_WhenCategoryDoesNotExist_Throws()
    {
        repository.Result = false;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().AddModelAsync("HRX 476", "Honda", 80m, null, 99));
    }

    [Fact]
    public async Task AddUnit_WithFuturePurchaseDate_Throws()
    {
        var tomorrow = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().AddUnitAsync(1, tomorrow));
    }

    [Fact]
    public async Task ArchiveUnit_WhenUnitDoesNotExist_Throws()
    {
        repository.Result = false;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().ArchiveUnitAsync(99));
    }

    [Fact]
    public async Task GetModels_WithArchived_RequiresAdmin()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => CreateService(isAdmin: false).GetModelsAsync(includeArchived: true));
    }

    [Fact]
    public async Task GetModels_WithoutArchived_WorksForUser()
    {
        await CreateService(isAdmin: false).GetModelsAsync(includeArchived: false);

        Assert.False(repository.IncludeArchivedRequested);
    }

    [Fact]
    public async Task GetModels_PassesTrimmedSearchAndCategory()
    {
        await CreateService(isAdmin: false).GetModelsAsync("  honda ", 3);

        Assert.Equal("honda", repository.RequestedSearch);
        Assert.Equal(3, repository.RequestedCategoryId);
    }

    [Fact]
    public async Task GetModels_WithBlankSearch_SearchesEverything()
    {
        await CreateService(isAdmin: false).GetModelsAsync("   ");

        Assert.Null(repository.RequestedSearch);
    }

    [Fact]
    public async Task UpdateModel_ValidatesLikeAdd()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().UpdateModelAsync(1, "", "Honda", 80m, null, 1));
        Assert.False(repository.ModelUpdated);
    }

    [Fact]
    public async Task UpdateModel_WithValidData_Updates()
    {
        await CreateService().UpdateModelAsync(1, "HRX 476", "Honda", 85m, null, 1);

        Assert.True(repository.ModelUpdated);
    }

    [Fact]
    public async Task DeleteModel_WhenModelHasUnits_Throws()
    {
        repository.Result = false;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().DeleteModelAsync(1));
    }

    [Fact]
    public async Task DeleteUnit_WhenUnitHasHistory_Throws()
    {
        repository.Result = false;

        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().DeleteUnitAsync(1));
    }

    [Fact]
    public async Task UpdateUnit_WithFuturePurchaseDate_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().UpdateUnitAsync(1, DateOnly.FromDateTime(DateTime.Today.AddDays(1))));
    }

    [Fact]
    public async Task DeleteModel_AsCustomer_Throws()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => CreateService(isAdmin: false).DeleteModelAsync(1));
    }
}
