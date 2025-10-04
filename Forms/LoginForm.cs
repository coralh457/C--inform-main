using System;
using System.Drawing;
using System.Windows.Forms;
using UniversityWinForms.Models;
using UniversityWinForms.Services;

namespace UniversityWinForms.Forms
{
    public class LoginForm : Form
    {
        private TextBox _txtUser = new();
        private TextBox _txtPass = new() { UseSystemPasswordChar = true };
        private Button _btnLogin = new();
        private Button _btnRegister = new();
        private Label _lblStatus = new();

        public LoginForm()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "מערכת אוניברסיטה - כניסה";
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(440, 200);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblUser = new Label { Text = "שם משתמש:", AutoSize = true, Top = 30, Left = 320 };
            var lblPass = new Label { Text = "סיסמה:", AutoSize = true, Top = 70, Left = 360 };

            _txtUser.SetBounds(30, 25, 280, 30);
            _txtPass.SetBounds(30, 65, 280, 30);

            _btnLogin.Text = "התחבר/י";
            _btnLogin.SetBounds(30, 110, 130, 40);
            _btnLogin.Click += (s, e) => DoLogin();

            _btnRegister.Text = "הרשמה";
            _btnRegister.SetBounds(180, 110, 130, 40);
            _btnRegister.Click += (s, e) => OpenRegisterForm();

            _lblStatus.AutoSize = true;
            _lblStatus.ForeColor = Color.DarkRed;
            _lblStatus.Top = 160;
            _lblStatus.Left = 30;

            Controls.AddRange(new Control[]
            {
                lblUser, _txtUser, lblPass, _txtPass, _btnLogin, _btnRegister, _lblStatus
            });
        }

        private void DoLogin()
        {
            try
            {
                var user = AuthService.Login(_txtUser.Text.Trim(), _txtPass.Text);
                if (user == null)
                {
                    _lblStatus.Text = "משתמש לא נמצא או סיסמה שגויה.";
                    return;
                }
                Hide();
                using var main = new MainForm(user);
                main.ShowDialog();
                Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenRegisterForm()
        {
            using var registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }
    }
}
