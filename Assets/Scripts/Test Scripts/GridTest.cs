using System;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

public class GridTest : MonoBehaviour
{
    void Start()
    {
        var random = new System.Random();
        int[,] grid = new int[8, 8];
        var output = new StringBuilder();

        FillGrid(grid, random);
        PrintGrid(grid, output);
    }

    private void FillGrid(int[,] grid, System.Random random)
    {
        for (int row = 0; row < grid.GetLength(0); row++)
        {
            for (int col = 0; col < grid.GetLength(1); col++)
            {
                do
                {
                    grid[row, col] = random.Next(0, 5); // 0-4
                }
                while (ControlGridMatch(grid, row, col));
            }
        }
    }

    private void PrintGrid(int[,] grid, StringBuilder output)
    {
        for (int row = 0; row < grid.GetLength(0); row++)
        {
            for (int col = 0; col < grid.GetLength(1); col++)
            {
                bool isValidShape = ControlGridMatch(grid, row, col);

                switch (grid[row, col])
                {
                    case 0:
                        output.Append("- ");
                        break;
                    case 1:
                        output.Append("+ ");
                        break;
                    case 2:
                        output.Append("* ");
                        break;
                    case 3:
                        output.Append("# ");
                        break;
                    case 4:
                        output.Append("% ");
                        break;
                    default:
                        output.Append("? ");
                        break;
                }

            }
            output.AppendLine();
        }

        Debug.Log(output.ToString());
    }

    private bool ControlGridMatch(int[,] grid, int row, int col)
    {
       if((col >= 2 && grid[row, col] == grid[row, col - 1] && grid[row, col] == grid[row, col - 2]) || 
            (row >= 2 && grid[row, col] == grid[row - 1, col] && grid[row, col] == grid[row - 2, col]))
        {
            return true; // Ayný sembolün yatayda veya dikeyde üçlü eþleþmesi var
        }

        return false; // eþleþme yok
    }
}