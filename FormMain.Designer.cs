namespace iSBMarkingConfig
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            MainMenu = new MenuStrip();
            mFile = new ToolStripMenuItem();
            mSettings = new ToolStripMenuItem();
            mSplitter = new ToolStripSeparator();
            mExit = new ToolStripMenuItem();
            gbMain = new GroupBox();
            bDriverSettings = new Button();
            label5 = new Label();
            eToken = new TextBox();
            bTest = new Button();
            bInit = new Button();
            label4 = new Label();
            ePassword = new TextBox();
            label3 = new Label();
            eLogin = new TextBox();
            label2 = new Label();
            eURL = new TextBox();
            label1 = new Label();
            cbPlugin = new ComboBox();
            bExit = new Button();
            bSave = new Button();
            MainMenu.SuspendLayout();
            gbMain.SuspendLayout();
            SuspendLayout();
            // 
            // MainMenu
            // 
            MainMenu.Items.AddRange(new ToolStripItem[] { mFile });
            MainMenu.Location = new Point(0, 0);
            MainMenu.Name = "MainMenu";
            MainMenu.Size = new Size(565, 24);
            MainMenu.TabIndex = 0;
            MainMenu.Text = "menuStrip1";
            // 
            // mFile
            // 
            mFile.DropDownItems.AddRange(new ToolStripItem[] { mSettings, mSplitter, mExit });
            mFile.Name = "mFile";
            mFile.Size = new Size(48, 20);
            mFile.Text = "Файл";
            // 
            // mSettings
            // 
            mSettings.Name = "mSettings";
            mSettings.Size = new Size(138, 22);
            mSettings.Text = "Параметры";
            mSettings.Click += mSettings_Click;
            // 
            // mSplitter
            // 
            mSplitter.Name = "mSplitter";
            mSplitter.Size = new Size(135, 6);
            // 
            // mExit
            // 
            mExit.Name = "mExit";
            mExit.Size = new Size(138, 22);
            mExit.Text = "Выход";
            mExit.Click += mExit_Click;
            // 
            // gbMain
            // 
            gbMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbMain.Controls.Add(bDriverSettings);
            gbMain.Controls.Add(label5);
            gbMain.Controls.Add(eToken);
            gbMain.Controls.Add(bTest);
            gbMain.Controls.Add(bInit);
            gbMain.Controls.Add(label4);
            gbMain.Controls.Add(ePassword);
            gbMain.Controls.Add(label3);
            gbMain.Controls.Add(eLogin);
            gbMain.Controls.Add(label2);
            gbMain.Controls.Add(eURL);
            gbMain.Controls.Add(label1);
            gbMain.Controls.Add(cbPlugin);
            gbMain.Location = new Point(12, 27);
            gbMain.Name = "gbMain";
            gbMain.Size = new Size(541, 205);
            gbMain.TabIndex = 1;
            gbMain.TabStop = false;
            // 
            // bDriverSettings
            // 
            bDriverSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bDriverSettings.Location = new Point(386, 167);
            bDriverSettings.Name = "bDriverSettings";
            bDriverSettings.Size = new Size(140, 23);
            bDriverSettings.TabIndex = 13;
            bDriverSettings.Text = "Настройки дравера";
            bDriverSettings.UseVisualStyleBackColor = true;
            bDriverSettings.Click += bDriverSettings_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 141);
            label5.Name = "label5";
            label5.Size = new Size(88, 15);
            label5.TabIndex = 11;
            label5.Text = "Токен доступа:";
            label5.TextAlign = ContentAlignment.TopRight;
            // 
            // eToken
            // 
            eToken.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            eToken.Location = new Point(117, 138);
            eToken.Name = "eToken";
            eToken.Size = new Size(409, 23);
            eToken.TabIndex = 10;
            // 
            // bTest
            // 
            bTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bTest.Location = new Point(116, 167);
            bTest.Name = "bTest";
            bTest.Size = new Size(131, 23);
            bTest.TabIndex = 11;
            bTest.Text = "Тест соединения";
            bTest.UseVisualStyleBackColor = true;
            bTest.Click += bTest_Click;
            // 
            // bInit
            // 
            bInit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bInit.Location = new Point(253, 167);
            bInit.Name = "bInit";
            bInit.Size = new Size(129, 23);
            bInit.TabIndex = 12;
            bInit.Text = "Инициализация";
            bInit.UseVisualStyleBackColor = true;
            bInit.Click += bInit_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(59, 112);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 7;
            label4.Text = "Пароль:";
            label4.TextAlign = ContentAlignment.TopRight;
            // 
            // ePassword
            // 
            ePassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ePassword.Location = new Point(117, 109);
            ePassword.Name = "ePassword";
            ePassword.Size = new Size(409, 23);
            ePassword.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(67, 83);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 5;
            label3.Text = "Логин:";
            label3.TextAlign = ContentAlignment.TopRight;
            // 
            // eLogin
            // 
            eLogin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            eLogin.Location = new Point(117, 80);
            eLogin.Name = "eLogin";
            eLogin.Size = new Size(409, 23);
            eLogin.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 54);
            label2.Name = "label2";
            label2.Size = new Size(75, 15);
            label2.TabIndex = 3;
            label2.Text = "URL модуля:";
            label2.TextAlign = ContentAlignment.TopRight;
            // 
            // eURL
            // 
            eURL.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            eURL.Location = new Point(117, 51);
            eURL.Name = "eURL";
            eURL.Size = new Size(409, 23);
            eURL.TabIndex = 2;
            eURL.Text = "http://127.0.0.1:5995";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 25);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 1;
            label1.Text = "Номер плагина:";
            label1.TextAlign = ContentAlignment.TopRight;
            // 
            // cbPlugin
            // 
            cbPlugin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbPlugin.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPlugin.FormattingEnabled = true;
            cbPlugin.Location = new Point(117, 22);
            cbPlugin.Name = "cbPlugin";
            cbPlugin.Size = new Size(409, 23);
            cbPlugin.TabIndex = 0;
            cbPlugin.SelectedIndexChanged += cbPlugin_SelectedIndexChanged;
            // 
            // bExit
            // 
            bExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            bExit.Location = new Point(478, 242);
            bExit.Name = "bExit";
            bExit.Size = new Size(75, 23);
            bExit.TabIndex = 2;
            bExit.Text = "Выйти";
            bExit.UseVisualStyleBackColor = true;
            bExit.Click += bExit_Click;
            // 
            // bSave
            // 
            bSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            bSave.Location = new Point(397, 242);
            bSave.Name = "bSave";
            bSave.Size = new Size(75, 23);
            bSave.TabIndex = 3;
            bSave.Text = "Сохранить";
            bSave.UseVisualStyleBackColor = true;
            bSave.Click += bSave_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(565, 277);
            Controls.Add(bSave);
            Controls.Add(bExit);
            Controls.Add(gbMain);
            Controls.Add(MainMenu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = MainMenu;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormMain";
            Text = "Настройки ЛМ Честный Знак";
            Shown += FormMain_Shown;
            MainMenu.ResumeLayout(false);
            MainMenu.PerformLayout();
            gbMain.ResumeLayout(false);
            gbMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip MainMenu;
        private ToolStripMenuItem mFile;
        private ToolStripMenuItem mSettings;
        private ToolStripSeparator mSplitter;
        private ToolStripMenuItem mExit;
        private GroupBox gbMain;
        private Button bExit;
        private Button bSave;
        private Label label2;
        private TextBox eURL;
        private Label label1;
        private ComboBox cbPlugin;
        private Button bTest;
        private Button bInit;
        private Label label4;
        private TextBox ePassword;
        private Label label3;
        private TextBox eLogin;
        private Label label5;
        private TextBox eToken;
        private Button bDriverSettings;
    }
}
