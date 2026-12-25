#if PLAYGAMA
using System;
using System.Collections.Generic;

// JsonUtility can't write dictionaries, so keys and values are kept in two lists.
[Serializable]
public class PlaygamaSaves
{
    public List<string> Keys = new();
    public List<string> Values = new();

    public static PlaygamaSaves FromDictionary(Dictionary<string, string> source) => new()
    {
        Keys = new List<string>(source.Keys),
        Values = new List<string>(source.Values),
    };

    public Dictionary<string, string> ToDictionary()
    {
        var result = new Dictionary<string, string>();

        for (int i = 0; i < Keys.Count; i++)
            result[Keys[i]] = Values[i];

        return result;
    }
}
#endif
