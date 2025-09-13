using CLIPSNET;
using System.Diagnostics;

namespace ClipsFront
{
    public partial class Form1 : Form
    {
        private Label lblName, lblProjectType, lblBudget, lblArea, lblSeason, lblExperience;
        private TextBox txtName, txtArea;
        private ComboBox cmbProjectType, cmbBudget, cmbSeason, cmbExperience;
        private Button btnGetRecommendation;
        private RichTextBox rtbResults;
        private TableLayoutPanel mainLayout;

        public Form1()
        {
            InitializeComponent();
            Setup();
        }

        private void Setup()
        {
            this.Text = "Система рекомендаций строительных материалов";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Создаем основной layout
            mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 8,
                Padding = new Padding(10)
            };

            // Настройка колонок и строк
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));

            for (int i = 0; i < 7; i++)
            {
                mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            }
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Имя заказчика
            lblName = new Label { Text = "Имя заказчика:", Anchor = AnchorStyles.Left, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            txtName = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, Text = "Тест" };
            mainLayout.Controls.Add(lblName, 0, 0);
            mainLayout.Controls.Add(txtName, 1, 0);

            // Тип проекта
            lblProjectType = new Label { Text = "Тип проекта:", Anchor = AnchorStyles.Left, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            cmbProjectType = new ComboBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbProjectType.Items.AddRange(new string[] { "дом", "ремонт", "кровля", "ландшафт" });
            cmbProjectType.SelectedIndex = 0;
            mainLayout.Controls.Add(lblProjectType, 0, 1);
            mainLayout.Controls.Add(cmbProjectType, 1, 1);

            // Бюджет
            lblBudget = new Label { Text = "Бюджет:", Anchor = AnchorStyles.Left, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            cmbBudget = new ComboBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbBudget.Items.AddRange(new string[] { "низкий", "средний", "высокий", "премиум" });
            cmbBudget.SelectedIndex = 0;
            mainLayout.Controls.Add(lblBudget, 0, 2);
            mainLayout.Controls.Add(cmbBudget, 1, 2);

            // Площадь
            lblArea = new Label { Text = "Площадь (м²):", Anchor = AnchorStyles.Left, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            txtArea = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, Text = "20" };
            mainLayout.Controls.Add(lblArea, 0, 3);
            mainLayout.Controls.Add(txtArea, 1, 3);

            // Сезон
            lblSeason = new Label { Text = "Сезон:", Anchor = AnchorStyles.Left, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            cmbSeason = new ComboBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbSeason.Items.AddRange(new string[] { "весна", "лето", "осень", "зима" });
            cmbSeason.SelectedIndex = 1; // лето по умолчанию
            mainLayout.Controls.Add(lblSeason, 0, 4);
            mainLayout.Controls.Add(cmbSeason, 1, 4);

            // Опыт
            lblExperience = new Label { Text = "Опыт:", Anchor = AnchorStyles.Left, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
            cmbExperience = new ComboBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbExperience.Items.AddRange(new string[] { "новичок", "любитель", "профи" });
            cmbExperience.SelectedIndex = 0;
            mainLayout.Controls.Add(lblExperience, 0, 5);
            mainLayout.Controls.Add(cmbExperience, 1, 5);

            // Кнопка получения рекомендаций
            btnGetRecommendation = new Button
            {
                Text = "Получить рекомендации",
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Height = 30,
                UseVisualStyleBackColor = true
            };
            btnGetRecommendation.Click += BtnGetRecommendation_Click;
            mainLayout.SetColumnSpan(btnGetRecommendation, 2);
            mainLayout.Controls.Add(btnGetRecommendation, 0, 6);

            // Область результатов
            rtbResults = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new System.Drawing.Font("Consolas", 9F),
                BackColor = System.Drawing.SystemColors.Window
            };
            mainLayout.SetColumnSpan(rtbResults, 2);
            mainLayout.Controls.Add(rtbResults, 0, 7);

            this.Controls.Add(mainLayout);
        }

        private void BtnGetRecommendation_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверка корректности введенных данных
                if (!int.TryParse(txtArea.Text, out int area) || area <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректную площадь (положительное число).",
                                  "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Пожалуйста, введите имя заказчика.",
                                  "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                rtbResults.Clear();
                rtbResults.AppendText("Обработка запроса...\n\n");
                Application.DoEvents();

                // Создание и настройка CLIPS окружения
                CLIPSNET.Environment clips = new CLIPSNET.Environment();

                // Загрузка базы знаний
                clips.Load("base.clp");
                clips.Watch(CLIPSNET.Environment.RULES);
                clips.Reset();

                // Формирование строки для создания факта заказчика
                string assertString = $"(assert (заказчик " +
                                    $"(имя \"{txtName.Text}\") " +
                                    $"(тип-проекта {cmbProjectType.SelectedItem}) " +
                                    $"(бюджет {cmbBudget.SelectedItem}) " +
                                    $"(площадь {area}) " +
                                    $"(сезон {cmbSeason.SelectedItem}) " +
                                    $"(опыт {cmbExperience.SelectedItem})))";

                rtbResults.AppendText($"Входные данные:\n");
                rtbResults.AppendText($"- Имя: {txtName.Text}\n");
                rtbResults.AppendText($"- Тип проекта: {cmbProjectType.SelectedItem}\n");
                rtbResults.AppendText($"- Бюджет: {cmbBudget.SelectedItem}\n");
                rtbResults.AppendText($"- Площадь: {area} м²\n");
                rtbResults.AppendText($"- Сезон: {cmbSeason.SelectedItem}\n");
                rtbResults.AppendText($"- Опыт: {cmbExperience.SelectedItem}\n\n");

                // Добавление факта в базу знаний
                clips.Eval(assertString);

                // Запуск правил
                clips.Run();

                // Получение рекомендаций
                string evalStr = "(find-all-facts ((?f рекомендация)) TRUE)";
                MultifieldValue allRecommendations = (MultifieldValue)clips.Eval(evalStr);

                if (allRecommendations.Count == 0)
                {
                    rtbResults.AppendText("Рекомендации не найдены. Возможно, нет подходящих правил в базе знаний.\n");
                }
                else
                {
                    rtbResults.AppendText($"Найдено рекомендаций: {allRecommendations.Count}\n\n");
                    rtbResults.AppendText("=== РЕКОМЕНДАЦИИ ===\n\n");

                    int counter = 1;
                    foreach (FactAddressValue recommendationFact in allRecommendations)
                    {
                        try
                        {
                            string клиент = recommendationFact.GetSlotValue("клиент")?.ToString() ?? "Не указан";
                            string материал = recommendationFact.GetSlotValue("материал")?.ToString() ?? "Не указан";
                            string количество = recommendationFact.GetSlotValue("количество")?.ToString() ?? "Не указано";
                            string стоимость = recommendationFact.GetSlotValue("общая-стоимость")?.ToString() ?? "Не указана";
                            string приоритет = recommendationFact.GetSlotValue("приоритет")?.ToString() ?? "Не указан";
                            string обоснование = recommendationFact.GetSlotValue("обоснование")?.ToString() ?? "Не указано";

                            rtbResults.AppendText($"Рекомендация #{counter}:\n");
                            rtbResults.AppendText($"  Клиент: {клиент}\n");
                            rtbResults.AppendText($"  Материал: {материал}\n");
                            rtbResults.AppendText($"  Количество: {количество}\n");
                            rtbResults.AppendText($"  Стоимость: {стоимость}\n");
                            rtbResults.AppendText($"  Приоритет: {приоритет}\n");
                            rtbResults.AppendText($"  Обоснование: {обоснование}\n");
                            rtbResults.AppendText($"{new string('-', 50)}\n");

                            // Логирование в Debug (как в оригинальном коде)
                            Debug.WriteLine($"Рекомендация для {клиент}: {материал}, Стоимость: {стоимость}");

                            counter++;
                        }
                        catch (Exception ex)
                        {
                            rtbResults.AppendText($"Ошибка при обработке рекомендации #{counter}: {ex.Message}\n");
                            counter++;
                        }
                    }
                }

                rtbResults.AppendText("\nОбработка завершена.");
                rtbResults.SelectionStart = 0;
                rtbResults.ScrollToCaret();
            }
            catch (Exception ex)
            {
                string errorMessage = $"Ошибка при работе с CLIPS:\n{ex.Message}";
                rtbResults.Clear();
                rtbResults.AppendText(errorMessage);
                MessageBox.Show(errorMessage, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Debug.WriteLine($"CLIPS Error: {ex}");
            }
        }
    }
}
