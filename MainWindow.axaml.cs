using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace UP_Ryzhukhin_app_17_var;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notify([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private string _statusBar = "";
    public string StatusBar
    {
        get { return _statusBar; }
        set { _statusBar = value; Notify(); }
    }

    private bool _isToolBarVisible = true;
    public bool IsToolBarVisible
    {
        get { return _isToolBarVisible; }
        set { _isToolBarVisible = value; Notify(); }
    }

    // 1 = разность, 2 = соотношение, 3 = стиль, 0 = не выбрано
    private int currentMode = 0;
    private string currentColor = "Green";
    private int currentWidth = 800;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        LoadSettings(); // Загружаем настройки при запуске
    }

    // --- Обработчики меню и панели инструментов ---

    private void Diff_Click(object? sender, RoutedEventArgs e)
    {
        currentMode = 1;
        Calc();
    }

    private void Rat_Click(object? sender, RoutedEventArgs e)
    {
        currentMode = 2;
        Calc();
    }

    private void Style_Click(object? sender, RoutedEventArgs e)
    {
        currentMode = 3;
        Calc();
    }

    private void ButtonClear_Click(object? sender, RoutedEventArgs e)
    {
        InputTeamName.Clear();
        InputGoalScored.Clear();
        InputGoalConceded.Clear();
        StatusBar = "Удалены все поля";
    }

    private async void Settings_Click(object? sender, RoutedEventArgs e)
    {
        var settings = new SettingsWindow();
        settings.SetCurrentValues(currentColor, currentWidth);
        await settings.ShowDialog(this);

        if (settings.IsApplied)
        {
            currentColor = settings.SelectedColor;
            currentWidth = settings.SelectedWidth;

            // Применяем цвет
            if (currentColor == "Green") MainDock.Background = Brushes.DarkGreen;
            else if (currentColor == "Blue") MainDock.Background = Brushes.DarkBlue;
            else if (currentColor == "Gray") MainDock.Background = Brushes.DarkGray;

            // Применяем ширину
            Width = currentWidth;

            // Сохраняем настройки в файл
            SaveSettings();
        }
    }

    // --- События полей ввода ---

    private void OnInputChanged(object? sender, TextChangedEventArgs e)
    {
        Calc();
    }

    // --- Логика расчёта ---

    private void Calc()
    {
        var teamName = InputTeamName.Text;
        var goalScoreText = InputGoalScored.Text;
        var goalConcText = InputGoalConceded.Text;

        if (string.IsNullOrEmpty(teamName) || string.IsNullOrEmpty(goalScoreText) || string.IsNullOrEmpty(goalConcText))
        {
            StatusBar = "Введите все поля";
            return;
        }

        if (!int.TryParse(goalScoreText, out int goalScore) || !int.TryParse(goalConcText, out int goalConc))
        {
            StatusBar = "Поля 'Забитые голы' и 'Пропущенные голы' должны быть целыми числами";
            return;
        }

        if (currentMode == 0)
        {
            StatusBar = "Выберите вариант расчёта в меню или на панели инструментов";
            return;
        }

        if (currentMode == 1)
        {
            int diff = goalScore - goalConc;
            StatusBar = "Разница голов: " + diff;
        }
        else if (currentMode == 2)
        {
            if (goalConc == 0)
            {
                StatusBar = "Соотношение невозможно при делении на ноль";
            }
            else
            {
                double rat = (double)goalScore / goalConc;
                StatusBar = "Соотношение голов: " + rat.ToString("0.00");
            }
        }
        else if (currentMode == 3)
        {
            string style = goalScore > goalConc ? "Атакующая" :
                          goalScore < goalConc ? "Оборонительная" : "Сбалансированная";
            StatusBar = "Стиль игры: " + style;
        }
    }

    // --- Сохранение настроек в файл ---

    private void SaveSettings()
    {
        using var writer = new StreamWriter("settings.txt", append: false);
        writer.WriteLine(currentColor);
        writer.WriteLine(currentWidth);
    }

    // --- Загрузка настроек при запуске ---

    private void LoadSettings()
    {
        if (File.Exists("settings.txt"))
        {
            try
            {
                var lines = File.ReadAllLines("settings.txt");
                if (lines.Length >= 2)
                {
                    string color = lines[0].Trim();
                    if (int.TryParse(lines[1].Trim(), out int width))
                    {
                        // Применяем цвет
                        if (color == "Green") { MainDock.Background = Brushes.DarkGreen; currentColor = "Green"; }
                        else if (color == "Blue") { MainDock.Background = Brushes.DarkBlue; currentColor = "Blue"; }
                        else if (color == "Gray") { MainDock.Background = Brushes.DarkGray; currentColor = "Gray"; }

                        // Применяем ширину
                        Width = width;
                        currentWidth = width;
                    }
                }
            }
            catch
            {
                // Если файл повреждён — оставляем значения по умолчанию
            }
        }
    }
}