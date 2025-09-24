using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using ND.iSB.db;
using ND.iSB.db.compiled.PgSql;
using Npgsql;

namespace iSBMarkingConfig
{
    public partial class FormSettings : Form
    {
        public FormSettings()
        {
            InitializeComponent();

            eIP.Text = Properties.Settings.Default.db_address;
            eDB.Text = Properties.Settings.Default.db_name;
            eLogin.Text = Properties.Settings.Default.db_login;
            if (Properties.Settings.Default.db_password.Trim() != string.Empty)
                ePassword.Text = Crypto.Decrypt(Properties.Settings.Default.db_password, Crypto.DEFAULT_PASSWORD, Crypto.DEFAULT_SALT);
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;

            Close();
        }

        private void bOK_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.db_address = eIP.Text.Trim();
            Properties.Settings.Default.db_name = eDB.Text.Trim();
            Properties.Settings.Default.db_login = eLogin.Text.Trim();
            Properties.Settings.Default.db_password = Crypto.Encrypt(ePassword.Text.Trim(), Crypto.DEFAULT_PASSWORD, Crypto.DEFAULT_SALT);

            Properties.Settings.Default.Save();

            DialogResult = DialogResult.OK;

            Close();
        }

        private void bTest_Click(object sender, EventArgs e)
        {
            string[] parts = eIP.Text.Split(":");
            if (parts.Length != 2)
            {
                MessageBox.Show("Неправильно задан IP/ Port для БД", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NpgsqlConnectionStringBuilder pgsb = new NpgsqlConnectionStringBuilder();
            pgsb.Host = parts[0];

            int port;
            if (int.TryParse(parts[1], out port))
            {
                pgsb.Port = port;
            }
            else
            {
                pgsb.Port = 5432;
            }

            pgsb.Database = eDB.Text;
            pgsb.Username = eLogin.Text;
            pgsb.Password = ePassword.Text;

            var optionsBuilder = new DbContextOptionsBuilder<IsbDbContext>();
            optionsBuilder.UseModel(IsbDbContextModel.Instance);
            optionsBuilder.UseNpgsql(pgsb.ConnectionString);

            try
            {
                IsbDbContext dbc = new IsbDbContext(optionsBuilder.Options);
                dbc.ConfPlugins.ToList();

                MessageBox.Show("Тест выполнен успешно", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
    }
}
