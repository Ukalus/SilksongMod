using System;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace Solksing;
public class FSMExplorer
{
    public Component[] allComponents;

    public void GetAllFSMComponents()
    {
        allComponents = GameObject.FindObjectsOfType<Component>();

        foreach (var c in allComponents)
        {
            var t = c.GetType();
            if (t.FullName == "HutongGames.PlayMaker.PlayMakerFSM")
            {
                Debug.Log("Found FSM on " + c.gameObject.name);
            }
        }
            }
}