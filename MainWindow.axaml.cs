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

        int goalScore = 0;
        int goalConc = 0;

        if (string.IsNullOrEmpty(teamName) || string.IsNullOrEmpty(goalScoreText) || string.IsNullOrEmpty(goalConcText))
        {
            StatusBar.Text = "Введите все поля";
            return;
        }

        if (!int.TryParse(goalScoreText, out goalScore) || !int.TryParse(goalConcText, out goalConc))
        {
            StatusBar.Text = "Поля 'Забитые голы' и 'Пропущенные голы' должны быть целыми числами";
            return;
        }


        if (DiffRadio.IsChecked == true)
        {
            int diff = goalScore - goalConc;
            StatusBar.Text = "Разница голов: " + diff;
        }
        else if (RatRadio.IsChecked == true)
        {
            if (goalConc == 0)
            {
                StatusBar.Text = "Соотношение невозможна при делении на ноль";
            }
            else
            {
                double rat = (double)goalScore / goalConc;
                StatusBar.Text = "Соотношение голов: " + rat.ToString("0.00");
            }
        }
        else if (StyleRadio.IsChecked == true)
        {
            string style = "";
            
            if (goalScore > goalConc)
            {
                style = "Атакующая";
            }
            else if (goalScore < goalConc)
            {
                style = "Оборонительная";
            }
            else if (goalScore == goalConc)
            {
                style = "Сбалансированная";
            }

            StatusBar.Text = "Стиль игры: " + style;
        }
        else
        {
            StatusBar.Text = "Выберите вариант расчёта";
        }

    }

}
