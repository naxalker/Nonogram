using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// Newtonsoft.Json adds about 1.7 MB to a Playgama build because of its XML and database code, so the progress is converted by hand.
// The format has to stay the same as Newtonsoft.Json wrote it: players already have such saves.
public static class GameDataJson
{
    public static string Serialize(GameData gameData)
    {
        var json = new StringBuilder();
        json.Append("{\"LevelsData\":{");

        bool isFirst = true;
        foreach (KeyValuePair<int, LevelData> level in gameData.LevelsData)
        {
            if (!isFirst)
                json.Append(',');

            isFirst = false;
            json.Append('"').Append(ToText(level.Key)).Append("\":");
            AppendLevel(json, level.Value);
        }

        json.Append("},\"LastPlayedLevelId\":").Append(ToText(gameData.LastPlayedLevelId)).Append('}');
        return json.ToString();
    }

    public static GameData Deserialize(string json)
    {
        int position = 0;
        var root = (Dictionary<string, object>)ReadValue(json, ref position);
        var gameData = new GameData { LastPlayedLevelId = (int)GetNumber(root, "LastPlayedLevelId") };

        if (root.TryGetValue("LevelsData", out object levels) && levels != null)
        {
            foreach (KeyValuePair<string, object> level in (Dictionary<string, object>)levels)
                gameData.LevelsData[int.Parse(level.Key, CultureInfo.InvariantCulture)] = ToLevel((Dictionary<string, object>)level.Value);
        }

        return gameData;
    }

    private static void AppendLevel(StringBuilder json, LevelData level)
    {
        json.Append("{\"LevelId\":").Append(ToText(level.LevelId));
        json.Append(",\"IsCompleted\":").Append(level.IsCompleted ? "true" : "false");
        json.Append(",\"NoMistakes\":").Append(level.NoMistakes ? "true" : "false");
        json.Append(",\"Progress\":").Append(ToText(level.Progress));
        json.Append(",\"CellStates\":");
        AppendCells(json, level.CellStates);
        json.Append(",\"Attempts\":").Append(ToText(level.Attempts));
        json.Append(",\"ElapsedTime\":").Append(ToText(level.ElapsedTime));
        json.Append(",\"Stars\":").Append(ToText(level.Stars)).Append('}');
    }

    private static void AppendCells(StringBuilder json, CellType[,] cells)
    {
        if (cells == null)
        {
            json.Append("null");
            return;
        }

        json.Append('[');

        for (int y = 0; y < cells.GetLength(0); y++)
        {
            json.Append(y == 0 ? "[" : ",[");

            for (int x = 0; x < cells.GetLength(1); x++)
            {
                if (x > 0)
                    json.Append(',');

                json.Append(ToText((int)cells[y, x]));
            }

            json.Append(']');
        }

        json.Append(']');
    }

    private static LevelData ToLevel(Dictionary<string, object> level)
        => new((int)GetNumber(level, "LevelId"),
               GetBool(level, "IsCompleted"),
               GetBool(level, "NoMistakes"),
               (float)GetNumber(level, "Progress"),
               ToCells(level),
               (int)GetNumber(level, "Attempts"),
               (float)GetNumber(level, "ElapsedTime"),
               (int)GetNumber(level, "Stars"));

    private static CellType[,] ToCells(Dictionary<string, object> level)
    {
        if (!level.TryGetValue("CellStates", out object value) || value == null)
            return null;

        var rows = (List<object>)value;
        int columnsCount = rows.Count > 0 ? ((List<object>)rows[0]).Count : 0;
        var cells = new CellType[rows.Count, columnsCount];

        for (int y = 0; y < rows.Count; y++)
        {
            var row = (List<object>)rows[y];

            for (int x = 0; x < columnsCount; x++)
                cells[y, x] = (CellType)(int)(double)row[x];
        }

        return cells;
    }

    private static double GetNumber(Dictionary<string, object> source, string key)
        => source.TryGetValue(key, out object value) ? (double)value : 0;

    private static bool GetBool(Dictionary<string, object> source, string key)
        => source.TryGetValue(key, out object value) && (bool)value;

    private static string ToText(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string ToText(float value) => value.ToString("R", CultureInfo.InvariantCulture);

    private static object ReadValue(string json, ref int position)
    {
        SkipSpaces(json, ref position);

        switch (json[position])
        {
            case '{': return ReadObject(json, ref position);
            case '[': return ReadArray(json, ref position);
            case '"': return ReadString(json, ref position);
            default: return ReadLiteral(json, ref position);
        }
    }

    private static Dictionary<string, object> ReadObject(string json, ref int position)
    {
        var result = new Dictionary<string, object>();
        position++;

        while (!TryReadEnd(json, ref position, '}'))
        {
            string key = ReadString(json, ref position);
            SkipSpaces(json, ref position);
            Expect(json, ref position, ':');
            result[key] = ReadValue(json, ref position);
        }

        return result;
    }

    private static List<object> ReadArray(string json, ref int position)
    {
        var result = new List<object>();
        position++;

        while (!TryReadEnd(json, ref position, ']'))
            result.Add(ReadValue(json, ref position));

        return result;
    }

    // Also skips the comma before the next element.
    private static bool TryReadEnd(string json, ref int position, char end)
    {
        SkipSpaces(json, ref position);

        if (json[position] == ',')
        {
            position++;
            SkipSpaces(json, ref position);
        }

        if (json[position] != end)
            return false;

        position++;
        return true;
    }

    // Keys and values of the progress never contain escaped characters.
    private static string ReadString(string json, ref int position)
    {
        Expect(json, ref position, '"');
        int start = position;

        while (json[position] != '"')
            position++;

        position++;
        return json.Substring(start, position - start - 1);
    }

    private static object ReadLiteral(string json, ref int position)
    {
        int start = position;

        while (position < json.Length && ",}] \t\r\n".IndexOf(json[position]) < 0)
            position++;

        string literal = json.Substring(start, position - start);

        return literal switch
        {
            "null" => null,
            "true" => true,
            "false" => false,
            _ => double.Parse(literal, NumberStyles.Float, CultureInfo.InvariantCulture),
        };
    }

    private static void Expect(string json, ref int position, char expected)
    {
        if (json[position] != expected)
            throw new FormatException($"Expected '{expected}' at {position}.");

        position++;
    }

    private static void SkipSpaces(string json, ref int position)
    {
        while (char.IsWhiteSpace(json[position]))
            position++;
    }
}
