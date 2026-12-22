using System;
using System.Globalization;
using System.Xml.Linq;
using TaleWorlds.InputSystem;

namespace CitadelRadialMenu.Config
{
    internal static class ConfigXml
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static XDocument Write(RadialConfig c)
        {
            var root = new XElement("CTLD_RadialMenu", new XAttribute("Version", RadialConfig.CurrentVersion));
            GeneralSettings g = c.General;
            root.Add(new XElement("General",
                Attr("EditorKey", g.EditorKey),
                Attr("EditorModifier", g.EditorModifier),
                Attr("ActionDelay", g.ActionDelay),
                Attr("CloseOnDeath", g.CloseOnDeath),
                Attr("PlaySounds", g.PlaySounds),
                Attr("ShowStartMessage", g.ShowStartMessage)));
            AppearanceSettings a = c.Appearance;
            root.Add(new XElement("Appearance",
                Attr("Scale", a.Scale),
                Attr("Opacity", a.Opacity),
                Attr("DimBackground", a.DimBackground),
                Attr("HighlightColor", a.HighlightColor),
                Attr("AccentColor", a.AccentColor),
                Attr("IconColor", a.IconColor),
                Attr("ShowLabels", a.ShowLabels),
                Attr("ShowTitle", a.ShowTitle),
                Attr("ShowHelp", a.ShowHelp)));
            var wheels = new XElement("Wheels");
            foreach (WheelConfig w in c.Wheels)
            {
                var we = new XElement("Wheel",
                    Attr("Id", w.Id),
                    Attr("Name", w.Name),
                    Attr("Key", w.Key),
                    Attr("Modifier", w.Modifier),
                    Attr("Mode", w.Mode),
                    Attr("Availability", w.Availability),
                    Attr("Enabled", w.Enabled),
                    Attr("SlotCount", w.SlotCount));
                foreach (SlotConfig s in w.Slots)
                {
                    var se = new XElement("Slot",
                        Attr("Label", s.Label),
                        Attr("Icon", s.Icon),
                        Attr("IconColor", s.IconColor),
                        Attr("Action", s.Action));
                    switch (s.Action)
                    {
                        case SlotAction.Keys:
                            se.Add(Attr("Repeat", s.Repeat));
                            foreach (KeyStep step in s.Steps)
                                se.Add(new XElement("Step", Attr("Keys", step.Keys), Attr("HoldMs", step.HoldMs), Attr("WaitMs", step.WaitMs)));
                            break;
                        case SlotAction.Chat:
                            se.Add(Attr("ChatChannel", s.ChatChannel));
                            se.Add(new XElement("ChatText", s.ChatText));
                            break;
                        case SlotAction.OpenWheel:
                            se.Add(Attr("TargetWheel", s.TargetWheel));
                            break;
                        case SlotAction.Order:
                            se.Add(Attr("Order", s.Order));
                            se.Add(Attr("OrderTarget", s.OrderTarget));
                            break;
                        case SlotAction.Console:
                            se.Add(Attr("ShowResult", s.ShowResult));
                            se.Add(new XElement("ConsoleCommand", s.ConsoleCommand));
                            break;
                        case SlotAction.Function:
                            se.Add(Attr("Function", s.Function));
                            break;
                    }
                    we.Add(se);
                }
                wheels.Add(we);
            }
            root.Add(wheels);
            return new XDocument(new XDeclaration("1.0", "utf-8", null), root);
        }

        public static RadialConfig Read(XDocument doc)
        {
            XElement root = doc.Root;
            if (root == null || (root.Name.LocalName != "CTLD_RadialMenu" && root.Name.LocalName != "CitadelRadialMenu"))
                throw new FormatException("Not a CITADEL: Radial Menu config.");
            var c = new RadialConfig();
            XElement g = root.Element("General");
            if (g != null)
            {
                c.General.EditorKey = GetEnum(g, "EditorKey", c.General.EditorKey);
                c.General.EditorModifier = GetEnum(g, "EditorModifier", c.General.EditorModifier);
                c.General.ActionDelay = GetFloat(g, "ActionDelay", c.General.ActionDelay);
                c.General.CloseOnDeath = GetBool(g, "CloseOnDeath", c.General.CloseOnDeath);
                c.General.PlaySounds = GetBool(g, "PlaySounds", c.General.PlaySounds);
                c.General.ShowStartMessage = GetBool(g, "ShowStartMessage", c.General.ShowStartMessage);
            }
            XElement a = root.Element("Appearance");
            if (a != null)
            {
                AppearanceSettings ap = c.Appearance;
                ap.Scale = GetFloat(a, "Scale", ap.Scale);
                ap.Opacity = GetFloat(a, "Opacity", ap.Opacity);
                ap.DimBackground = GetFloat(a, "DimBackground", ap.DimBackground);
                ap.HighlightColor = GetString(a, "HighlightColor", ap.HighlightColor);
                ap.AccentColor = GetString(a, "AccentColor", ap.AccentColor);
                ap.IconColor = GetString(a, "IconColor", ap.IconColor);
                ap.ShowLabels = GetBool(a, "ShowLabels", ap.ShowLabels);
                ap.ShowTitle = GetBool(a, "ShowTitle", ap.ShowTitle);
                ap.ShowHelp = GetBool(a, "ShowHelp", ap.ShowHelp);
            }
            XElement wheels = root.Element("Wheels");
            if (wheels != null)
            {
                foreach (XElement we in wheels.Elements("Wheel"))
                {
                    var w = new WheelConfig
                    {
                        Id = GetString(we, "Id", WheelConfig.NewId()),
                        Name = GetString(we, "Name", "Wheel"),
                        Key = GetEnum(we, "Key", InputKey.Invalid),
                        Modifier = GetEnum(we, "Modifier", KeyModifier.None),
                        Mode = GetEnum(we, "Mode", OpenMode.Toggle),
                        Availability = GetEnum(we, "Availability", Availability.Always),
                        Enabled = GetBool(we, "Enabled", true),
                        SlotCount = GetInt(we, "SlotCount", 8)
                    };
                    foreach (XElement se in we.Elements("Slot"))
                    {
                        var s = new SlotConfig
                        {
                            Label = GetString(se, "Label", ""),
                            Icon = GetString(se, "Icon", ""),
                            IconColor = GetString(se, "IconColor", ""),
                            Action = GetEnum(se, "Action", SlotAction.None),
                            Repeat = GetInt(se, "Repeat", 1),
                            ChatChannel = GetEnum(se, "ChatChannel", ChatChannel.All),
                            TargetWheel = GetString(se, "TargetWheel", ""),
                            ChatText = (string)se.Element("ChatText") ?? "",
                            Order = GetString(se, "Order", "charge"),
                            OrderTarget = GetEnum(se, "OrderTarget", OrderTarget.All),
                            ShowResult = GetBool(se, "ShowResult", true),
                            ConsoleCommand = (string)se.Element("ConsoleCommand") ?? "",
                            Function = GetEnum(se, "Function", GameFunction.SlowMotion)
                        };
                        foreach (XElement st in se.Elements("Step"))
                            s.Steps.Add(new KeyStep
                            {
                                Keys = GetString(st, "Keys", ""),
                                HoldMs = GetInt(st, "HoldMs", 60),
                                WaitMs = GetInt(st, "WaitMs", 80)
                            });
                        w.Slots.Add(s);
                    }
                    c.Wheels.Add(w);
                }
            }
            c.Normalize();
            return c;
        }

        private static XAttribute Attr(string name, object value)
        {
            string text;
            switch (value)
            {
                case float f:
                    text = f.ToString("0.###", Inv);
                    break;
                case bool b:
                    text = b ? "true" : "false";
                    break;
                case null:
                    text = "";
                    break;
                default:
                    text = Convert.ToString(value, Inv);
                    break;
            }
            return new XAttribute(name, text);
        }

        private static string GetString(XElement e, string name, string fallback)
        {
            XAttribute a = e.Attribute(name);
            return a != null ? a.Value : fallback;
        }

        private static int GetInt(XElement e, string name, int fallback)
        {
            XAttribute a = e.Attribute(name);
            return a != null && int.TryParse(a.Value, NumberStyles.Integer, Inv, out int v) ? v : fallback;
        }

        private static float GetFloat(XElement e, string name, float fallback)
        {
            XAttribute a = e.Attribute(name);
            return a != null && float.TryParse(a.Value, NumberStyles.Float, Inv, out float v) ? v : fallback;
        }

        private static bool GetBool(XElement e, string name, bool fallback)
        {
            XAttribute a = e.Attribute(name);
            return a != null && bool.TryParse(a.Value, out bool v) ? v : fallback;
        }

        private static T GetEnum<T>(XElement e, string name, T fallback) where T : struct
        {
            XAttribute a = e.Attribute(name);
            return a != null && Enum.TryParse(a.Value, true, out T v) ? v : fallback;
        }
    }
}
