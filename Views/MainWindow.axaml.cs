using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Globalization;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Layout;
using Avalonia.Platform.Storage;

namespace TSP_APP.Views;

public partial class MainWindow : Window
{
    private readonly GraphValidator _validator;
    private readonly GraphIo _ioService;
    private readonly MatrixUiManager _matrixManager;
    private readonly GraphVisualizer _visualizer;

    public MainWindow()
    {
        try
        {
            InitializeComponent();
            _validator = new GraphValidator();
            _ioService = new GraphIo();
            _matrixManager = new MatrixUiManager(MatrixGrid);
            _visualizer = new GraphVisualizer(Canva);
            
            _matrixManager.UpdateSize(3);
        }
        catch (Exception ex)
        {
            _ = ShowError($"FATAL ERROR! {ex.Message}");
        }
    }

    private async void SizeSliderOnValueChangedChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        try
        {
            if (sender is Slider slider && MatrixGrid != null)
            {
                int newSize = (int)slider.Value;

                if (StartNodeNumeric != null && StartNodeNumeric.Value > newSize)
                {
                    StartNodeNumeric.Value = newSize;
                }

                _matrixManager.UpdateSize(newSize);
            }
        }
        catch (Exception ex)
        {
            await ShowError($"FATAL ERROR! {ex.Message}");
        }
    }

    private async void GenerateRandomMatrixOnClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (sender is Button)
            {
                _matrixManager.GenerateRandom();
            }
        }
        catch (Exception ex)
        {
            await ShowError($"FATAL ERROR! {ex.Message}");
        }
    }

    private async void ClearButtonOnClick(object? sender, TappedEventArgs e)
    {
        try
        {
            _matrixManager.Clear();
            _visualizer.Clear();
            CostBlock.Text = "0";
            RouteTextBlock.Text = "ROUTE:";
            CompBlock.Text = "NONE";
        }
        catch (Exception ex)
        {
            await ShowError($"FATAL ERROR! {ex.Message}");
        }
    }

    private async void ImportFileOnClick(object? sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        try
        {
            await Task.Delay(400);
            Focus();

            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            if (button != null) button.IsEnabled = false;

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Choose file to IMPORT",
                AllowMultiple = false,
                FileTypeFilter = new[] { new FilePickerFileType("Text files") { Patterns = new[] { "*.txt" } } }
            });

            if (files.Count > 0)
            {
                var filePath = files[0].Path.LocalPath;
                string allContent = await File.ReadAllTextAsync(filePath);
                
                double[,] graphMatrix = _ioService.ParseGraphData(allContent);
                
                if (_validator.IsValidGraph(graphMatrix))
                {
                    int matrixSize = graphMatrix.GetLength(0);
                    SizeSlider.Value = matrixSize;
                    _matrixManager.SetMatrix(graphMatrix);
                }
                else
                {
                    await ShowError("МATRIX IS NOT VALID (e.g: check diagonal)!");
                }
            }
        }
        catch (Exception ex)
        {
            await ShowError($"FATAL ERROR! {ex.Message}");
        }
        finally
        {
            if (button != null) button.IsEnabled = true;
            Focus();
        }
    }

    private async Task ShowError(string message)
    {
        try
        {
            var errorWin = new ErrorWindow(message);
            await errorWin.ShowDialog(this);
        }
        catch
        {
        }
    }

    private async void SaveToFileOnClick(object? sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        try
        {
            await Task.Delay(400);
            Focus();

            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            if (button != null) button.IsEnabled = false;

            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save Matrix To File",
                SuggestedFileName = "HamiltoniaGraph.txt",
                DefaultExtension = "txt",
            });

            if (file != null)
            {
                double[,] currentMatrix = _matrixManager.GetMatrix();
                string outputText = _ioService.BuildMatrixText(currentMatrix);

                await using var stream = await file.OpenWriteAsync();
                await using var writer = new StreamWriter(stream);
                await writer.WriteAsync(outputText);
                await writer.FlushAsync();
            }
        }
        catch (Exception ex)
        {
            await ShowError($"FATAL ERROR! {ex.Message}");
        }
        finally
        {
            if (button != null)
            {
                button.IsEnabled = true;
                Focus();
            }
        }
    }

    private async void DrawButtonOnClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            double[,] graphMatrix = _matrixManager.GetMatrix();

            if (!_validator.IsValidGraph(graphMatrix))
            {
                await ShowError("MATRIX FORMAT IS NOT VALID");
                return;
            }

            _visualizer.DrawGraph(graphMatrix);
        }
        catch (Exception ex)
        {
            await ShowError($"FATAL ERROR! {ex.Message}");
        }
    }

    private async void SolveButtonOnClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            DrawButtonOnClick(sender, e);
            if (Canva.Children.Count == 0) return;

            double[,] graphMatrix = _matrixManager.GetMatrix();
            int size = graphMatrix.GetLength(0);
            int startNode = StartNodeNumeric != null ? (int)(StartNodeNumeric.Value ?? 1) : 1;

            ITspSolver solver = TspSolverFactory.CreateSolver(GMethod.IsChecked, NnaMethod.IsChecked);
            int[] resultPath = solver.Solve(graphMatrix, startNode);

            if (resultPath.Length == 0)
            {
                await ShowError("INPUT VALUE ERROR!");
                return;
            }
            if (resultPath[0] == -1)
            {
                await ShowError("NO SOLUTION FOR THIS METHOD!");
                return;
            }

            double cost = CalculateRouteCost(graphMatrix, resultPath);
            
            CostBlock.Text = cost.ToString(CultureInfo.InvariantCulture);
            if (RouteTextBlock != null)
            {
                string routeString = string.Join(", ", resultPath);
                RouteTextBlock.Text = $"ROUTE: {routeString}, {resultPath[0]}\nCOST: {cost}";
            }

            _visualizer.DrawRoute(resultPath, size);
            CompBlock.Text = TspSolverFactory.GetComplexity(solver);
        }
        catch (Exception ex)
        {
            await ShowError($"FATAL ERROR! {ex.Message}");
        }
    }

    private double CalculateRouteCost(double[,] graphMatrix, int[] resultPath)
    {
        double cost = 0;
        for (int i = 0; i < resultPath.Length; i++)
        {
            int fromIdx = resultPath[i] - 1;
            int toIdx = resultPath[(i + 1) % resultPath.Length] - 1;
            cost += graphMatrix[fromIdx, toIdx];
        }
        return cost;
    }

    private async void SaveSolutionButtonOnClick(object? sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        try
        {
            if (CostBlock.Text == "0") return;
            await Task.Delay(400);
            Focus();

            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            if (button != null) button.IsEnabled = false;

            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save Solution To File",
                SuggestedFileName = "solution.txt", 
                DefaultExtension = "txt",
            });

            if (file != null)
            {
                double[,] currentMatrix = _matrixManager.GetMatrix();
                string outputText = _ioService.BuildSolutionText(currentMatrix, RouteTextBlock.Text ?? "");

                await using var stream = await file.OpenWriteAsync();
                await using var writer = new StreamWriter(stream);
                await writer.WriteAsync(outputText);
                await writer.FlushAsync();
            }
        }
        catch (Exception ex)
        {
            await ShowError($"FATAL ERROR! {ex.Message}");
        }
        finally
        {
            if (button != null)
            {
                button.IsEnabled = true;
                Focus();
            }
        }
    }
}

public class MatrixUiManager
{
    private readonly UniformGrid _grid;

    public MatrixUiManager(UniformGrid grid)
    {
        _grid = grid;
    }

    public double[,] GetMatrix()
    {
        int size = _grid.Rows;
        double[,] graphMatrix = new double[size, size];
        
        for (int pos = 0; pos < size * size; pos++)
        {
            int i = pos / size;
            int j = pos % size;
            if (_grid.Children[pos] is TextBox tb)
            {
                string textValue = string.IsNullOrWhiteSpace(tb.Text) ? "0" : tb.Text;
                if (!double.TryParse(textValue, NumberStyles.Any, CultureInfo.InvariantCulture, out graphMatrix[i, j]))
                {
                    throw new Exception($"INVALID DATA AT POSITION {i + 1}, {j + 1}: MUST BE A NUMBER!");
                }
            }
        }
        return graphMatrix;
    }

    public void UpdateSize(int size)
    {
        var oldValues = new Dictionary<(int, int), string>();
        int oldSize = _grid.Columns;
        for (int i = 0; i < oldSize; i++)
        {
            for (int j = 0; j < oldSize; j++)
            {
                int index = i * oldSize + j;
                if (index < _grid.Children.Count && _grid.Children[index] is TextBox tb)
                {
                    oldValues[(i, j)] = tb.Text!;
                }
            }
        }

        _grid.Children.Clear();
        _grid.Rows = size;
        _grid.Columns = size;

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                string cellText = "0";

                if (oldValues.TryGetValue((i, j), out var oldText))
                {
                    cellText = oldText;
                }
                else if (i == j)
                {
                    cellText = $"-{i + 1}";
                }

                var textBox = new TextBox
                {
                    Text = cellText,
                    Width = 30,
                    Height = 60,
                    FontSize = 25,
                    Margin = new Thickness(1),
                    Padding = new Thickness(0),
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    IsEnabled = (i != j),
                    Background = (i == j) ? Brush.Parse("#00000000") : Brush.Parse("#11FFFFFF"),
                    Foreground = Brushes.White
                };

                _grid.Children.Add(textBox);
            }
        }
    }

    public void GenerateRandom()
    {
        int size = _grid.Rows;
        Random random = new Random();
        for (int pos = 0; pos < size * size; pos++)
        {
            if (_grid.Children[pos] is TextBox tb)
            {
                if (pos == 0 || pos % (size + 1) == 0)
                    continue;
                tb.Text = random.Next(1, 101).ToString();
            }
        }
    }

    public void Clear()
    {
        int size = _grid.Rows;
        for (int pos = 0; pos < size * size; pos++)
        {
            if (_grid.Children[pos] is TextBox tb)
            {
                if (pos == 0 || pos % (size + 1) == 0)
                    continue;
                tb.Text = "0";
            }
        }
    }

    public void SetMatrix(double[,] graphMatrix)
    {
        int matrixSize = graphMatrix.GetLength(0);
        UpdateSize(matrixSize);

        for (int i = 0; i < matrixSize; i++)
        {
            for (int j = 0; j < matrixSize; j++)
            {
                int index = i * matrixSize + j;
                if (_grid.Children[index] is TextBox tb)
                {
                    tb.Text = (i == j)
                        ? $"-{i + 1}"
                        : graphMatrix[i, j].ToString(CultureInfo.InvariantCulture);
                }
            }
        }
    }
}
