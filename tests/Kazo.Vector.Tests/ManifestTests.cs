using Kazo.Os.App.Abstractions;

namespace Kazo.Vector.Tests;

/// <summary>The app's manifest class, the source of the generated manifest.json (doc/en/plan.md, decision 1).</summary>
public sealed class ManifestTests
{
    private readonly VectorApp _app = new();

    [Fact]
    public void The_app_is_the_Kazo_Vector_window_app()
    {
        Assert.Equal("ca.kazo.vector", _app.Id);
        Assert.Equal("Kazo Vector", _app.Name);
        Assert.Equal("pub.kazo", _app.PublisherId);
        Assert.Equal("graphics", _app.Category);
        Assert.Equal(AppKind.Window, _app.Kind);
        Assert.Equal(typeof(VectorWindow), _app.EntryPoint);
    }

    [Fact]
    public void Several_windows_can_run_at_once()
    {
        Assert.False(_app.SingleInstancePerUser);
    }

    [Fact]
    public void The_window_opens_at_1280_by_820_and_keeps_VectorCraft_minimum()
    {
        WindowOptions window = Assert.IsType<WindowOptions>(_app.Window);
        Assert.Equal(1280, window.DefaultWidth);
        Assert.Equal(820, window.DefaultHeight);
        // 800 × 500 of content (VectorCraft's desktop minimum), plus the borders and the title bar.
        Assert.Equal(802, window.MinWidth);
        Assert.Equal(540, window.MinHeight);
    }

    [Fact]
    public void The_window_restarts_to_change_screen_because_moving_it_reloads_VectorCraft()
    {
        // Kazo OS ADR 0295: another screen or the computer's desktop is another document, where the
        // iframe would reload, so Kazo OS warns, closes the app and starts it again there.
        WindowOptions window = Assert.IsType<WindowOptions>(_app.Window);
        Assert.True(window.CanChangeScreen);
        Assert.Equal(WindowScreenChange.Restart, window.ScreenChange);
    }

    [Fact]
    public void The_icon_is_declared_as_the_app_icon()
    {
        Assert.Equal(["icons/app.svg"], _app.Icons);
        AssetManifest icon = Assert.Single(_app.Assets, asset => asset.Role == "app-icon");
        Assert.Equal("icons/app.svg", icon.Path);
    }

    [Fact]
    public void Every_default_format_has_a_declared_document_icon()
    {
        // Kazo OS ADR 0293: the File Explorer shows the handler's icon, an image the app declares.
        FileHandler[] editable = [.. _app.FileHandlers.Where(handler => handler.Actions.Contains("edit"))];
        Assert.NotEmpty(editable);
        foreach (FileHandler handler in editable)
        {
            Assert.NotNull(handler.Icon);
            AssetManifest asset = Assert.Single(_app.Assets, asset => asset.Path == handler.Icon);
            Assert.Equal(AssetKind.Image, asset.Kind);
            Assert.Equal("file-icon", asset.Role);
            Assert.True(File.Exists(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "Kazo.Vector", "wwwroot", handler.Icon)), handler.Icon);
        }

        Assert.DoesNotContain(_app.FileHandlers, handler => !handler.Actions.Contains("edit") && handler.Icon is not null);
    }

    [Fact]
    public void The_app_asks_for_the_capabilities_of_Kazo_Photo()
    {
        Assert.Equal(
            [
                AppCapabilities.DialogFileOpen,
                AppCapabilities.DialogFileSave,
                AppCapabilities.FileSystemUserHomeRead,
                AppCapabilities.FileSystemUserHomeWrite,
                AppCapabilities.FileSystemPrivateRead,
                AppCapabilities.FileSystemPrivateWrite,
                AppCapabilities.AppsLaunch,
            ],
            _app.Capabilities);
    }

    [Fact]
    public void The_file_handlers_are_the_formats_of_question_Q2()
    {
        Assert.Equal(Documents.VectorFormats.FileHandlers, _app.FileHandlers);
    }
}
