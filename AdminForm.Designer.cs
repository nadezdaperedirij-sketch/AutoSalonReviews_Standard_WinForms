namespace BeautySalonReviews;

partial class AdminForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label averageLabel = null!;
    private Label categoryStatsLabel = null!;
    private TextBox categoryStatsTextBox = null!;
    private Label criticalLabel = null!;
    private TextBox criticalTextBox = null!;
    private Label categoryFilterLabel = null!;
    private ComboBox categoryFilterComboBox = null!;
    private Label ratingFilterLabel = null!;
    private ComboBox ratingFilterComboBox = null!;
    private Button filterButton = null!;
    private Button refreshButton = null!;
    private DataGridView reviewsGrid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        averageLabel = new Label();
        categoryStatsLabel = new Label();
        categoryStatsTextBox = new TextBox();
        criticalLabel = new Label();
        criticalTextBox = new TextBox();
        categoryFilterLabel = new Label();
        categoryFilterComboBox = new ComboBox();
        ratingFilterLabel = new Label();
        ratingFilterComboBox = new ComboBox();
        filterButton = new Button();
        refreshButton = new Button();
        reviewsGrid = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)reviewsGrid).BeginInit();
        SuspendLayout();
        // 
        // averageLabel
        // 
        averageLabel.AutoSize = true;
        averageLabel.Font = new Font("Sylfaen", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
        averageLabel.ForeColor = Color.White;
        averageLabel.Location = new Point(18, 15);
        averageLabel.Name = "averageLabel";
        averageLabel.Size = new Size(166, 25);
        averageLabel.TabIndex = 0;
        averageLabel.Text = "Средняя оценка:";
        // 
        // categoryStatsLabel
        // 
        categoryStatsLabel.AutoSize = true;
        categoryStatsLabel.ForeColor = Color.White;
        categoryStatsLabel.Location = new Point(18, 48);
        categoryStatsLabel.Name = "categoryStatsLabel";
        categoryStatsLabel.Size = new Size(182, 15);
        categoryStatsLabel.TabIndex = 1;
        categoryStatsLabel.Text = "Средняя оценка по категориям:";
        // 
        // categoryStatsTextBox
        // 
        categoryStatsTextBox.BackColor = Color.Gray;
        categoryStatsTextBox.Location = new Point(210, 45);
        categoryStatsTextBox.Multiline = true;
        categoryStatsTextBox.Name = "categoryStatsTextBox";
        categoryStatsTextBox.ReadOnly = true;
        categoryStatsTextBox.Size = new Size(650, 65);
        categoryStatsTextBox.TabIndex = 2;
        // 
        // criticalLabel
        // 
        criticalLabel.AutoSize = true;
        criticalLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        criticalLabel.ForeColor = Color.White;
        criticalLabel.Location = new Point(18, 415);
        criticalLabel.Name = "criticalLabel";
        criticalLabel.Size = new Size(212, 15);
        criticalLabel.TabIndex = 10;
        criticalLabel.Text = "Критические отзывы (оценка 1–2):";
        // 
        // criticalTextBox
        // 
        criticalTextBox.BackColor = Color.Gray;
        criticalTextBox.ForeColor = Color.White;
        criticalTextBox.Location = new Point(18, 440);
        criticalTextBox.Multiline = true;
        criticalTextBox.Name = "criticalTextBox";
        criticalTextBox.ReadOnly = true;
        criticalTextBox.ScrollBars = ScrollBars.Vertical;
        criticalTextBox.Size = new Size(860, 110);
        criticalTextBox.TabIndex = 11;
        // 
        // categoryFilterLabel
        // 
        categoryFilterLabel.AutoSize = true;
        categoryFilterLabel.ForeColor = Color.White;
        categoryFilterLabel.Location = new Point(18, 130);
        categoryFilterLabel.Name = "categoryFilterLabel";
        categoryFilterLabel.Size = new Size(66, 15);
        categoryFilterLabel.TabIndex = 3;
        categoryFilterLabel.Text = "Категория:";
        // 
        // categoryFilterComboBox
        // 
        categoryFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryFilterComboBox.Items.AddRange(new object[] { "Все категории", "Покупка автомобиля", "Качество автомобиля", "Работа менеджера", "Сервисное обслуживание", "Скорость оформления" });
        categoryFilterComboBox.Location = new Point(90, 126);
        categoryFilterComboBox.Name = "categoryFilterComboBox";
        categoryFilterComboBox.Size = new Size(250, 23);
        categoryFilterComboBox.TabIndex = 4;
        // 
        // ratingFilterLabel
        // 
        ratingFilterLabel.AutoSize = true;
        ratingFilterLabel.Location = new Point(285, 130);
        ratingFilterLabel.Name = "ratingFilterLabel";
        ratingFilterLabel.Size = new Size(51, 15);
        ratingFilterLabel.TabIndex = 5;
        ratingFilterLabel.Text = "Оценка:";
        // 
        // ratingFilterComboBox
        // 
        ratingFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        ratingFilterComboBox.Items.AddRange(new object[] { "Любая оценка", "1", "2", "3", "4", "5", "1–2 (критические)" });
        ratingFilterComboBox.Location = new Point(415, 126);
        ratingFilterComboBox.Name = "ratingFilterComboBox";
        ratingFilterComboBox.Size = new Size(160, 23);
        ratingFilterComboBox.TabIndex = 6;
        // 
        // filterButton
        // 
        filterButton.BackColor = Color.Maroon;
        filterButton.ForeColor = Color.White;
        filterButton.Location = new Point(585, 125);
        filterButton.Name = "filterButton";
        filterButton.Size = new Size(75, 30);
        filterButton.TabIndex = 7;
        filterButton.Text = "Фильтр";
        filterButton.UseVisualStyleBackColor = false;
        filterButton.Click += filterButton_Click;
        // 
        // refreshButton
        // 
        refreshButton.BackColor = Color.Maroon;
        refreshButton.ForeColor = Color.White;
        refreshButton.Location = new Point(665, 125);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(85, 30);
        refreshButton.TabIndex = 8;
        refreshButton.Text = "Обновить";
        refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Click += refreshButton_Click;
        // 
        // reviewsGrid
        // 
        reviewsGrid.AllowUserToAddRows = false;
        reviewsGrid.AllowUserToDeleteRows = false;
        reviewsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        reviewsGrid.BackgroundColor = Color.Black;
        reviewsGrid.GridColor = Color.Maroon;
        reviewsGrid.Location = new Point(18, 170);
        reviewsGrid.Name = "reviewsGrid";
        reviewsGrid.ReadOnly = true;
        reviewsGrid.RowHeadersVisible = false;
        reviewsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        reviewsGrid.Size = new Size(860, 230);
        reviewsGrid.TabIndex = 9;
        // 
        // AdminForm
        // 
        BackColor = Color.Black;
        ClientSize = new Size(900, 650);
        Controls.Add(averageLabel);
        Controls.Add(categoryStatsLabel);
        Controls.Add(categoryStatsTextBox);
        Controls.Add(categoryFilterLabel);
        Controls.Add(categoryFilterComboBox);
        Controls.Add(ratingFilterLabel);
        Controls.Add(ratingFilterComboBox);
        Controls.Add(filterButton);
        Controls.Add(refreshButton);
        Controls.Add(reviewsGrid);
        Controls.Add(criticalLabel);
        Controls.Add(criticalTextBox);
        Name = "AdminForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Панель администратора";
        ((System.ComponentModel.ISupportInitialize)reviewsGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
