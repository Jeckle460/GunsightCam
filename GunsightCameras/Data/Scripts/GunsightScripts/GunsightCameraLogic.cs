using System;
using System.Collections.Generic;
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

namespace Jeckle.Scripts
{
    [MyEntityComponentDescriptor(typeof(MyObjectBuilder_CameraBlock), false)]
    public class GunsightCamLogic : MyGameLogicComponent
    {
        private static int rangeDelayTicks = 0;
        private static int rangeRefreshTicks = 180; // 30 seconds
        private static double pendingRange = 0;
        private static bool pendingOutput = false;
        private static bool rangefinderReady = true;
        private static MyRelationsBetweenPlayerAndBlock pendingRelation = MyRelationsBetweenPlayerAndBlock.Neutral;

        public IMyHudNotification Notification;
        

        public IMyCameraBlock Camera;

        public override void UpdateBeforeSimulation()
        {
            IMyCameraBlock cameraBlock = (MyAPIGateway.Session?.CameraController as IMyCameraBlock);

            // Get the camera block definition
            var def = MyDefinitionManager.Static.GetCubeBlockDefinition(new MyDefinitionId(typeof(MyObjectBuilder_CameraBlock))) as MyCameraBlockDefinition; 
            if (rangefinderReady == false)
            {
                rangeRefreshTicks--;
                if (rangeRefreshTicks <= 0)
                {
                    rangefinderReady = true;
                    rangeRefreshTicks = 180; // reset to 30 seconds
                }
            }
            if (pendingOutput)
            {
                if (rangeDelayTicks % 60 == 0) // every second
                {
                    MyAPIGateway.Utilities.ShowNotification($": {rangeDelayTicks / 60}", 240, MyFontEnum.LoadingScreen);
                }
                rangeDelayTicks--;


                if (rangeDelayTicks == 0 && pendingOutput)
                {
                    if (pendingRelation == MyRelationsBetweenPlayerAndBlock.Friends || pendingRelation == MyRelationsBetweenPlayerAndBlock.Owner)
                    {
                        MyAPIGateway.Utilities.ShowNotification("Allies at Coordinates!", 2500, MyFontEnum.Green);
                    }
                    MyAPIGateway.Utilities.ShowNotification($"Range: {pendingRange:n0} m", 2500, MyFontEnum.Green);
                    pendingOutput = false;
                    rangefinderReady = false;
                }
            }
        }

        public override void Init(MyObjectBuilder_EntityBase objectBuilder)
        {
            NeedsUpdate = MyEntityUpdateEnum.EACH_FRAME | MyEntityUpdateEnum.BEFORE_NEXT_FRAME;
        }

        public override void UpdateOnceBeforeFrame()
        {
            GunsightCam.DoOnce(ModContext);

            Camera = (IMyCameraBlock)Entity;
            if (Camera.CubeGrid?.Physics == null)
                return; // ignore ghost/projected grids

        }

        public static void Rangefind(IMyCameraBlock camera)
        {
            //MyAPIGateway.Utilities.ShowMessage("GC DEBUG", $"camera: {camera?.CustomName}");
            //MyAPIGateway.Utilities.ShowMessage("GC DEBUG", $"ticks: {rangeDelayTicks}");
            //MyAPIGateway.Utilities.ShowMessage("GC DEBUG", $"pending: {pendingOutput}");
            
            if (pendingOutput)
            {
                MyAPIGateway.Utilities.ShowNotification("Rangefinding...", 1350, MyFontEnum.LoadingScreen);
                return;
            }

            if(!rangefinderReady)
            {
                return;
            }

            float ClassMultiplier = 1f;
            float _maxRange = 200f;

            // Get the SubtypeId from the block definition
            var subtypeId = camera.BlockDefinition.SubtypeId.ToString();
            int Class0Multiplier = 1; // Manual Rangefinding
            int Class1Multiplier = 20; // Optical Rangefinding
            int Class2Multiplier = 50; // Laser Rangefinding
            int Class3Multiplier = 100; // Advanced Laser Rangefinding

            if (subtypeId.Contains("Class0_"))
            {
                ClassMultiplier = Class0Multiplier;
                rangeDelayTicks = 360; // 6 seconds
            }
            else if (subtypeId.Contains("Class1_"))
            {
                ClassMultiplier = Class1Multiplier;
                rangeDelayTicks = 180; // 3 seconds
            }
            else if (subtypeId.Contains("Class2_"))
            {
                ClassMultiplier = Class2Multiplier;
                rangeDelayTicks = 60; // 1 second
            }
            else if (subtypeId.Contains("Class3_"))
            {
                ClassMultiplier = Class3Multiplier;
                rangeDelayTicks = 30; // 0.5 seconds
            }
            else
            {
                ClassMultiplier = Class0Multiplier;
                rangeDelayTicks = 360; // 6 seconds (DEFAULT)
            }
                _maxRange *= ClassMultiplier;

            if (!camera.EnableRaycast)
                camera.EnableRaycast = true;

            var detectedInfo = camera.Raycast(_maxRange);

            if (detectedInfo.IsEmpty())
            {
                MyAPIGateway.Utilities.ShowNotification("No target found", 2500, MyFontEnum.BuildInfoHighlight);
                return;
            }
            var distance = Vector3D.Distance((Vector3D)detectedInfo.HitPosition, camera.GetPosition());
            if (distance <= _maxRange)
            {
                MyAPIGateway.Utilities.ShowNotification("Rangefinding...", 1350, MyFontEnum.LoadingScreen);
                pendingRange = distance;
                pendingRelation = detectedInfo.Relationship;
                pendingOutput = true;

                return;
            }
        }

    }


}