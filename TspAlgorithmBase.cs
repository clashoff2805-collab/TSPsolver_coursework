using System;

namespace TSP_APP;

public abstract class TspAlgorithmBase : ITspSolver
{
    public int[] Solve(double[,] distances, int startCity)
    {
        try
        {
            if (distances == null) return Array.Empty<int>();
            
            int nodeCount = distances.GetLength(0);
            
            if (startCity < 1 || startCity > nodeCount || startCity > 20) 
                return Array.Empty<int>();

            return CalculateTour(distances, startCity, nodeCount);
        }
        catch (Exception ex)
        {
            throw new Exception($"Помилка в {this.GetType().Name}: {ex.Message}");
        }
    }

    protected abstract int[] CalculateTour(double[,] distances, int startCity, int nodeCount);

    protected int[] RouteNotFound() => new int[] { -1 };
}