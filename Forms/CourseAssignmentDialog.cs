using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UniversityWinForms.Models;

namespace UniversityWinForms.Forms
{
    /// <summary>
    /// Dialog for assigning courses to users
    /// </summary>
    public partial class CourseAssignmentDialog : Form
    {
        private readonly UserBase _user;
        public UserBase? UpdatedUser { get; private set; }

        private ListBox _listAvailableCourses = new();
        private ListBox _listAssignedCourses = new();
        private Button _btnAssign = new();
        private Button _btnUnassign = new();
        private Button _btnOK = new();
        private Button _btnCancel = new();

        public CourseAssignmentDialog(List<Course> courses, UserBase user)
        {
            _user = user;
            InitializeComponent();
            
            // Populate available courses
            var availableCourses = new List<Course>(courses);
            var assignedCourses = new List<string>();

            // Get currently assigned courses based on user type
            switch (user)
            {
                case Student student when student.CoursesTeaching.Count > 0:
                    assignedCourses = student.CoursesTeaching;
                    break;
                case Student student:
                    assignedCourses = new List<string>(); // Regular students don't have direct course assignments
                    break;
                case TA ta:
                    assignedCourses = ta.CoursesAssisting;
                    break;
            }

            // Remove already assigned courses from available list
            availableCourses = availableCourses.Where(c => !assignedCourses.Contains(c.Code)).ToList();

            foreach (var course in availableCourses)
            {
                _listAvailableCourses.Items.Add($"{course.Code} - {course.Name}");
            }

            foreach (var courseCode in assignedCourses)
            {
                var course = courses.FirstOrDefault(c => c.Code == courseCode);
                _listAssignedCourses.Items.Add(course != null ? 
                    $"{course.Code} - {course.Name}" : courseCode);
            }

            // Set title based on user type
            Text = $"הקצאת קורסים ל-{user.Username} ({user.Role})";
        }

        private void InitializeComponent()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(600, 450);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblAvailable = new Label { Text = "קורסים זמינים:", AutoSize = true };
            lblAvailable.SetBounds(20, 30, 120, 30);

            _listAvailableCourses.SetBounds(20, 60, 200, 250);
            _listAvailableCourses.SelectionMode = SelectionMode.One;

            var lblAssigned = new Label { Text = "קורסים מוקצים:", AutoSize = true };
            lblAssigned.SetBounds(350, 30, 120, 30);

            _listAssignedCourses.SetBounds(350, 60, 200, 250);
            _listAssignedCourses.SelectionMode = SelectionMode.One;

            _btnAssign.Text = "הקצה ←";
            _btnAssign.SetBounds(250, 120, 80, 35);
            _btnAssign.Click += BtnAssign_Click;

            _btnUnassign.Text = "הסר הקצאה →";
            _btnUnassign.SetBounds(250, 170, 80, 35);
            _btnUnassign.Click += BtnUnassign_Click;

            _btnOK.Text = "אישור";
            _btnOK.SetBounds(350, 350, 80, 35);
            _btnOK.Click += BtnOK_Click;

            _btnCancel.Text = "ביטול";
            _btnCancel.SetBounds(450, 350, 80, 35);
            _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] 
            { 
                lblAvailable, _listAvailableCourses, lblAssigned, _listAssignedCourses,
                _btnAssign, _btnUnassign, _btnOK, _btnCancel 
            });
        }

        private void BtnAssign_Click(object? sender, EventArgs e)
        {
            if (_listAvailableCourses.SelectedItem == null) return;

            var selectedItem = _listAvailableCourses.SelectedItem?.ToString() ?? "";
            var courseCode = selectedItem.Split(' ')[0];

            _listAvailableCourses.Items.Remove(selectedItem);
            _listAssignedCourses.Items.Add(selectedItem);
        }

        private void BtnUnassign_Click(object? sender, EventArgs e)
        {
            if (_listAssignedCourses.SelectedItem == null) return;

            var selectedItem = _listAssignedCourses.SelectedItem?.ToString() ?? "";
            var courseCode = selectedItem.Split(' ')[0];

            _listAssignedCourses.Items.Remove(selectedItem);
            _listAvailableCourses.Items.Add(selectedItem);
        }

        private void BtnOK_Click(object? sender, EventArgs e)
        {
            try
            {
                var assignedCourses = GetAssignedCourseCodes();
                
                // Create updated user with new course assignments
                UpdatedUser = _user switch
                {
                    Student student when student.CoursesTeaching.Count > 0 => new Student
                    {
                        Id = student.Id,
                        Username = student.Username,
                        Email = student.Email,
                        Role = student.Role,
                        PicturePath = student.PicturePath,
                        LastLogin = student.LastLogin,
                        PasswordHash = student.PasswordHash,
                        ProgramId = student.ProgramId,
                        Specialization = student.Specialization,
                        TotalCredits = student.TotalCredits,
                        CoursesTeaching = assignedCourses
                    },
                    Student student => new Student
                    {
                        Id = student.Id,
                        Username = student.Username,
                        Email = student.Email,
                        Role = student.Role,
                        PicturePath = student.PicturePath,
                        LastLogin = student.LastLogin,
                        PasswordHash = student.PasswordHash,
                        ProgramId = student.ProgramId,
                        Specialization = student.Specialization,
                        TotalCredits = student.TotalCredits
                    },
                    TA ta => new TA
                    {
                        Id = ta.Id,
                        Username = ta.Username,
                        Email = ta.Email,
                        Role = ta.Role,
                        PicturePath = ta.PicturePath,
                        LastLogin = ta.LastLogin,
                        PasswordHash = ta.PasswordHash,
                        CoursesAssisting = assignedCourses,
                        AssignedStudentIds = ta.AssignedStudentIds,
                        Specialization = ta.Specialization
                    },
                    _ => _user
                };

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה בעדכון הקצאות: {ex.Message}", "שגיאה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> GetAssignedCourseCodes()
        {
            var courseCodes = new List<string>();
            foreach (string item in _listAssignedCourses.Items)
            {
                var courseCode = item.Split(' ')[0];
                courseCodes.Add(courseCode);
            }
            return courseCodes;
        }
    }
}
