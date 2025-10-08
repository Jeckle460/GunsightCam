using System;
using System.Collections.Generic;
using System.Text;
using Sandbox.Game.Localization;
using Sandbox.Common.ObjectBuilders;
using Sandbox.Definitions;
using Sandbox.Game;
using Sandbox.Game.Entities;
using Sandbox.ModAPI;
using VRage.Game.Components;
using VRage.Game.Entity;
using VRage.Game.ModAPI;
using VRage.Input;
using VRage.ModAPI;
using VRage.ObjectBuilders;
using VRageMath;
using VRage.Utils;
using Sandbox.ModAPI.Interfaces.Terminal;

namespace Jeckle.Scripts
{
    [MySessionComponentDescriptor(MyUpdateOrder.NoUpdate)]
    public class GunsightAddon : MySessionComponentBase

    {
        //an Example of a Addon Pack that adds more sights to the GunsightCam Mod
        public static void AddonOverlays()
        {
            //Syntax for adding overlays: GunsightCam.AddOverlay(new Overlay(NextRegistryKey, "Display Name", "Texture_Name", FOVMin, FOVMax));
            //Add Overlays Below
            
            //Do Not Edit below this line
        }
         public override void BeforeStart()
        {
            DoOnce();
        }
        static bool isDone = false;
        public static void DoOnce()
        {
            if (isDone) return;
            AddonOverlays();
            isDone = true;
        }

        
    }
}