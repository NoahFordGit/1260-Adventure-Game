using _1260_Adventure_Game;
using Xunit;

namespace _1260_Adventure_Game.Tests;

internal class FakeItemDisplay : IItemDisplay
{
    public void DisplayAddInventoryText(string inventoryText) { }

    public void DisplayItemText(string itemText) { }
}

public class ItemTests
{
    private readonly FakeItemDisplay display = new();

    [Fact]
    public void Sorcerer_StartsWithCorrectStats()
    {
        var p = new Sorcerer();
        Assert.Equal(150, p.MaxHealth);
        Assert.Equal(100, p.CurrentHealth);
        Assert.Equal(20, p.Damage);
    }

    [Fact]
    public void HealthPotion_Heals60PercentOfMax()
    {
        var p = new Sorcerer { CurrentHealth = 10 };
        new HealthPotion().Effect(p, display);
        Assert.Equal(100, p.CurrentHealth); // 10 + 0.6 * 150
    }

    [Fact]
    public void HealthPotion_DoesNotHealPastMax()
    {
        var p = new Sorcerer { CurrentHealth = 140 };
        new HealthPotion().Effect(p, display);
        Assert.Equal(150, p.CurrentHealth);
    }

    [Fact]
    public void WeaponUpgrade_Adds5Damage()
    {
        var p = new Sorcerer();
        new WeaponUpgrade().Effect(p, display);
        Assert.Equal(25, p.Damage);
    }

    [Fact]
    public void HealthUpgrade_Adds20MaxHealth()
    {
        var p = new Sorcerer();
        new HealthUpgrade().Effect(p, display);
        Assert.Equal(170, p.MaxHealth);
    }
}