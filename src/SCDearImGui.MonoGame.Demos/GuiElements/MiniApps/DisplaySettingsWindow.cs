using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Diagnostics;
using System.Linq;
using static ImGuiNET.ImGui;
using static SCDearImGui.MonoGame.Demos.GuiElements.GuiElementHelpers;

namespace SCDearImGui.MonoGame.Demos.GuiElements.MiniApps;

class DisplaySettingsWindow
{
    private static readonly TimeSpan UiScaleDebounceDuration = TimeSpan.FromSeconds(0.5);

    public bool IsOpen;

    private readonly GameWindow window;
    private readonly GraphicsDeviceManager graphicsDeviceManager;
    private readonly DisplayMode[] displayModes;
    private readonly string[] displayModeDescriptions;
    private readonly ImGuiRenderer guiRenderer;
    private readonly Stopwatch guiScaleDebouncer = new();

    private int displayModeIndex;
    private bool isFullScreen;
    private bool isHardwareModeSwitch;
    private bool isMSAA;
    private bool isVSync;
    private float uiScale = 1f;

    public DisplaySettingsWindow(GameWindow window, GraphicsDeviceManager graphicsDeviceManager, ImGuiRenderer guiRenderer, bool isOpen = false)
    {
        this.IsOpen = isOpen;

        this.window = window;
        this.graphicsDeviceManager = graphicsDeviceManager;
        this.guiRenderer = guiRenderer;
        this.displayModes = [.. graphicsDeviceManager.GraphicsDevice.Adapter.SupportedDisplayModes];
        this.displayModeDescriptions = [.. displayModes.Select(a => $"{a.Width}x{a.Height} ({MakeAspectRatioString(a)})")];
        this.displayModeIndex = Array.FindIndex(
            displayModes,
            dm => dm.Width == graphicsDeviceManager.GraphicsDevice.PresentationParameters.BackBufferWidth && dm.Height == graphicsDeviceManager.GraphicsDevice.PresentationParameters.BackBufferHeight);
        this.isFullScreen = graphicsDeviceManager.IsFullScreen;
        this.isHardwareModeSwitch = graphicsDeviceManager.HardwareModeSwitch;
        this.isVSync = graphicsDeviceManager.SynchronizeWithVerticalRetrace;
    }

    public void PreUpdate()
    {
        if (guiScaleDebouncer.IsRunning && guiScaleDebouncer.Elapsed > UiScaleDebounceDuration)
        {
            guiRenderer.ApplyStyleAndFonts(uiScale);
            guiScaleDebouncer.Reset();
        }
    }

    public void Update()
    {
        if (!IsOpen) return;

        SetNextWindowSize(new(300, 220), ImGuiCond.FirstUseEver);
        SetNextWindowPos(new(10, 140), ImGuiCond.FirstUseEver);

        if (!Begin("Example: Display Settings", ref IsOpen, ImGuiWindowFlags.NoCollapse))
        {
            End();
            return;
        }

        SeparatorText("Display Settings");

        // When switching to fullscreen and HardwareModeSwitch is false, back buffer size seems to get forcibly reset back to display mode resolution.
        // This would be fine(-ish), except that it seems to happen at some point after the ApplyChanges call completes, making it difficult to 
        // respond to (by setting displayModeIndex) here, except to check every update, which is what we do here.
        // Doing this also has the nice side effect of unselecting any entry when not fullscreen and using an arbitrary window size, which is nice and intuitive, IMO.
        this.displayModeIndex = Array.FindIndex(
            displayModes,
            dm => dm.Width == graphicsDeviceManager.GraphicsDevice.PresentationParameters.BackBufferWidth && dm.Height == graphicsDeviceManager.GraphicsDevice.PresentationParameters.BackBufferHeight);

        if (Combo("Display Size", ref displayModeIndex, displayModeDescriptions, displayModeDescriptions.Length) && displayModeIndex > -1)
        {
            graphicsDeviceManager.PreferredBackBufferWidth = displayModes[displayModeIndex].Width;
            graphicsDeviceManager.PreferredBackBufferHeight = displayModes[displayModeIndex].Height;
            graphicsDeviceManager.PreferredBackBufferFormat = displayModes[displayModeIndex].Format;
            graphicsDeviceManager.ApplyChanges();
        }

        if (Checkbox("Fullscreen", ref isFullScreen))
        {
            graphicsDeviceManager.IsFullScreen = isFullScreen;
            graphicsDeviceManager.ApplyChanges();
        }

        if (Checkbox("Hardware Mode Switch", ref isHardwareModeSwitch))
        {
            graphicsDeviceManager.HardwareModeSwitch = isHardwareModeSwitch;
            graphicsDeviceManager.ApplyChanges();
        }

        if (Checkbox("Prefer Multi-sampling", ref isMSAA))
        {
            graphicsDeviceManager.PreferMultiSampling = isMSAA;
            graphicsDeviceManager.ApplyChanges();
        }

        if (Checkbox("Synchronise with Vertical Retrace", ref isVSync))
        {
            graphicsDeviceManager.SynchronizeWithVerticalRetrace = isVSync;
            graphicsDeviceManager.ApplyChanges();
        }

        SeparatorText("GUI Settings");

        if (SliderFloat("GUI Scale", ref uiScale, 0.5f, 2.0f, "%.2f"))
        {
            // Scaling the UI involves reloading fonts. We don't want to do this
            // *too* much (e.g. for every tick along the slider), so we debounce.
            // That is, we use a timer to make sure we only actually change the scale
            // (in PreUpdate - has to happen outside of a frame) if the slider value
            // hasn't changed for a couple of seconds.
            guiScaleDebouncer.Restart();
        }

        var speed = guiRenderer.MouseWheelVScale;
        if (SliderFloat("GUI Mouse Wheel V Scaling", ref speed, 1f / 400, 1f / 40))
        {
            guiRenderer.MouseWheelVScale = speed;
        }

        speed = guiRenderer.MouseWheelHScale;
        if (SliderFloat("GUI Mouse Wheel H Scaling", ref speed, 1f / 400, 1f / 40))
        {
            guiRenderer.MouseWheelHScale = speed;
        }

        SeparatorText("Info");

        if (CollapsingHeader("Display Info"))
        {
            Text($"Window Screen Device Name: {window.ScreenDeviceName}");
            Text($"Window Position X,Y: {window.Position.X},{window.Position.Y}");
            Text($"Window ClientBounds L - R: {window.ClientBounds.Left} - {window.ClientBounds.Right}");
            Text($"Window ClientBounds T - B: {window.ClientBounds.Top} - {window.ClientBounds.Bottom}");
            Text($"GDM Preferred Back Buffer WxH: {graphicsDeviceManager.PreferredBackBufferWidth}x{graphicsDeviceManager.PreferredBackBufferHeight}");
            Text($"GD Adapter Name: {graphicsDeviceManager.GraphicsDevice.Adapter.DeviceName}");
            Text($"GD Display Mode WxH: {graphicsDeviceManager.GraphicsDevice.DisplayMode.Width}x{graphicsDeviceManager.GraphicsDevice.DisplayMode.Height}");
            Text($"GD Presentation Parameters Back Buffer WxH: {graphicsDeviceManager.GraphicsDevice.PresentationParameters.BackBufferWidth}x{graphicsDeviceManager.GraphicsDevice.PresentationParameters.BackBufferHeight}");
            Text($"GD Viewport X,Y: {graphicsDeviceManager.GraphicsDevice.Viewport.X},{graphicsDeviceManager.GraphicsDevice.Viewport.Y}");
            Text($"GD Viewport WxH: {graphicsDeviceManager.GraphicsDevice.Viewport.Width}x{graphicsDeviceManager.GraphicsDevice.Viewport.Height}");
            Text($"ImGui Window Viewport Size X,Y: {GetWindowViewport().Size.X},{GetWindowViewport().Size.Y}");
        }

        foreach (var adapter in GraphicsAdapter.Adapters)
        {
            if (CollapsingHeader($"Adapter Info: {adapter.DeviceName} ({adapter.DeviceId})"))
            {
                Text($"Is Default: {adapter.IsDefaultAdapter}");
                Text($"Description: {adapter.Description}");
                Text($"Current Display Mode: {adapter.CurrentDisplayMode}");
                Text($"VendorId: {adapter.VendorId}");

                Text("Supported Display Modes:");
                foreach (var dm in adapter.SupportedDisplayModes)
                {
                    Text($"{dm.Width} x {dm.Height}, {dm.Format}");
                }
            }
        }

        End();
    }

    private string MakeAspectRatioString(DisplayMode displayMode)
    {
        var a = displayMode.Width;
        var b = displayMode.Height;

        while (b != 0)
        {
            var r = a % b;
            a = b;
            b = r;
        }

        return $"{displayMode.Width / a}:{displayMode.Height / a}";
    }
}
