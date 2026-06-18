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

namespace zd3_GaitovDenisIvanovich
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void bt1_1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(tb1_1.Text)) { MessageBox.Show("Введите название", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_2.Text)) { MessageBox.Show("Введите колличество белков", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_3.Text)) { MessageBox.Show("Введите колличество углеводов", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_4.Text)) { MessageBox.Show("Введите колличество жиров", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_5.Text)) { MessageBox.Show("Введите вес", "Ошибка"); return; }

                int b = int.Parse(tb1_2.Text);
                int c = int.Parse(tb1_3.Text);
                int f = int.Parse(tb1_4.Text);
                double w = Double.Parse(tb1_5.Text);

                if (b > 40) { MessageBox.Show("Белков не может быть больше 40г", "Ошибка"); return; }
                if (b < 0) { MessageBox.Show("Отрицательное колличество белков быть не может", "Ошибка"); return; }
                if (c > 100) { MessageBox.Show("Углеводов не может быть больше 100г", "Ошибка"); return; }
                if (c < 0) { MessageBox.Show("Отрицательное колличество углеводов быть не может", "Ошибка"); return; }
                if (f > 100) { MessageBox.Show("Жиров не может быть больше 100г", "Ошибка"); return; }
                if (f < 0) { MessageBox.Show("Отрицательное колличество жиров быть не может", "Ошибка"); return; }

                if (w > 20100000) { MessageBox.Show("Такого веса еда не существует", "Ошибка"); return; }
                if (w <= 0) { MessageBox.Show("Вес не может быть меньше 1г", "Ошибка"); return; }

                Food food = new Food(tb1_1.Text, b, c, f, w);

                Food.AddFood(food);

                tb1_1.Text = "";
                tb1_2.Text = "";
                tb1_3.Text = "";
                tb1_4.Text = "";
                tb1_5.Text = "";
            }
            catch
            {
                MessageBox.Show("Некорректный ввод данных", "Ошибка");
            }
        }

        private void bt1_2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(tb1_1.Text)) { MessageBox.Show("Введите название", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_2.Text)) { MessageBox.Show("Введите колличество белков", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_3.Text)) { MessageBox.Show("Введите колличество углеводов", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_4.Text)) { MessageBox.Show("Введите колличество жиров", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_5.Text)) { MessageBox.Show("Введите вес", "Ошибка"); return; }

                int b = int.Parse(tb1_2.Text);
                int c = int.Parse(tb1_3.Text);
                int f = int.Parse(tb1_4.Text);
                double w = Double.Parse(tb1_5.Text);

                if (b > 40) { MessageBox.Show("Белков не может быть больше 40г", "Ошибка"); return; }
                if (b < 0) { MessageBox.Show("Отрицательное колличество белков быть не может", "Ошибка"); return; }
                if (c > 100) { MessageBox.Show("Углеводов не может быть больше 100г", "Ошибка"); return; }
                if (c < 0) { MessageBox.Show("Отрицательное колличество углеводов быть не может", "Ошибка"); return; }
                if (f > 100) { MessageBox.Show("Жиров не может быть больше 100г", "Ошибка"); return; }
                if (f < 0) { MessageBox.Show("Отрицательное колличество жиров быть не может", "Ошибка"); return; }

                if (w > 20100000) { MessageBox.Show("Такого веса еда не существует", "Ошибка"); return; }
                if (w <= 0) { MessageBox.Show("Вес не может быть меньше 1г", "Ошибка"); return; }

                Food.AddFood(tb1_1.Text, b, c, f, w);

                tb1_1.Text = "";
                tb1_2.Text = "";
                tb1_3.Text = "";
                tb1_4.Text = "";
                tb1_5.Text = "";
            }
            catch
            {
                MessageBox.Show("Некорректный ввод данных", "Ошибка");
            }
        }

        private void bt1_3_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(tb1_1_Copy.Text)) { MessageBox.Show("Введите название", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_5_Copy.Text)) { MessageBox.Show("Введите вес", "Ошибка"); return; }

                double w = Double.Parse(tb1_5_Copy.Text);

                if (w > 20100000) { MessageBox.Show("Такого веса еда не существует", "Ошибка"); return; }
                if (w <= 0) { MessageBox.Show("Вес не может быть меньше 1г", "Ошибка"); return; }

                Food food = Food.GetFoods()
                                .FirstOrDefault(f => f.name == tb1_1_Copy.Text);

                if (food != null)
                {
                    if (food.Weight != w)
                    {
                        Food.AddFood(food, w);
                    }
                    else MessageBox.Show("Запись у этой еды с таким весом уже существует", "Ошибка");
                }
                else MessageBox.Show("Данного названия еды не найдено", "Ошибка");

                tb1_1_Copy.Text = "";
                tb1_5_Copy.Text = "";
            }
            catch
            {
                MessageBox.Show("Некорректный ввод данных", "Ошибка");
            }
        }

        private void bt1_4_Click(object sender, RoutedEventArgs e)
        {
            string rez = Food.Info();
            tb1_6.Text = rez;
        }

        private void bt1_1_Copy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(tb1_1.Text)) { MessageBox.Show("Введите название", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_2.Text)) { MessageBox.Show("Введите колличество белков", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_3.Text)) { MessageBox.Show("Введите колличество углеводов", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_4.Text)) { MessageBox.Show("Введите колличество жиров", "Ошибка"); return; }
                if (string.IsNullOrEmpty(tb1_5.Text)) { MessageBox.Show("Введите вес", "Ошибка"); return; }

                int b = int.Parse(tb1_2.Text);
                int c = int.Parse(tb1_3.Text);
                int fat = int.Parse(tb1_4.Text);
                double w = Double.Parse(tb1_5.Text);

                Food food = Food.GetFoods().FirstOrDefault(f => f.name == tb1_1.Text && f.Proteins == b && f.Carbohydrates == c && f.Fats == fat && f.Weight == w);

                if (food == null) Food.RemFood(food);
                else MessageBox.Show("По заданным характеристикам не найдено еды");

                tb1_1.Text = "";
                tb1_2.Text = "";
                tb1_3.Text = "";
                tb1_4.Text = "";
                tb1_5.Text = "";
            }
            catch
            {
                MessageBox.Show("Некорректный ввод данных", "Ошибка");
            }
        }

        private void bt1_2_Copy_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(tb1_7.Text)) MessageBox.Show("Введите название для удаления", "Ошибка");

            Food.RemFood(tb1_7.Text);

            tb1_7.Text = "";
        }

        private void bt1_3_Copy_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(tb1_3_Copy.Text)) MessageBox.Show("Введите индекс для удаления", "Ошибка");

                int i = int.Parse(tb1_3_Copy.Text);

                Food.RemFood(i-1);

                tb1_3_Copy.Text = "";
            }
            catch
            {
                MessageBox.Show("Некорректный ввод данных", "Ошибка");
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            tb1_1.Visibility = Visibility.Visible;
            tb1_1_Copy.Visibility = Visibility.Visible;
            tb1_2.Visibility = Visibility.Visible;
            tb1_3.Visibility = Visibility.Visible;
            tb1_3_Copy.Visibility = Visibility.Visible;
            tb1_4.Visibility = Visibility.Visible;
            tb1_5.Visibility = Visibility.Visible;
            tb1_5_Copy.Visibility = Visibility.Visible;
            tb1_6.Visibility = Visibility.Visible;
            tb1_7.Visibility = Visibility.Visible;
            lbl1_1.Visibility = Visibility.Visible;
            lbl1_1_Copy.Visibility = Visibility.Visible;
            lbl1_2.Visibility = Visibility.Visible; 
            lbl1_2_Copy.Visibility = Visibility.Visible;
            lbl1_3.Visibility = Visibility.Visible;
            lbl1_3_Copy.Visibility = Visibility.Visible;
            lbl1_4.Visibility = Visibility.Visible;
            lbl1_5.Visibility = Visibility.Visible;
            lbl1_5_Copy.Visibility = Visibility.Visible;
            lbl1_6.Visibility = Visibility.Visible;
            lbl1_6_Copy.Visibility = Visibility.Visible;
            bt1_1.Visibility = Visibility.Visible;
            bt1_1_Copy.Visibility = Visibility.Visible;
            bt1_2.Visibility = Visibility.Visible;
            bt1_2_Copy.Visibility = Visibility.Visible;
            bt1_3.Visibility = Visibility.Visible;
            bt1_3_Copy.Visibility = Visibility.Visible;
            bt1_4.Visibility = Visibility.Visible;
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            tb1_1.Visibility = Visibility.Hidden;
            tb1_1_Copy.Visibility = Visibility.Hidden;
            tb1_2.Visibility = Visibility.Hidden;
            tb1_3.Visibility = Visibility.Hidden;
            tb1_3_Copy.Visibility = Visibility.Hidden;
            tb1_4.Visibility = Visibility.Hidden;
            tb1_5.Visibility = Visibility.Hidden;
            tb1_5_Copy.Visibility = Visibility.Hidden;
            tb1_6.Visibility = Visibility.Hidden;
            tb1_7.Visibility = Visibility.Hidden;
            lbl1_1.Visibility = Visibility.Hidden;
            lbl1_1_Copy.Visibility = Visibility.Hidden;
            lbl1_2.Visibility = Visibility.Hidden;
            lbl1_2_Copy.Visibility = Visibility.Hidden;
            lbl1_3.Visibility = Visibility.Hidden;
            lbl1_3_Copy.Visibility = Visibility.Hidden;
            lbl1_4.Visibility = Visibility.Hidden;
            lbl1_5.Visibility = Visibility.Hidden;
            lbl1_5_Copy.Visibility = Visibility.Hidden;
            lbl1_6.Visibility = Visibility.Hidden;
            lbl1_6_Copy.Visibility = Visibility.Hidden;
            bt1_1.Visibility = Visibility.Hidden;
            bt1_1_Copy.Visibility = Visibility.Hidden;
            bt1_2.Visibility = Visibility.Hidden;
            bt1_2_Copy.Visibility = Visibility.Hidden;
            bt1_3.Visibility = Visibility.Hidden;
            bt1_3_Copy.Visibility = Visibility.Hidden;
            bt1_4.Visibility = Visibility.Hidden;
        }
    }
}
