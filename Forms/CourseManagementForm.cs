using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UniversityWinForms.Models;
using UniversityWinForms.Services;

namespace UniversityWinForms.Forms
{
    /// <summary>
    /// Simple and clean course management form for Head of Department
    /// </summary>
    public partial class CourseManagementForm : Form
    {
        private readonly HeadOfDepartment _hod;
        
        // Main controls
        private TabControl _mainTabs = new();
        private ListBox _listCourses = new();
        private ListBox _listUsers = new();
        
        // Course management
        private TextBox _txtCourseCode = new();
        private TextBox _txtCourseName = new();
        private NumericUpDown _numCredits = new();
        private Button _btnAddCourse = new();
        private Button _btnDeleteCourse = new();
        
        // Teacher assignment management (for TAs and Student-Lecturers)
        private Label _lblCourseTeachers = new();
        private ListBox _listCourseTeachers = new();
        private Label _lblAvailableTeachers = new();
        private ComboBox _cmbAvailableTeachers = new();
        private Button _btnAssignTeacherToCourse = new();
        private Button _btnRemoveTeacherFromCourse = new();
        
        
        // Program management
        private ListBox _listPrograms = new();
        private TextBox _txtProgramId = new();
        private TextBox _txtProgramName = new();
        private ListBox _listProgramCourses = new();
        private ComboBox _cmbAvailableCourses = new();
        private Button _btnAddProgram = new();
        private Button _btnDeleteProgram = new();
        private Button _btnAddCourseToProgram = new();
        private Button _btnRemoveCourseFromProgram = new();
        
        // Student management in programs
        private Label _lblProgramStudents = new();
        private ListBox _listProgramStudents = new();
        private Label _lblAvailableStudents = new();
        private ComboBox _cmbAvailableStudents = new();
        private Button _btnAddStudentToProgram = new();
        private Button _btnRemoveStudentFromProgram = new();
        
        // Data
        private List<Course> _courses = new();
        private List<UserBase> _allUsers = new();
        private List<ProgramModel> _programs = new();

        public CourseManagementForm(HeadOfDepartment hod)
        {
            _hod = hod;
            InitializeForm();
            LoadData();
            SetupEvents();
            RefreshDisplay();
        }

        private void InitializeForm()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "ניהול קורסים והקצאות - ראש/ת מחלקה";
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1400, 700);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            // Create main tabs
            _mainTabs.Dock = DockStyle.Fill;
            Controls.Add(_mainTabs);

            // Tab 1: Course Management
            var tabCourses = new TabPage("ניהול קורסים");
            tabCourses.Padding = new Padding(10);
            SetupCourseManagementTab(tabCourses);

            // Tab 2: Program Management
            var tabPrograms = new TabPage("ניהול תכניות לימוד");
            tabPrograms.Padding = new Padding(10);
            SetupProgramManagementTab(tabPrograms);

            _mainTabs.TabPages.Add(tabCourses);
            _mainTabs.TabPages.Add(tabPrograms);
        }

        private void SetupCourseManagementTab(TabPage tab)
        {
            // Left side - Course list
            var lblCourses = new Label { Text = "רשימת קורסים:", AutoSize = true };
            lblCourses.SetBounds(10, 10, 120, 25);

            _listCourses.SetBounds(10, 40, 350, 400);
            _listCourses.SelectionMode = SelectionMode.One;

            // Right side - Course details
            var lblCode = new Label { Text = "קוד קורס:", AutoSize = true };
            lblCode.SetBounds(380, 40, 80, 25);

            _txtCourseCode.SetBounds(380, 65, 200, 25);

            var lblName = new Label { Text = "שם קורס:", AutoSize = true };
            lblName.SetBounds(380, 100, 80, 25);

            _txtCourseName.SetBounds(380, 125, 300, 25);

            var lblCredits = new Label { Text = "נקודות זכות:", AutoSize = true };
            lblCredits.SetBounds(380, 160, 100, 25);

            _numCredits.Minimum = 1;
            _numCredits.Maximum = 10;
            _numCredits.Value = 3;
            _numCredits.SetBounds(380, 185, 80, 25);

            _btnAddCourse.Text = "הוסף קורס";
            _btnAddCourse.SetBounds(380, 230, 100, 35);

            _btnDeleteCourse.Text = "מחק קורס";
            _btnDeleteCourse.SetBounds(500, 230, 100, 35);

            // Teacher assignment section (TAs and Student-Lecturers)
            _lblCourseTeachers.Text = "מורים/מרצים בקורס:";
            _lblCourseTeachers.AutoSize = true;
            _lblCourseTeachers.SetBounds(720, 40, 150, 25);

            _listCourseTeachers.SetBounds(720, 70, 300, 200);

            _lblAvailableTeachers.Text = "מורים/מרצים זמינים:";
            _lblAvailableTeachers.AutoSize = true;
            _lblAvailableTeachers.SetBounds(720, 280, 150, 25);

            _cmbAvailableTeachers.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbAvailableTeachers.SetBounds(720, 305, 200, 25);

            _btnAssignTeacherToCourse.Text = "הקצה מורה לקורס";
            _btnAssignTeacherToCourse.SetBounds(720, 340, 150, 35);

            _btnRemoveTeacherFromCourse.Text = "הסר מורה מהקורס";
            _btnRemoveTeacherFromCourse.SetBounds(880, 340, 150, 35);

            tab.Controls.AddRange(new Control[]
            {
                lblCourses, _listCourses,
                lblCode, _txtCourseCode,
                lblName, _txtCourseName,
                lblCredits, _numCredits,
                _btnAddCourse, _btnDeleteCourse,
                _lblCourseTeachers, _listCourseTeachers,
                _lblAvailableTeachers, _cmbAvailableTeachers,
                _btnAssignTeacherToCourse, _btnRemoveTeacherFromCourse
            });
        }


        private void SetupProgramManagementTab(TabPage tab)
        {
            // Left side - Program list
            var lblPrograms = new Label { Text = "תכניות לימוד:", AutoSize = true };
            lblPrograms.SetBounds(10, 10, 100, 25);

            _listPrograms.SetBounds(10, 40, 300, 200);
            _listPrograms.SelectionMode = SelectionMode.One;

            // Program creation
            var lblProgramId = new Label { Text = "מזהה תכנית:", AutoSize = true };
            lblProgramId.SetBounds(10, 250, 80, 25);

            _txtProgramId.SetBounds(10, 275, 120, 25);

            var lblProgramName = new Label { Text = "שם תכנית:", AutoSize = true };
            lblProgramName.SetBounds(140, 250, 80, 25);

            _txtProgramName.SetBounds(140, 275, 170, 25);

            _btnAddProgram.Text = "הוסף תכנית";
            _btnAddProgram.SetBounds(10, 310, 100, 35);

            _btnDeleteProgram.Text = "מחק תכנית";
            _btnDeleteProgram.SetBounds(120, 310, 100, 35);

            // Right side - Program courses
            var lblProgramCourses = new Label { Text = "קורסים בתכנית:", AutoSize = true };
            lblProgramCourses.SetBounds(350, 10, 100, 25);

            _listProgramCourses.SetBounds(350, 40, 300, 150);

            var lblAvailableCourses = new Label { Text = "קורסים זמינים:", AutoSize = true };
            lblAvailableCourses.SetBounds(350, 200, 100, 25);

            _cmbAvailableCourses.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbAvailableCourses.SetBounds(350, 225, 200, 25);

            _btnAddCourseToProgram.Text = "הוסף קורס לתכנית";
            _btnAddCourseToProgram.SetBounds(350, 260, 150, 35);

            _btnRemoveCourseFromProgram.Text = "הסר קורס מהתכנית";
            _btnRemoveCourseFromProgram.SetBounds(510, 260, 150, 35);

            // Student management section
            _lblProgramStudents.Text = "סטודנטים בתכנית:";
            _lblProgramStudents.AutoSize = true;
            _lblProgramStudents.SetBounds(700, 10, 120, 25);

            _listProgramStudents.SetBounds(700, 40, 300, 150);

            _lblAvailableStudents.Text = "סטודנטים זמינים:";
            _lblAvailableStudents.AutoSize = true;
            _lblAvailableStudents.SetBounds(700, 200, 120, 25);

            _cmbAvailableStudents.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbAvailableStudents.SetBounds(700, 225, 200, 25);

            _btnAddStudentToProgram.Text = "הוסף סטודנט לתכנית";
            _btnAddStudentToProgram.SetBounds(700, 260, 150, 35);

            _btnRemoveStudentFromProgram.Text = "הסר סטודנט מהתכנית";
            _btnRemoveStudentFromProgram.SetBounds(860, 260, 150, 35);

            tab.Controls.AddRange(new Control[]
            {
                lblPrograms, _listPrograms,
                lblProgramId, _txtProgramId,
                lblProgramName, _txtProgramName,
                _btnAddProgram, _btnDeleteProgram,
                lblProgramCourses, _listProgramCourses,
                lblAvailableCourses, _cmbAvailableCourses,
                _btnAddCourseToProgram, _btnRemoveCourseFromProgram,
                _lblProgramStudents, _listProgramStudents,
                _lblAvailableStudents, _cmbAvailableStudents,
                _btnAddStudentToProgram, _btnRemoveStudentFromProgram
            });
        }

        private void SetupEvents()
        {
            _btnAddCourse.Click += BtnAddCourse_Click;
            _btnDeleteCourse.Click += BtnDeleteCourse_Click;
            _listCourses.SelectedIndexChanged += ListCourses_SelectedIndexChanged;
            _btnAssignTeacherToCourse.Click += BtnAssignTeacherToCourse_Click;
            _btnRemoveTeacherFromCourse.Click += BtnRemoveTeacherFromCourse_Click;

            
            // Program management events
            _btnAddProgram.Click += BtnAddProgram_Click;
            _btnDeleteProgram.Click += BtnDeleteProgram_Click;
            _listPrograms.SelectedIndexChanged += ListPrograms_SelectedIndexChanged;
            _btnAddCourseToProgram.Click += BtnAddCourseToProgram_Click;
            _btnRemoveCourseFromProgram.Click += BtnRemoveCourseFromProgram_Click;
            _btnAddStudentToProgram.Click += BtnAddStudentToProgram_Click;
            _btnRemoveStudentFromProgram.Click += BtnRemoveStudentFromProgram_Click;
        }

        private void LoadData()
        {
            try
            {
                _courses = DataService.LoadCourses();
                _allUsers = DataService.LoadUsers();
                _programs = DataService.LoadPrograms();

                // Create sample courses if none exist
                if (_courses.Count == 0)
                {
                    _courses.AddRange(new[]
                    {
                        new Course { Code = "CS101", Name = "מבוא למדעי המחשב", Credits = 4 },
                        new Course { Code = "CS102", Name = "תכנות בסיסי", Credits = 5 },
                        new Course { Code = "MATH101", Name = "מתמטיקה דיסקרטית", Credits = 3 },
                        new Course { Code = "ENG101", Name = "אנגלית טכנית", Credits = 2 },
                        new Course { Code = "PHYS101", Name = "פיזיקה בסיסית", Credits = 4 }
                    });
                    DataService.SaveCourses(_courses);
                }

                // Create sample programs if none exist
                if (_programs.Count == 0)
                {
                    _programs.AddRange(new[]
                    {
                        new ProgramModel { ProgramId = "CS", Name = "מדעי המחשב", CourseCodes = new List<string> { "CS101", "CS102", "MATH101" } },
                        new ProgramModel { ProgramId = "ENG", Name = "הנדסה", CourseCodes = new List<string> { "ENG101", "PHYS101", "MATH101" } }
                    });
                    DataService.SavePrograms(_programs);
                }

                // FIX EXISTING USERS - Ensure all users have proper course fields initialized
                FixExistingUsers();

                // FIX EXISTING STUDENT CREDITS - Recalculate credits for all existing students
                RecalculateAllStudentCredits();

                // Initialize Head of Department's management lists
                UpdateHeadOfDepartmentPrograms();
                UpdateHeadOfDepartmentUserLists();

                RefreshProgramsList();
                RefreshAvailableCoursesComboBox();
                RefreshAvailableStudentsComboBox();
                RefreshAvailableTeachersComboBox();
            }
            catch (Exception)
            {
                MessageBox.Show("שגיאה בטעינת נתונים", "שגיאה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FixExistingUsers()
        {
            bool needsSave = false;
            var fixedUsers = new List<UserBase>();

            foreach (var user in _allUsers)
            {
                bool userFixed = false;
                UserBase fixedUser = user;

                switch (user)
                {
                    case Student student:
                        // Ensure student has ProgramId initialized
                        if (string.IsNullOrEmpty(student.ProgramId))
                        {
                            fixedUser = new Student
                            {
                                Id = student.Id,
                                Username = student.Username,
                                Email = student.Email,
                                PhoneNumber = student.PhoneNumber,
                                Age = student.Age,
                                Role = student.Role,
                                PicturePath = student.PicturePath,
                                LastLogin = student.LastLogin,
                                PasswordHash = student.PasswordHash,
                                ProgramId = "",
                                Specialization = student.Specialization,
                                TotalCredits = student.TotalCredits
                            };
                            userFixed = true;
                        }
                        break;

                    case TA ta:
                        // Ensure TA has CoursesAssisting list initialized
                        if (ta.CoursesAssisting == null)
                        {
                            fixedUser = new TA
                            {
                                Id = ta.Id,
                                Username = ta.Username,
                                Email = ta.Email,
                                Role = ta.Role,
                                PicturePath = ta.PicturePath,
                                LastLogin = ta.LastLogin,
                                PasswordHash = ta.PasswordHash,
                                CoursesAssisting = new List<string>(),
                                AssignedStudentIds = ta.AssignedStudentIds ?? new List<string>()
                            };
                            userFixed = true;
                        }
                        break;

                }

                fixedUsers.Add(fixedUser);
                if (userFixed) needsSave = true;
            }

            if (needsSave)
            {
                DataService.SaveUsers(fixedUsers);
                _allUsers = fixedUsers;
            }
        }


        private void RefreshDisplay()
        {
            RefreshCoursesList();
        }

        private void RefreshCoursesList()
        {
            _listCourses.Items.Clear();
            foreach (var course in _courses)
            {
                _listCourses.Items.Add($"{course.Code} - {course.Name} ({course.Credits} נק')");
            }
        }


        #region Course Management Events

        private void BtnAddCourse_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtCourseCode.Text) || string.IsNullOrWhiteSpace(_txtCourseName.Text))
            {
                MessageBox.Show("נא למלא קוד קורס ושם קורס.", "שגיאה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var courseCode = _txtCourseCode.Text.Trim().ToUpper();
            if (_courses.Any(c => c.Code == courseCode))
            {
                MessageBox.Show("קוד קורס כבר קיים במערכת.", "שגיאה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newCourse = new Course
            {
                Code = courseCode,
                Name = _txtCourseName.Text.Trim(),
                Credits = (int)_numCredits.Value
            };

            _courses.Add(newCourse);
            DataService.SaveCourses(_courses);
            
            // Update Head of Department's program IDs (courses are part of programs)
            UpdateHeadOfDepartmentPrograms();
            
            _txtCourseCode.Clear();
            _txtCourseName.Clear();
            _numCredits.Value = 3;
            
            RefreshCoursesList();
            RefreshAvailableCoursesComboBox();
            RefreshAvailableStudentsComboBox();
            RefreshAvailableTeachersComboBox();
            
            MessageBox.Show($"קורס {newCourse.Name} נוסף בהצלחה!", "הצלחה", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDeleteCourse_Click(object? sender, EventArgs e)
        {
            if (_listCourses.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור קורס למחיקה.", "שגיאה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedText = _listCourses.SelectedItem?.ToString() ?? "";
            var courseCode = selectedText.Split(' ')[0];

            var result = MessageBox.Show($"האם אתה בטוח שברצונך למחוק את הקורס {courseCode}?", 
                "אישור מחיקה", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Remove course from all users first
                var allUsers = DataService.LoadUsers();
                bool usersUpdated = false;
                
                foreach (var user in allUsers)
                {
                    switch (user)
                    {
                        case Student student:
                            // Remove from student-lecturer courses if assigned
                            if (student.CoursesTeaching.Contains(courseCode))
                            {
                                student.CoursesTeaching.Remove(courseCode);
                                usersUpdated = true;
                            }
                            break;
                            
                        case TA ta:
                            if (ta.CoursesAssisting.Contains(courseCode))
                            {
                                ta.CoursesAssisting.Remove(courseCode);
                                usersUpdated = true;
                            }
                            break;
                    }
                }
                
                // Save updated users if any were modified
                if (usersUpdated)
                {
                    DataService.SaveUsers(allUsers);
                    _allUsers = allUsers; // Update local cache
                }
                
                // Remove course from all programs and track affected programs
                bool programsUpdated = false;
                var affectedPrograms = new List<string>();
                
                foreach (var program in _programs)
                {
                    if (program.CourseCodes.Contains(courseCode))
                    {
                        program.CourseCodes.Remove(courseCode);
                        programsUpdated = true;
                        affectedPrograms.Add(program.ProgramId);
                    }
                }
                
                // Save updated programs if any were modified
                if (programsUpdated)
                {
                    DataService.SavePrograms(_programs);
                    
                    // Recalculate credits for all students in affected programs
                    foreach (var programId in affectedPrograms)
                    {
                        RecalculateStudentCreditsForProgram(programId);
                    }
                }
                
                // Remove course from courses list
                _courses.RemoveAll(c => c.Code == courseCode);
                DataService.SaveCourses(_courses);
                
                // Update Head of Department's program IDs
                UpdateHeadOfDepartmentPrograms();
                
                RefreshCoursesList();
                RefreshAvailableCoursesComboBox();
                RefreshAvailableStudentsComboBox();
                RefreshAvailableTeachersComboBox();
                
                MessageBox.Show("קורס נמחק בהצלחה! הקורס הוסר גם מכל המשתמשים והתכניות שהיו רשומים אליו.", "הצלחה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ListCourses_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_listCourses.SelectedIndex >= 0)
            {
var selectedText = _listCourses.SelectedItem?.ToString() ?? "";
            var courseCode = selectedText.Split(' ')[0];
                var course = _courses.FirstOrDefault(c => c.Code == courseCode);
                
                if (course != null)
                {
                    _txtCourseCode.Text = course.Code;
                    _txtCourseName.Text = course.Name;
                    _numCredits.Value = course.Credits;
                }
            }
            RefreshCourseTeachersList();
        }

        #endregion


        private void UpdateHeadOfDepartmentPrograms()
        {
            try
            {
                var allUsers = DataService.LoadUsers();
                var allPrograms = DataService.LoadPrograms();
                
                // Find the Head of Department in the users list
                var hodIndex = allUsers.FindIndex(u => u.Id == _hod.Id);
                if (hodIndex >= 0 && allUsers[hodIndex] is HeadOfDepartment hod)
                {
                    // Update program IDs - add all existing program IDs
                    hod.ProgramIds.Clear();
                    hod.ProgramIds.AddRange(allPrograms.Select(p => p.ProgramId));
                    
                    // Update the user in the list
                    allUsers[hodIndex] = hod;
                    
                    // Save the updated users
                    DataService.SaveUsers(allUsers);
                }
            }
            catch (Exception)
            {
                // Log error but don't show to user as this is background operation
            }
        }

        private void UpdateHeadOfDepartmentUserLists()
        {
            try
            {
                var allUsers = DataService.LoadUsers();
                
                // Find the Head of Department in the users list
                var hodIndex = allUsers.FindIndex(u => u.Id == _hod.Id);
                if (hodIndex >= 0 && allUsers[hodIndex] is HeadOfDepartment hod)
                {
                    
                    hod.TAIds.Clear();
                    hod.TAIds.AddRange(allUsers.OfType<TA>().Select(ta => ta.Id));
                    
                    hod.StudentIds.Clear();
                    hod.StudentIds.AddRange(allUsers.OfType<Student>().Select(s => s.Id));
                    
                    // Update the user in the list
                    allUsers[hodIndex] = hod;
                    
                    // Save the updated users
                    DataService.SaveUsers(allUsers);
                }
            }
            catch (Exception)
            {
                // Log error but don't show to user as this is background operation
            }
        }

        private void RefreshProgramsList()
        {
            _listPrograms.Items.Clear();
            foreach (var program in _programs)
            {
                _listPrograms.Items.Add($"{program.ProgramId} - {program.Name} ({program.CourseCodes.Count} קורסים)");
            }
        }

        private void RefreshAvailableCoursesComboBox()
        {
            _cmbAvailableCourses.Items.Clear();
            foreach (var course in _courses)
            {
                _cmbAvailableCourses.Items.Add($"{course.Code} - {course.Name}");
            }
        }

        private void RefreshAvailableStudentsComboBox()
        {
            _cmbAvailableStudents.Items.Clear();
            var students = _allUsers.OfType<Student>().ToList();
            foreach (var student in students)
            {
                var programName = "";
                if (!string.IsNullOrEmpty(student.ProgramId))
                {
                    var program = _programs.FirstOrDefault(p => p.ProgramId == student.ProgramId);
                    programName = program != null ? $" ({program.Name})" : $" ({student.ProgramId})";
                }
                _cmbAvailableStudents.Items.Add($"{student.Username}{programName}");
            }
        }

        private void RefreshAvailableTeachersComboBox()
        {
            _cmbAvailableTeachers.Items.Clear();
            // Show all TAs and all Students (so Head of Department can assign courses to any student)
            var teachers = _allUsers.Where(u => u.Role == Role.TA || u.Role == Role.Student).ToList();
            foreach (var teacher in teachers)
            {
                var roleText = teacher.Role == Role.TA ? "מורה" : "סטודנט";
                var courseCount = 0;
                if (teacher is TA ta)
                {
                    courseCount = ta.CoursesAssisting.Count;
                }
                else if (teacher is Student student)
                {
                    courseCount = student.CoursesTeaching.Count;
                }
                _cmbAvailableTeachers.Items.Add($"{teacher.Username} ({roleText}) - {courseCount} קורסים");
            }
        }

        private void RefreshCourseTeachersList()
        {
            _listCourseTeachers.Items.Clear();
            if (_listCourses.SelectedIndex >= 0)
            {
var selectedText = _listCourses.SelectedItem?.ToString() ?? "";
            var courseCode = selectedText.Split(' ')[0];
                
                var teachersInCourse = _allUsers.Where(u => u.Role == Role.TA || u.Role == Role.Student)
                    .Where(teacher => 
                    {
                        if (teacher is TA ta)
                            return ta.CoursesAssisting.Contains(courseCode);
                        else if (teacher is Student student)
                            return student.CoursesTeaching.Contains(courseCode);
                        return false;
                    })
                    .ToList();
                
                foreach (var teacher in teachersInCourse)
                {
                    var roleText = teacher.Role == Role.TA ? "מורה" : "סטודנט-מרצה";
                    _listCourseTeachers.Items.Add($"{teacher.Username} | {roleText}");
                }
            }
        }

        private void RecalculateStudentCreditsForProgram(string programId)
        {
            var program = _programs.FirstOrDefault(p => p.ProgramId == programId);
            if (program == null) return;

            // Find all students in this program
            var studentsInProgram = _allUsers.OfType<Student>()
                .Where(s => s.ProgramId == programId)
                .ToList();

            // Recalculate credits for each student
            foreach (var student in studentsInProgram)
            {
                student.TotalCredits = 0;
                foreach (var courseCode in program.CourseCodes)
                {
                    var course = _courses.FirstOrDefault(c => c.Code == courseCode);
                    if (course != null)
                    {
                        student.TotalCredits += course.Credits;
                    }
                }
            }

            // Save the updated users
            DataService.SaveUsers(_allUsers);
        }

        private void RecalculateAllStudentCredits()
        {
            bool creditsUpdated = false;
            
            foreach (var student in _allUsers.OfType<Student>())
            {
                if (!string.IsNullOrEmpty(student.ProgramId))
                {
                    var program = _programs.FirstOrDefault(p => p.ProgramId == student.ProgramId);
                    if (program != null)
                    {
                        int calculatedCredits = 0;
                        foreach (var courseCode in program.CourseCodes)
                        {
                            var course = _courses.FirstOrDefault(c => c.Code == courseCode);
                            if (course != null)
                            {
                                calculatedCredits += course.Credits;
                            }
                        }
                        
                        if (student.TotalCredits != calculatedCredits)
                        {
                            student.TotalCredits = calculatedCredits;
                            creditsUpdated = true;
                        }
                    }
                }
                else
                {
                    // Student not in any program, credits should be 0
                    if (student.TotalCredits != 0)
                    {
                        student.TotalCredits = 0;
                        creditsUpdated = true;
                    }
                }
            }
            
            // Save the updated users if any changes were made
            if (creditsUpdated)
            {
                DataService.SaveUsers(_allUsers);
            }
        }

        private void RefreshProgramCoursesList()
        {
            _listProgramCourses.Items.Clear();
            if (_listPrograms.SelectedIndex >= 0)
            {
                var selectedText = _listPrograms.SelectedItem?.ToString() ?? "";
                var programId = selectedText.Split(' ')[0];
                var program = _programs.FirstOrDefault(p => p.ProgramId == programId);
                
                if (program != null)
                {
                    foreach (var courseCode in program.CourseCodes)
                    {
                        var course = _courses.FirstOrDefault(c => c.Code == courseCode);
                        _listProgramCourses.Items.Add(course != null ? $"{course.Code} - {course.Name}" : courseCode);
                    }
                }
            }
            RefreshProgramStudentsList();
        }

        private void RefreshProgramStudentsList()
        {
            _listProgramStudents.Items.Clear();
            if (_listPrograms.SelectedIndex >= 0)
            {
                var selectedText = _listPrograms.SelectedItem?.ToString() ?? "";
                var programId = selectedText.Split(' ')[0];
                
                var studentsInProgram = _allUsers.OfType<Student>()
                    .Where(s => s.ProgramId == programId)
                    .ToList();
                
                foreach (var student in studentsInProgram)
                {
                    _listProgramStudents.Items.Add($"{student.Username} | {student.Email}");
                }
            }
        }

        private void BtnAddProgram_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtProgramId.Text) || string.IsNullOrWhiteSpace(_txtProgramName.Text))
            {
                MessageBox.Show("יש למלא את כל השדות.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_programs.Any(p => p.ProgramId == _txtProgramId.Text.Trim()))
            {
                MessageBox.Show("תכנית עם מזהה זה כבר קיימת.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newProgram = new ProgramModel
            {
                ProgramId = _txtProgramId.Text.Trim(),
                Name = _txtProgramName.Text.Trim(),
                CourseCodes = new List<string>()
            };

            _programs.Add(newProgram);
            DataService.SavePrograms(_programs);

            _txtProgramId.Clear();
            _txtProgramName.Clear();

            RefreshProgramsList();
            UpdateHeadOfDepartmentPrograms();

            MessageBox.Show($"תכנית {newProgram.Name} נוספה בהצלחה!", "הצלחה", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDeleteProgram_Click(object? sender, EventArgs e)
        {
            if (_listPrograms.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור תכנית למחיקה.", "שגיאה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedText = _listPrograms.SelectedItem?.ToString() ?? "";
            var programId = selectedText.Split(' ')[0];

            var result = MessageBox.Show($"האם אתה בטוח שברצונך למחוק את התכנית {programId}?", 
                "אישור מחיקה", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Remove program from all students first
                var allUsers = DataService.LoadUsers();
                bool usersUpdated = false;
                
                foreach (var user in allUsers)
                {
                    if (user is Student student && student.ProgramId == programId)
                    {
                        student.ProgramId = "";
                        usersUpdated = true;
                    }
                }
                
                if (usersUpdated)
                {
                    DataService.SaveUsers(allUsers);
                    _allUsers = allUsers;
                }

                // Remove program from programs list
                _programs.RemoveAll(p => p.ProgramId == programId);
                DataService.SavePrograms(_programs);

                RefreshProgramsList();
                RefreshProgramCoursesList();
                UpdateHeadOfDepartmentPrograms();

                MessageBox.Show("תכנית נמחקה בהצלחה!", "הצלחה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ListPrograms_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefreshProgramCoursesList();
        }

        private void BtnAddCourseToProgram_Click(object? sender, EventArgs e)
        {
            if (_listPrograms.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור תכנית.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_cmbAvailableCourses.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור קורס.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedProgramText = _listPrograms.SelectedItem?.ToString() ?? "";
            var programId = selectedProgramText.Split(' ')[0];
            var program = _programs.FirstOrDefault(p => p.ProgramId == programId);

            var selectedCourseText = _cmbAvailableCourses.SelectedItem?.ToString() ?? "";
            var courseCode = selectedCourseText.Split(' ')[0];

            if (program != null && !program.CourseCodes.Contains(courseCode))
            {
                program.CourseCodes.Add(courseCode);
                DataService.SavePrograms(_programs);
                
                // Recalculate credits for all students in this program
                RecalculateStudentCreditsForProgram(programId);
                
                RefreshProgramCoursesList();
                MessageBox.Show($"קורס {courseCode} נוסף לתכנית {program.Name} בהצלחה!", "הצלחה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (program != null && program.CourseCodes.Contains(courseCode))
            {
                MessageBox.Show("הקורס כבר קיים בתכנית.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnRemoveCourseFromProgram_Click(object? sender, EventArgs e)
        {
            if (_listPrograms.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור תכנית.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_listProgramCourses.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור קורס להסרה.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedProgramText = _listPrograms.SelectedItem?.ToString() ?? "";
            var programId = selectedProgramText.Split(' ')[0];
            var program = _programs.FirstOrDefault(p => p.ProgramId == programId);

            var selectedCourseText = _listProgramCourses.SelectedItem?.ToString() ?? "";
            var courseCode = selectedCourseText.Split(' ')[0];

            if (program != null && program.CourseCodes.Contains(courseCode))
            {
                program.CourseCodes.Remove(courseCode);
                DataService.SavePrograms(_programs);
                
                // Recalculate credits for all students in this program
                RecalculateStudentCreditsForProgram(programId);
                
                RefreshProgramCoursesList();
                MessageBox.Show($"קורס {courseCode} הוסר מהתכנית {program.Name} בהצלחה!", "הצלחה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnAddStudentToProgram_Click(object? sender, EventArgs e)
        {
            if (_listPrograms.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור תכנית.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_cmbAvailableStudents.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור סטודנט.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedProgramText = _listPrograms.SelectedItem?.ToString() ?? "";
            var programId = selectedProgramText.Split(' ')[0];

            var selectedStudentText = _cmbAvailableStudents.SelectedItem?.ToString() ?? "";
            var studentUsername = selectedStudentText.Split('(')[0].Trim();

            var student = _allUsers.OfType<Student>().FirstOrDefault(s => s.Username == studentUsername);
            if (student == null)
            {
                MessageBox.Show("סטודנט לא נמצא.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (student.ProgramId == programId)
            {
                MessageBox.Show("הסטודנט כבר רשום לתכנית זו.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Remove student from current program if any
            if (!string.IsNullOrEmpty(student.ProgramId))
            {
                var oldProgram = _programs.FirstOrDefault(p => p.ProgramId == student.ProgramId);
                if (oldProgram != null)
                {
                    MessageBox.Show($"הסטודנט יועבר מתכנית {oldProgram.Name} לתכנית {programId}.", "העברה", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            // Assign student to new program
            student.ProgramId = programId;
            
            // Calculate total credits for the program
            var program = _programs.FirstOrDefault(p => p.ProgramId == programId);
            if (program != null)
            {
                student.TotalCredits = 0;
                foreach (var courseCode in program.CourseCodes)
                {
                    var course = _courses.FirstOrDefault(c => c.Code == courseCode);
                    if (course != null)
                    {
                        student.TotalCredits += course.Credits;
                    }
                }
            }
            
            DataService.SaveUsers(_allUsers);

            RefreshProgramStudentsList();
            RefreshAvailableStudentsComboBox();

            MessageBox.Show($"סטודנט {student.Username} נוסף לתכנית {program?.Name} בהצלחה!", "הצלחה", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnRemoveStudentFromProgram_Click(object? sender, EventArgs e)
        {
            if (_listPrograms.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור תכנית.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_listProgramStudents.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור סטודנט להסרה.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedProgramText = _listPrograms.SelectedItem?.ToString() ?? "";
            var programId = selectedProgramText.Split(' ')[0];

            var selectedStudentText = _listProgramStudents.SelectedItem?.ToString() ?? "";
            var studentUsername = selectedStudentText.Split('|')[0].Trim();

            var student = _allUsers.OfType<Student>().FirstOrDefault(s => s.Username == studentUsername);
            if (student == null)
            {
                MessageBox.Show("סטודנט לא נמצא.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (student.ProgramId != programId)
            {
                MessageBox.Show("הסטודנט לא רשום לתכנית זו.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Remove student from program
            student.ProgramId = "";
            student.TotalCredits = 0; // Reset credits when removed from program
            DataService.SaveUsers(_allUsers);

            RefreshProgramStudentsList();
            RefreshAvailableStudentsComboBox();

            var program = _programs.FirstOrDefault(p => p.ProgramId == programId);
            MessageBox.Show($"סטודנט {student.Username} הוסר מהתכנית {program?.Name} בהצלחה!", "הצלחה", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnAssignTeacherToCourse_Click(object? sender, EventArgs e)
        {
            if (_listCourses.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור קורס.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_cmbAvailableTeachers.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור מורה/מרצה.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedCourseText = _listCourses.SelectedItem?.ToString() ?? "";
            var courseCode = selectedCourseText.Split(' ')[0];

            var selectedTeacherText = _cmbAvailableTeachers.SelectedItem?.ToString() ?? "";
            var teacherUsername = selectedTeacherText.Split('(')[0].Trim();

            var teacher = _allUsers.FirstOrDefault(u => u.Username == teacherUsername);
            if (teacher == null)
            {
                MessageBox.Show("מורה/מרצה לא נמצא.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if teacher is already assigned to this course
            bool alreadyAssigned = false;
            if (teacher is TA ta)
            {
                alreadyAssigned = ta.CoursesAssisting.Contains(courseCode);
            }
            else if (teacher is Student student)
            {
                alreadyAssigned = student.CoursesTeaching.Contains(courseCode);
            }

            if (alreadyAssigned)
            {
                MessageBox.Show("המורה/מרצה כבר מוקצה לקורס זה.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Assign teacher to course
            if (teacher is TA taUser)
            {
                taUser.CoursesAssisting.Add(courseCode);
            }
            else if (teacher is Student studentUser)
            {
                studentUser.CoursesTeaching.Add(courseCode);
            }

            DataService.SaveUsers(_allUsers);

            RefreshCourseTeachersList();
            RefreshAvailableTeachersComboBox();

            var course = _courses.FirstOrDefault(c => c.Code == courseCode);
            var roleText = teacher.Role == Role.TA ? "מורה" : "סטודנט-מרצה";
            MessageBox.Show($"{roleText} {teacher.Username} הוקצה לקורס {course?.Name} בהצלחה!", "הצלחה", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnRemoveTeacherFromCourse_Click(object? sender, EventArgs e)
        {
            if (_listCourses.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור קורס.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_listCourseTeachers.SelectedIndex < 0)
            {
                MessageBox.Show("נא לבחור מורה/מרצה להסרה.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedCourseText = _listCourses.SelectedItem?.ToString() ?? "";
            var courseCode = selectedCourseText.Split(' ')[0];

            var selectedTeacherText = _listCourseTeachers.SelectedItem?.ToString() ?? "";
            var teacherUsername = selectedTeacherText.Split('|')[0].Trim();

            var teacher = _allUsers.FirstOrDefault(u => u.Username == teacherUsername);
            if (teacher == null)
            {
                MessageBox.Show("מורה/מרצה לא נמצא.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if teacher is actually assigned to this course
            bool isAssigned = false;
            if (teacher is TA ta)
            {
                isAssigned = ta.CoursesAssisting.Contains(courseCode);
            }
            else if (teacher is Student student)
            {
                isAssigned = student.CoursesTeaching.Contains(courseCode);
            }

            if (!isAssigned)
            {
                MessageBox.Show("המורה/מרצה לא מוקצה לקורס זה.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Remove teacher from course
            if (teacher is TA taUser)
            {
                taUser.CoursesAssisting.Remove(courseCode);
            }
            else if (teacher is Student studentUser)
            {
                studentUser.CoursesTeaching.Remove(courseCode);
            }

            DataService.SaveUsers(_allUsers);

            RefreshCourseTeachersList();
            RefreshAvailableTeachersComboBox();

            var course = _courses.FirstOrDefault(c => c.Code == courseCode);
            var roleText = teacher.Role == Role.TA ? "מורה" : "סטודנט-מרצה";
            MessageBox.Show($"{roleText} {teacher.Username} הוסר מקורס {course?.Name} בהצלחה!", "הצלחה", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}