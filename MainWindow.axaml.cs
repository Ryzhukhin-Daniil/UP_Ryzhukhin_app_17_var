using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace UP_Ryzhukhin_app_17_var;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    public new event PropertyChangedEventHandler? PropertyChanged;
    private void Notify([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private string _statusBar = "";
    public string StatusBar
    {
        get { return _statusBar; }
        set { _statusBar = value; Notify(); }
    }

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
    }

    private void ButtonClear_Click(object? sender, RoutedEventArgs e)
    {
        InputTeamName.Clear();
        InputGoalScored.Clear();
        InputGoalConceded.Clear();
        StatusBar = "Удалены все поля";
    }

    private void OnInputChanged(object? sender, TextChangedEventArgs e) => Calc();

    private void OnRadioChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is RadioButton rb && rb.IsChecked == true)
            Calc();
    }

    private void Calc()
    {
        var teamName = InputTeamName.Text;
        var goalScoreText = InputGoalScored.Text;
        var goalConcText = InputGoalConceded.Text;

        if (string.IsNullOrEmpty(teamName) || string.IsNullOrEmpty(goalScoreText) || string.IsNullOrEmpty(goalConcText))
        { StatusBar = "Введите все поля"; return; }

        if (!int.TryParse(goalScoreText, out int goalScore) || !int.TryParse(goalConcText, out int goalConc))
        { StatusBar = "Поля 'Забитые голы' и 'Пропущенные голы' должны быть целыми числами"; return; }

        if (DiffRadio.IsChecked == true)
        {
            int diff = goalScore - goalConc;
            StatusBar = "Разница голов: " + diff;
        }
        else if (RatRadio.IsChecked == true)
        {
            if (goalConc == 0)
                StatusBar = "Соотношение невозможно при делении на ноль";
            else
            {
                double rat = (double)goalScore / goalConc;
                StatusBar = "Соотношение голов: " + rat.ToString("0.00");
            }
        }
        else if (StyleRadio.IsChecked == true)
        {
            string style = goalScore > goalConc ? "Атакующая" :
                           goalScore < goalConc ? "Оборонительная" : "Сбалансированная";
            StatusBar = "Стиль игры: " + style;
        }
        else
        {
            StatusBar = "Выберите вариант расчёта";
        }
    }
}