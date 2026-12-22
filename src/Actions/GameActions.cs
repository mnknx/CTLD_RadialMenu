using System;
using System.Collections.Generic;
using System.Linq;
using CitadelRadialMenu.Config;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace CitadelRadialMenu.Actions
{
    public sealed class OrderInfo
    {
        public OrderInfo(string key, OrderType type, string name)
        {
            Key = key;
            Type = type;
            Name = name;
        }

        public string Key { get; }

        public OrderType Type { get; }

        public string Name { get; }

        public string Display => new TextObject("{=crm_order_" + Key + "}" + Name).ToString();
    }

    public sealed class FunctionInfo
    {
        public FunctionInfo(GameFunction function, string key, string name, string hint)
        {
            Function = function;
            Key = key;
            Name = name;
            Hint = hint;
        }

        public GameFunction Function { get; }

        public string Key { get; }

        public string Name { get; }

        public string Hint { get; }

        public string Display => new TextObject("{=crm_fn_" + Key + "}" + Name).ToString();

        public string HintText => new TextObject("{=crm_fn_" + Key + "_hint}" + Hint).ToString();
    }

    public static class GameActions
    {
        private const int SlowMotionRequestId = 0x43524D;

        public static readonly IReadOnlyList<OrderInfo> Orders = new List<OrderInfo>
        {
            new OrderInfo("charge", OrderType.Charge, "Charge"),
            new OrderInfo("follow", OrderType.FollowMe, "Follow me"),
            new OrderInfo("move_here", OrderType.Move, "Move to my position"),
            new OrderInfo("hold", OrderType.StandYourGround, "Hold this position"),
            new OrderInfo("advance", OrderType.Advance, "Advance"),
            new OrderInfo("fall_back", OrderType.FallBack, "Fall back"),
            new OrderInfo("advance_10", OrderType.AdvanceTenPaces, "Advance ten paces"),
            new OrderInfo("fall_back_10", OrderType.FallBackTenPaces, "Fall back ten paces"),
            new OrderInfo("retreat", OrderType.Retreat, "Retreat"),
            new OrderInfo("face_enemy", OrderType.LookAtEnemy, "Face the enemy"),
            new OrderInfo("line", OrderType.ArrangementLine, "Line formation"),
            new OrderInfo("shield_wall", OrderType.ArrangementCloseOrder, "Shield wall"),
            new OrderInfo("loose", OrderType.ArrangementLoose, "Loose formation"),
            new OrderInfo("circle", OrderType.ArrangementCircular, "Circle formation"),
            new OrderInfo("square", OrderType.ArrangementSchiltron, "Square formation"),
            new OrderInfo("skein", OrderType.ArrangementVee, "Skein formation"),
            new OrderInfo("column", OrderType.ArrangementColumn, "Column formation"),
            new OrderInfo("scatter", OrderType.ArrangementScatter, "Scatter"),
            new OrderInfo("deeper", OrderType.FormDeep, "Form deeper"),
            new OrderInfo("wider", OrderType.FormWide, "Form wider"),
            new OrderInfo("fire_at_will", OrderType.FireAtWill, "Fire at will"),
            new OrderInfo("hold_fire", OrderType.HoldFire, "Hold fire"),
            new OrderInfo("mount", OrderType.Mount, "Mount"),
            new OrderInfo("dismount", OrderType.Dismount, "Dismount"),
            new OrderInfo("ai_on", OrderType.AIControlOn, "Delegate command"),
            new OrderInfo("ai_off", OrderType.AIControlOff, "Take back command")
        };

        public static readonly IReadOnlyList<FunctionInfo> Functions = new List<FunctionInfo>
        {
            new FunctionInfo(GameFunction.SlowMotion, "slow_motion", "Slow motion on / off", "Singleplayer: slows the battle down to a third, select again to return."),
            new FunctionInfo(GameFunction.HealSelf, "heal_self", "Heal yourself", "Singleplayer: fills your health."),
            new FunctionInfo(GameFunction.HealMount, "heal_mount", "Heal your mount", "Singleplayer: fills your horse's health."),
            new FunctionInfo(GameFunction.HealTroops, "heal_troops", "Heal your troops", "Singleplayer: fills the health of everyone on your side."),
            new FunctionInfo(GameFunction.ShowInfo, "show_info", "Battle info", "Shows how many troops each side has left.")
        };

        public static OrderInfo FindOrder(string key) => Orders.FirstOrDefault(o => o.Key == key) ?? Orders[0];

        public static FunctionInfo FindFunction(GameFunction f) => Functions.FirstOrDefault(x => x.Function == f) ?? Functions[0];

        public static string TargetName(OrderTarget target)
        {
            switch (target)
            {
                case OrderTarget.Infantry: return new TextObject("{=crm_target_infantry}Infantry").ToString();
                case OrderTarget.Ranged: return new TextObject("{=crm_target_ranged}Archers").ToString();
                case OrderTarget.Cavalry: return new TextObject("{=crm_target_cavalry}Cavalry").ToString();
                case OrderTarget.HorseArcher: return new TextObject("{=crm_target_horse_archer}Horse archers").ToString();
                case OrderTarget.Skirmisher: return new TextObject("{=crm_target_skirmisher}Skirmishers").ToString();
                case OrderTarget.HeavyInfantry: return new TextObject("{=crm_target_heavy_infantry}Heavy infantry").ToString();
                case OrderTarget.LightCavalry: return new TextObject("{=crm_target_light_cavalry}Light cavalry").ToString();
                case OrderTarget.HeavyCavalry: return new TextObject("{=crm_target_heavy_cavalry}Heavy cavalry").ToString();
                default: return new TextObject("{=crm_target_all}All troops").ToString();
            }
        }

        public static void GiveOrder(SlotConfig slot)
        {
            Mission mission = Mission.Current;
            Agent me = Agent.Main;
            Team team = mission?.PlayerTeam;
            OrderController orders = team?.PlayerOrderController;
            if (orders == null || me == null || !me.IsActive())
            {
                Say("crm_no_command", "You have no troops to command right now.");
                return;
            }
            OrderInfo order = FindOrder(slot.Order);
            orders.ClearSelectedFormations();
            foreach (Formation f in team.FormationsIncludingEmpty)
            {
                if (f.CountOfUnits <= 0 || !orders.IsFormationSelectable(f)) continue;
                if (slot.OrderTarget != OrderTarget.All && (int)f.FormationIndex != (int)slot.OrderTarget) continue;
                orders.SelectFormation(f);
            }
            if (orders.SelectedFormations.Count == 0)
            {
                Say("crm_no_formation", "No troops of that kind are under your command.");
                return;
            }
            switch (order.Type)
            {
                case OrderType.FollowMe:
                    orders.SetOrderWithAgent(OrderType.FollowMe, me);
                    break;
                case OrderType.Move:
                    orders.SetOrderWithPosition(OrderType.Move, new WorldPosition(mission.Scene, UIntPtr.Zero, me.Position, false));
                    break;
                default:
                    orders.SetOrder(order.Type);
                    break;
            }
        }

        public static void RunFunction(GameFunction function)
        {
            Mission mission = Mission.Current;
            if (mission == null) return;
            if (function != GameFunction.ShowInfo && GameNetwork.IsMultiplayer)
            {
                Say("crm_sp_only", "This only works in singleplayer.");
                return;
            }
            switch (function)
            {
                case GameFunction.SlowMotion:
                    if (mission.GetRequestedTimeSpeed(SlowMotionRequestId, out float _))
                    {
                        mission.RemoveTimeSpeedRequest(SlowMotionRequestId);
                        Say("crm_slow_off", "Slow motion off.");
                    }
                    else
                    {
                        mission.AddTimeSpeedRequest(new Mission.TimeSpeedRequest(0.33f, SlowMotionRequestId));
                        Say("crm_slow_on", "Slow motion on.");
                    }
                    break;
                case GameFunction.HealSelf:
                    if (Agent.Main != null && Agent.Main.IsActive()) Agent.Main.Health = Agent.Main.HealthLimit;
                    break;
                case GameFunction.HealMount:
                    Agent mount = Agent.Main?.MountAgent;
                    if (mount != null && mount.IsActive()) mount.Health = mount.HealthLimit;
                    break;
                case GameFunction.HealTroops:
                    Team side = mission.PlayerTeam;
                    if (side == null) break;
                    foreach (Agent a in mission.Agents)
                        if (a.IsActive() && a.Team != null && a.Team.IsFriendOf(side)) a.Health = a.HealthLimit;
                    break;
                case GameFunction.ShowInfo:
                    ShowInfo(mission);
                    break;
            }
        }

        private static void ShowInfo(Mission mission)
        {
            Team mine = mission.PlayerTeam;
            int friends = 0, enemies = 0;
            foreach (Agent a in mission.Agents)
            {
                if (!a.IsActive() || !a.IsHuman || a.Team == null) continue;
                if (mine != null && a.Team.IsFriendOf(mine)) friends++;
                else if (mine != null && a.Team.IsEnemyOf(mine)) enemies++;
            }
            var text = new TextObject("{=crm_info}Your side: {FRIENDS}   Enemies: {ENEMIES}");
            text.SetTextVariable("FRIENDS", friends);
            text.SetTextVariable("ENEMIES", enemies);
            InformationManager.DisplayMessage(new InformationMessage(text.ToString(), Color.FromUint(0xFFCDA860)));
        }

        public static void RunConsole(SlotConfig slot)
        {
            string line = (slot.ConsoleCommand ?? "").Trim();
            if (line.Length == 0) return;
            int space = line.IndexOf(' ');
            string name = space < 0 ? line : line.Substring(0, space);
            string args = space < 0 ? "" : line.Substring(space + 1).Trim();
            string result;
            bool found;
            try
            {
                result = CommandLineFunctionality.CallFunction(name, args, out found);
            }
            catch (Exception e)
            {
                result = e.Message;
                found = true;
            }
            if (!found)
            {
                var t = new TextObject("{=crm_console_unknown}Unknown console command: {NAME}");
                t.SetTextVariable("NAME", name);
                InformationManager.DisplayMessage(new InformationMessage(t.ToString(), Color.FromUint(0xFFD9A066)));
                return;
            }
            if (slot.ShowResult && !string.IsNullOrWhiteSpace(result))
                InformationManager.DisplayMessage(new InformationMessage("> " + name + ": " + result.Trim(), Color.FromUint(0xFFB5D7E8)));
        }

        private static void Say(string id, string text)
        {
            InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=" + id + "}" + text).ToString(), Color.FromUint(0xFFD9A066)));
        }
    }
}
