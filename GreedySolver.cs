using System.Collections.Generic;

namespace TSP_APP;

public class GreedySolver : TspAlgorithmBase
{
    protected override int[] CalculateTour(double[,] distances, int startNode, int totalNodes)
    {
        var validEdges = new List<(int fromNode, int toNode, double weight)>();
        
        for (int i = 0; i < totalNodes; i++)
        {
            for (int j = 0; j < totalNodes; j++)
            {
                if (i != j && distances[i, j] > 0)
                    validEdges.Add((i, j, distances[i, j]));
            }
        }

        validEdges.Sort((a, b) => a.weight.CompareTo(b.weight));

        int[] outgoing = new int[totalNodes];
        int[] incoming = new int[totalNodes];
        for (int i = 0; i < totalNodes; i++) 
        { 
            outgoing[i] = -1; 
            incoming[i] = -1; 
        }
        
        int addedEdges = 0;

        foreach (var edge in validEdges)
        {
            if (outgoing[edge.fromNode] == -1 && incoming[edge.toNode] == -1)
            {
                bool formsCycle = FormsCycle(edge.fromNode, edge.toNode, outgoing);

                if (!formsCycle || addedEdges == totalNodes - 1)
                {
                    outgoing[edge.fromNode] = edge.toNode;
                    incoming[edge.toNode] = edge.fromNode;
                    addedEdges++;
                    
                    if (addedEdges == totalNodes) break;
                }
            }
        }

        if (addedEdges < totalNodes) return RouteNotFound();

        return BuildTourArray(startNode, totalNodes, outgoing);
    }

    private bool FormsCycle(int fromNode, int toNode, int[] outgoing)
    {
        int traceNode = toNode;
        while (outgoing[traceNode] != -1)
        {
            traceNode = outgoing[traceNode];
            if (traceNode == fromNode) return true;
        }
        return false;
    }

    private int[] BuildTourArray(int startNode, int totalNodes, int[] outgoing)
    {
        int[] resultTour = new int[totalNodes];
        int currentNode = startNode - 1;
        
        for (int i = 0; i < totalNodes; i++)
        {
            resultTour[i] = currentNode + 1; 
            currentNode = outgoing[currentNode];
        }

        if (currentNode != startNode - 1) return RouteNotFound();

        return resultTour;
    }
}