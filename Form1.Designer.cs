using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            main_form();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "Form1";
            this.Text = "Лабораторная работа 2";
            this.ResumeLayout(false);
        }
        private void main_form()
        {
            // Настройка основной формы
            this.Text = "Лабораторная работа 2";
            this.Size = new Size(850, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            // вкладки
            TabControl tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Arial", 10);
            TabPage tabPage1 = new TabPage("Задания 1.1-1.4");
            tabControl.TabPages.Add(tabPage1);
            SetupTab1(tabPage1);
            TabPage tabPage2 = new TabPage("Административное здание");
            tabControl.TabPages.Add(tabPage2);
            SetupTab2(tabPage2);

            this.Controls.Add(tabControl);
        }

        private void SetupTab1(TabPage tabPage)
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.AutoScroll = true;
            panel.BackColor = Color.LightGray;
            int yPos = 20;

            // 1.1
            GroupBox task1_1 = CreateTaskGroupBox("Задание 1.1 - Вычисление a и b", 20, yPos, 500, 180);
            yPos += 180;
            TextBox txtX = new TextBox()
            {
                Location = new Point(120, 40),
                Width = 150,
                Font = new Font("Arial", 10)
            };
            TextBox txtY = new TextBox()
            {
                Location = new Point(120, 70),
                Width = 150,
                Font = new Font("Arial", 10)
            };
            TextBox txtZ = new TextBox()
            {
                Location = new Point(120, 100),
                Width = 150,
                Font = new Font("Arial", 10)
            };

            Button btnCalc1 = new Button()
            {
                Text = "Вычислить",
                Location = new Point(300, 40),
                Width = 100,
                Height = 30,
                Font = new Font("Arial", 10),
                BackColor = Color.LightBlue
            };
            Label lblResult1 = new Label()
            {
                Location = new Point(120, 130),
                Width = 350,
                Height = 40,
                Font = new Font("Arial", 10),
                ForeColor = Color.DarkBlue
            };
            // Подписи
            task1_1.Controls.Add(new Label()
            {
                Text = "X:",
                Location = new Point(80, 40),
                Width = 30,
                Font = new Font("Arial", 10, FontStyle.Bold)
            });
            task1_1.Controls.Add(new Label()
            {
                Text = "Y:",
                Location = new Point(80, 70),
                Width = 30,
                Font = new Font("Arial", 10, FontStyle.Bold)
            });
            task1_1.Controls.Add(new Label()
            {
                Text = "Z:",
                Location = new Point(80, 100),
                Width = 30,
                Font = new Font("Arial", 10, FontStyle.Bold)
            });
            task1_1.Controls.Add(txtX);
            task1_1.Controls.Add(txtY);
            task1_1.Controls.Add(txtZ);
            task1_1.Controls.Add(btnCalc1);
            task1_1.Controls.Add(lblResult1);

            btnCalc1.Click += (s, e) => Task1_1(txtX, txtY, txtZ, lblResult1);

            // 1.2
            GroupBox task1_2 = CreateTaskGroupBox("Задание 1.2 - Радиус описанной окружности", 20, yPos, 500, 280);
            yPos += 280;

            TextBox[] coords = new TextBox[6];
            string[] labels = { "x1:", "y1:", "x2:", "y2:", "x3:", "y3:" };

            for (int i = 0; i < 6; i++)
            {
                coords[i] = new TextBox()
                {
                    Location = new Point(120, 40 + i * 30),
                    Width = 150,
                    Font = new Font("Arial", 10)
                };

                task1_2.Controls.Add(new Label()
                {
                    Text = labels[i],
                    Location = new Point(80, 40 + i * 30),
                    Width = 30,
                    Font = new Font("Arial", 10, FontStyle.Bold)
                });
                task1_2.Controls.Add(coords[i]);
            }

            Button btnCalc2 = new Button() {
                Text = "Вычислить",
                Location = new Point(120, 220),
                Width = 100,
                Height = 30,
                Font = new Font("Arial", 10),
                BackColor = Color.LightBlue
            };

            Label lblResult2 = new Label()
            {
                Location = new Point(240, 220),
                Width = 200,
                Height = 30,
                Font = new Font("Arial", 10),
                ForeColor = Color.DarkBlue
            };

            task1_2.Controls.Add(btnCalc2);
            task1_2.Controls.Add(lblResult2);

            btnCalc2.Click += (s, e) => Task1_2(coords, lblResult2);

            // 1.3
            GroupBox task1_3 = CreateTaskGroupBox("Задание 1.3 - Сравнение чисел", 20, yPos, 500, 175);
            yPos += 175;

            TextBox txtNum1 = new TextBox()
            {
                Location = new Point(120, 40),
                Width = 150,
                Font = new Font("Arial", 10)
            };
            TextBox txtNum2 = new TextBox()
            {
                Location = new Point(120, 70),
                Width = 150,
                Font = new Font("Arial", 10)
            };

            Button btnCalc3 = new Button()
            {
                Text = "Сравнить",
                Location = new Point(300, 40),
                Width = 100,
                Height = 30,
                Font = new Font("Arial", 10),
                BackColor = Color.LightBlue
            };

            Label lblResult3 = new Label()
            {
                Location = new Point(120, 100),
                Width = 350,
                Height = 40,
                Font = new Font("Arial", 10),
                ForeColor = Color.DarkBlue
            };

            task1_3.Controls.Add(new Label()
            {
                Text = "Число 1:",
                Location = new Point(50, 40),
                Width = 60,
                Font = new Font("Arial", 10, FontStyle.Bold)
            });
            task1_3.Controls.Add(new Label()
            {
                Text = "Число 2:",
                Location = new Point(50, 70),
                Width = 60,
                Font = new Font("Arial", 10, FontStyle.Bold)
            });

            task1_3.Controls.Add(txtNum1);
            task1_3.Controls.Add(txtNum2);
            task1_3.Controls.Add(btnCalc3);
            task1_3.Controls.Add(lblResult3);

            btnCalc3.Click += (s, e) => Task1_3(txtNum1, txtNum2, lblResult3);

            // 1.4
            GroupBox task1_4 = CreateTaskGroupBox("Задание 1.4 - Время суток", 20, yPos, 500, 140);
            yPos += 150;

            TextBox txtTime = new TextBox()
            {
                Location = new Point(150, 40),
                Width = 100,
                Font = new Font("Arial", 10)
            };

            Button btnCalc4 = new Button()
            {
                Text = "Определить",
                Location = new Point(270, 40),
                Width = 100,
                Height = 30,
                Font = new Font("Arial", 10),
                BackColor = Color.LightBlue
            };

            Label lblResult4 = new Label()
            {
                Location = new Point(150, 75),
                Width = 250,
                Height = 30,
                Font = new Font("Arial", 10),
                ForeColor = Color.DarkBlue
            };

            task1_4.Controls.Add(new Label()
            {
                Text = "Час (0-23):",
                Location = new Point(50, 40),
                Width = 90,
                Font = new Font("Arial", 10, FontStyle.Bold)
            });
            task1_4.Controls.Add(txtTime);
            task1_4.Controls.Add(btnCalc4);
            task1_4.Controls.Add(lblResult4);

            btnCalc4.Click += (s, e) => Task1_4(txtTime, lblResult4);

            panel.Controls.AddRange(new Control[] { task1_1, task1_2, task1_3, task1_4 });
            tabPage.Controls.Add(panel);
        }

        // 2
        private void SetupTab2(TabPage tabPage)
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.AutoScroll = true;
            panel.BackColor = Color.LightGray;

            int yPos = 30;

            // GroupBox для лучшей организации
            GroupBox buildingGroup = new GroupBox();
            buildingGroup.Text = "Административное здание";
            buildingGroup.Location = new Point(20, 20);
            buildingGroup.Size = new Size(500, 500);
            buildingGroup.Font = new Font("Arial", 11, FontStyle.Bold);
            int groupYPos = 40;
            // поля ввода
            TextBox txtName = CreateLabeledTextBox("Название:", 30, groupYPos, 300, buildingGroup);
            groupYPos += 45;
            TextBox txtAddress = CreateLabeledTextBox("Адрес:", 30, groupYPos, 300, buildingGroup);
            groupYPos += 45;
            TextBox txtFloors = CreateLabeledTextBox("Этажей:", 30, groupYPos, 300, buildingGroup);
            groupYPos += 45;
            TextBox txtYear = CreateLabeledTextBox("Год постройки:", 30, groupYPos, 300, buildingGroup);
            groupYPos += 45;
            TextBox txtArea = CreateLabeledTextBox("Площадь (м^2):", 30, groupYPos, 300, buildingGroup);
            groupYPos += 45;

            Label lblParking = new Label()
            {
                Text = "Парковка:",
                Location = new Point(30, groupYPos),
                Width = 100,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            CheckBox chkParking = new CheckBox()
            {
                Location = new Point(140, groupYPos),
                Text = "Есть парковка",
                Font = new Font("Arial", 10),
                Width = 150
            };
            buildingGroup.Controls.Add(lblParking);
            buildingGroup.Controls.Add(chkParking);
            groupYPos += 45;

            Button btnCreate = new Button()
            {
                Text = "Создать объект",
                Location = new Point(30, groupYPos),
                Width = 150,
                Height = 35,
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.LightGreen
            };
            buildingGroup.Controls.Add(btnCreate);
            groupYPos += 60;

            // вывод результата
            TextBox txtResult = new TextBox()
            {
                Location = new Point(30, groupYPos),
                Size = new Size(440, 128),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Arial", 10),
                BackColor = Color.White
            };
            buildingGroup.Controls.Add(txtResult);

            panel.Controls.Add(buildingGroup);
            tabPage.Controls.Add(panel);

            btnCreate.Click += (s, e) => Task2(txtName, txtAddress, txtFloors, txtYear, txtArea, chkParking, txtResult);
        }

        private GroupBox CreateTaskGroupBox(string title, int x, int y, int width, int height)
        {
            return new GroupBox()
            {
                Text = title,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.White
            };
        }

        private TextBox CreateLabeledTextBox(string label, int x, int y, int width, Control parent)
        {
            Label lbl = new Label()
            {
                Text = label,
                Location = new Point(x, y),
                Width = 120,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            TextBox txt = new TextBox()
            {
                Location = new Point(x + 130, y),
                Width = width,
                Font = new Font("Arial", 10)
            };
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }

        // Методы из 1-й лабы
        private void Task1_1(TextBox txtX, TextBox txtY, TextBox txtZ, Label resultLabel)
        {
            if (double.TryParse(txtX.Text, out double x) &&
                double.TryParse(txtY.Text, out double y) &&
                double.TryParse(txtZ.Text, out double z))
            {
                double e = 2.718;
                double a = Math.Abs(5 - 2 * e) / (1 + Math.Pow(x, 2) * (y - Math.Tan(z)));
                double b = Math.Abs(y - 4) + (Math.Pow(y - x, 2) / 6) + (Math.Pow(x - y, 2) / 7);
                resultLabel.Text = $"a = {a:F4}\nb = {b:F4}";
            }
            else
            {
                MessageBox.Show("Некорректные числа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Task1_2(TextBox[] coords, Label resultLabel)
        {
            double[] values = new double[6];
            for (int i = 0; i < 6; i++)
            {
                if (!double.TryParse(coords[i].Text, out values[i]))
                {
                    MessageBox.Show("Некорректные координаты", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (!IsValidTriangle(values[0], values[1], values[2], values[3], values[4], values[5]))
            {
                resultLabel.Text = "Треугольник не существует";
                return;
            }

            double A = Math.Sqrt(Math.Pow(values[2] - values[0], 2) + Math.Pow(values[3] - values[1], 2));
            double B = Math.Sqrt(Math.Pow(values[4] - values[0], 2) + Math.Pow(values[5] - values[1], 2));
            double C = Math.Sqrt(Math.Pow(values[2] - values[4], 2) + Math.Pow(values[3] - values[5], 2));
            double S = 0.5 * Math.Abs(values[0] * (values[3] - values[5]) + values[2] * (values[5] - values[1]) + values[4] * (values[1] - values[3]));
            double R = (A * B * C) / (4 * S);

            resultLabel.Text = $"R = {R:F4}";
        }

        private void Task1_3(TextBox txtNum1, TextBox txtNum2, Label resultLabel)
        {
            if (double.TryParse(txtNum1.Text, out double c1) &&
                double.TryParse(txtNum2.Text, out double c2))
            {
                if (c1 == c2)
                    resultLabel.Text = "Числа равны";
                else
                    resultLabel.Text = $"Числа не равны.\nСумма = {c1 + c2}  Произведение = {c1 * c2}";
            }
            else
            {
                MessageBox.Show("Некорректные числа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Task1_4(TextBox txtTime, Label resultLabel)
        {
            if (double.TryParse(txtTime.Text, out double time))
            {
                string daytime;
                if (time >= 0 && time <= 5) daytime = "ночь";
                else if (time >= 6 && time <= 11) daytime = "утро";
                else if (time >= 12 && time <= 17) daytime = "день";
                else if (time >= 18 && time <= 23) daytime = "вечер";
                else daytime = "некорректное время суток";

                resultLabel.Text = $"Сейчас {daytime}";
            }
            else
            {
                MessageBox.Show("Неправильное время", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Task2(TextBox txtName, TextBox txtAddress, TextBox txtFloors, TextBox txtYear, TextBox txtArea, CheckBox chkParking, TextBox resultBox)
        {
            AdministrativeBuilding building = new AdministrativeBuilding();
            building.Name = txtName.Text;
            building.Address = txtAddress.Text;

            if (!int.TryParse(txtFloors.Text, out building.Floors))
            {
                MessageBox.Show("Введите число этажей правильно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtYear.Text, out building.Year))
            {
                MessageBox.Show("Введите год правильно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!double.TryParse(txtArea.Text, out building.Area))
            {
                MessageBox.Show("Введите площадь правильно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            building.Parking = chkParking.Checked;

            resultBox.Text = $"/// АДМИНИСТРАТИВНОЕ | ЗДАНИЕ ///\r\n" +
                           $"Название: {building.Name}\r\n" +
                           $"Адрес: {building.Address}\r\n" +
                           $"Этажей: {building.Floors}\r\n" +
                           $"Год постройки: {building.Year}\r\n" +
                           $"Площадь (кв. м): {building.Area}\r\n" +
                           $"Парковка: {(building.Parking ? "Есть" : "Нет")}";
        }

        private bool IsValidTriangle(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            if ((x1 == x2 && y1 == y2) ||
                (x1 == x3 && y1 == y3) ||
                (x2 == x3 && y2 == y3))
            {
                return false;
            }
            double area = 0.5 * Math.Abs(x1 * (y2 - y3) + x2 * (y3 - y1) + x3 * (y1 - y2));
            if (area < 0.000001)
            {
                return false;
            }
            return true;
        }

        public struct AdministrativeBuilding
        {
            public string Name;
            public string Address;
            public int Floors;
            public int Year;
            public double Area;
            public bool Parking;
        }
    }
}