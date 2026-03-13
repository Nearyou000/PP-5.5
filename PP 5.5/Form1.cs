using System;
using System.Windows.Forms;

namespace PP_5._5
{
    public partial class Form1 : Form
    {
        private ListBox lstPoints;
        private Button btnDeconstruct;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }
        private void SetupUI()
        {
            this.Text = "Задача 5: Деконструкция Точки";
            this.Size = new System.Drawing.Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Деконструкция объектов Point:",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(200, 25)
            };

            lstPoints = new ListBox
            {
                Location = new System.Drawing.Point(20, 50),
                Size = new System.Drawing.Size(390, 200)
            };

            btnDeconstruct = new Button
            {
                Text = "Выполнить деконструкцию",
                Location = new System.Drawing.Point(20, 260),
                Size = new System.Drawing.Size(180, 30)
            };
            btnDeconstruct.Click += BtnDeconstruct_Click;

            this.Controls.AddRange(new Control[] { lblTitle, lstPoints, btnDeconstruct });
        }

        private void BtnDeconstruct_Click(object sender, EventArgs e)
        {
            lstPoints.Items.Clear();

            Point point1 = new Point(10, 20);

            (int x1, int y1) = point1;

            lstPoints.Items.Add("Точка 1: (10, 20)");
            lstPoints.Items.Add($"Деконструкция: x = {x1}, y = {y1}");

            Console.WriteLine($"Точка 1: x = {x1}, y = {y1}");
            lstPoints.Items.Add("");

            Point point2 = new Point(5, 7);

            (int _, int y2) = point2;

            lstPoints.Items.Add("Точка 2: (5, 7)");
            lstPoints.Items.Add($"Деконструкция (только Y): y = {y2}");

            Console.WriteLine($"Точка 2 (только Y): y = {y2}");
        }
    }
}