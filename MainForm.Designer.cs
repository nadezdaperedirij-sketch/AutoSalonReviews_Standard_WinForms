namespace BeautySalonReviews;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label titleLabel = null!;
    private Label nameLabel = null!;
    private TextBox nameTextBox = null!;
    private Label dateLabel = null!;
    private DateTimePicker datePicker = null!;
    private Label categoryLabel = null!;
    private ComboBox categoryComboBox = null!;
    private Label ratingLabel = null!;
    private NumericUpDown ratingNumeric = null!;
    private Label commentLabel = null!;
    private TextBox commentTextBox = null!;
    private Button sendButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        titleLabel = new Label();
        nameLabel = new Label();
        nameTextBox = new TextBox();
        dateLabel = new Label();
        datePicker = new DateTimePicker();
        categoryLabel = new Label();
        categoryComboBox = new ComboBox();
        ratingLabel = new Label();
        ratingNumeric = new NumericUpDown();
        commentLabel = new Label();
        commentTextBox = new TextBox();
        sendButton = new Button();
        ((System.ComponentModel.ISupportInitialize)ratingNumeric).BeginInit();
        SuspendLayout();
        // 
        // titleLabel
        // 
        titleLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        titleLabel.ForeColor = Color.Maroon;
        titleLabel.Location = new Point(105, 42);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(640, 45);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "ОТЗЫВ О ПОКУПКЕ ИЛИ ОБСЛУЖИВАНИИ";
        titleLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // nameLabel
        // 
        nameLabel.AutoSize = true;
        nameLabel.ForeColor = Color.Maroon;
        nameLabel.Location = new Point(125, 125);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(143, 15);
        nameLabel.TabIndex = 1;
        nameLabel.Text = "ВАШЕ ИМЯ / НИКНЕЙМ:";
        // 
        // nameTextBox
        // 
        nameTextBox.BackColor = Color.Gray;
        nameTextBox.Location = new Point(335, 120);
        nameTextBox.Name = "nameTextBox";
        nameTextBox.Size = new Size(360, 23);
        nameTextBox.TabIndex = 2;
        // 
        // dateLabel
        // 
        dateLabel.AutoSize = true;
        dateLabel.ForeColor = Color.Maroon;
        dateLabel.Location = new Point(125, 170);
        dateLabel.Name = "dateLabel";
        dateLabel.Size = new Size(40, 15);
        dateLabel.TabIndex = 3;
        dateLabel.Text = "ДАТА:";
        // 
        // datePicker
        // 
        datePicker.CalendarMonthBackground = Color.Gray;
        datePicker.Format = DateTimePickerFormat.Short;
        datePicker.Location = new Point(335, 165);
        datePicker.Name = "datePicker";
        datePicker.Size = new Size(180, 23);
        datePicker.TabIndex = 4;
        // 
        // categoryLabel
        // 
        categoryLabel.AutoSize = true;
        categoryLabel.ForeColor = Color.Maroon;
        categoryLabel.Location = new Point(125, 215);
        categoryLabel.Name = "categoryLabel";
        categoryLabel.Size = new Size(75, 15);
        categoryLabel.TabIndex = 5;
        categoryLabel.Text = "КАТЕГОРИЯ:";
        // 
        // categoryComboBox
        // 
        categoryComboBox.BackColor = Color.Gray;
        categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryComboBox.Items.AddRange(new object[] { "Покупка автомобиля", "Качество автомобиля", "Работа менеджера", "Сервисное обслуживание", "Скорость оформления" });
        categoryComboBox.Location = new Point(335, 210);
        categoryComboBox.Name = "categoryComboBox";
        categoryComboBox.Size = new Size(360, 23);
        categoryComboBox.TabIndex = 6;
        // 
        // ratingLabel
        // 
        ratingLabel.AutoSize = true;
        ratingLabel.ForeColor = Color.Maroon;
        ratingLabel.Location = new Point(125, 260);
        ratingLabel.Name = "ratingLabel";
        ratingLabel.Size = new Size(87, 15);
        ratingLabel.TabIndex = 7;
        ratingLabel.Text = "ОЦЕНКА (1–5):";
        // 
        // ratingNumeric
        // 
        ratingNumeric.BackColor = Color.White;
        ratingNumeric.Location = new Point(335, 255);
        ratingNumeric.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
        ratingNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        ratingNumeric.Name = "ratingNumeric";
        ratingNumeric.Size = new Size(90, 23);
        ratingNumeric.TabIndex = 8;
        ratingNumeric.Value = new decimal(new int[] { 5, 0, 0, 0 });
        // 
        // commentLabel
        // 
        commentLabel.AutoSize = true;
        commentLabel.ForeColor = Color.Maroon;
        commentLabel.Location = new Point(125, 305);
        commentLabel.Name = "commentLabel";
        commentLabel.Size = new Size(77, 15);
        commentLabel.TabIndex = 9;
        commentLabel.Text = "ВАШ ОТЗЫВ:";
        // 
        // commentTextBox
        // 
        commentTextBox.BackColor = Color.Gray;
        commentTextBox.Location = new Point(335, 300);
        commentTextBox.Multiline = true;
        commentTextBox.Name = "commentTextBox";
        commentTextBox.ScrollBars = ScrollBars.Vertical;
        commentTextBox.Size = new Size(360, 125);
        commentTextBox.TabIndex = 10;
        // 
        // sendButton
        // 
        sendButton.BackColor = Color.Maroon;
        sendButton.ForeColor = Color.White;
        sendButton.Location = new Point(335, 455);
        sendButton.Name = "sendButton";
        sendButton.Size = new Size(220, 42);
        sendButton.TabIndex = 11;
        sendButton.Text = "ОТПРАВИТЬ ОТЗЫВ";
        sendButton.UseVisualStyleBackColor = false;
        sendButton.Click += sendButton_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Black;
        ClientSize = new Size(1200, 680);
        Controls.Add(titleLabel);
        Controls.Add(nameLabel);
        Controls.Add(nameTextBox);
        Controls.Add(dateLabel);
        Controls.Add(datePicker);
        Controls.Add(categoryLabel);
        Controls.Add(categoryComboBox);
        Controls.Add(ratingLabel);
        Controls.Add(ratingNumeric);
        Controls.Add(commentLabel);
        Controls.Add(commentTextBox);
        Controls.Add(sendButton);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Автосалон — новый отзыв";
        ((System.ComponentModel.ISupportInitialize)ratingNumeric).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
