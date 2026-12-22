using System;
using CitadelRadialMenu.Actions;
using CitadelRadialMenu.Config;
using CitadelRadialMenu.Input;
using CitadelRadialMenu.Wheel;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace CitadelRadialMenu
{
    public sealed class SubModule : MBSubModuleBase
    {
        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();
            try
            {
                ConfigStore.Load();
            }
            catch (Exception e)
            {
                Debug.Print("[CTLD_RadialMenu] Startup failed: " + e.Message);
            }
        }

        protected override void OnApplicationTick(float dt)
        {
            base.OnApplicationTick(dt);
            try
            {
                KeyInjector.Tick(dt);
                ActionRunner.Tick(dt);
                RadialMenuView.RegisterPending();
            }
            catch (Exception e)
            {
                Debug.Print("[CTLD_RadialMenu] Tick failed: " + e.Message);
            }
        }

        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);
            if (GameNetwork.IsDedicatedServer) return;
            try
            {
                RadialMenuView.Install(mission);
            }
            catch (Exception e)
            {
                Debug.Print("[CTLD_RadialMenu] Could not add the wheel to the mission: " + e.Message);
            }
        }
    }
}
