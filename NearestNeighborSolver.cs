namespace TSP_APP;

public class NearestNeighborSolver : TspAlgorithmBase
{
    protected override int[] CalculateTour(double[,] distances, int startNode, int totalNodes)
    {
        int currentNode = startNode - 1;
        bool[] isVisited = new bool[totalNodes];
        isVisited[currentNode] = true;
        
        int[] resultTour = new int[totalNodes];
        resultTour[0] = currentNode + 1;

        for (int step = 1; step < totalNodes; step++)
        {
            double minDistance = double.MaxValue;
            int nearestNode = -1;

            for (int i = 0; i < totalNodes; i++)
            {
                if (!isVisited[i] && distances[currentNode, i] > 0 && distances[currentNode, i] < minDistance)
                {
                    minDistance = distances[currentNode, i];
                    nearestNode = i;
                }
            }

            if (nearestNode == -1) return RouteNotFound(); 

            isVisited[nearestNode] = true;
            resultTour[step] = nearestNode + 1;
            currentNode = nearestNode;
        }

        if (distances[currentNode, startNode - 1] <= 0) return RouteNotFound();

        return resultTour;
    }
}