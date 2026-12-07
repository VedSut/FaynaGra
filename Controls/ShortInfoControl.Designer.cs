namespace Project.Forms
{
    partial class ShortInfoControl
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
            panel1 = new Panel();
            NameCharacter = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(43, 43, 43);
            panel1.Controls.Add(NameCharacter);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(978, 94);
            panel1.TabIndex = 0;
            // 
            // NameCharacter
            // 
            NameCharacter.AutoSize = true;
            NameCharacter.Font = new Font("Comic Sans MS", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            NameCharacter.ForeColor = Color.FromArgb(230, 230, 230);
            NameCharacter.Location = new Point(338, 32);
            NameCharacter.Name = "NameCharacter";
            NameCharacter.Size = new Size(66, 33);
            NameCharacter.TabIndex = 0;
            NameCharacter.Text = "Test";
            NameCharacter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ShortInfoControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "ShortInfoControl";
            Size = new Size(984, 100);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label NameCharacter;
    }
}
