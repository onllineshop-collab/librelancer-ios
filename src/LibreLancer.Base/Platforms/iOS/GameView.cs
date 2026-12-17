// MIT License - Copyright (c) Callum McGing
// This file is subject to the terms and conditions defined in
// LICENSE, which is part of this source code package

#if __IOS__
using System;
using CoreAnimation;
using CoreGraphics;
using Foundation;
using ObjCRuntime;
using UIKit;

namespace LibreLancer.Platforms;

/// <summary>
/// The UIView that owns the CAEAGLLayer drawable. Lives on the main thread and forwards touches
/// (and software keyboard text) to the game thread through UIKitGame's input queue.
/// </summary>
[Register("LLGameView")]
internal class GameView : UIView
{
    internal UIKitGame? Game;

    // Make CAEAGLLayer the backing layer of this view
    [Export("layerClass")]
    public static Class LayerClass() => new Class(typeof(CAEAGLLayer));

    public GameView(CGRect frame) : base(frame)
    {
        MultipleTouchEnabled = true;
        ContentScaleFactor = UIKitGame.RenderScale;
        BackgroundColor = UIColor.Black;
        var layer = (CAEAGLLayer)Layer;
        layer.Opaque = true;
        layer.ContentsScale = UIKitGame.RenderScale;
        layer.DrawableProperties = NSDictionary.FromObjectsAndKeys(
            new NSObject[]
            {
                NSNumber.FromBoolean(false), // kEAGLDrawablePropertyRetainedBacking: no (saves memory)
                new NSString("kEAGLColorFormatRGBA8")
            },
            new NSObject[]
            {
                new NSString("kEAGLDrawablePropertyRetainedBacking"),
                new NSString("kEAGLDrawablePropertyColorFormat")
            });
    }

    public override bool CanBecomeFirstResponder => true;

    public override void TouchesBegan(NSSet touches, UIEvent evt) => Dispatch(touches, 0);
    public override void TouchesMoved(NSSet touches, UIEvent evt) => Dispatch(touches, 1);
    public override void TouchesEnded(NSSet touches, UIEvent evt) => Dispatch(touches, 2);
    public override void TouchesCancelled(NSSet touches, UIEvent evt) => Dispatch(touches, 3);

    private void Dispatch(NSSet touches, int phase)
    {
        var game = Game;
        if (game == null)
            return;
        foreach (var t in touches.ToArray<UITouch>())
        {
            var loc = t.LocationInView(this);
            game.EnqueueTouch(t.Handle.Handle.ToInt64(), phase,
                (float)loc.X * UIKitGame.RenderScale,
                (float)loc.Y * UIKitGame.RenderScale);
        }
    }

    // ---- UIKeyInput: makes the software keyboard appear when the game enables text input ----

    [Export("hasText")]
    public bool HasText => true;

    [Export("insertText:")]
    public void InsertText(string text) => Game?.EnqueueText(text);

    [Export("deleteBackward")]
    public void DeleteBackward() => Game?.EnqueueBackspace();

    [Export("autocorrectionType")]
    public UITextAutocorrectionType AutocorrectionType => UITextAutocorrectionType.No;

    [Export("autocapitalizationType")]
    public UITextAutocapitalizationType AutocapitalizationType => UITextAutocapitalizationType.None;

    [Export("spellCheckingType")]
    public UITextSpellCheckingType SpellCheckingType => UITextSpellCheckingType.No;

    [Export("keyboardType")]
    public UIKeyboardType KeyboardType => UIKeyboardType.Default;

    [Export("returnKeyType")]
    public UIReturnKeyType ReturnKeyType => UIReturnKeyType.Default;
}
#endif
