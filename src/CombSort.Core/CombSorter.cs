namespace CombSort.Core;

public enum SortDirection
{
    Ascending,
    Descending
}

/// <summary>Counts work performed by Comb Sort. A swap writes two array positions.</summary>
public readonly record struct SortMetrics(long Comparisons, long Swaps, long Movements)
{
    public static SortMetrics Empty => new(0, 0, 0);
}

/// <summary>In-place Comb Sort with a shrink factor of 1.3.</summary>
public static class CombSorter
{
    private const double ShrinkFactor = 1.3;

    public static SortMetrics Sort<T>(
        T[] items,
        SortDirection direction = SortDirection.Ascending,
        Comparison<T>? comparison = null)
    {
        ArgumentNullException.ThrowIfNull(items);
        comparison ??= Comparer<T>.Default.Compare;

        long comparisons = 0;
        long swaps = 0;
        long movements = 0;
        var gap = items.Length;
        var swapped = true;

        while (gap > 1 || swapped)
        {
            gap = Math.Max(1, (int)(gap / ShrinkFactor));
            swapped = false;

            for (var left = 0; left + gap < items.Length; left++)
            {
                var right = left + gap;
                comparisons++;
                var order = comparison(items[left], items[right]);
                var outOfOrder = direction == SortDirection.Ascending ? order > 0 : order < 0;
                if (!outOfOrder)
                    continue;

                (items[left], items[right]) = (items[right], items[left]);
                swaps++;
                movements += 2;
                swapped = true;
            }
        }

        return new SortMetrics(comparisons, swaps, movements);
    }
}
