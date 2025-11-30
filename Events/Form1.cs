using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Events
{
    public partial class Form1 : Form
    {
        private ManualResetEvent generationCompleted = new ManualResetEvent(false);
        private int[] numbers = new int[1000];
        private int max, min;
        private double average;

        public Form1()
        {
            InitializeComponent();
        }

        private void GenerateNumbers()
        {
            Random rand = new Random();
            for (int i = 0; i < 1000; i++)
            {
                numbers[i] = rand.Next(0, 5001);
            }

            UpdateTextBox(txtOutput, "Генерация чисел завершена");
            generationCompleted.Set(); // Сигнал что генерация завершена
        }

        private void FindMax()
        {
            generationCompleted.WaitOne(); // Ждем завершения генерации

            max = numbers[0];
            foreach (int num in numbers)
            {
                if (num > max) max = num;
            }
            UpdateTextBox(txtOutput, $"Максимум: {max}");
        }

        private void FindMin()
        {
            generationCompleted.WaitOne(); // Ждем завершения генерации

            min = numbers[0];
            foreach (int num in numbers)
            {
                if (num < min) min = num;
            }
            UpdateTextBox(txtOutput, $"Минимум: {min}");
        }

        private void FindAverage()
        {
            generationCompleted.WaitOne(); // Ждем завершения генерации

            long sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            average = (double)sum / numbers.Length;
            UpdateTextBox(txtOutput, $"Среднее: {average:F2}");
        }

        private void UpdateTextBox(TextBox textBox, string text)
        {
            if (textBox.InvokeRequired)
            {
                textBox.Invoke(new Action(() =>
                {
                    textBox.AppendText(text + Environment.NewLine);
                }));
            }
            else
            {
                textBox.AppendText(text + Environment.NewLine);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            txtOutput.Clear();
            generationCompleted.Reset();

            Thread generator = new Thread(GenerateNumbers);
            Thread maxFinder = new Thread(FindMax);
            Thread minFinder = new Thread(FindMin);
            Thread averageFinder = new Thread(FindAverage);

            generator.Start();
            maxFinder.Start();
            minFinder.Start();
            averageFinder.Start();
        }
    }
}
