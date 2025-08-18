public enum CellType
{
    Empty,
    Filled,
    Marked,
}

public static class CellTypeExtensions
{
    public static bool ToBool(this CellType cellType)
    {
        return cellType == CellType.Filled;
    }

    public static bool[,] ToBoolArray(this CellType[,] cellTypes)
    {
        int rows = cellTypes.GetLength(0);
        int cols = cellTypes.GetLength(1);
        bool[,] result = new bool[rows, cols];

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                result[y, x] = cellTypes[y, x] == CellType.Filled;
            }
        }

        return result;
    }
}