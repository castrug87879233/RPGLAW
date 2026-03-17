using UnityEditor;
using UnityEngine;

public class BuildScript
{
    public static void BuildWindows()
    {
        Debug.Log("Starting build...");
        string[] scenes = { "Assets/Scenes/SampleScene.unity" };
        string buildPath = "Build/Game.exe";

        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = scenes;
        buildPlayerOptions.locationPathName = buildPath;
        buildPlayerOptions.target = BuildTarget.StandaloneWindows64;
        buildPlayerOptions.options = BuildOptions.None;

        Debug.Log("Building to " + buildPath);
        BuildPipeline.BuildPlayer(buildPlayerOptions);
        Debug.Log("Build completed.");
    }
}