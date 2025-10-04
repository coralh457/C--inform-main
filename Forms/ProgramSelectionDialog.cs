using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UniversityWinForms.Models;

namespace UniversityWinForms.Forms
{
    public class ProgramSelectionDialog : Form
    {
        private readonly List<ProgramModel> _programs;
        private ListBox _listPrograms = new();
        private Button _btnOK = new();
        private Button _btnCancel = new();
        
        public string SelectedProgramId { get; private set; } = "";

        public ProgramSelectionDialog(List<ProgramModel> programs)
        {
            _programs = programs;
            InitializeForm();
            LoadPrograms();
        }

        private void InitializeForm()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "בחר תכנית לימוד";
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(400, 300);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblPrograms = new Label { Text = "תכניות לימוד זמינות:", AutoSize = true };
            lblPrograms.SetBounds(20, 20, 150, 25);

            _listPrograms.SetBounds(20, 50, 350, 150);
            _listPrograms.SelectionMode = SelectionMode.One;

            _btnOK.Text = "אישור";
            _btnOK.SetBounds(20, 220, 100, 35);
            _btnOK.Click += BtnOK_Click;

            _btnCancel.Text = "ביטול";
            _btnCancel.SetBounds(130, 220, 100, 35);
            _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { lblPrograms, _listPrograms, _btnOK, _btnCancel });
        }

        private void LoadPrograms()
        {
            _listPrograms.Items.Clear();
            // Always load fresh programs from DataService to ensure we have the latest data
            var freshPrograms = UniversityWinForms.Services.DataService.LoadPrograms();
            foreach (var program in freshPrograms)
            {
                _listPrograms.Items.Add($"{program.ProgramId} - {program.Name} ({program.CourseCodes.Count} קורסים)");
            }
        }

        private void BtnOK_Click(object? sender, EventArgs e)
        {
            if (_listPrograms.SelectedIndex >= 0)
            {
                var selectedText = _listPrograms.SelectedItem?.ToString() ?? "";
                SelectedProgramId = selectedText.Split(' ')[0];
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("נא לבחור תכנית לימוד.", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

