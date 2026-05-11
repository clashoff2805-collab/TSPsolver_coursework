using System;
using System.Globalization;
using System.Text;

namespace TSP_APP;

public class GraphIo
{
    public double[,] ParseGraphData(string content)
    {
        try
        {
            var allValues = content.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            if (allValues.Length == 0)
                throw new Exception("FILE IS EMPTY!");

            if (!int.TryParse(allValues[0], out int matrixSize) || matrixSize < 3 || matrixSize > 20)
            {
                throw new Exception("INCORRECT MATRIX SIZE IN FILE. MUST BE BETWEEN 3 AND 20!");
            }

            if (allValues.Length < (matrixSize * matrixSize) + 1)
            {
                throw new Exception("FILE DOES NOT CONTAIN ENOUGH DATA!");
            }

            double[,] graphMatrix = new double[matrixSize, matrixSize];
            int k = 1;

            for (int i = 0; i < matrixSize; i++)
            {
                for (int j = 0; j < matrixSize; j++)
                {
                    if (!double.TryParse(allValues[k++], NumberStyles.Any, CultureInfo.InvariantCulture, out graphMatrix[i, j]))
                    {
                        throw new Exception($"INVALID DATA AT POSITION {i + 1}, {j + 1}: MUST BE A NUMBER!");
                    }
                }
            }

            return graphMatrix;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public string BuildMatrixText(double[,] matrix)
    {
        try
        {
            var sb = new StringBuilder(1000);
            int size = matrix.GetLength(0);
            sb.AppendLine(size.ToString());

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    sb.Append(matrix[i, j].ToString(CultureInfo.InvariantCulture)).Append(" ");
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public string BuildSolutionText(double[,] matrix, string routeInfo)
    {
        try
        {
            var sb = new StringBuilder(1000);
            sb.Append(BuildMatrixText(matrix));
            sb.AppendLine();
            sb.AppendLine(routeInfo);
            return sb.ToString();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}