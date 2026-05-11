namespace TSP_APP;

public interface ITspSolver
{
    int[] Solve(double[,] distances, int startCity);
}