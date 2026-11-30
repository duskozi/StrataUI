using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Strata.Gallery.Pages;

public partial class InputsPage : UserControl
{
    public InputsPage()
    {
        AvaloniaXamlLoader.Load(this);
        DataValidationErrors.SetError(this.GetControl<TextBox>("ErrorBox"), new ArgumentException("Must be zero or more"));
        this.GetControl<AutoCompleteBox>("ComponentSearch").ItemsSource = new[]
        {
            "Anim", "Audio listener", "Button", "Camera", "Collision", "Element", "Layout group",
            "Light", "Model", "Particle system", "Render", "Rigid body", "Screen", "Script", "Sound", "Sprite",
        };
    }
}
