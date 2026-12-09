
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelSequence", menuName = "Scriptable Objects/LevelSequence")]
public class LevelSequence : ScriptableObject
{
    public List<string> levels = new List<string>();

    public int IndexOf(string scenePathOrName)
    {
        for (int i = 0; i < levels.Count; i++)
        {
            string level = levels[i];
            if(level == scenePathOrName || System.IO.Path.GetFileNameWithoutExtension(level) == scenePathOrName)
            {
                return i;
            }
        }
        return -1;
    }
}
