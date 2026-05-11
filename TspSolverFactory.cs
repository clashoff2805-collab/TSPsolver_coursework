namespace TSP_APP;

public static class TspSolverFactory
{
    public static ITspSolver CreateSolver(bool? isGreedy, bool? isNna)
    {
        if (isGreedy == true) return new GreedySolver();
        if (isNna == true) return new NearestNeighborSolver();
        return new SimulatedAnnealingSolver();
    }

    public static string GetComplexity(ITspSolver solver)
    {
        if (solver is GreedySolver) return "O(N\u00B2*logN)";
        if (solver is NearestNeighborSolver) return "O(N\u00B2)";
        return "O(ITER * N)";
    }
}