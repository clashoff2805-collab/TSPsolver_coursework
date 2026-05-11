using System;

namespace TSP_APP;

public class GraphValidator
{
    public bool IsValidGraph(double[,] graphMatrix)
    {
        try
        {
            int graphSize = graphMatrix.GetLength(0);

            for (int i = 0; i < graphSize; i++)
            {
                for (int j = 0; j < graphSize; j++)
                {
                    if (i == j)
                    {
                        if (graphMatrix[i, j] >= 0)
                            return false;
                    }
                    if (Math.Abs(graphMatrix[i, j]) > 10000)
                        return false;
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}