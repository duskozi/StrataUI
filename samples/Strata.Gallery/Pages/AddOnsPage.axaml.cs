using System.Collections.ObjectModel;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Strata.Gallery.Pages;

/// <summary>A row in the sample asset grid.</summary>
public sealed class Asset(string name, string kind, int sizeKb, bool preload)
{
    public string Name { get; set; } = name;
    public string Kind { get; set; } = kind;
    public int SizeKb { get; set; } = sizeKb;
    public bool Preload { get; set; } = preload;
}

public partial class AddOnsPage : UserControl
{
    public AddOnsPage()
    {
        AvaloniaXamlLoader.Load(this);

        var assets = new ObservableCollection<Asset>
        {
            new("player.glb", "Model", 1840, true),
            new("crate.glb", "Model", 312, true),
            new("hero_diffuse.png", "Texture", 8192, false),
            new("hero_normal.png", "Texture", 4096, false),
            new("ui_atlas.png", "Texture", 640, true),
            new("player.js", "Script", 18, true),
            new("camera-orbit.js", "Script", 6, true),
            new("footsteps.ogg", "Audio", 220, false),
        };
        var view = new DataGridCollectionView(assets);
        view.GroupDescriptions.Add(new DataGridPathGroupDescription(nameof(Asset.Kind)));
        this.GetControl<DataGrid>("Grid").ItemsSource = view;
    }
}
