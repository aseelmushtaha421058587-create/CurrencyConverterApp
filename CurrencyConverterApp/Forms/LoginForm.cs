using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public partial class LoginForm : Form
    {
        private TextBox _txtUsername;
        private Button _btnLogin;
        private Label _lblTitle;
        private Label _lblHint;

        public string LoggedInUsername { get; private set; }

        public LoginForm()
        {

            BuildLoginUi();
        }

        private void BuildLoginUi()
        {
            this.Text = "Currency Converter - Login";
            this.Size = new Size(420, 240);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(24, 26, 32);
            this.ForeColor = Color.White;

            _lblTitle = new Label
            {
                Text = "تسجيل الدخول إلى محول العملات",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 20),
                Size = new Size(365, 35)
            };

            _lblHint = new Label
            {
                Text = "أدخل اسم المستخدم لحفظ عملاتك المفضلة:",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.LightGray,
                Location = new Point(35, 68),
                Size = new Size(340, 22)
            };

            _txtUsername = new TextBox
            {
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(35, 95),
                Size = new Size(335, 28),
                Text = "student"
            };

            _btnLogin = new Button
            {
                Text = "دخول",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(35, 138),
                Size = new Size(335, 36),
                Cursor = Cursors.Hand
            };
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.Click += BtnLogin_Click;

            this.AcceptButton = _btnLogin;

            this.Controls.Add(_lblTitle);
            this.Controls.Add(_lblHint);
            this.Controls.Add(_txtUsername);
            this.Controls.Add(_btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = _txtUsername.Text?.Trim();
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("يرجى إدخال اسم مستخدم صحيح.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtUsername.Focus();
                return;
            }

            LoggedInUsername = username;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}