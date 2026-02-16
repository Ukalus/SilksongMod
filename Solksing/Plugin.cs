using BepInEx;
using BepInEx.Logging;
using GlobalEnums;
using UnityEngine;
using Solksing;

namespace Solksing;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    private HeroController hero;
    private UIManager uiManager;
    private InventoryPaneInput inventoryPaneInput;
    private MainMenuState mainMenuState;
    private UIState uiState;
    private string healthUI;
    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }
    private void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 50;
        style.normal.textColor = Color.white;

    }
       

    void Update()
    {
        if(uiManager == null)
        {
            if (UIManager.instance != null)
            {
                uiManager = UIManager.instance;
                if (uiManager != null)
                {
                    Logger.LogDebug("UIController found via Instance");
                }
            
            }
            else
            {
                 Logger.LogDebug("No instance of UIManager Class Available");
            }

            
        }
        else if(uiManager != null)
        {
            if (mainMenuState != uiManager.menuState)
            {
                mainMenuState = uiManager.menuState;
                Logger.LogDebug($"Changed menustate to {mainMenuState}");
            } 
            if (uiState != uiManager.uiState)
            {
                uiState = uiManager.uiState;
                Logger.LogDebug($"Changed menustate to {uiState}");
            }
        }
        
        
    }
}
