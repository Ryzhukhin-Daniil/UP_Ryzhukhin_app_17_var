using Avalonia.Controls;
using System;

namespace UP_Ryzhukhin_app_17_var;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ButtonClear_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        InputTeamName.Clear();
        InputGoalScored.Clear();
        InputGoalConceded.Clear();

        StatusBar.Text = "Удалены все поля";
    }
    private void ButtonCalc_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var teamName = InputTeamName.Text;
        var goalScoreText = InputGoalScored.Text;
        var goalConcText = InputGoalConceded.Text;

        if (string.IsNullOrEmpty(teamName) || string.IsNullOrEmpty(goalScoreText) || string.IsNullOrEmpty(goalConcText))
        {
            StatusBar.Text = "Введите все поля";
        }
        else
        {
            StatusBar.Text = $"Команда: {teamName}, " +
            $"Количество забитых голов: {goalScoreText}, " +
            $"Количество пропущенных голов: {goalConcText}";
        }
    }

}
