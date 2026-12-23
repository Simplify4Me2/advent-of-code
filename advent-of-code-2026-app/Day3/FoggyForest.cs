namespace advent_of_code_2026_app.Day3;

public class FoggyForest
{
    private const char Tree = '#';

    public static int CountSquareFormations(char[][] map)
    {
        int count = 0;

        for (int i = 0; i < map.Length; i++)
        {
            char[] row = map[i];

            for (int j = 0; j < row.Length; j++)
            {
                if (row[j] == Tree)
                {
                    int nextTreeIndex = Array.IndexOf(row, Tree, j + 1);

                    while (nextTreeIndex != -1)
                    {
                        int treeDistance = nextTreeIndex - j;
                        bool hasTreeBelow = i + treeDistance < map.Length && map[i + treeDistance][j] == Tree;
                        bool hasTreeBelowRight = i + treeDistance < map.Length && nextTreeIndex < map[i + treeDistance].Length && map[i + treeDistance][nextTreeIndex] == Tree;

                        if (hasTreeBelow && hasTreeBelowRight)
                        {
                            count++;
                        }

                        nextTreeIndex = Array.IndexOf(row, Tree, nextTreeIndex + 1);
                    }
                }
            }


            //int firstTreeIndex = Array.IndexOf(row, Tree);
            //if (firstTreeIndex == -1)
            //    continue; // No trees in this row

            //int nextTreeIndex = Array.IndexOf(row, Tree, firstTreeIndex + 1);
            //if (nextTreeIndex == -1)
            //    continue; // No second tree in this row

            //int treeDistance = nextTreeIndex - firstTreeIndex;

            //bool hasTreeBelow = i + treeDistance < map.Length && map[i + treeDistance][firstTreeIndex] == Tree;
            //bool hasTreeBelowRight = i + treeDistance < map.Length && nextTreeIndex < map[i + treeDistance].Length && map[i + treeDistance][nextTreeIndex] == Tree;

            //if (hasTreeBelow && hasTreeBelowRight)
            //{
            //    count++;
            //}
        }

        return count;
    }

    public static char[][] ReadMapFromFile(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        var map = new char[lines.Length][];
        for (int i = 0; i < lines.Length; i++)
        {
            map[i] = lines[i].ToCharArray();
        }
        return map;
    }
}
