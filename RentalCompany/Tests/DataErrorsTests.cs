using Core;
using Data.Persistence;
using Xunit;

namespace Tests;

public sealed class DataErrorsTests
{
    [Fact]
    public async Task Translate_KnownConstraint_UsesSpecificMessage()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => DataErrors.TranslateAsync<bool>(
            () => throw new DataConstraintException(ConstraintKind.Unique, "IX_EquipmentCategories_Name", new Exception())));

        Assert.Equal("Kategoria o tej nazwie już istnieje.", error.Message);
    }

    [Theory]
    [InlineData(ConstraintKind.Unique, "Taki wpis już istnieje.")]
    [InlineData(ConstraintKind.Check, "Dane nie spełniają reguł bazy danych.")]
    [InlineData(ConstraintKind.ForeignKey, "Rekord jest powiązany z innymi danymi albo wskazany rekord nie istnieje.")]
    public async Task Translate_UnknownConstraint_UsesMessageForKind(ConstraintKind kind, string expected)
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => DataErrors.TranslateAsync<bool>(
            () => throw new DataConstraintException(kind, "nowe_ograniczenie", new Exception())));

        Assert.Equal(expected, error.Message);
    }

    [Fact]
    public async Task Translate_WithoutError_ReturnsResult()
    {
        Assert.True(await DataErrors.TranslateAsync(() => Task.FromResult(true)));
    }
}
