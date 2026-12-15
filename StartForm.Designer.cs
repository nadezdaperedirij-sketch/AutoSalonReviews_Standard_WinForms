namespace BeautySalonReviews;

partial class StartForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private GroupBox loginGroupBox = null!;
    private Button userButton = null!;
    private Label passwordLabel = null!;
    private TextBox passwordTextBox = null!;
    private Button adminButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        titleLabel = new Label();
        subtitleLabel = new Label();
        loginGroupBox = new GroupBox();
        userButton = new Button();
        passwordLabel = new Label();
        passwordTextBox = new TextBox();
        adminButton = new Button();
        loginGroupBox.SuspendLayout();
        SuspendLayout();
        // 
        // titleLabel
        // 
        titleLabel.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
        titleLabel.ForeColor = Color.Maroon;
        titleLabel.Location = new Point(280, 125);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(640, 55);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "АВТОСАЛОН";
        titleLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // subtitleLabel
        // 
        subtitleLabel.Font = new Font("Segoe UI", 10F);
        subtitleLabel.ForeColor = Color.Maroon;
        subtitleLabel.Location = new Point(280, 180);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(640, 30);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "ОЦЕНКА КАЧЕСТВА ОБСЛУЖИВАНИЯ";
        subtitleLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // loginGroupBox
        // 
        loginGroupBox.Controls.Add(userButton);
        loginGroupBox.Controls.Add(passwordLabel);
        loginGroupBox.Controls.Add(passwordTextBox);
        loginGroupBox.Controls.Add(adminButton);
        loginGroupBox.ForeColor = Color.FromArgb(220, 20, 28);
        loginGroupBox.Location = new Point(385, 230);
        loginGroupBox.Name = "loginGroupBox";
        loginGroupBox.Size = new Size(430, 230);
        loginGroupBox.TabIndex = 2;
        loginGroupBox.TabStop = false;
        loginGroupBox.Text = "ДОСТУП К СИСТЕМЕ";
        // 
        // userButton
        // 
        userButton.Location = new Point(22, 38);
        userButton.Name = "userButton";
        userButton.Size = new Size(384, 40);
        userButton.TabIndex = 0;
        userButton.Text = "ОСТАВИТЬ ОТЗЫВ";
        userButton.Click += userButton_Click;
        // 
        // passwordLabel
        // 
        passwordLabel.AutoSize = true;
        passwordLabel.Location = new Point(22, 98);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(171, 15);
        passwordLabel.TabIndex = 1;
        passwordLabel.Text = "ПАРОЛЬ АДМИНИСТРАТОРА";
        // 
        // passwordTextBox
        // 
        passwordTextBox.BackColor = Color.Gray;
        passwordTextBox.Location = new Point(22, 123);
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.Size = new Size(384, 23);
        passwordTextBox.TabIndex = 2;
        passwordTextBox.UseSystemPasswordChar = true;
        // 
        // adminButton
        // 
        adminButton.Location = new Point(22, 169);
        adminButton.Name = "adminButton";
        adminButton.Size = new Size(384, 36);
        adminButton.TabIndex = 3;
        adminButton.Text = "ВОЙТИ КАК АДМИНИСТРАТОР";
        adminButton.Click += adminButton_Click;
        // 
        // StartForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Black;
        ClientSize = new Size(1200, 680);
        Controls.Add(titleLabel);
        Controls.Add(subtitleLabel);
        Controls.Add(loginGroupBox);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "StartForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Автосалон — обратная связь";
        loginGroupBox.ResumeLayout(false);
        loginGroupBox.PerformLayout();
        ResumeLayout(false);
    }
}
