using System;
using System.Collections.Generic;
using CitadelRadialMenu.Config;
using CitadelRadialMenu.Input;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace CitadelRadialMenu.Actions
{
    public static class ActionRunner
    {
        private sealed class Job
        {
            public float Wait;
            public List<KeyStep> Steps;
            public int Index;
            public int RepeatLeft;
            public SlotConfig Chat;
            public Action Instant;
        }

        private static readonly Queue<Job> Jobs = new Queue<Job>();
        private static Job _current;
        private static float _chatCooldown;

        public static bool IsRunning => _current != null || Jobs.Count > 0;

        public static void Cancel()
        {
            Jobs.Clear();
            _current = null;
            KeyInjector.ReleaseAll();
        }

        public static void Run(SlotConfig slot, float delay)
        {
            if (slot == null) return;
            switch (slot.Action)
            {
                case SlotAction.Keys:
                    if (slot.Steps.Count == 0) return;
                    Jobs.Enqueue(new Job { Wait = delay, Steps = new List<KeyStep>(slot.Steps), RepeatLeft = slot.Repeat - 1 });
                    break;
                case SlotAction.Chat:
                    if (string.IsNullOrWhiteSpace(slot.ChatText)) return;
                    Jobs.Enqueue(new Job { Wait = delay, Chat = slot });
                    break;
                case SlotAction.Order:
                    Jobs.Enqueue(new Job { Wait = delay, Instant = () => GameActions.GiveOrder(slot) });
                    break;
                case SlotAction.Console:
                    if (string.IsNullOrWhiteSpace(slot.ConsoleCommand)) return;
                    Jobs.Enqueue(new Job { Wait = delay, Instant = () => GameActions.RunConsole(slot) });
                    break;
                case SlotAction.Function:
                    GameFunction function = slot.Function;
                    Jobs.Enqueue(new Job { Wait = delay, Instant = () => GameActions.RunFunction(function) });
                    break;
            }
        }

        public static void Tick(float dt)
        {
            if (_chatCooldown > 0f) _chatCooldown -= dt;
            if (_current == null)
            {
                if (Jobs.Count == 0) return;
                _current = Jobs.Dequeue();
            }
            Job job = _current;
            if (job.Wait > 0f)
            {
                job.Wait -= dt;
                if (job.Wait > 0f) return;
            }
            try
            {
                if (job.Instant != null)
                {
                    _current = null;
                    job.Instant();
                    return;
                }
                if (job.Chat != null)
                {
                    SendChat(job.Chat);
                    _current = null;
                    return;
                }
                if (job.Index >= job.Steps.Count)
                {
                    if (job.RepeatLeft > 0)
                    {
                        job.RepeatLeft--;
                        job.Index = 0;
                    }
                    else
                    {
                        _current = null;
                        return;
                    }
                }
                KeyStep step = job.Steps[job.Index++];
                float hold = step.HoldMs / 1000f;
                foreach (InputKey key in step.Parse()) KeyInjector.Press(key, hold);
                job.Wait = hold + step.WaitMs / 1000f;
            }
            catch (Exception e)
            {
                Debug.Print("[CTLD_RadialMenu] Action failed: " + e.Message);
                _current = null;
            }
        }

        private static void SendChat(SlotConfig slot)
        {
            if (_chatCooldown > 0f) return;
            _chatCooldown = 0.75f;
            string text = slot.ChatText.Trim();
            if (text.Length > 200) text = text.Substring(0, 200);
            if (GameNetwork.IsClient)
            {
                ChatBox chat = Game.Current?.GetGameHandler<ChatBox>();
                if (chat != null)
                {
                    if (slot.ChatChannel == ChatChannel.Team) chat.SendMessageToTeam(text);
                    else chat.SendMessageToAll(text);
                    return;
                }
            }
            InformationManager.DisplayMessage(new InformationMessage(text, Color.FromUint(0xFFF2E6C8)));
        }
    }
}
