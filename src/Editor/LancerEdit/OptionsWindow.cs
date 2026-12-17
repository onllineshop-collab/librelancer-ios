// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using LibreLancer;
using LibreLancer.ImUI;
using ImGuiNET;
using LancerEdit.ModelEditor;
using LibreLancer.ContentEdit;
using LibreLancer.Dialogs;
using LibreLancer.Graphics;

namespace LancerEdit
{
    public class OptionsWindow
    {
        private MainWindow win;
        private EditorConfiguration config;
        private RenderContext rstate;
        private ImGuiHelper guiHelper;

        static readonly string[] defaultFilters =
        {
            "Linear", "Bilinear", "Trilinear"
        };

        int[] aaLevels;
        string[] antialiasStrings =
        {
            "None",
            "SMAA Low",
            "SMAA Medium",
            "SMAA High",
            "SMAA Ultra",
            "2x MSAA",
            "4x MSAA",
            "8x MSAA",
            "16x MSAA",
            "32x MSAA"
        };
        string[] updateChannels = { "Stable", "Daily" };
        int cMsaa = 0;
        string[] filters;
        int[] anisotropyLevels;
        int cFilter = 2;
        private bool windowOpen = false;

        private static readonly DropdownOption[] camModesNormal = new[]
        {
            new DropdownOption("Arcball", Icons.Globe, CameraModes.Arcball),
            new DropdownOption("Walkthrough", Icons.StreetView, CameraModes.Walkthrough)
        };

        private string autodetectedPath;
        private bool autodetectedValid;

        public OptionsWindow(MainWindow win)
        {
            this.win = win;
            config = win.Config;
            rstate = win.RenderContext;
            guiHelper = win.guiHelper;
            autodetectedPath = Blender.AutodetectBlender();
            autodetectedValid = Blender.BlenderPathValid();

            var texturefilters = new List<string>(defaultFilters);
            if (win.RenderContext.MaxAnisotropy > 0)
            {
                anisotropyLevels = win.RenderContext.GetAnisotropyLevels();
                foreach (var lvl in anisotropyLevels)
                {
                    texturefilters.Add(string.Format("Anisotropic {0}x", lvl));
                }
            }

            var aa = new List<int>();
            for (int i = 0; i <= (int)win.RenderContext.MaxAntialias; i++)
            {
                aa.Add(i);
            }

            aaLevels = aa.ToArray();
            cMsaa = config.Antialias;

            filters = texturefilters.ToArray();
            cFilter = config.TextureFilter;
            SetTexFilter();
        }

        void SetTexFilter()
        {
            switch (cFilter)
            {
                case 0:
                    rstate.PreferredFilterLevel = TextureFiltering.Linear;
                    break;
                case 1:
                    rstate.PreferredFilterLevel = TextureFiltering.Bilinear;
                    break;
                case 2:
                    rstate.PreferredFilterLevel = TextureFiltering.Trilinear;
                    break;
                default:
                    rstate.AnisotropyLevel = anisotropyLevels[cFilter - 3];
                    rstate.PreferredFilterLevel = TextureFiltering.Anisotropic;
                    break;
            }
        }

        public void Show()
        {
            windowOpen = true;
        }

        Vector4 editCol;
        private EditorGradient editGrad = new();
        private bool editUseGrad;

        void EditorTab()
        {
            if (ImGui.BeginCombo("Vertical Tab Style", config.TabStyle == 1 ? "Icons Only" : "Icons and Text"))
            {
                if (ImGui.Selectable("Icons and Text"))
                    config.TabStyle = 0;
                if (ImGui.Selectable("Icons Only"))
                    config.TabStyle = 1;
                ImGui.EndCombo();
            }
            ImGuiExt.DropdownButton("Default Camera", ref config.DefaultCameraMode, camModesNormal);
            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();
            ImGui.Text("Default Camera");
            ImGuiExt.DropdownButton("Default View", ref config.DefaultRenderMode, ModelEditorTab.ViewModes);
            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();
            ImGui.Text("Default View");
            var pastC = cFilter;
            ImGui.Checkbox("Per-Pixel Lighting", ref config.PerPixelLighting);
            ImGui.Combo("Texture Filter", ref cFilter, filters, filters.Length);
            if (cFilter != pastC)
            {
                SetTexFilter();
                config.TextureFilter = cFilter;
            }

            ImGui.Combo("Antialiasing", ref cMsaa, antialiasStrings, Math.Min(aaLevels.Length, antialiasStrings.Length));
            config.Antialias = aaLevels[cMsaa];
            ImGui.Checkbox("View Buttons", ref config.ViewButtons);
            ImGui.Checkbox("Pause When Unfocused", ref config.PauseWhenUnfocused);
            if (GradientButton("Viewport Background", config.Background, config.BackgroundGradient,
                    new Vector2(22 * ImGuiHelper.Scale), config.UseBackgroundGradient))
            {
                ImGui.OpenPopup("Viewport Background");
                editCol = config.Background;
                editGrad = config.BackgroundGradient.MakeCopy();
                editUseGrad = config.UseBackgroundGradient;
            }

            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();
            ImGui.Text("Viewport Background");
            bool wOpen = true;
            ImGui.SetNextWindowSize(new Vector2(300 * ImGuiHelper.Scale), ImGuiCond.FirstUseEver);
            if (ImGui.BeginPopupModal("Viewport Background", ref wOpen))
            {
                ImGui.Checkbox("Gradient", ref editUseGrad);
                if (!editUseGrad)
                {
                    ImGui.ColorPicker4(editUseGrad ? "Top###a" : "###a", ref editCol, ImGuiColorEditFlags.NoAlpha);
                }
                else
                {
                    int delIdx = -1;
                    var prevSz = MathHelper.Clamp(ImGui.GetContentRegionAvail().X,
                        10 * ImGuiHelper.Scale, 200 * ImGuiHelper.Scale);
                    var pos = ImGui.GetCursorScreenPos();
                    ImGui.Dummy(new Vector2(prevSz));
                    var dlist = ImGui.GetWindowDrawList();
                    DrawGradient(dlist, pos, pos + new Vector2(prevSz), editGrad);
                    if (ImGui.BeginTable("colors", editGrad.Stops.Count > 1 ? 3 : 2,
                            ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.SizingFixedFit |
                            ImGuiTableFlags.NoPadOuterX))
                    {
                        ImGui.TableSetupColumn("Position", ImGuiTableColumnFlags.WidthStretch);
                        ImGui.TableSetupColumn("Color", ImGuiTableColumnFlags.WidthStretch);
                        if (editGrad.Stops.Count > 1)
                            ImGui.TableSetupColumn("##", ImGuiTableColumnFlags.WidthFixed);
                        for (int j = 0; j < editGrad.Stops.Count; j++)
                        {
                            ImGui.PushID(j);
                            var idx = j; // capture variable
                            ImGui.TableNextRow();
                            var val = editGrad.Stops[idx].Color;
                            ImGui.TableSetBgColor(ImGuiTableBgTarget.RowBg0, (VertexDiffuse)new Vector4(val.R, val.G, val.B, 1));
                            ImGui.TableNextColumn();
                            ImGui.SetNextItemWidth(-1);
                            ImGui.InputFloat("##time", ref editGrad.Stops[j].Position);
                            ImGui.TableNextColumn();
                            ImGui.SetNextItemWidth(-1);
                            ImGui.ColorEdit3("##input", ref Unsafe.As<Color3f, Vector3>(ref editGrad.Stops[j].Color));
                            if (editGrad.Stops.Count > 1)
                            {
                                ImGui.TableNextColumn();
                                if (ImGui.Button($"{Icons.TrashAlt}"))
                                {
                                    delIdx = idx;
                                }
                            }
                            ImGui.PopID();
                        }
                        ImGui.TableHeadersRow();
                        ImGui.EndTable();
                    }
                    if (delIdx != -1)
                    {
                        editGrad.Stops.RemoveAt(delIdx);
                    }

                    if (ImGui.Button("Add Stop"))
                    {
                        var newPos = editGrad.Stops.Count == 0 ? 0 : editGrad.Stops.Max(x => x.Position);
                        editGrad.Stops.Add(new() { Position = newPos });
                    }
                }

                if (ImGui.Button("OK"))
                {
                    config.Background = new Color4(editCol.X, editCol.Y, editCol.Z, 1);
                    config.BackgroundGradient = editGrad;
                    config.UseBackgroundGradient = editUseGrad;
                    ImGui.CloseCurrentPopup();
                }

                ImGui.SameLine();
                if (ImGui.Button("Default"))
                {
                    var def = Color4.CornflowerBlue * new Color4(0.3f, 0.3f, 0.3f, 1f);
                    editCol = def;
                    editGrad = new EditorGradient() { Stops = [default] };
                    editUseGrad = false;
                }

                ImGui.SameLine();
                if (ImGui.Button("Cancel")) ImGui.CloseCurrentPopup();
                ImGui.EndPopup();
            }

            if (ImGui.ColorButton("Grid Color", config.GridColor, ImGuiColorEditFlags.NoAlpha,
                    new Vector2(22 * ImGuiHelper.Scale)))
            {
                ImGui.OpenPopup("Grid Color");
                editCol = config.GridColor;
            }

            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();
            ImGui.Text("Grid Color");
            wOpen = true;
            if (ImGui.BeginPopupModal("Grid Color",  ref wOpen, ImGuiWindowFlags.AlwaysAutoResize))
            {
                ImGui.ColorPicker4("###a", ref editCol, ImGuiColorEditFlags.AlphaBar);
                if (ImGui.Button("OK"))
                {
                    config.GridColor = new Color4(editCol.X, editCol.Y, editCol.Z, editCol.W);
                    ImGui.CloseCurrentPopup();
                }

                ImGui.SameLine();
                if (ImGui.Button("Default"))
                {
                    var def = Color4.CornflowerBlue;
                    editCol = new Vector4(def.R, def.G, def.B, 1) * new Vector4(0.5f, 0.5f, 0.5f, 1);
                    editUseGrad = false;
                }

                ImGui.EndPopup();
            }

            ImGui.AlignTextToFramePadding();
            ImGui.Text("Ui Scale");
            ImGui.SameLine();
            ImGui.SliderFloat("##uiscale", ref config.UiScale, 1, 2.5f);
            if (!ImGui.IsItemActive())
            {
                ImGuiHelper.UserScale = config.UiScale;
            }
            if (Platform.RunningOS == OS.Windows && ImGui.Button("Set File Assocations"))
            {
                Win32Integration.FileTypes();
            }

            ImGui.AlignTextToFramePadding();
            ImGui.Text("Auto Load Path");
            ImGui.SameLine();
            ImGui.InputText("##autoloadPath", ref config.AutoLoadPath, 255, ImGuiInputTextFlags.ReadOnly);
            ImGui.SameLine();
            if (ImGui.Button("Browse##autoloadPath"))
            {
                FileDialog.ChooseFolder((path) =>
                {
                    if (!GameConfig.CheckFLDirectory(path))
                    {
                        win.ErrorDialog("The provided path was not a valid Freelancer installation.");
                        return;
                    }

                    config.AutoLoadPath = path;
                });
            }
            ImGui.SameLine();
            if (ImGui.Button($"{Icons.TrashAlt}"))
                config.AutoLoadPath = "";

            guiHelper.PauseWhenUnfocused = config.PauseWhenUnfocused;
        }

        static void DrawGradient(ImDrawListPtr dlist, Vector2 min, Vector2 max, EditorGradient grad)
        {
            if (grad.Stops.Count == 0)
                return;
            var height = max.Y - min.Y;
            dlist.AddRectFilled(min, max, (VertexDiffuse)(new Color4(grad.Stops[^1].Color, 1f)));
            if (grad.Stops[0].Position > 0)
            {
                var h = min.Y + (grad.Stops[0].Position) * height;
                dlist.AddRectFilled(min, new(max.X, h), (VertexDiffuse)(new Color4(grad.Stops[0].Color, 1f)));
            }
            for (int i = 0; i < grad.Stops.Count - 1; i++)
            {
                var sTop = grad.Stops[i];
                var sBtm = grad.Stops[i + 1];
                var y1 = min.Y + (height * sTop.Position);
                var y2 = min.Y + (height * sBtm.Position);
                ImGuiHelper.DrawVerticalGradient(
                    dlist,
                    new(min.X, y1),
                    new(max.X, y2),
                    (VertexDiffuse)(new Color4(sTop.Color, 1)),
                    (VertexDiffuse)(new Color4(sBtm.Color, 1)),
                    EasingTypes.Linear);
            }
        }

        static bool GradientButton(string id, Color4 colA, EditorGradient grad, Vector2 size, bool useGradient)
        {
            if (!useGradient)
                return ImGui.ColorButton(id, colA, ImGuiColorEditFlags.NoAlpha, size);
            var retval = ImGui.InvisibleButton(id, size);
            var min = ImGui.GetItemRectMin();
            var max = ImGui.GetItemRectMax();
            var dlist = ImGui.GetWindowDrawList();
            DrawGradient(dlist, min, max, grad);
            var b = ImGui.IsItemHovered() ? ImGui.GetColorU32(ImGuiCol.ButtonHovered) : ImGui.GetColorU32(ImGuiCol.Border);
            dlist.AddRect(min, max, b);
            return retval;
        }


        void ImportExportTab()
        {
            ImGui.AlignTextToFramePadding();
            ImGui.Text("Blender Path: ");
            ImGui.SameLine();
            string p = config.BlenderPath ?? "";
            ImGui.InputText("##blenderpath", ref p, 1024);
            if (p != config.BlenderPath)
                config.BlenderPath = p;
            ImGui.SameLine();
            if (ImGui.Button(".."))
                FileDialog.Open(path => config.BlenderPath = path);
            ImGui.SameLine();
            if (ImGui.Button("Check"))
            {
                var res = Blender.BlenderPathValid(config.BlenderPath);
                win.Popups.MessageBox("Blender", res
                ? "Blender path is valid. You may need to re-open model editors if this path has changed."
                : "Blender not detected at the specified path.");
            }
            ImGui.BeginDisabled(true);
            if (!string.IsNullOrWhiteSpace(autodetectedPath)) {
                ImGui.Text($"Blender was detected at '{autodetectedPath}'");
                if (!string.IsNullOrWhiteSpace(config.BlenderPath)) {
                    ImGui.Text("But importer will use specified path");
                }
                if (!autodetectedValid) {
                    ImGui.TextColored(Color4.DarkRed, "Autodetect Blender test run failed");
                }
            }
            else
            {
                ImGui.Text("Blender was not autodetected");
            }
            ImGui.EndDisabled();
            ImGui.Checkbox("Enable Collada (Not recommended)", ref config.ColladaVisible);
            ImGui.SetItemTooltip("Collada is not well supported by modelling programs, use GLB when possible");
        }

        void SystemViewerTab()
        {
            ImGui.AlignTextToFramePadding();
            ImGui.Text("Render Distance: ");
            ImGui.SameLine();
            ImGui.SliderFloat("##lodmultiplier", ref config.LodMultiplier, 1.0f, 8.0f);
            ImGuiExt.DropdownButton("Default Camera", ref config.DefaultSysEditCameraMode, camModesNormal);
            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();
            ImGui.Text("Default Camera");
        }

        void UpdateTab()
        {
            int index = 0;
            for (int i = 0; i < updateChannels.Length; i++) {
                if (updateChannels[i].Equals(config.UpdateChannel, StringComparison.OrdinalIgnoreCase)) {
                    index = i;
                    break;
                }
            }
            ImGui.Combo("Channel", ref index, updateChannels, updateChannels.Length);
            config.UpdateChannel = updateChannels[index].ToLowerInvariant();
            win.Updater.Config.Channel = config.UpdateChannel;
        }

        public void Draw()
        {
            if (windowOpen)
            {
                ImGui.Begin("Options", ref windowOpen, ImGuiWindowFlags.AlwaysAutoResize);
                if (ImGui.BeginTabBar("##tabs", ImGuiTabBarFlags.NoCloseWithMiddleMouseButton))
                {
                    if (ImGui.BeginTabItem("Editor"))
                    {
                        EditorTab();
                        ImGui.EndTabItem();
                    }

                    if (ImGui.BeginTabItem("Import/Export"))
                    {
                        ImportExportTab();
                        ImGui.EndTabItem();
                    }

                    if (ImGui.BeginTabItem("System Viewer"))
                    {
                        SystemViewerTab();
                        ImGui.EndTabItem();
                    }

                    if (win.Updater.Enabled && ImGui.BeginTabItem("Updates"))
                    {
                        UpdateTab();
                        ImGui.EndTabItem();
                    }

                    ImGui.EndTabBar();
                }

                ImGui.End();
            }
        }
    }
}
