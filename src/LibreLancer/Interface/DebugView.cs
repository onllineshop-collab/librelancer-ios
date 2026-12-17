// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Collections.Generic;
using System.Numerics;
using ImGuiNET;
using LibreLancer.ImUI;
using LibreLancer.Missions;
using LibreLancer.Render;
using LibreLancer.World;

namespace LibreLancer.Interface
{
    public class DebugView
    {
        private FreelancerGame game;
        private ImGuiHelper? igrender;

        public DebugView(FreelancerGame game)
        {
            this.game = game;
        }

        /// <summary>Set to false on platforms without the cimgui native library (iOS)</summary>
        public static bool Available { get; set; } = true;

        public bool Enabled = false;
        public bool CaptureMouse = false;

        public void MissionWindow(MissionRuntime.TriggerInfo[]? triggers)
        {
            if (triggers == null)
            {
                return;
            }

            var fsize = ImGui.GetFrameHeightWithSpacing();

            ImGui.SetNextWindowSize(new Vector2(600, 500), ImGuiCond.FirstUseEver);
            ImGui.Begin("Triggers");
            int i = 0;
            foreach (var t in triggers)
            {
                float height = fsize * 3 + (t.Conditions.Count * fsize) + (t.Actions.Count * fsize);
                ImGui.BeginChild($"{t.Name};{i++}", new Vector2(-1, height), ImGuiChildFlags.Borders);
                ImGui.PushFont(ImGuiHelper.SystemMonospace, 0);
                ImGui.Text(t.Name);
                ImGui.PopFont();
                ImGui.Text("Conditions");
                ImGui.Separator();
                for(int j = 0; j < t.Conditions.Count; j++)
                {
                    if(t.Satisfied[j])
                        ImGui.TextColored(Color4.Green, t.Conditions[j]);
                    else
                        ImGui.Text(t.Conditions[j]);
                }

                ImGui.Separator();
                ImGui.Text("Actions");
                ImGui.Separator();
                foreach (var a in t.Actions)
                    ImGui.Text(a);
                ImGui.EndChild();
            }

            ImGui.End();
        }

        private ObjectRenderer? lastHighlight = null;
        private bool lastAmbient;
        private bool lastDynamic;

        public void ObjectsWindow(IReadOnlyCollection<GameObject> objects, ref GameObject? selected)
        {
            if(selected != null && (selected.Flags & GameObjectFlags.Exists) == 0)
            {
                selected = null;
            }
            ImGui.SetNextWindowSize(new Vector2(300, 500), ImGuiCond.FirstUseEver);
            ImGui.Begin("Objects");
            ObjectRenderer? toHighlight = null;
            foreach (var obj in objects)
            {
                if (ImGui.Selectable(obj.ToString()))
                {
                    selected = obj;
                }
                if (ImGui.IsItemHovered() && obj.RenderComponent != null)
                {
                    toHighlight = obj.RenderComponent;
                }
            }

            if (toHighlight != lastHighlight)
            {
                if (lastHighlight != null)
                {
                    lastHighlight.LitAmbient = lastAmbient;
                    lastHighlight.LitDynamic = lastDynamic;
                    if (lastHighlight is ParticleEffectRenderer pren)
                    {
                        pren.DrawBounds = false;
                    }
                }

                if (toHighlight != null)
                {
                    lastAmbient = toHighlight.LitAmbient;
                    lastDynamic = toHighlight.LitDynamic;
                    toHighlight.LitAmbient = false;
                    toHighlight.LitDynamic = false;
                    if (toHighlight is ParticleEffectRenderer pren)
                    {
                        pren.DrawBounds = true;
                    }
                }

                lastHighlight = toHighlight;
            }

            ImGui.End();

            if (selected == null)
                return;
            ImGui.SetNextWindowSize(new Vector2(300, 500), ImGuiCond.FirstUseEver);
            ImGui.Begin("Selected");
            ImGui.Text(selected.ToString());
            ImGui.Text(selected.Transform.ToString());
            bool visible = (selected.Flags & GameObjectFlags.Hidden) == 0;
            ImGui.Checkbox("Visible", ref visible);
            if (visible)
                selected.Flags &= ~GameObjectFlags.Hidden;
            else
                selected.Flags |= GameObjectFlags.Hidden;
            ImGui.End();
        }

        public void Draw(double elapsed, Action? debugWindow = null, Action? otherWindows = null)
        {
            if (Enabled && !Available)
            {
                Enabled = false;
            }
            if (Enabled)
            {
                // Created lazily: constructing ImGuiHelper loads the native cimgui library
                igrender ??= new ImGuiHelper(game, 1f)
                {
                    SetCursor = false,
                    HandleKeyboard = false
                };
                igrender.NewFrame(elapsed);
                ImGui.PushFont(ImGuiHelper.Roboto, 0);
                ImGui.Begin("Debug");
                ImGui.Text($"FPS: {game.RenderFrequency:F2}");
                debugWindow?.Invoke();
                CaptureMouse = ImGui.IsWindowHovered();
                ImGui.End();
                otherWindows?.Invoke();
                ImGui.PopFont();
                igrender.Render(game.RenderContext);
            }
            else
            {
                CaptureMouse = false;
            }
        }
    }
}
