using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Legacy.Tests.Support;

namespace PharmacyManagementSystem.Legacy.Tests;

/// <summary>
/// The application is single-user today, but the stock invariant must hold even if two
/// sales race. The exact error the losing sale reports is deliberately NOT pinned.
/// </summary>
public sealed class ConcurrencyTests : IDisposable
{
    private readonly TempDatabase _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public void Two_simultaneous_sales_of_the_last_unit_never_oversell()
    {
        int id = Meds.Add(Meds.Make(barcode: "C-1", quantity: 1));
        var succeeded = new bool[2];

        using var barrier = new Barrier(2);
        Task[] tasks = Enumerable.Range(0, 2).Select(i => Task.Run(() =>
        {
            barrier.SignalAndWait(TimeSpan.FromSeconds(10));
            try
            {
                Database.CreateSale(id, 1);
                succeeded[i] = true;
            }
            catch (Exception)
            {
                succeeded[i] = false;
            }
        })).ToArray();

        Assert.True(Task.WaitAll(tasks, TimeSpan.FromSeconds(120)), "Sales did not finish in time.");

        int successes = succeeded.Count(s => s);
        Assert.True(successes <= 1, "More than one sale succeeded for a single unit of stock.");
        Assert.Equal(1 - successes, Meds.Get(id).Quantity);
        Assert.Equal((long)successes, RawDb.Count("Sales"));
        Assert.Equal((long)successes, RawDb.Count("SaleItems"));
    }
}
