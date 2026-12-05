using System.Diagnostics;
using CombSort.Core;

var sizes = args.Length == 0
    ? new[] { 100, 1_000, 10_000, 50_000 }
    : args.Select(x => int.TryParse(x, out var n) && n > 0 ? n : throw new ArgumentException($"Tamaño inválido: {x}"))
        .Distinct().Order().ToArray();
var random = new Random(20261203);

Console.WriteLine("COMB SORT — BENCHMARK .NET 10");
Console.WriteLine("Datos enteros; el tiempo mide únicamente Comb Sort; Array.Sort valida el resultado fuera del cronómetro.");
Console.WriteLine($"{"Tamaño",9} | {"Escenario",-12} | {"ms",10} | {"ticks",12} | {"Comparaciones",15} | {"Intercambios",13} | {"Movimientos",12} | OK");
Console.WriteLine(new string('-', 112));

foreach (var size in sizes)
{
    var baseData = Enumerable.Range(0, size).Select(_ => random.Next(-1_000_000, 1_000_001)).ToArray();
    foreach (var scenario in new[] { "Aleatorio", "Ordenado", "Invertido" })
    {
        var data = scenario switch
        {
            "Aleatorio" => (int[])baseData.Clone(),
            "Ordenado" => baseData.Order().ToArray(),
            _ => baseData.OrderDescending().ToArray()
        };

        var timer = Stopwatch.StartNew();
        var metrics = CombSorter.Sort(data);
        timer.Stop();

        var expected = (int[])baseData.Clone();
        Array.Sort(expected); // Referencia de validación; no realiza el ordenamiento principal.
        var valid = data.AsSpan().SequenceEqual(expected);
        Console.WriteLine($"{size,9:N0} | {scenario,-12} | {timer.Elapsed.TotalMilliseconds,10:F3} | {timer.ElapsedTicks,12:N0} | {metrics.Comparisons,15:N0} | {metrics.Swaps,13:N0} | {metrics.Movements,12:N0} | {(valid ? "Sí" : "NO")}");
        if (!valid)
            throw new InvalidOperationException("La salida de Comb Sort no coincide con el resultado de referencia.");
    }
}

Console.WriteLine("\nMovimientos = escrituras en posiciones del arreglo; cada intercambio cuenta dos.");
Console.WriteLine("Agrega tamaños como argumentos, por ejemplo: dotnet run --project src/CombSort.Console -- 100000");
