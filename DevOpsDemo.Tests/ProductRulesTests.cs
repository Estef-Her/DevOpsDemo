using DevOpsDemo.Api.Services;
using NUnit.Framework;

namespace DevOpsDemo.Tests;

[TestFixture]
public class ProductRulesTests
{
    [Test]
    public void ProductoValido_DebeRetornarTrue()
    {
        var result = ProductRules.IsValid(
            "Cafe", 2500);

        Assert.That(result, Is.True);
    }

    [Test]
    public void ProductoSinNombre_DebeRetornarFalse()
    {
        var result = ProductRules.IsValid(
            "", 2500);

        Assert.That(result, Is.False);
    }

    [Test]
    public void ProductoConPrecioCero_DebeRetornarFalse()
    {
        var result = ProductRules.IsValid(
            "Cafe", 0);

        Assert.That(result, Is.False);
    }

    [Test]
    public void ProductoConPrecioNegativo_DebeRetornarFalse()
    {
        var result = ProductRules.IsValid(
            "Cafe", -100);

        Assert.That(result, Is.False);
    }
}