// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

#if __IOS__
using System;
using CoreGraphics;
using UIKit;

namespace LibreLancer.Platforms;

/// <summary>
/// A small semi-transparent strip of virtual keys for the touch-only iPad. It only injects raw
/// key codes; what they do is decided by the game's normal key bindings. Toggle with the "Keys"
/// button in the top-right corner.
/// </summary>
internal sealed class UIKitOverlay
{
    private static readonly (string Label, Keys Key)[] KeyList =
    {
        ("Esc", Keys.Escape), ("Tab", Keys.Tab), ("Ret", Keys.Enter), ("Spc", Keys.Space),
        ("W", Keys.W), ("S", Keys.S), ("A", Keys.A), ("D", Keys.D), ("Q", Keys.Q), ("E", Keys.E),
        ("F", Keys.F), ("R", Keys.R), ("T", Keys.T), ("G", Keys.G), ("M", Keys.M), ("L", Keys.L),
        ("F1", Keys.F1), ("Shift", Keys.LeftShift),
    };

    private readonly UIButton[] buttons;
    private readonly UIButton toggle;
    private bool visible = true;

    public UIKitOverlay(GameView view)
    {
        var bounds = view.Bounds;
        buttons = new UIButton[KeyList.Length];
        const float w = 44, h = 36, gap = 4;
        var totalW = KeyList.Length * w + (KeyList.Length - 1) * gap;
        var x0 = (float)(bounds.Width - totalW) / 2f;
        var y = (float)bounds.Height - h - 6f;
        for (int i = 0; i < KeyList.Length; i++)
        {
            var key = KeyList[i].Key;
            var b = MakeButton(KeyList[i].Label, new CGRect(x0 + i * (w + gap), y, w, h));
            b.AddTarget((s, e) => Send(key, true), UIControlEvent.TouchDown);
            b.AddTarget((s, e) => Send(key, false), UIControlEvent.TouchUpInside);
            b.AddTarget((s, e) => Send(key, false), UIControlEvent.TouchUpOutside);
            b.AddTarget((s, e) => Send(key, false), UIControlEvent.TouchCancel);
            buttons[i] = b;
            view.AddSubview(b);
        }

        toggle = MakeButton("Keys", new CGRect((float)bounds.Width - 62, 8, 54, 30));
        toggle.AddTarget((s, e) => SetVisible(!visible), UIControlEvent.TouchUpInside);
        view.AddSubview(toggle);
    }

    public void SetVisible(bool show)
    {
        visible = show;
        foreach (var b in buttons)
            b.Hidden = !show;
    }

    private static UIButton MakeButton(string label, CGRect frame)
    {
        var b = UIButton.FromType(UIButtonType.System);
        b.Frame = frame;
        b.SetTitle(label, UIControlState.Normal);
        b.SetTitleColor(UIColor.White, UIControlState.Normal);
        b.BackgroundColor = UIColor.FromRGBA(0, 0, 0, 130);
        b.Alpha = 0.7f;
        b.TitleLabel.Font = UIFont.SystemFontOfSize(14);
        b.Layer.CornerRadius = 6;
        b.ClipsToBounds = true;
        return b;
    }

    private static void Send(Keys key, bool down)
    {
        UIKitHost.View?.Game?.EnqueueKey(key, down);
    }
}
#endif
