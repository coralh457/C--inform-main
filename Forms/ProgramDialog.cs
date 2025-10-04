using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UniversityWinForms.Models;

namespace UniversityWinForms.Forms
{
    /// <summary>
    /// Dialog for adding or editing study programs
    /// </summary>
    public partial class ProgramDialog : Form
    {
        private readonly ProgramModel? _originalProgram;
        public ProgramModel Program { get; private set; } = new();

        private TextBox _txtProgramId = new();
        private TextBox _txtName = new();
        private ListBox _listAvailableCourses = new();
        private ListBox _listSelectedCourses = new();
        private Button _btnAddCourse = new();
        private Button _btnRemoveCourse = new();
        private Button _btnOK = new();
        private Button _btnCancel = new();

        public ProgramDialog(List<Course> courses, ProgramModel? program = null)
        {
            _originalProgram = program;
            InitializeComponent();
            
            // Always load fresh courses from DataService to ensure we have the latest data
            var freshCourses = UniversityWinForms.Services.DataService.LoadCourses();
            PopulateAvailableCourses(freshCourses);

            if (program != null)
            {
                _txtProgramId.Text = program.ProgramId;
                _txtName.Text = program.Name;
                
                // Move selected courses to selected list
                foreach (var courseCode in program.CourseCodes)
                {
                    var courseItem = _listAvailableCourses.Items.Cast<string>()
                        .FirstOrDefault(item => item.StartsWith(courseCode));
                    if (courseItem != null)
                    {
                        _listAvailableCourses.Items.Remove(courseItem);
                        _listSelectedCourses.Items.Add(courseItem);
                    }
                }
            }
        }

        private void PopulateAvailableCourses(List<Course> courses)
        {
            _listAvailableCourses.Items.Clear();
            foreach (var course in courses)
            {
                _listAvailableCourses.Items.Add($"{course.Code} - {course.Name}");
            }
        }

        private void InitializeComponent()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = _originalProgram == null ? "הוספת תכנית חדשה" : "עריכת תכנית";
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(700, 500);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblProgramId = new Label { Text = "קוד תכנית:", AutoSize = true };
            lblProgramId.SetBounds(20, 30, 80, 30);

            _txtProgramId.SetBounds(120, 28, 200, 30);

            var lblName = new Label { Text = "שם תכנית:", AutoSize = true };
            lblName.SetBounds(20, 70, 80, 30);

            _txtName.SetBounds(120, 68, 300, 30);

            var lblAvailable = new Label { Text = "קורסים זמינים:", AutoSize = true };
            lblAvailable.SetBounds(20, 120, 120, 30);

            _listAvailableCourses.SetBounds(20, 150, 250, 200);
            _listAvailableCourses.SelectionMode = SelectionMode.MultiExtended;

            var lblSelected = new Label { Text = "קורסים בתכנית:", AutoSize = true };
            lblSelected.SetBounds(400, 120, 120, 30);

            _listSelectedCourses.SetBounds(400, 150, 250, 200);
            _listSelectedCourses.SelectionMode = SelectionMode.MultiExtended;

            _btnAddCourse.Text = "← הוסף";
            _btnAddCourse.SetBounds(300, 180, 80, 35);
            _btnAddCourse.Click += BtnAddCourse_Click;

            _btnRemoveCourse.Text = "הסר →";
            _btnRemoveCourse.SetBounds(300, 230, 80, 35);
            _btnRemoveCourse.Click += BtnRemoveCourse_Click;

            _btnOK.Text = "אישור";
            _btnOK.SetBounds(400, 380, 80, 35);
            _btnOK.Click += BtnOK_Click;

            _btnCancel.Text = "ביטול";
            _btnCancel.SetBounds(500, 380, 80, 35);
            _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] 
            { 
                lblProgramId, _txtProgramId, lblName, _txtName, 
                lblAvailable, _listAvailableCourses, lblSelected, _listSelectedCourses,
                _btnAddCourse, _btnRemoveCourse, _btnOK, _btnCancel 
            });
        }

        private void BtnAddCourse_Click(object? sender, EventArgs e)
        {
            if (_listAvailableCourses.SelectedItems.Count == 0) return;

            var itemsToMove = new List<string>();
            foreach (string item in _listAvailableCourses.SelectedItems)
            {
                itemsToMove.Add(item);
            }

            foreach (var item in itemsToMove)
            {
                _listAvailableCourses.Items.Remove(item);
                _listSelectedCourses.Items.Add(item);
            }
        }

        private void BtnRemoveCourse_Click(object? sender, EventArgs e)
        {
            if (_listSelectedCourses.SelectedItems.Count == 0) return;

            var itemsToMove = new List<string>();
            foreach (string item in _listSelectedCourses.SelectedItems)
            {
                itemsToMove.Add(item);
            }

            foreach (var item in itemsToMove)
            {
                _listSelectedCourses.Items.Remove(item);
                _listAvailableCourses.Items.Add(item);
            }
        }

        private void BtnOK_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtProgramId.Text))
            {
                MessageBox.Show("נא להזין קוד תכנית.", "שגיאה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtProgramId.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show("נא להזין שם תכנית.", "שגיאה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtName.Focus();
                return;
            }

            var courseCodes = new List<string>();
            foreach (string item in _listSelectedCourses.Items)
            {
                var courseCode = item.Split(' ')[0];
                courseCodes.Add(courseCode);
            }

            Program = new ProgramModel
            {
                ProgramId = _txtProgramId.Text.Trim().ToUpper(),
                Name = _txtName.Text.Trim(),
                CourseCodes = courseCodes
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
