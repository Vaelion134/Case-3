using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Case_3
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            double weight = Convert.ToDouble(WeightBox.Text);
            double height = Convert.ToDouble(HeightBox.Text);
            double Цель = Convert.ToDouble(TargetBox.Text);

            string goal = (Список.SelectedItem as ComboBoxItem)?.Content.ToString();

            double calories = 0;
            string тренировки = "";
            string diet = "";

            if (goal == "Набор массы")
            {
                calories = weight * 35;

                if (weight < 70)
                {
                    тренировки = "Базовые силовые тренировки (3 раза в неделю)";
                }
                else
                {
                    тренировки = "Интенсивные силовые тренировки (5 раз в неделю)";
                }

                diet = "Профицит калорий, белок, углеводы";
            }

            else if (goal == "Похудение")
            {
                calories = weight * 25;

                if (weight > 80)
                {
                    тренировки = "Кардио + силовые (5-6 раз в неделю)";
                }
                else
                {
                    тренировки = "Лёгкое кардио и HIIT (3-4 раза в неделю)";
                }

                diet = "Дефицит калорий, белок, овощи";
            }

            ResultBox.Text =
                "РЕЗУЛЬТАТ:\n\n" +
                "Рост: " + height + " см\n" +
                "Вес: " + weight + " кг\n" +
                "Цель: " + Цель + " кг\n\n" +
                "Калории в день: " + calories + "\n\n" +
                "Тренировки:\n" + тренировки + "\n\n" +
                "Диета:\n" + diet;
        }
    }

}
