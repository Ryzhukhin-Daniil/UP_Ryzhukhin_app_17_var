using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace UP_Ryzhukhin_app_17_var;

public partial class SettingsWindow : Window
{
    // Публичные свойства для передачи настроек в главное окно
    public string SelectedColor { get; private set; } = "Green";
    public int SelectedWidth { get; private set; } = 800;
    public bool IsApplied { get; private set; } = false;

    public SettingsWindow()
    {
        InitializeComponent();
    }

    // Метод для установки текущих значений (чтобы при открытии было видно, что выбрано)
    public void SetCurrentValues(string color, int width)
    {
        if (color == "Green") RadioGreen.IsChecked = true;
        else if (color == "Blue") RadioBlue.IsChecked = true;
        else if (color == "Gray") RadioGray.IsChecked = true;

        if (width == 800) RadioWidth800.IsChecked = true;
        else if (width == 1000) RadioWidth1000.IsChecked = true;
        else if (width == 1200) RadioWidth1200.IsChecked = true;
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        // Определяем выбранный цвет
        if (RadioGreen.IsChecked == true) SelectedColor = "Green";
        else if (RadioBlue.IsChecked == true) SelectedColor = "Blue";
        else if (RadioGray.IsChecked == true) SelectedColor = "Gray";

        // Определяем выбранную ширину
        if (RadioWidth800.IsChecked == true) SelectedWidth = 800;
        else if (RadioWidth1000.IsChecked == true) SelectedWidth = 1000;
        else if (RadioWidth1200.IsChecked == true) SelectedWidth = 1200;

        IsApplied = true;
        Close();
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        IsApplied = false;
        Close();
    }
}