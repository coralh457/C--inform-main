using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UniversityWinForms.Models;
using UniversityWinForms.Services;

namespace UniversityWinForms.Forms
{
    public class MainForm : Form
    {
        private readonly UserBase _currentUser;
        private readonly TabControl _tabs = new();
        private readonly Panel _panelPersonal = new();
        private readonly Panel _panelMessages = new();
        private readonly Panel _panelSearch = new();
        private readonly Panel _panelAppearance = new();

        // Personal controls
        private PictureBox _pic = new();
        private Label _lblName = new();
        private Label _lblId = new();
        private Label _lblEmail = new();
        private Label _lblPhone = new();
        private Label _lblAge = new();
        private Label _lblLastLogin = new();
        private Label _lblSpecialization = new();
        private ListBox _listCourses = new();
        private Label _lblRecentMessages = new();
        private ListBox _listRecentMessages = new();
        private Label _lblFavoriteMessages = new();
        private ListBox _listFavoriteMessages = new();

        // Messages
        private ListView _listMessages = new();
        private Button _btnSortDate = new();
        private Button _btnSortFav = new();
        private Button _btnSortImp = new();

        // Search
        private TextBox _txtSearch = new();
        private Button _btnSearch = new();
        private ListBox _listPeople = new();
        private Button _btnSendMessage = new();
        private TextBox _txtNewMessage = new();

        // Appearance
        private CheckBox _chkDark = new();
        private NumericUpDown _numFont = new();

        // Management button for Head of Department
        private Button _btnManageCourses = new();

        // Management panel for TA and Student-Lecturers
        private ListBox _listMyCourses = new();
        private ListBox _listMyStudents = new();
        private Button _btnViewStudents = new();

        // Data cache
        private List<UserBase> _allUsers = new();
        private List<MessageItem> _allMessages = new();

        public MainForm(UserBase currentUser)
        {
            _currentUser = currentUser;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = $"שלום {_currentUser.Username}!";
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            _tabs.Dock = DockStyle.Fill;
            Controls.Add(_tabs);

            var tab1 = new TabPage("פרטים אישיים") { Padding = new Padding(10) };
            var tab2 = new TabPage("הודעות") { Padding = new Padding(10) };
            var tab3 = new TabPage("חיפוש אנשים") { Padding = new Padding(10) };
            var tab4 = new TabPage("עיצוב") { Padding = new Padding(10) };
            
            // Add management tab for TA and Student-Lecturers
            TabPage? tab5 = null;
            if (_currentUser is TA || (_currentUser is Student student && student.CoursesTeaching.Count > 0))
            {
                tab5 = new TabPage("ניהול קורסים וסטודנטים") { Padding = new Padding(10) };
                _tabs.TabPages.AddRange(new[] { tab1, tab2, tab3, tab4, tab5 });
            }
            else
            {
                _tabs.TabPages.AddRange(new[] { tab1, tab2, tab3, tab4 });
            }

            BuildPersonalPanel();
            BuildMessagesPanel();
            BuildSearchPanel();
            BuildAppearancePanel();
            
            // Build management panel for TA and Student-Lecturers
            Panel? panelManagement = null;
            if (tab5 != null)
            {
                panelManagement = BuildManagementPanel();
                tab5.Controls.Add(panelManagement);
            }

            tab1.Controls.Add(_panelPersonal);
            tab2.Controls.Add(_panelMessages);
            tab3.Controls.Add(_panelSearch);
            tab4.Controls.Add(_panelAppearance);

            LoadData();
            FillPersonal();
            RefreshMessages();
        }

        private void LoadData()
        {
            try
            {
                _allUsers = DataService.LoadUsers();
                _allMessages = DataService.LoadMessages();
                
                // Recalculate credits for all existing students
                RecalculateAllStudentCredits();
            }
            catch (Exception)
            {
                MessageBox.Show("שגיאה בטעינת נתונים", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BuildPersonalPanel()
        {
            _panelPersonal.Dock = DockStyle.Fill;

            _pic.SizeMode = PictureBoxSizeMode.Zoom;
            _pic.BorderStyle = BorderStyle.FixedSingle;
            _pic.SetBounds(20, 20, 160, 160);

            _lblName.AutoSize = true;
            _lblName.Top = 20; _lblName.Left = 200;

            _lblId.AutoSize = true;
            _lblId.Top = 50; _lblId.Left = 200;

            _lblEmail.AutoSize = true;
            _lblEmail.Top = 80; _lblEmail.Left = 200;

            _lblPhone.AutoSize = true;
            _lblPhone.Top = 110; _lblPhone.Left = 200;

            _lblAge.AutoSize = true;
            _lblAge.Top = 140; _lblAge.Left = 200;

            _lblLastLogin.AutoSize = true;
            _lblLastLogin.Top = 170; _lblLastLogin.Left = 200;

            _lblSpecialization.AutoSize = true;
            _lblSpecialization.Top = 200; _lblSpecialization.Left = 200;
            _lblSpecialization.Visible = false; // Will be shown only for teachers

            var lblCourses = new Label { Text = "קורסים:", AutoSize = true };
            lblCourses.Top = 230; lblCourses.Left = 200;

            _listCourses.SetBounds(200, 260, 400, 120);

            _lblRecentMessages.Text = "3 הודעות אחרונות:";
            _lblRecentMessages.AutoSize = true;
            _lblRecentMessages.Top = 390; _lblRecentMessages.Left = 200;

            _listRecentMessages.SetBounds(200, 420, 400, 80);

            _lblFavoriteMessages.Text = "הודעות מועדפות:";
            _lblFavoriteMessages.AutoSize = true;
            _lblFavoriteMessages.Top = 510; _lblFavoriteMessages.Left = 200;

            _listFavoriteMessages.SetBounds(200, 540, 400, 100);

            _panelPersonal.Controls.AddRange(new Control[]
            {
                _pic, _lblName, _lblId, _lblEmail, _lblPhone, _lblAge, _lblLastLogin, _lblSpecialization,
                lblCourses, _listCourses, _lblRecentMessages, _listRecentMessages, 
                _lblFavoriteMessages, _listFavoriteMessages
            });
        }

        private void BuildMessagesPanel()
        {
            _panelMessages.Dock = DockStyle.Fill;

            _listMessages.SetBounds(20, 20, 800, 300);
            _listMessages.MouseClick += ListMessages_MouseClick;

            _btnSortDate.Text = "לפי תאריך";
            _btnSortDate.SetBounds(20, 330, 120, 35);
            _btnSortDate.Click += (s, e) => { 
                var items = MessageService.SortByDate(CurrentUserMessages());
                RenderMessages(items);
            };

            _btnSortFav.Text = "לפי מועדפים";
            _btnSortFav.SetBounds(160, 330, 120, 35);
            _btnSortFav.Click += (s, e) => { 
                var items = MessageService.SortByFavorite(CurrentUserMessages());
                RenderMessages(items);
            };

            _btnSortImp.Text = "לפי חשיבות";
            _btnSortImp.SetBounds(300, 330, 120, 35);
            _btnSortImp.Click += (s, e) => { 
                var items = MessageService.SortByImportance(CurrentUserMessages());
                RenderMessages(items);
            };

            _panelMessages.Controls.AddRange(new Control[] { _listMessages, _btnSortDate, _btnSortFav, _btnSortImp });
        }

        private void BuildSearchPanel()
        {
            _panelSearch.Dock = DockStyle.Fill;

            var lbl = new Label { Text = "חפש/י לפי שם או ת\"ז:", AutoSize = true };
            lbl.SetBounds(20, 20, 200, 30);

            _txtSearch.SetBounds(180, 18, 300, 30);

            _btnSearch.Text = "חיפוש";
            _btnSearch.SetBounds(500, 18, 100, 30);
            _btnSearch.Click += (s, e) => DoSearch();

            _listPeople.SetBounds(20, 60, 580, 260);

            _txtNewMessage.PlaceholderText = "כתוב/כתבי הודעה...";
            _txtNewMessage.SetBounds(20, 330, 480, 30);

            _btnSendMessage.Text = "שליחת הודעה";
            _btnSendMessage.SetBounds(520, 330, 120, 30);
            _btnSendMessage.Click += (s, e) => SendMessageToSelected();

            _panelSearch.Controls.AddRange(new Control[] { lbl, _txtSearch, _btnSearch, _listPeople, _txtNewMessage, _btnSendMessage });
        }

        private void BuildAppearancePanel()
        {
            _panelAppearance.Dock = DockStyle.Fill;
            var lblDark = new Label { Text = "מצב כהה:", AutoSize = true };
            lblDark.SetBounds(20, 20, 100, 30);

            _chkDark.SetBounds(120, 20, 20, 30);
            _chkDark.CheckedChanged += (s, e) => ApplyTheme();

            var lblFont = new Label { Text = "גודל גופן:", AutoSize = true };
            lblFont.SetBounds(20, 60, 100, 30);

            _numFont.Minimum = 8; _numFont.Maximum = 24; _numFont.Value = (decimal)Font.Size;
            _numFont.SetBounds(120, 60, 60, 30);
            _numFont.ValueChanged += (s, e) => ApplyFontSize();

            _panelAppearance.Controls.AddRange(new Control[] { lblDark, _chkDark, lblFont, _numFont });
        }

        private Panel BuildManagementPanel()
        {
            var panel = new Panel { Dock = DockStyle.Fill };

            var lblCourses = new Label { Text = "הקורסים שלי:", AutoSize = true };
            lblCourses.SetBounds(20, 20, 120, 30);

            _listMyCourses.SetBounds(20, 60, 400, 200);
            _listMyCourses.SelectionMode = SelectionMode.One;

            _btnViewStudents.Text = "צפה בסטודנטים";
            _btnViewStudents.SetBounds(450, 60, 150, 35);
            _btnViewStudents.Click += BtnViewStudents_Click;

            var lblStudents = new Label { Text = "סטודנטים בקורס:", AutoSize = true };
            lblStudents.SetBounds(20, 280, 150, 30);

            _listMyStudents.SetBounds(20, 320, 580, 200);

            panel.Controls.AddRange(new Control[] 
            { 
                lblCourses, _listMyCourses, _btnViewStudents, lblStudents, _listMyStudents 
            });

            LoadMyCourses();
            return panel;
        }

        private void ApplyFontSize()
        {
            var newFont = new Font(Font.FontFamily, (float)_numFont.Value);
            this.Font = newFont;
        }

        private void ApplyTheme()
        {
            var dark = _chkDark.Checked;
            Color back = dark ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
            Color fore = dark ? Color.White : Color.Black;

            void Apply(Control c)
            {
                c.BackColor = back;
                c.ForeColor = fore;
                foreach (Control child in c.Controls) Apply(child);
            }
            Apply(this);
        }

        private System.Collections.Generic.IEnumerable<MessageItem> CurrentUserMessages()
        {
            return _allMessages.Where(m => m.ToUserId == _currentUser.Id);
        }

        private void RenderMessages(System.Collections.Generic.IEnumerable<MessageItem> items)
        {
            _listMessages.Items.Clear();
            _listMessages.Columns.Clear();
            
            // Setup ListView
            _listMessages.View = View.Details;
            _listMessages.FullRowSelect = true;
            _listMessages.GridLines = true;
            _listMessages.CheckBoxes = false;
            
            // Add columns
            _listMessages.Columns.Add("כוכב", 50);
            _listMessages.Columns.Add("תאריך", 120);
            _listMessages.Columns.Add("מאת", 100);
            _listMessages.Columns.Add("חשיבות", 80);
            _listMessages.Columns.Add("הודעה", 400);
            
            var dictUsers = _allUsers.ToDictionary(u => u.Id, u => u.Username);
            foreach (var m in items)
            {
                var from = dictUsers.ContainsKey(m.FromUserId) ? dictUsers[m.FromUserId] : "לא ידוע";
                var starText = m.Favorite ? "★" : "☆";
                
                var item = new ListViewItem(starText);
                item.SubItems.Add(m.SentAt.ToString("yyyy-MM-dd HH:mm"));
                item.SubItems.Add(from);
                item.SubItems.Add(m.Importance.ToString());
                item.SubItems.Add(m.Text);
                item.Tag = m; // Store the message object for easy access
                
                _listMessages.Items.Add(item);
            }
            
            // Auto-resize columns
            foreach (ColumnHeader column in _listMessages.Columns)
            {
                column.AutoResize(ColumnHeaderAutoResizeStyle.ColumnContent);
            }
        }

        private void FillPersonal()
        {
            _lblName.Text = $"שם: {_currentUser.Username} ({_currentUser.Role})";
            _lblId.Text = $"ת\"ז: {_currentUser.Id}";
            _lblEmail.Text = $"אימייל: {_currentUser.Email}";
            _lblPhone.Text = $"טלפון: {_currentUser.PhoneNumber}";
            _lblAge.Text = $"גיל: {_currentUser.Age}";
            _lblLastLogin.Text = $"כניסה אחרונה: {_currentUser.LastLogin:G}";
            
            // Show specialization for teachers
            if (_currentUser is TA teacher)
            {
                if (!string.IsNullOrWhiteSpace(teacher.Specialization))
                {
                    _lblSpecialization.Text = $"התמחות: {teacher.Specialization}";
                    _lblSpecialization.Visible = true;
                }
                else
                {
                    _lblSpecialization.Text = "התמחות: לא הוגדרה";
                    _lblSpecialization.Visible = true;
                }
            }
            else
            {
                _lblSpecialization.Visible = false;
            }
            
            if (!string.IsNullOrWhiteSpace(_currentUser.PicturePath) && System.IO.File.Exists(_currentUser.PicturePath))
            {
                _pic.Image = Image.FromFile(_currentUser.PicturePath!);
            }

            _listCourses.Items.Clear();
            switch (_currentUser)
            {
                case Student s:
                    if (!string.IsNullOrEmpty(s.ProgramId))
                    {
                        var allPrograms = DataService.LoadPrograms();
                        var program = allPrograms.FirstOrDefault(p => p.ProgramId == s.ProgramId);
                        if (program != null)
                        {
                            _listCourses.Items.Add($"תכנית לימוד: {program.Name}");
                            _listCourses.Items.Add("קורסים בתכנית:");
                            var courses = DataService.LoadCourses();
                            foreach (var courseCode in program.CourseCodes)
                            {
                                var course = courses.FirstOrDefault(c => c.Code == courseCode);
                                _listCourses.Items.Add(course != null ? $"- {course.Code} - {course.Name}" : $"- {courseCode}");
                            }
                        }
                        else
                        {
                            _listCourses.Items.Add("תכנית לימוד: לא מוקצה");
                        }
                    }
                    else
                    {
                        _listCourses.Items.Add("תכנית לימוד: לא מוקצה");
                    }
                    _listCourses.Items.Add($"התמחות: {s.Specialization} | נק\"ז: {s.TotalCredits}");
                    break;
                case TA ta:
                    _listCourses.Items.Add("קורסים מסייעים:");
                    var taCourses = DataService.LoadCourses();
                    foreach (var courseCode in ta.CoursesAssisting)
                    {
                        var course = taCourses.FirstOrDefault(c => c.Code == courseCode);
                        _listCourses.Items.Add(course != null ? $"- {course.Code} - {course.Name}" : $"- {courseCode}");
                    }
                    _listCourses.Items.Add($"התמחות: {ta.Specialization}");
                    _listCourses.Items.Add($"סטודנטים משויכים: {ta.AssignedStudentIds.Count}");
                    break;
                case HeadOfDepartment h:
                    _listCourses.Items.Add("ניהול תכניות/מורים/סטודנטים:");
                    
                    // Calculate actual counts of existing entities
                    var programs = DataService.LoadPrograms();
                    var actualProgramsCount = programs.Count(p => h.ProgramIds.Contains(p.ProgramId));
                    
                    // Count all users in the system (not just those in Head of Department's lists)
                    var actualTAsCount = _allUsers.OfType<TA>().Count();
                    var actualStudentsCount = _allUsers.OfType<Student>().Count();
                    var studentLecturersCount = _allUsers.OfType<Student>().Count(s => s.CoursesTeaching.Count > 0);
                    
                    _listCourses.Items.Add($"תכניות: {actualProgramsCount}, סטודנטים-מרצים: {studentLecturersCount}, מורים: {actualTAsCount}, סטודנטים: {actualStudentsCount}");
                    
                    // Add management button for Head of Department
                    if (!_panelPersonal.Controls.Contains(_btnManageCourses))
                    {
                        _btnManageCourses = new Button
                        {
                            Text = "ניהול קורסים ותכניות",
                            Size = new Size(200, 40),
                            Location = new Point(20, 400)
                        };
                        _btnManageCourses.Click += BtnManageCourses_Click;
                        _panelPersonal.Controls.Add(_btnManageCourses);
                    }
                    break;
            }

            // Fill recent messages (last 3)
            FillRecentMessages();
            
            // Fill favorite messages
            FillFavoriteMessages();
        }

        private void FillRecentMessages()
        {
            _listRecentMessages.Items.Clear();
            var recentMessages = CurrentUserMessages()
                .OrderByDescending(m => m.SentAt)
                .Take(3)
                .ToList();

            var dictUsers = _allUsers.ToDictionary(u => u.Id, u => u.Username);
            foreach (var message in recentMessages)
            {
                var from = dictUsers.ContainsKey(message.FromUserId) ? dictUsers[message.FromUserId] : "לא ידוע";
                _listRecentMessages.Items.Add($"[{message.SentAt:MM-dd HH:mm}] {from}: {message.Text}");
            }

            if (recentMessages.Count == 0)
            {
                _listRecentMessages.Items.Add("אין הודעות");
            }
        }

        private void FillFavoriteMessages()
        {
            _listFavoriteMessages.Items.Clear();
            var favoriteMessages = CurrentUserMessages()
                .Where(m => m.Favorite)
                .OrderByDescending(m => m.SentAt)
                .ToList();

            var dictUsers = _allUsers.ToDictionary(u => u.Id, u => u.Username);
            foreach (var message in favoriteMessages)
            {
                var from = dictUsers.ContainsKey(message.FromUserId) ? dictUsers[message.FromUserId] : "לא ידוע";
                _listFavoriteMessages.Items.Add($"[{message.SentAt:MM-dd HH:mm}] {from}: {message.Text}");
            }

            if (favoriteMessages.Count == 0)
            {
                _listFavoriteMessages.Items.Add("אין הודעות מועדפות");
            }
        }

        private void RefreshMessages()
        {
            RenderMessages(CurrentUserMessages());
            FillRecentMessages();
            FillFavoriteMessages();
        }

        private void DoSearch()
        {
            string q = _txtSearch.Text.Trim();
            System.Collections.Generic.IEnumerable<UserBase> target = _allUsers;

            // Exclude current user from search results
            target = _allUsers.Where(u => u.Id != _currentUser.Id);

            if (!string.IsNullOrWhiteSpace(q))
            {
                target = target.Where(u => 
                    u.Username.Contains(q, StringComparison.OrdinalIgnoreCase) || 
                    u.Id.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    u.PhoneNumber.Contains(q, StringComparison.OrdinalIgnoreCase));
            }

            _listPeople.Items.Clear();
            foreach (var u in target)
            {
                _listPeople.Items.Add($"{u.Username} ({u.Role}) | {u.Email} | {u.PhoneNumber} | {u.Id}");
            }
        }

        private void SendMessageToSelected()
        {
            if (_listPeople.SelectedItem == null)
            {
                MessageBox.Show("נא לבחור אדם מהרשימה.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtNewMessage.Text))
            {
                MessageBox.Show("אי אפשר לשלוח הודעה ריקה.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedLine = _listPeople.SelectedItem.ToString()!;
            var id = selectedLine.Split('|')[^1].Trim();
            var msg = new MessageItem
            {
                FromUserId = _currentUser.Id,
                ToUserId = id,
                Text = _txtNewMessage.Text.Trim(),
                Favorite = false,
                Importance = GetImportanceByRole(_currentUser.Role),
                SentAt = DateTime.Now
            };
            var msgs = DataService.LoadMessages();
            msgs.Add(msg);
            DataService.SaveMessages(msgs);
            _txtNewMessage.Clear();
            RefreshMessages();
            MessageBox.Show("הודעה נשלחה.", "הצלחה", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnManageCourses_Click(object? sender, EventArgs e)
        {
            if (_currentUser is HeadOfDepartment hod)
            {
                using var managementForm = new CourseManagementForm(hod);
                managementForm.ShowDialog();
                
                // Refresh data after management form closes
                LoadData();
                FillPersonal();
            }
        }

        private void LoadMyCourses()
        {
            _listMyCourses.Items.Clear();
            var courses = DataService.LoadCourses();
            
            switch (_currentUser)
            {
                case Student student when student.CoursesTeaching.Count > 0:
                    _listMyCourses.Items.Add("קורסים שאני מלמד:");
                    foreach (var courseCode in student.CoursesTeaching)
                    {
                        var course = courses.FirstOrDefault(c => c.Code == courseCode);
                        _listMyCourses.Items.Add(course != null ? $"{course.Code} - {course.Name}" : courseCode);
                    }
                    break;
                case TA ta:
                    foreach (var courseCode in ta.CoursesAssisting)
                    {
                        var course = courses.FirstOrDefault(c => c.Code == courseCode);
                        _listMyCourses.Items.Add(course != null ? $"{course.Code} - {course.Name}" : courseCode);
                    }
                    break;
            }
        }

        private void BtnViewStudents_Click(object? sender, EventArgs e)
        {
            if (_listMyCourses.SelectedItem == null)
            {
                MessageBox.Show("נא לבחור קורס.", "שגיאה", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedItem = _listMyCourses.SelectedItem?.ToString() ?? "";
            var courseCode = selectedItem.Split(' ')[0];
            
            _listMyStudents.Items.Clear();
            
            // Find students enrolled in programs that contain this course
            var programs = DataService.LoadPrograms();
            var programsWithCourse = programs.Where(p => p.CourseCodes.Contains(courseCode)).ToList();
            var studentsInCourse = _allUsers.OfType<Student>()
                .Where(s => !string.IsNullOrEmpty(s.ProgramId) && programsWithCourse.Any(p => p.ProgramId == s.ProgramId))
                .ToList();

            if (studentsInCourse.Any())
            {
                _listMyStudents.Items.Add($"סטודנטים בקורס {courseCode}:");
                foreach (var student in studentsInCourse)
                {
                    var program = programs.FirstOrDefault(p => p.ProgramId == student.ProgramId);
                    _listMyStudents.Items.Add($"• {student.Username} | {student.Email} | תכנית: {program?.Name ?? "לא ידוע"} | נק\"ז: {student.TotalCredits}");
                }
            }
            else
            {
                _listMyStudents.Items.Add("אין סטודנטים רשומים לקורס זה.");
            }

            // For TAs, also show assigned students
            if (_currentUser is TA ta && ta.AssignedStudentIds.Any())
            {
                var assignedStudents = _allUsers.Where(u => ta.AssignedStudentIds.Contains(u.Id)).ToList();
                if (assignedStudents.Any())
                {
                    _listMyStudents.Items.Add("");
                    _listMyStudents.Items.Add("סטודנטים מוקצים אלי:");
                    foreach (var student in assignedStudents)
                    {
                        _listMyStudents.Items.Add($"• {student.Username} | {student.Email}");
                    }
                }
            }
        }

        private void ListMessages_MouseClick(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                var hitTest = _listMessages.HitTest(e.Location);
                if (hitTest.Item != null && hitTest.SubItem != null)
                {
                    // Check if clicked on the star column (first column)
                    if (hitTest.SubItem == hitTest.Item.SubItems[0])
                    {
                        var message = hitTest.Item.Tag as MessageItem;
                        if (message != null)
                        {
                            // Toggle favorite status
                            message.Favorite = !message.Favorite;
                            
                            // Save updated messages
                            DataService.SaveMessages(_allMessages);
                            
                            // Refresh the display
                            var currentSort = GetCurrentSortMethod();
                            RenderMessages(currentSort);
                            
                            // Also refresh the personal panel message lists
                            FillRecentMessages();
                            FillFavoriteMessages();
                            
                            var status = message.Favorite ? "הוסף למועדפים" : "הוסר מהמועדפים";
                            MessageBox.Show($"הודעה {status}!", "עדכון מועדפים", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
        }

        private System.Collections.Generic.IEnumerable<MessageItem> GetCurrentSortMethod()
        {
            // Determine which sort method was last used based on button states
            // For now, default to date sort
            return MessageService.SortByDate(CurrentUserMessages());
        }

        private void RecalculateAllStudentCredits()
        {
            try
            {
                var allPrograms = DataService.LoadPrograms();
                var allCourses = DataService.LoadCourses();
                bool creditsUpdated = false;
                
                foreach (var student in _allUsers.OfType<Student>())
                {
                    if (!string.IsNullOrEmpty(student.ProgramId))
                    {
                        var program = allPrograms.FirstOrDefault(p => p.ProgramId == student.ProgramId);
                        if (program != null)
                        {
                            int calculatedCredits = 0;
                            foreach (var courseCode in program.CourseCodes)
                            {
                                var course = allCourses.FirstOrDefault(c => c.Code == courseCode);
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
            catch (Exception)
            {
                // Log error but don't show to user as this is background operation
            }
        }

        private Importance GetImportanceByRole(Role role)
        {
            return role switch
            {
                Role.HeadOfDepartment => Importance.High,     // High importance
                Role.TA => Importance.Medium,                 // Medium importance
                Role.Student => Importance.Low,               // Low importance
                _ => Importance.Medium
            };
        }

    }
}
