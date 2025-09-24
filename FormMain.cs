using Microsoft.EntityFrameworkCore;
using ND.iSB.db.compiled.PgSql;
using ND.iSB.db;
using Npgsql;
using Microsoft.Extensions.Options;
using System.Reflection.Metadata.Ecma335;
using iSBMarkingConfig.Models;
using iSBMarkingConfig.Utils;
using iSBMarkingConfig.Services;
using iSBMarkingConfig.Properties;
using ND.iSB.db.Models;
using ND.iSB.db.Models.Configuration;
using Atol.Drivers10.Fptr;
using static System.Windows.Forms.Design.AxImporter;

namespace iSBMarkingConfig
{
    public partial class FormMain : Form
    {
        private IsbDbContext? dbc = null;

        public FormMain()
        {
            InitializeComponent();

            gbMain.Enabled = false;
        }

        public DbContextOptions? GetDbConnectionOptions()
        {
            string[] parts = Properties.Settings.Default.db_address.Split(":");
            if (parts.Length != 2)
            {
                return null;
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

            pgsb.Database = Properties.Settings.Default.db_name;
            pgsb.Username = Properties.Settings.Default.db_login;
            pgsb.Password = Crypto.Decrypt(Properties.Settings.Default.db_password, Crypto.DEFAULT_PASSWORD, Crypto.DEFAULT_SALT);

            var optionsBuilder = new DbContextOptionsBuilder<IsbDbContext>();
            optionsBuilder.UseModel(IsbDbContextModel.Instance);
            optionsBuilder.UseNpgsql(pgsb.ConnectionString);

            return optionsBuilder.Options;
        }

        private void mExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mSettings_Click(object sender, EventArgs e)
        {
            using (FormSettings f = new FormSettings())
            {
                f.ShowDialog();
                if (f.DialogResult == DialogResult.OK) FillInterface();
            }
        }

        private void FormMain_Shown(object sender, EventArgs e)
        {
            Refresh();

            if ((Properties.Settings.Default.db_login == string.Empty) || (GetDbConnectionOptions() == null))
            {
                using (FormSettings f = new FormSettings())
                {
                    f.ShowDialog();
                    if (f.DialogResult != DialogResult.OK) return;
                }
            }

            FillInterface();
        }

        private void FillInterface()
        {
            gbMain.Enabled = false;

            try
            {
                dbc = new IsbDbContext(GetDbConnectionOptions());
                dbc.ConfPlugins.FirstOrDefault();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<int> plugin_numbers = dbc.ConfPlugins.Where(pt => pt.SoftwareId == ND.iSB.db.Types.Directories.System.EnGeneralSoftware.Printer && pt.SoftwareActivityId.Value == ND.iSB.db.Types.Directories.System.EnGeneralSoftwareActivities.Active).Select(n => n.Number).ToList();
            cbPlugin.Items.Clear();

            if (plugin_numbers.Count <= 0) return;
            for (int i = 0; i < plugin_numbers.Count; ++i)
            {
                cbPlugin.Items.Add(plugin_numbers[i]);
            }
            cbPlugin.SelectedIndex = 0;

            gbMain.Enabled = true;
        }

        private void bExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cbPlugin_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPlugin.SelectedIndex < 0) return;
            if (dbc == null) return;
            if (cbPlugin.SelectedItem == null) return;

            int pn = (int)cbPlugin.SelectedItem;

            string? plugin_config_string = dbc.ConfPlugins.Where(i => i.Number == pn && i.SoftwareActivityId.Value == ND.iSB.db.Types.Directories.System.EnGeneralSoftwareActivities.Active).Select(i => i.PluginSettings).FirstOrDefault();

            SettingsData data = new SettingsData();
            try
            {
                if ((plugin_config_string != null) && (plugin_config_string != string.Empty))
                {
                    data = JsonUtils.GetObjectFromJson<SettingsData>(plugin_config_string);
                }
            }
            catch (Exception) { }

            eURL.Text = data.MarkingsLocalUrl.Value;
            eLogin.Text = data.MarkingsLocalLogin.Value;
            ePassword.Text = data.MarkingsLocalPassword.Value;
            eToken.Text = data.MarkingsToken.Value;
        }

        private void bSave_Click(object sender, EventArgs e)
        {
            if (cbPlugin.SelectedIndex < 0) return;
            if (dbc == null) return;
            if (cbPlugin.SelectedItem == null) return;

            int pn = (int)cbPlugin.SelectedItem;

            ConfPlugins? item = dbc.ConfPlugins.Where(i => i.Number == pn && i.SoftwareActivityId.Value == ND.iSB.db.Types.Directories.System.EnGeneralSoftwareActivities.Active).FirstOrDefault();
            if (item == null) return;

            string plugin_config_string = item.PluginSettings;

            SettingsData data = new SettingsData();
            try
            {
                if (plugin_config_string != string.Empty)
                {
                    data = JsonUtils.GetObjectFromJson<SettingsData>(plugin_config_string);
                }
            }
            catch (Exception) { }

            data.MarkingsLocalUrl.Value = eURL.Text.Trim();
            data.MarkingsLocalLogin.Value = eLogin.Text.Trim();
            data.MarkingsLocalPassword.Value = ePassword.Text.Trim();
            data.MarkingsToken.Value = eToken.Text.Trim();

            plugin_config_string = JsonUtils.GetObjectToJson(data);
            item.PluginSettings = plugin_config_string;

            dbc.SaveChanges();

            MessageBox.Show("Настройки сохранены", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void bTest_Click(object sender, EventArgs e)
        {
            string msg;

            if (MarkingsService.GetStatus(eURL.Text.Trim(), eLogin.Text.Trim(), ePassword.Text.Trim(), out msg))
            {
                MessageBox.Show("Тест связи выполнен успешно", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ошибка проверки связи: " + msg, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void bInit_Click(object sender, EventArgs e)
        {
            string msg;

            if (MarkingsService.Init(eURL.Text.Trim(), eLogin.Text.Trim(), ePassword.Text.Trim(), eToken.Text.Trim(), out msg))
            {
                MessageBox.Show("Инициализация выполнен успешно", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ошибка инициализации: " + msg, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void bDriverSettings_Click(object sender, EventArgs e)
        {
            if (dbc == null) return;
            if (cbPlugin.SelectedItem == null) return;

            int pn = (int)cbPlugin.SelectedItem;

            string? plugin_config_string = dbc.ConfPlugins.Where(i => i.Number == pn && i.SoftwareActivityId.Value == ND.iSB.db.Types.Directories.System.EnGeneralSoftwareActivities.Active).Select(i => i.PluginSettings).FirstOrDefault();

            SettingsData data = new SettingsData();
            try
            {
                if ((plugin_config_string != null) && (plugin_config_string != string.Empty))
                {
                    data = JsonUtils.GetObjectFromJson<SettingsData>(plugin_config_string);
                }
            }
            catch (Exception) { }

            IFptr KKM = new Fptr();

            if (data.DriverSettings.Value != string.Empty)
                KKM.setSettings(data.DriverSettings.Value);

            int cr = KKM.showProperties(Constants.LIBFPTR_GUI_PARENT_NATIVE, this.Handle);
            if (cr == -1) cr = KKM.showProperties(Constants.LIBFPTR_GUI_PARENT_NATIVE, 0);

            if (cr == -1)
            {
                MessageBox.Show("Ошибка настроек драйвера: " + KKM.errorDescription(), "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cr != 0) return;

            ConfPlugins? item = dbc.ConfPlugins.Where(i => i.Number == pn && i.SoftwareActivityId.Value == ND.iSB.db.Types.Directories.System.EnGeneralSoftwareActivities.Active).FirstOrDefault();
            if (item == null) return;

            data.DriverSettings.Value = KKM.getSettings();

            plugin_config_string = JsonUtils.GetObjectToJson(data);
            item.PluginSettings = plugin_config_string;

            dbc.SaveChanges();
        }
    }
}
