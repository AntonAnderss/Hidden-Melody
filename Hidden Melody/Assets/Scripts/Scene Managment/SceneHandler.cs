using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unity.Loading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
/* Author: Anton Andersson
 * Taken and modified from: https://github.com/Fageltomten/Grupp2Spel/blob/main/Grupp2Game/Assets/Scripts/Managers/SceneHandler.cs
 */

public enum Level
{
    MainMenu,
    Hub,
    ZoneOne,
    ZoneTwo
}

public class SceneHandler : MonoBehaviour
{
    public static Dictionary<Level, string> LevelToString = new Dictionary<Level, string>
    {
        { Level.MainMenu, "Start_Scene" },
        { Level.Hub, "Hub" },
        { Level.ZoneOne, "MainScene" },
        { Level.ZoneTwo, "Zone2" }
    };

    public void ChangeScene(Level level)
    {
        SceneManager.LoadScene(LevelToString[level]);

    }
}
