using System.IO;
using System.Numerics;
using ImGuiNET;
using LibreLancer.Data.Schema.Save;
using LibreLancer.Data.Schema.Save;
using LibreLancer.ImUI;

namespace LancerEdit;

public class TextFileTab : EditorTab
{
    private ColorTextEdit colorTextEdit;
    private bool isThn;
    public TextFileTab(string filename, string text, bool isThn)
    {
        this.isThn = isThn;
        colorTextEdit = new();
        colorTextEdit.SetReadOnly(true);
        colorTextEdit.SetText(text);
        if(isThn)
            colorTextEdit.SetMode(ColorTextEditMode.Lua);

        DocumentName = Path.GetFileName(filename);
        Title = $"{DocumentName} (read-only)";
    }

    public override void Draw(double elapsed)
    {
        if(isThn)
            ImGui.Text("Load game data and re-open this file to use the Thn player.");
        colorTextEdit.Render("text-file");
    }
}
