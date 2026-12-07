namespace Project.Forms
{
    partial class InfoCharacter
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InfoCharacter));
            label1 = new Label();
            StatusHealth = new ProgressBar();
            label2 = new Label();
            ShowCurrentMana = new Label();
            kabek1249 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            CurrentLvL = new Label();
            InfoButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(25, 105);
            label1.Name = "label1";
            label1.Size = new Size(82, 26);
            label1.TabIndex = 0;
            label1.Text = "Health: ";
            // 
            // StatusHealth
            // 
            StatusHealth.ForeColor = Color.Green;
            StatusHealth.Location = new Point(113, 105);
            StatusHealth.Name = "StatusHealth";
            StatusHealth.Size = new Size(262, 23);
            StatusHealth.Style = ProgressBarStyle.Continuous;
            StatusHealth.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(25, 154);
            label2.Name = "label2";
            label2.Size = new Size(71, 26);
            label2.TabIndex = 0;
            label2.Text = "Mana: ";
            // 
            // ShowCurrentMana
            // 
            ShowCurrentMana.AutoSize = true;
            ShowCurrentMana.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ShowCurrentMana.Location = new Point(113, 154);
            ShowCurrentMana.Name = "ShowCurrentMana";
            ShowCurrentMana.Size = new Size(71, 26);
            ShowCurrentMana.TabIndex = 0;
            ShowCurrentMana.Text = "Mana: ";
            // 
            // kabek1249
            // 
            kabek1249.AutoSize = true;
            kabek1249.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            kabek1249.Location = new Point(25, 194);
            kabek1249.Name = "kabek1249";
            kabek1249.Size = new Size(47, 26);
            kabek1249.TabIndex = 0;
            kabek1249.Text = "LvL:";
            kabek1249.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(25, 230);
            label4.Name = "label4";
            label4.Size = new Size(78, 26);
            label4.TabIndex = 0;
            label4.Text = "Agility: ";
            label4.Click += label3_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(25, 265);
            label5.Name = "label5";
            label5.Size = new Size(78, 26);
            label5.TabIndex = 0;
            label5.Text = "Agility: ";
            label5.Click += label3_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(25, 301);
            label6.Name = "label6";
            label6.Size = new Size(78, 26);
            label6.TabIndex = 0;
            label6.Text = "Agility: ";
            label6.Click += label3_Click;
            // 
            // CurrentLvL
            // 
            CurrentLvL.AutoSize = true;
            CurrentLvL.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            CurrentLvL.Location = new Point(113, 194);
            CurrentLvL.Name = "CurrentLvL";
            CurrentLvL.Size = new Size(47, 26);
            CurrentLvL.TabIndex = 0;
            CurrentLvL.Text = "LvL:";
            CurrentLvL.Click += label3_Click;
            // 
            // InfoButton
            // 
            InfoButton.Image = (Image)resources.GetObject("InfoButton.Image");
            InfoButton.Location = new Point(3, 3);
            InfoButton.Name = "InfoButton";
            InfoButton.Size = new Size(55, 53);
            InfoButton.TabIndex = 2;
            InfoButton.UseVisualStyleBackColor = true;
            InfoButton.Click += InfoButton_Click;
            // 
            // InfoCharacter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            Controls.Add(InfoButton);
            Controls.Add(StatusHealth);
            Controls.Add(ShowCurrentMana);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(CurrentLvL);
            Controls.Add(kabek1249);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "InfoCharacter";
            Size = new Size(491, 561);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ProgressBar StatusHealth;
        private Label label2;
        private Label ShowCurrentMana;
        private Label kabek1249;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label CurrentLvL;
        private Button InfoButton;
    }
}
