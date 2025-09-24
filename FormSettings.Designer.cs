namespace iSBMarkingConfig
{
    partial class FormSettings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gbSettings = new GroupBox();
            label4 = new Label();
            eIP = new TextBox();
            label3 = new Label();
            ePassword = new TextBox();
            label2 = new Label();
            eLogin = new TextBox();
            label1 = new Label();
            eDB = new TextBox();
            bCancel = new Button();
            bOK = new Button();
            bTest = new Button();
            gbSettings.SuspendLayout();
            SuspendLayout();
            // 
            // gbSettings
            // 
            gbSettings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbSettings.Controls.Add(label4);
            gbSettings.Controls.Add(eIP);
            gbSettings.Controls.Add(label3);
            gbSettings.Controls.Add(ePassword);
            gbSettings.Controls.Add(label2);
            gbSettings.Controls.Add(eLogin);
            gbSettings.Controls.Add(label1);
            gbSettings.Controls.Add(eDB);
            gbSettings.Location = new Point(12, 12);
            gbSettings.Name = "gbSettings";
            gbSettings.Size = new Size(428, 148);
            gbSettings.TabIndex = 0;
            gbSettings.TabStop = false;
            gbSettings.Text = "Подключение к БД";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(44, 25);
            label4.Name = "label4";
            label4.Size = new Size(53, 15);
            label4.TabIndex = 7;
            label4.Text = "IP / Port:";
            label4.TextAlign = ContentAlignment.TopRight;
            // 
            // eIP
            // 
            eIP.Location = new Point(103, 22);
            eIP.Name = "eIP";
            eIP.Size = new Size(309, 23);
            eIP.TabIndex = 1;
            eIP.Text = "127.0.0.1:5432";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 112);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 5;
            label3.Text = "Пароль:";
            label3.TextAlign = ContentAlignment.TopRight;
            // 
            // ePassword
            // 
            ePassword.Location = new Point(103, 109);
            ePassword.Name = "ePassword";
            ePassword.PasswordChar = '*';
            ePassword.Size = new Size(309, 23);
            ePassword.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 83);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 3;
            label2.Text = "Логин:";
            label2.TextAlign = ContentAlignment.TopRight;
            // 
            // eLogin
            // 
            eLogin.Location = new Point(103, 80);
            eLogin.Name = "eLogin";
            eLogin.Size = new Size(309, 23);
            eLogin.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 54);
            label1.Name = "label1";
            label1.Size = new Size(80, 15);
            label1.TabIndex = 1;
            label1.Text = "Название БД:";
            label1.TextAlign = ContentAlignment.TopRight;
            // 
            // eDB
            // 
            eDB.Location = new Point(103, 51);
            eDB.Name = "eDB";
            eDB.Size = new Size(309, 23);
            eDB.TabIndex = 2;
            eDB.Text = "isb";
            // 
            // bCancel
            // 
            bCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            bCancel.Location = new Point(365, 172);
            bCancel.Name = "bCancel";
            bCancel.Size = new Size(75, 23);
            bCancel.TabIndex = 7;
            bCancel.Text = "Отмена";
            bCancel.UseVisualStyleBackColor = true;
            bCancel.Click += bCancel_Click;
            // 
            // bOK
            // 
            bOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            bOK.Location = new Point(284, 172);
            bOK.Name = "bOK";
            bOK.Size = new Size(75, 23);
            bOK.TabIndex = 6;
            bOK.Text = "ОК";
            bOK.UseVisualStyleBackColor = true;
            bOK.Click += bOK_Click;
            // 
            // bTest
            // 
            bTest.Location = new Point(12, 172);
            bTest.Name = "bTest";
            bTest.Size = new Size(75, 23);
            bTest.TabIndex = 5;
            bTest.Text = "Тест";
            bTest.UseVisualStyleBackColor = true;
            bTest.Click += bTest_Click;
            // 
            // FormSettings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(452, 207);
            Controls.Add(bTest);
            Controls.Add(bOK);
            Controls.Add(bCancel);
            Controls.Add(gbSettings);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSettings";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "Параметры";
            gbSettings.ResumeLayout(false);
            gbSettings.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbSettings;
        private Button bCancel;
        private Button bOK;
        private Label label3;
        private TextBox ePassword;
        private Label label2;
        private TextBox eLogin;
        private Label label1;
        private TextBox eDB;
        private Label label4;
        private TextBox eIP;
        private Button bTest;
    }
}