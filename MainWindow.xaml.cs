using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BackpackMathMod
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Предметы по умолчанию
        private List<Item> items = new List<Item>();  //счетчик всех предметов
        private int itemCounter = 1; //счетчик для нумерации предметов
        public MainWindow()
        {
            InitializeComponent();
            UpdateItemCount();
        }
        

        //Добавление предмета
        private void BtnAddItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {   //попытка преобразовать в число и записать в weight
                if (!int.TryParse(txtNewWeight.Text, out int weight) || weight <= 0)
                {
                    MessageBox.Show("Введите положительное число для веса");
                    return;
                }

                if (!int.TryParse(txtNewValue.Text, out int value) || value <= 0)
                {
                    MessageBox.Show("Введите положительное число для ценности");
                    return;
                }

                //Создание нового предмет
                Item newItem = new Item
                {
                    Index = itemCounter,
                    Weight = weight,
                    Value = value
                };

                items.Add(newItem);
                itemCounter++;

                // Обновляем список
                UpdateItemsList();

                //очистка полей ввода
                txtNewWeight.Text = "1";
                txtNewValue.Text = "5";

                txtInfo.Text = $"Предмет добавлен: вес={weight}, ценность={value}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        // Удалить предмет
        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //извлечение номер предмета из кнопки
                if (sender is Button button && button.Tag is int index)
                {
                    //находим и удаляем предмет
                    Item itemToRemove = items.Find(item => item.Index == index);
                    if (itemToRemove != null)
                    {
                        items.Remove(itemToRemove);
                        UpdateItemsList();
                        txtInfo.Text = $"Предмет {index} удален";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }

        // Очистить все предметы
        private void BtnClearAll_Click(object sender, RoutedEventArgs e)
        {
            items.Clear();
            itemCounter = 1;
            UpdateItemsList();
            ClearResults();
            txtInfo.Text = "Все предметы удалены";
        }

        // Загрузить пример
        private void BtnLoadExample_Click(object sender, RoutedEventArgs e)
        {
            items.Clear();
            itemCounter = 1;

            //данные для примера
            int[] weights = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int[] values = { 5, 16, 14, 3, 1, 8, 10, 29, 23, 5 };

            for (int i = 0; i < weights.Length; i++)
            {
                items.Add(new Item
                {
                    Index = itemCounter,
                    Weight = weights[i],
                    Value = values[i]
                });
                itemCounter++;
            }

            UpdateItemsList();
            txtCapacity.Text = "30";
            txtInfo.Text = "Загружен пример (10 предметов)";
        }

        // Решить задачу
        private void BtnSolve_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (items.Count == 0)
                {
                    MessageBox.Show("Нужно добавить предмет");
                    return;
                }

                if (!int.TryParse(txtCapacity.Text, out int capacity) || capacity <= 0)
                {
                    MessageBox.Show("Введите положительное число для вместимости рюкзака");
                    return;
                }

                //подготовка данных
                int n = items.Count;
                int[] weights = new int[n];
                int[] values = new int[n];

                for (int i = 0; i < n; i++)
                {
                    weights[i] = items[i].Weight;
                    values[i] = items[i].Value;
                }

                //решение
                var result = SolveKnapsack(capacity, weights, values);

                //вывод результатов
                ShowResults(result, capacity);

                txtInfo.Text = $"Задача решена! Максимальная ценность: {result.MaxValue}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        // решение задачи о рюкзаке
        private KnapsackResult SolveKnapsack(int capacity, int[] weights, int[] values)
        {
            int n = weights.Length; //колво предметов

            //создание таблицы для реализации динамического программирования
            int[,] dp = new int[n + 1, capacity + 1];

            // строки - предметы, столбцы - вместимости. dp[i, w] - макс ценность исп первые i и вместимость w
            // Заполняем таблицу
            for (int i = 1; i <= n; i++)
            {
                for (int w = 0; w <= capacity; w++)
                {
                    if (weights[i - 1] <= w)
                    {
                        dp[i, w] = Math.Max(
                            dp[i - 1, w], // не берем последний предмет
                            dp[i - 1, w - weights[i - 1]] + values[i - 1] // берем ДО предмета и ценность этого предмет
                        );
                    }
                    else //если предмет не поместился
                    {
                        dp[i, w] = dp[i - 1, w]; 
                    }
                }
            }

            // Находим выбранные предметы, идем обратно по таблице
            List<int> selectedIndices = new List<int>();
            int weightLeft = capacity; //начинаем с полного рюкзака

            for (int i = n; i > 0; i--)
            {
                if (dp[i, weightLeft] != dp[i - 1, weightLeft])
                {
                    selectedIndices.Add(i - 1); // индекс предмета в массиве
                    weightLeft -= weights[i - 1]; //уменьшение оставшейся вместимости
                }
            }

            //считаем общий вес
            int totalWeight = 0;
            foreach (int index in selectedIndices)
            {
                totalWeight += weights[index];
            }

            return new KnapsackResult
            {
                MaxValue = dp[n, capacity], //из табл
                TotalWeight = totalWeight, 
                SelectedIndices = selectedIndices
            };
        }

        // Показываем результаты
        private void ShowResults(KnapsackResult result, int capacity)
        {
            // Основные результаты
            txtResult.Text = result.MaxValue.ToString();
            txtWeight.Text = $"{result.TotalWeight} / {capacity}";
            txtCount.Text = result.SelectedIndices.Count.ToString();

            // Выбранные предметы
            lvSelected.Items.Clear();
            foreach (int index in result.SelectedIndices)
            {
                lvSelected.Items.Add(items[index]);
            }
        }

        // Обновить список предметов
        private void UpdateItemsList()
        {
            lvItems.Items.Clear();
            foreach (var item in items)
            {
                lvItems.Items.Add(item);
            }
            UpdateItemCount();
        }

        //обновить счетчик предметов
        private void UpdateItemCount()
        {
            txtItemCount.Text = $"Предметов: {items.Count}";
        }

        // Очистить результаты
        private void ClearResults()
        {
            txtResult.Text = "0";
            txtWeight.Text = "0 / 0";
            txtCount.Text = "0";
            lvSelected.Items.Clear();
        }
    }

    // Класс для предмета
    public class Item
    {
        public int Index { get; set; }
        public int Weight { get; set; }
        public int Value { get; set; }
    }

    // Класс для результата
    public class KnapsackResult
    {
        public int MaxValue { get; set; }
        public int TotalWeight { get; set; }
        public List<int> SelectedIndices { get; set; } //индексы выбранных предметов
    }
}