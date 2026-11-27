using System.Globalization;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Shapes;

namespace FitTreino.Views;

public static class UiKit
{
    // Paleta: "ficha de academia" — cinza-aço claro, papel branco, grafite,
    // e o azul da anilha de 20 kg como cor de ação.
    public static readonly Color Background = Color.FromArgb("#E8EAED");
    public static readonly Color Card = Color.FromArgb("#FFFFFF");
    public static readonly Color Line = Color.FromArgb("#D2D6DB");
    public static readonly Color Primary = Color.FromArgb("#2B4C96");
    public static readonly Color PrimaryText = Color.FromArgb("#FFFFFF");
    public static readonly Color MainText = Color.FromArgb("#1D2228");
    public static readonly Color MutedText = Color.FromArgb("#5E6772");
    public static readonly Color Danger = Color.FromArgb("#A8322A");

    public const string Regular = "OpenSansRegular";
    public const string Semibold = "OpenSansSemibold";

    // Cores de anilha olímpica para identificar o grupo muscular.
    public static Color MuscleColor(string? group) => group switch
    {
        "Peito" => Color.FromArgb("#C3352B"),
        "Costas" => Color.FromArgb("#2B4C96"),
        "Pernas" => Color.FromArgb("#D9A400"),
        "Ombros" => Color.FromArgb("#2F7A4D"),
        "Braços" => Color.FromArgb("#3A3F45"),
        "Abdômen" => Color.FromArgb("#8A939C"),
        _ => Color.FromArgb("#8A939C")
    };

    public static Label Heading(string text, double size = 26) => new()
    {
        Text = text,
        FontSize = size,
        FontFamily = Semibold,
        TextColor = MainText
    };

    public static Label Subheading(string text) => new()
    {
        Text = text,
        FontSize = 14,
        FontFamily = Regular,
        TextColor = MutedText,
        LineHeight = 1.25
    };

    public static Label Body(string text = "", double size = 14, Color? color = null) => new()
    {
        Text = text,
        FontSize = size,
        FontFamily = Regular,
        TextColor = color ?? MainText
    };

    public static Entry Entry(string placeholder, Keyboard? keyboard = null) => new()
    {
        Placeholder = placeholder,
        PlaceholderColor = Color.FromArgb("#8A939C"),
        TextColor = MainText,
        FontFamily = Regular,
        FontSize = 15,
        BackgroundColor = Colors.Transparent,
        HeightRequest = 48,
        ClearButtonVisibility = ClearButtonVisibility.WhileEditing,
        Keyboard = keyboard ?? Keyboard.Default
    };

    // Envolve Entry/Editor/Picker numa caixa com borda, escondendo o sublinhado do Android.
    public static Border Field(View input) => new()
    {
        Content = input,
        BackgroundColor = Card,
        Stroke = Line,
        StrokeThickness = 1,
        StrokeShape = new RoundRectangle { CornerRadius = 8 },
        Padding = new Thickness(12, 0)
    };

    public static Button PrimaryButton(string text) => new()
    {
        Text = text,
        BackgroundColor = Primary,
        TextColor = PrimaryText,
        FontFamily = Semibold,
        FontSize = 15,
        CornerRadius = 8,
        HeightRequest = 48
    };

    public static Button SecondaryButton(string text) => new()
    {
        Text = text,
        BackgroundColor = Card,
        TextColor = MainText,
        BorderColor = Line,
        BorderWidth = 1,
        FontFamily = Semibold,
        FontSize = 15,
        CornerRadius = 8,
        HeightRequest = 48
    };

    // Botão de texto, para ações secundárias dentro dos cards.
    public static Button TextButton(string text, Color? color = null) => new()
    {
        Text = text,
        BackgroundColor = Colors.Transparent,
        TextColor = color ?? Primary,
        FontFamily = Semibold,
        FontSize = 14,
        Padding = new Thickness(4, 0),
        HeightRequest = 36,
        MinimumWidthRequest = 0
    };

    public static Border CardFrame(View content) => new()
    {
        Content = content,
        BackgroundColor = Card,
        Stroke = Line,
        StrokeThickness = 1,
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
        Padding = 16,
        Margin = new Thickness(0, 0, 0, 10)
    };

    // Card com uma faixa colorida à esquerda (cor do grupo muscular).
    public static Border StripedCard(View content, BindingBase stripeColorBinding)
    {
        var stripe = new BoxView { WidthRequest = 5 };
        stripe.SetBinding(BoxView.ColorProperty, stripeColorBinding);

        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = GridLength.Star }
            }
        };
        grid.Add(stripe, 0, 0);
        content.Margin = new Thickness(14, 14, 14, 10);
        grid.Add(content, 1, 0);

        return new Border
        {
            Content = grid,
            BackgroundColor = Card,
            Stroke = Line,
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = 10 },
            Padding = 0,
            Margin = new Thickness(0, 0, 0, 10)
        };
    }

    // Pequena etiqueta de texto com fundo claro (ex.: nível do treino).
    public static Border Tag(Label label) => new()
    {
        Content = label,
        BackgroundColor = Color.FromArgb("#EEF1F6"),
        StrokeThickness = 0,
        StrokeShape = new RoundRectangle { CornerRadius = 4 },
        Padding = new Thickness(8, 2),
        HorizontalOptions = LayoutOptions.Start
    };

    public static BoxView Divider() => new() { HeightRequest = 1, Color = Line };

    public static NavigationPage ModalNavigation(Page page) => new(page)
    {
        BarBackgroundColor = Card,
        BarTextColor = MainText
    };

    // Usa o Toast nativo do Android, sem depender do CommunityToolkit.Maui.
    public static Task ShowToastAsync(string message)
    {
#if ANDROID
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Android.Widget.Toast.MakeText(
                Android.App.Application.Context,
                message,
                Android.Widget.ToastLength.Short)?.Show();
        });
        return Task.CompletedTask;
#else
        return Shell.Current.DisplayAlert("FitTreino", message, "OK");
#endif
    }

    public static Label FieldLabel(string text) => new()
    {
        Text = text,
        TextColor = MainText,
        FontSize = 14,
        FontFamily = Semibold,
        Margin = new Thickness(0, 12, 0, 4)
    };
}

public sealed class MuscleColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => UiKit.MuscleColor(value as string);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
