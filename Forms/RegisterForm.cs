using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using UniversityWinForms.Models;
using UniversityWinForms.Services;

namespace UniversityWinForms.Forms
{
    public class RegisterForm : Form
    {
        private TextBox _txtUser = new();
        private TextBox _txtPass = new() { UseSystemPasswordChar = true };
        private TextBox _txtEmail = new();
        private TextBox _txtId = new();
        private TextBox _txtPhone = new();
        private NumericUpDown _numAge = new();
        private ComboBox _cmbRole = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private TextBox _txtSpecialization = new();
        private Label _lblSpecialization = new();
        private Button _btnRegister = new();
        private Button _btnCancel = new();
        private Button _btnUploadImage = new();
        private PictureBox _picPreview = new();
        private Label _lblStatus = new();
        private string _selectedImagePath = "";

        public RegisterForm()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "מערכת אוניברסיטה - הרשמה";
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(500, 600);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblUser = new Label { Text = "שם משתמש:", AutoSize = true, Top = 30, Left = 380 };
            var lblPass = new Label { Text = "סיסמה:", AutoSize = true, Top = 70, Left = 420 };
            var lblEmail = new Label { Text = "אימייל:", AutoSize = true, Top = 110, Left = 420 };
            var lblId = new Label { Text = "ת.ז (מספר):", AutoSize = true, Top = 150, Left = 360 };
            var lblPhone = new Label { Text = "טלפון:", AutoSize = true, Top = 190, Left = 420 };
            var lblAge = new Label { Text = "גיל:", AutoSize = true, Top = 230, Left = 420 };
            var lblRole = new Label { Text = "תפקיד:", AutoSize = true, Top = 270, Left = 420 };
            _lblSpecialization = new Label { Text = "התמחות:", AutoSize = true, Top = 310, Left = 420, Visible = false };
            var lblImage = new Label { Text = "תמונה:", AutoSize = true, Top = 350, Left = 420 };

            _txtUser.SetBounds(30, 25, 280, 30);
            _txtPass.SetBounds(30, 65, 280, 30);
            _txtEmail.SetBounds(30, 105, 280, 30);
            _txtId.SetBounds(30, 145, 280, 30);
            _txtPhone.SetBounds(30, 185, 280, 30);
            
            _numAge.SetBounds(30, 225, 280, 30);
            _numAge.Minimum = 16;
            _numAge.Maximum = 100;
            _numAge.Value = 18;

            _cmbRole.SetBounds(30, 265, 280, 30);
            _cmbRole.Items.AddRange(new object[] { "סטודנט/ית", "מורה", "ראש/ת מחלקה" });
            _cmbRole.SelectedIndex = 0;
            _cmbRole.SelectedIndexChanged += CmbRole_SelectedIndexChanged;

            _txtSpecialization.SetBounds(30, 305, 280, 30);
            _txtSpecialization.Visible = false;

            _btnUploadImage.Text = "בחר תמונה";
            _btnUploadImage.SetBounds(30, 345, 100, 30);
            _btnUploadImage.Click += BtnUploadImage_Click;

            _picPreview.SetBounds(140, 345, 80, 80);
            _picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            _picPreview.BorderStyle = BorderStyle.FixedSingle;

            _btnRegister.Text = "הרשמה";
            _btnRegister.SetBounds(30, 440, 130, 40);
            _btnRegister.Click += (s, e) => DoRegister();

            _btnCancel.Text = "ביטול";
            _btnCancel.SetBounds(180, 440, 130, 40);
            _btnCancel.Click += (s, e) => Close();

            _lblStatus.AutoSize = true;
            _lblStatus.ForeColor = Color.DarkRed;
            _lblStatus.Top = 490;
            _lblStatus.Left = 30;

            Controls.AddRange(new Control[]
            {
                lblUser, _txtUser, lblPass, _txtPass, lblEmail, _txtEmail, 
                lblId, _txtId, lblPhone, _txtPhone, lblAge, _numAge,
                lblRole, _cmbRole, _lblSpecialization, _txtSpecialization, lblImage, _btnUploadImage, _picPreview,
                _btnRegister, _btnCancel, _lblStatus
            });
        }

        private void CmbRole_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool isTeacher = _cmbRole.SelectedIndex == 1; // מורה is at index 1
            _lblSpecialization.Visible = isTeacher;
            _txtSpecialization.Visible = isTeacher;
            
            if (isTeacher)
            {
                _txtSpecialization.Focus();
            }
        }

        private void BtnUploadImage_Click(object? sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Title = "בחר תמונה"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                _selectedImagePath = openFileDialog.FileName;
                _picPreview.Image = Image.FromFile(_selectedImagePath);
            }
        }

        private void DoRegister()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_txtUser.Text) || string.IsNullOrWhiteSpace(_txtPass.Text) || 
                    string.IsNullOrWhiteSpace(_txtEmail.Text) || string.IsNullOrWhiteSpace(_txtId.Text) ||
                    string.IsNullOrWhiteSpace(_txtPhone.Text))
                {
                    _lblStatus.Text = "יש למלא את כל השדות החובה.";
                    return;
                }

                // Check if teacher specialization is required
                if (_cmbRole.SelectedIndex == 1 && string.IsNullOrWhiteSpace(_txtSpecialization.Text)) // מורה is at index 1
                {
                    _lblStatus.Text = "יש למלא את שדה ההתמחות למורה.";
                    return;
                }

                // Validate ID is a number
                if (!int.TryParse(_txtId.Text.Trim(), out int idNumber))
                {
                    _lblStatus.Text = "ת.ז חייבת להיות מספר.";
                    return;
                }

                // Validate age
                if (_numAge.Value < 16 || _numAge.Value > 100)
                {
                    _lblStatus.Text = "גיל חייב להיות בין 16 ל-100.";
                    return;
                }

                Role role = _cmbRole.SelectedIndex switch
                {
                    0 => Role.Student,
                    1 => Role.TA,
                    2 => Role.HeadOfDepartment,
                    _ => Role.Student
                };

                var user = AuthService.Register(_txtUser.Text.Trim(), _txtEmail.Text.Trim(), _txtPass.Text, role, idNumber.ToString());
                
                // Set additional user properties
                user.PhoneNumber = _txtPhone.Text.Trim();
                user.Age = (int)_numAge.Value;
                
                // Set specialization for teachers
                if (user is TA teacher)
                {
                    teacher.Specialization = _txtSpecialization.Text.Trim();
                }
                
                // Handle image upload
                if (!string.IsNullOrEmpty(_selectedImagePath))
                {
                    user.PicturePath = DataService.SaveUserImage(_selectedImagePath, user.Id);
                }

                // Save the updated user
                var users = DataService.LoadUsers();
                var existingUser = users.FirstOrDefault(u => u.Id == user.Id);
                if (existingUser != null)
                {
                    existingUser.PhoneNumber = user.PhoneNumber;
                    existingUser.Age = user.Age;
                    existingUser.PicturePath = user.PicturePath;
                    
                    // Update specialization for teachers
                    if (existingUser is TA existingTeacher && user is TA newTeacher)
                    {
                        existingTeacher.Specialization = newTeacher.Specialization;
                    }
                }
                DataService.SaveUsers(users);

                _lblStatus.ForeColor = Color.DarkGreen;
                _lblStatus.Text = "נרשמת בהצלחה! עכשיו אפשר להתחבר.";
                
                // Clear form after successful registration
                _txtUser.Clear();
                _txtPass.Clear();
                _txtEmail.Clear();
                _txtId.Clear();
                _txtPhone.Clear();
                _txtSpecialization.Clear();
                _numAge.Value = 18;
                _cmbRole.SelectedIndex = 0;
                _picPreview.Image = null;
                _selectedImagePath = "";
                _lblSpecialization.Visible = false;
                _txtSpecialization.Visible = false;
            }
            catch (Exception ex)
            {
                _lblStatus.ForeColor = Color.DarkRed;
                _lblStatus.Text = ex.Message;
            }
        }
    }
}

