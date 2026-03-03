using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using volonteer.Models;
namespace volonteer
{
    public partial class FormEvents : Form
    {
        public User? CurrentUser { get; private set; }
        public Role UserRole { get; private set; }
        public bool IsGuest { get; private set; }

        public FormEvents(User? user, Role userRole, bool isGuest)
        {
            InitializeComponent();
            CurrentUser = user;
            UserRole = userRole;
            IsGuest = isGuest;

            if (CurrentUser != null)
            {
                lblUser.Text = $"{CurrentUser.Surname} {CurrentUser.Name} {CurrentUser.Patronimyc} - {UserRole.RoleName}";
            }
            else
            {
                lblUser.Text = "Гость";
            }

            var colInfo = new DataGridViewTextBoxColumn();
            colInfo.Name = "Информация";
            colInfo.FillWeight = 80;
            colInfo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            var colVolonteers = new DataGridViewTextBoxColumn();
            colVolonteers.Name = "Волонтёры";
            colVolonteers.FillWeight = 20;
            colVolonteers.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvEvents.Columns.AddRange(colInfo, colVolonteers);

            dgvEvents.Rows.Clear();

            LoadEvents();
        }

        private void LoadEvents()
        {
            try
            {
                using(var db = new VolonterContext())
                {
                    var events = db.Events
                        .Include(e => e.Category)
                        .Include(e => e.User)
                        .Include(e => e.EventStatus)
                        .OrderBy(e => e.Id)
                        .ToList();

                    foreach( var eventt in events)
                    {
                        int rowIndex = dgvEvents.Rows.Add();
                        var row = dgvEvents.Rows[rowIndex];

                        row.Cells["Информация"].Value = FormatInfo(eventt);
                        row.Cells["Волонтёры"].Value = eventt.NumberOfVolunteers;
                    }    
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatInfo(Event eventt)
        {
            return 
                $"Название: {eventt.EventName}" + Environment.NewLine +
                $"Категория: {eventt.Category.CategoryName}" + Environment.NewLine +
                $"Дата: {eventt.Date}" + Environment.NewLine +
                $"Статус: {eventt.EventStatus.StatusName}" + Environment.NewLine +
                $"Место проведения: {eventt.EventPlace}" + Environment.NewLine +
                $"Координатор: {eventt.User.Surname} {eventt.User.Name}" + Environment.NewLine;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
