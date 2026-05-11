using System;

namespace TSP_APP;

public class SimulatedAnnealingSolver : TspAlgorithmBase
{
    public double InitialTemperature { get; set; } = 10000.0;
    public double CoolingFactor { get; set; } = 0.995;
    public int MaxIterations { get; set; } = 10000;
    private const double PenaltyDist = 1000000.0;

    protected override int[] CalculateTour(double[,] distances, int startNode, int totalNodes)
    {
        int[] currentTour = GenerateInitialTour(startNode, totalNodes);
        double currentDistance = GetTourLength(currentTour, distances, totalNodes);
        
        int[] bestTour = (int[])currentTour.Clone();
        double bestDistance = currentDistance;

        Random rng = new Random();
        double temperature = InitialTemperature;
        int iteration = 0;

        while (temperature > 1 && iteration < MaxIterations)
        {
            int[] neighborTour = (int[])currentTour.Clone();
            
            int idxA = rng.Next(1, totalNodes);
            int idxB = rng.Next(1, totalNodes);

            (neighborTour[idxA], neighborTour[idxB]) = (neighborTour[idxB], neighborTour[idxA]);

            double neighborDistance = GetTourLength(neighborTour, distances, totalNodes);

            if (neighborDistance < currentDistance || Math.Exp((currentDistance - neighborDistance) / temperature) > rng.NextDouble())
            {
                currentTour = neighborTour;
                currentDistance = neighborDistance;

                if (currentDistance < bestDistance)
                {
                    bestDistance = currentDistance;
                    bestTour = (int[])currentTour.Clone();
                }
            }
            
            temperature *= CoolingFactor;
            iteration++;
        }

        if (bestDistance >= PenaltyDist) return RouteNotFound();

        int[] resultTour = new int[totalNodes];
        for (int i = 0; i < totalNodes; i++) resultTour[i] = bestTour[i] + 1;
        
        return resultTour;
    }

    private int[] GenerateInitialTour(int startNode, int totalNodes)
    {
        int[] initialTour = new int[totalNodes];
        initialTour[0] = startNode - 1;
        int fillIdx = 1;
        
        for (int i = 0; i < totalNodes; i++)
        {
            if (i != startNode - 1) initialTour[fillIdx++] = i;
        }
        return initialTour;
    }

    private double GetTourLength(int[] pathConfig, double[,] distances, int totalNodes)
    {
        double totalDistance = 0;
        for (int i = 0; i < totalNodes; i++)
        {
            int fromNode = pathConfig[i];
            int toNode = pathConfig[(i + 1) % totalNodes];
            
            if (distances[fromNode, toNode] <= 0) 
                totalDistance += PenaltyDist; 
            else 
                totalDistance += distances[fromNode, toNode];
        }
        return totalDistance;
    }
}