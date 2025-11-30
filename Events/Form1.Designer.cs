using System.Drawing;
using System.Windows.Forms;
using System;

namespace Events
{
    partial class Form1
    {

        private System.ComponentModel.IContainer components = null;
        private TextBox txtOutput;
        private Button btnStart;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        private void InitializeComponent()
        {
            this.txtOutput = new TextBox();
            this.btnStart = new Button();

            // Form1
            this.ClientSize = new Size(400, 300);
            this.Text = "Задание 1 - События";

            // txtOutput
            this.txtOutput.Location = new Point(20, 20);
            this.txtOutput.Multiline = true;
            this.txtOutput.ScrollBars = ScrollBars.Vertical;
            this.txtOutput.Size = new Size(360, 200);

            // btnStart
            this.btnStart.Location = new Point(20, 240);
            this.btnStart.Size = new Size(360, 30);
            this.btnStart.Text = "Запуск потоков";
            this.btnStart.Click += new EventHandler(this.btnStart_Click);

            this.Controls.AddRange(new Control[] { this.txtOutput, this.btnStart });
        }

        #region Код, автоматически созданный конструктором форм Windows


        #endregion
    }
}

