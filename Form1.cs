using System;
using System.Collections.Generic;
using System.Collections; // Потрібно для IComparable
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace labka_8
{
   

    /// <summary>
    /// Клас Triangle: Реалізує IComparable для порівняння трикутників за їхньою площею.
    /// </summary>
    public class Triangle : IComparable
    {
        public double Base { get; private set; }
        public double Height { get; private set; }
        public double Area { get; private set; }

        public Triangle(double triangleBase, double height)
        {
            this.Base = triangleBase;
            this.Height = height;
            // Розрахунок площі
            this.Area = 0.5 * Base * Height;
        }

        /// <summary>
        /// Метод CompareTo() інтерфейсу IComparable. Визначає порядок сортування.
        /// </summary>
        public int CompareTo(object obj)
        {
            if (obj == null) return 1;

            Triangle otherTriangle = obj as Triangle;

            if (otherTriangle != null)
            {
                // Порівнюємо площі (Area). Сортування відбувається за зростанням площі.
                return this.Area.CompareTo(otherTriangle.Area);
            }
            else
            {
                throw new ArgumentException("Об'єкт не є типом Triangle");
            }
        }

        public override string ToString()
        {
            return $"Трикутник: Основа={Base}, Висота={Height}, Площа={Area:F2}";
        }
    }

    // ====================================================================
    // --- ЛОГІКА ФОРМИ (Form1) ---
    // ====================================================================

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        /// <summary>
        /// Обробник події "натиснення на кнопку" (button1_Click).
        /// Демонструє сортування об'єктів Triangle завдяки інтерфейсу IComparable.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            // КОМЕНТАР: Знаходимо мітку 'label1' та починаємо формування виводу.
            if (Controls.Find("label1", true).FirstOrDefault() is Label label1)
            {
                label1.Text = string.Empty;
                string ss = string.Empty;

                
                ss += "   Дослідження IComparable (Triangle)\n";
               

                // Створюємо масив об'єктів, які реалізують IComparable
                Triangle[] triangles = new Triangle[]
                {
                    new Triangle(10, 5),   // Площа: 25.00
                    new Triangle(4, 10),   // Площа: 20.00
                    new Triangle(8, 8),    // Площа: 32.00
                    new Triangle(20, 1)    // Площа: 10.00
                };

                // 1. Вивід до сортування
                ss += "1. Список трикутників ДО сортування:\n";
                foreach (Triangle t in triangles)
                {
                    ss += $"   {t.ToString()}\n";
                }

                // 2. Сортування
                // Array.Sort() автоматично викликає метод Triangle.CompareTo()
                Array.Sort(triangles);

                // 3. Вивід після сортування
                ss += "\n2. Список трикутників ПІСЛЯ сортування (за зростанням площі):\n";
                foreach (Triangle t in triangles)
                {
                    ss += $"   {t.ToString()}\n";
                }

                label1.Text = ss;
            }
            else
            {
                MessageBox.Show("Помилка: Не знайдено елемент керування 'label1'.");
            }
        }
    }
}