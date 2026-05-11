using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace TSP_APP;

public class GraphVisualizer
{
    private readonly Canvas _canvas;

    public GraphVisualizer(Canvas canvas)
    {
        _canvas = canvas;
    }

    public void Clear()
    {
        _canvas.Children.Clear();
    }

    public void DrawGraph(double[,] graphMatrix)
    {
        Clear();
        int size = graphMatrix.GetLength(0);
        Point[] nodePositions = CalculateNodePositions(size);

        for (int i = 0; i < size; i++)
        {
            for (int j = i + 1; j < size; j++)
            {
                if (graphMatrix[i, j] > 0 || graphMatrix[j, i] > 0)
                {
                    var edge = new Line
                    {
                        StartPoint = nodePositions[i],
                        EndPoint = nodePositions[j],
                        Stroke = Brushes.Black,
                        StrokeThickness = 2,
                        ZIndex = 1
                    };
                    _canvas.Children.Add(edge);
                }
            }
        }

        for (int i = 0; i < size; i++)
        {
            var p = nodePositions[i];
            bool hasConnect = false;
            for (int k = 0; k < size; k++)
            {
                if (graphMatrix[i, k] > 0 || graphMatrix[k, i] > 0)
                {
                    hasConnect = true;
                    break;
                }
            }

            DrawNode(p, i + 1, hasConnect);
        }
    }

    public void DrawRoute(int[] resultPath, int size)
    {
        Point[] nodePositions = CalculateNodePositions(size);

        for (int i = 0; i < resultPath.Length; i++)
        {
            int fromIdx = resultPath[i] - 1;
            int toIdx = resultPath[(i + 1) % resultPath.Length] - 1;

            var routeEdge = new Line
            {
                StartPoint = nodePositions[fromIdx],
                EndPoint = nodePositions[toIdx],
                Stroke = (i == 0) ? Brushes.Yellow : Brushes.Red,
                StrokeThickness = 6, 
                ZIndex = 1 
            };
            
            _canvas.Children.Add(routeEdge);
        }
    }

    private Point[] CalculateNodePositions(int size)
    {
        double centerX = _canvas.Bounds.Width / 2;
        double centerY = _canvas.Bounds.Height / 2;
        double radius = 300;
        Point[] positions = new Point[size];

        for (int i = 0; i < size; i++)
        {
            double angle = 2 * Math.PI * i / size;
            double x = centerX + radius * Math.Cos(angle);
            double y = centerY + radius * Math.Sin(angle);
            positions[i] = new Point(x, y);
        }
        return positions;
    }

    private void DrawNode(Point p, int number, bool hasConnect)
    {
        double nodeSize = 60;
        var node = new Ellipse
        {
            Width = nodeSize, Height = nodeSize,
            Fill = hasConnect ? Brushes.BlueViolet : Brushes.Gray,
            Stroke = Brushes.Black, StrokeThickness = 2,
            ZIndex = 2
        };

        var text = new TextBlock
        {
            Text = number.ToString(),
            Foreground = hasConnect ? Brushes.White : Brushes.Black,
            FontSize = 18, FontWeight = FontWeight.Bold,
            ZIndex = 3
        };

        Canvas.SetLeft(node, p.X - nodeSize / 2);
        Canvas.SetTop(node, p.Y - nodeSize / 2);
        Canvas.SetLeft(text, p.X - 10);
        Canvas.SetTop(text, p.Y - 12);

        _canvas.Children.Add(node);
        _canvas.Children.Add(text);
    }
}
