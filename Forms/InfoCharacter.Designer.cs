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
            label1 = new Label();
            StatusHealth = new ProgressBar();
            label2 = new Label();
            ShowCurrentMana = new Label();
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
            // InfoCharacter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(StatusHealth);
            Controls.Add(ShowCurrentMana);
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
    }
}
