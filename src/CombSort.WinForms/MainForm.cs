using System.Diagnostics;
using System.Globalization;
using CombSort.Core;

namespace CombSort.WinForms;

public sealed class MainForm : Form
{
    private readonly ComboBox _type = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
    private readonly ComboBox _direction = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
    private readonly TextBox _input = new() { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Font = new Font("Consolas", 11) };
    private readonly TextBox _original = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Font = new Font("Consolas", 10) };
    private readonly TextBox _sorted = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Font = new Font("Consolas", 10) };
    private readonly Label _metrics = new() { AutoSize = true, Padding = new Padding(6) };

    public MainForm()
    {
        Text = "Comb Sort — Laboratorio";
        MinimumSize = new Size(860, 620);
        Size = new Size(1050, 720);
        StartPosition = FormStartPosition.CenterScreen;

        _type.Items.AddRange(["Enteros (int)", "Decimales (double)", "Caracteres (char)", "Palabras (string)"]);
        _type.SelectedIndex = 0;
        _direction.Items.AddRange(["Ascendente", "Descendente"]);
        _direction.SelectedIndex = 0;

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(8) };
        toolbar.Controls.Add(new Label { Text = "Tipo:", AutoSize = true, Margin = new Padding(4, 9, 2, 0) });
        toolbar.Controls.Add(_type);
        toolbar.Controls.Add(new Label { Text = "Dirección:", AutoSize = true, Margin = new Padding(12, 9, 2, 0) });
        toolbar.Controls.Add(_direction);
        var run = new Button { Text = "Ordenar", AutoSize = true };
        run.Click += (_, _) => SortInput();
        toolbar.Controls.Add(run);
        var generate = new Button { Text = "Generar ejemplo", AutoSize = true };
        generate.Click += (_, _) => GenerateExample();
        toolbar.Controls.Add(generate);
        var load = new Button { Text = "Cargar archivo…", AutoSize = true };
        load.Click += (_, _) => LoadFile();
        toolbar.Controls.Add(load);

        var inputGroup = new GroupBox { Text = "Datos de entrada (separados por coma, espacio o salto de línea)", Dock = DockStyle.Fill, Padding = new Padding(8) };
        inputGroup.Controls.Add(_input);
        var results = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(4) };
        results.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        results.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        results.Controls.Add(Labeled("Original", _original), 0, 0);
        results.Controls.Add(Labeled("Ordenado", _sorted), 1, 0);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 1, Padding = new Padding(10) };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 65));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(inputGroup, 0, 1);
        layout.Controls.Add(results, 0, 2);
        layout.Controls.Add(_metrics, 0, 3);
        Controls.Add(layout);
        _input.Text = "8, 3, 7, 4, 9, 2, 6, 1";
    }

    private static Control Labeled(string title, Control control)
    {
        var group = new GroupBox { Text = title, Dock = DockStyle.Fill, Padding = new Padding(8) };
        group.Controls.Add(control);
        return group;
    }

    private void SortInput()
    {
        try
        {
            var tokens = _input.Text.Split([',', ';', ' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var direction = _direction.SelectedIndex == 0 ? SortDirection.Ascending : SortDirection.Descending;
            var timer = Stopwatch.StartNew();
            SortMetrics counts;
            string[] output;
            switch (_type.SelectedIndex)
            {
                case 0:
                    var ints = tokens.Select(x => int.Parse(x, CultureInfo.InvariantCulture)).ToArray();
                    _original.Text = string.Join(", ", ints);
                    counts = CombSorter.Sort(ints, direction);
                    output = ints.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToArray();
                    break;
                case 1:
                    var doubles = tokens.Select(x => double.Parse(x, CultureInfo.InvariantCulture)).ToArray();
                    _original.Text = string.Join(", ", doubles);
                    counts = CombSorter.Sort(doubles, direction);
                    output = doubles.Select(x => x.ToString("G", CultureInfo.InvariantCulture)).ToArray();
                    break;
                case 2:
                    var chars = tokens.Select(x => x.Length == 1 ? x[0] : throw new FormatException($"'{x}' debe ser un solo carácter.")).ToArray();
                    _original.Text = string.Join(", ", chars);
                    counts = CombSorter.Sort(chars, direction);
                    output = chars.Select(x => x.ToString()).ToArray();
                    break;
                default:
                    var words = tokens;
                    _original.Text = string.Join(", ", words);
                    counts = CombSorter.Sort(words, direction, (a, b) => StringComparer.OrdinalIgnoreCase.Compare(a, b));
                    output = words;
                    break;
            }
            timer.Stop();
            _sorted.Text = string.Join(", ", output);
            _metrics.Text = $"Elementos: {tokens.Length:N0}    Comparaciones: {counts.Comparisons:N0}    Intercambios: {counts.Swaps:N0}    Movimientos: {counts.Movements:N0}    Tiempo: {timer.Elapsed.TotalMilliseconds:F4} ms ({timer.ElapsedTicks:N0} ticks)";
        }
        catch (Exception ex) when (ex is FormatException or OverflowException or ArgumentException)
        {
            MessageBox.Show(this, ex.Message, "No se pudieron procesar los datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void GenerateExample()
    {
        var random = new Random();
        _input.Text = _type.SelectedIndex switch
        {
            0 => string.Join(", ", Enumerable.Range(0, 20).Select(_ => random.Next(-99, 100))),
            1 => string.Join(", ", Enumerable.Range(0, 20).Select(_ => (random.NextDouble() * 200 - 100).ToString("F2", CultureInfo.InvariantCulture))),
            2 => string.Join(", ", Enumerable.Range(0, 20).Select(_ => (char)('A' + random.Next(26)))),
            _ => "pera, manzana, kiwi, uva, naranja, ciruela, fresa, mango"
        };
    }

    private void LoadFile()
    {
        using var dialog = new OpenFileDialog { Filter = "Texto (*.txt;*.csv)|*.txt;*.csv|Todos los archivos (*.*)|*.*" };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            _input.Text = File.ReadAllText(dialog.FileName);
    }
}
