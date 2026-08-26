using BepInEx;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kable;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class ModEntry : BaseUnityPlugin
{
    private GameObject? _canvas;
    private GameObject? _nameplate;
    private GameObject? _cursor;
    
    private void Awake()
    {
        try
        {
            transform.parent = null;
            gameObject.hideFlags = HideFlags.HideAndDontSave;
            
            Log.Initialize(Logger);
            ModConfig.Initialize(Config);
            
            SceneManager.sceneLoaded += OnSceneLoaded;

            Log.Info("Moonlight initialized");
        }
        catch (Exception ex)
        {
            Log.Exception("Failed to initialize", ex);
            throw;
        }
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "MainMenu")
            return;
        
        var canvas = GameObject.Find("PLAYER/Canvas");
        var nameplate = GameObject.Find("HEAD/CAM/NAMEPLATE");
        var cursor = GameObject.Find("CONTROL");

        if (canvas != null)
        {
            _canvas = canvas;
            Log.Info($"Found canvas: {canvas.name}");
        }

        if (nameplate != null)
        {
            _nameplate = nameplate;
            Log.Info($"Found nameplate: {nameplate.name}");
        }

        if (cursor != null)
        {
            _cursor = cursor;
            Log.Info($"Found cursor: {cursor.name}");
        }
    }

    private void Update()
    {
        try
        {
            if (!Input.GetKeyDown(ModConfig.ToggleUIKey.Value) || !_canvas || !_nameplate || !_cursor) return;
            _canvas!.SetActive(!_canvas.activeSelf);
            _nameplate!.SetActive(!_nameplate.activeSelf);
            _cursor!.SetActive(!_cursor.activeSelf);
        }
        catch (Exception ex)
        {
            Log.Exception("Failed in update", ex);
            throw;
        }
    }
}
