using System;
using System.Drawing;
using System.Windows.Forms;
using UniversityWinForms.Models;

namespace UniversityWinForms.Forms
{
    /// <summary>
    /// Dialog for adding or editing courses
    /// </summary>
    public partial class CourseDialog : Form
    {
        private readonly Course? _originalCourse;
        public Course Course { get; private set; } = new();

        private TextBox _txtCode = new();
        private TextBox _txtName = new();
        private NumericUpDown _numCredits = new();
        private Button _btnOK = new();
        private Button _btnCancel = new();

        public CourseDialog(Course? course = null)
        {
            _originalCourse = course;
            InitializeComponent();
            
            if (course != null)
            {
                _txtCode.Text = course.Code;
                _txtName.Text = course.Name;
                _numCredits.Value = course.Credits;
            }
        }

        private void InitializeComponent()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = _originalCourse == null ? "הוספת קורס חדש" : "עריכת קורס";
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(400, 250);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblCode = new Label { Text = "קוד קורס:", AutoSize = true };
            lblCode.SetBounds(20, 30, 80, 30);

            _txtCode.SetBounds(120, 28, 200, 30);

            var lblName = new Label { Text = "שם קורס:", AutoSize = true };
            lblName.SetBounds(20, 70, 80, 30);

            _txtName.SetBounds(120, 68, 200, 30);

            var lblCredits = new Label { Text = "נקודות זכות:", AutoSize = true };
            lblCredits.SetBounds(20, 110, 100, 30);

            _numCredits.Minimum = 1;
            _numCredits.Maximum = 10;
            _numCredits.Value = 3;
            _numCredits.SetBounds(120, 108, 80, 30);

            _btnOK.Text = "אישור";
            _btnOK.SetBounds(120, 160, 80, 35);
            _btnOK.Click += BtnOK_Click;

            _btnCancel.Text = "ביטול";
            _btnCancel.SetBounds(220, 160, 80, 35);
            _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] 
            { 
                lblCode, _txtCode, lblName, _txtName, lblCredits, _numCredits, 
                _btnOK, _btnCancel 
            });
        }

        private void BtnOK_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtCode.Text))
            {
                MessageBox.Show("נא להזין קוד קורס.", "שגיאה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtCode.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("נא להזין שם קורס.", "שגיאה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtName.Focus();
                return;
            }

            Course = new Course
            {
                Code = _txtCode.Text.Trim().ToUpper(),
                Name = _txtName.Text.Trim(),
                Credits = (int)_numCredits.Value
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
