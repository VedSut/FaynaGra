namespace Project.Controls
{
    partial class ActionPanelControl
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            ShopButtonOpen = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(34, 27);
            button1.Name = "button1";
            button1.Size = new Size(163, 45);
            button1.TabIndex = 0;
            button1.Text = "Наступний хiд";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(231, 27);
            button2.Name = "button2";
            button2.Size = new Size(163, 45);
            button2.TabIndex = 0;
            button2.Text = "button1";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(428, 27);
            button3.Name = "button3";
            button3.Size = new Size(163, 45);
            button3.TabIndex = 0;
            button3.Text = "button1";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(612, 27);
            button4.Name = "button4";
            button4.Size = new Size(163, 45);
            button4.TabIndex = 0;
            button4.Text = "button1";
            button4.UseVisualStyleBackColor = true;
            // 
            // ShopButtonOpen
            // 
            ShopButtonOpen.Location = new Point(857, 14);
            ShopButtonOpen.Name = "ShopButtonOpen";
            ShopButtonOpen.Size = new Size(96, 70);
            ShopButtonOpen.TabIndex = 0;
            ShopButtonOpen.Text = "Магазин";
            ShopButtonOpen.UseVisualStyleBackColor = true;
            ShopButtonOpen.Click += ShopButtonOpen_Click;
            // 
            // ActionPanelControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(ShopButtonOpen);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "ActionPanelControl";
            Size = new Size(984, 100);
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button ShopButtonOpen;
    }
}
