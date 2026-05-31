using HarmonyLib;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RecipeInspectorNS
{
    public class RecipeInspectorMod : Mod
    {
        private static ModLogger L;
        private static string _modPath;
        private static bool _patchError;

        private void Awake()
        {
            try
            {
                L = Logger;
                RecipeCache.SetLogger(Logger);
                _modPath = this.Path ?? "";
                new HarmonyLib.Harmony("recipe_inspector").PatchAll();
                Logger.Log("RecipeInspector v1.0.0 loaded.");
            }
            catch (Exception ex) { Logger.Log("Load error: " + ex.Message); }
        }

        public override void Ready() { }

        [HarmonyPatch(typeof(GameScreen), "InitIdeaElements")]
        public class InitPatch
        {
            public static void Postfix()
            {
                try { RecipeCache.Build(); RecipePanel.EnsureCreated(_modPath); }
                catch (Exception ex) { if (L != null) L.Log("Init error: " + ex.Message); }
            }
        }

        [HarmonyPatch(typeof(WorldManager), "Awake")]
        public class WorldAwakePatch { public static void Postfix() { RecipeCache.InvalidateCache(); } }

        // Ctrl + click on card
        [HarmonyPatch(typeof(GameCard), "Clicked")]
        public class GameCardClickedPatch
        {
            public static void Postfix(GameCard __instance)
            {
                try
                {
                    if (Keyboard.current == null) return;
                    if (!Keyboard.current.leftCtrlKey.isPressed && !Keyboard.current.rightCtrlKey.isPressed) return;
                    if (__instance?.CardData == null) return;
                    RecipePanel.EnsureCreated(_modPath);
                    if (!RecipeCache.IsReady) RecipeCache.Build();
                    RecipePanel.ShowForCard(__instance.CardData.Id);
                }
                catch { }
            }
        }
    }
}
