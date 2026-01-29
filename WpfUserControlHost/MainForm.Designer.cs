namespace WpfUserControlHost
{
    partial class MainForm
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

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabOne = new System.Windows.Forms.TabPage();
            this.elementHost = new System.Windows.Forms.Integration.ElementHost();
            this.tabTwo = new System.Windows.Forms.TabPage();
            this.elementHostTwo = new System.Windows.Forms.Integration.ElementHost();
            this.tabThree = new System.Windows.Forms.TabPage();
            this.elementHostThree = new System.Windows.Forms.Integration.ElementHost();
            this.tabFour = new System.Windows.Forms.TabPage();
            this.elementHostFour = new System.Windows.Forms.Integration.ElementHost();
            this.tabFive = new System.Windows.Forms.TabPage();
            this.elementHostFive = new System.Windows.Forms.Integration.ElementHost();
            this.tabControl.SuspendLayout();
            this.tabOne.SuspendLayout();
            this.tabTwo.SuspendLayout();
            this.tabThree.SuspendLayout();
            this.tabFour.SuspendLayout();
            this.tabFive.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabOne);
            this.tabControl.Controls.Add(this.tabTwo);
            this.tabControl.Controls.Add(this.tabThree);
            this.tabControl.Controls.Add(this.tabFour);
            this.tabControl.Controls.Add(this.tabFive);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(800, 450);
            this.tabControl.TabIndex = 0;
            // 
            // tabOne
            // 
            this.tabOne.Controls.Add(this.elementHost);
            this.tabOne.Location = new System.Drawing.Point(4, 25);
            this.tabOne.Name = "tabOne";
            this.tabOne.Padding = new System.Windows.Forms.Padding(3);
            this.tabOne.Size = new System.Drawing.Size(792, 421);
            this.tabOne.TabIndex = 1;
            this.tabOne.Text = "tabOne";
            this.tabOne.UseVisualStyleBackColor = true;
            // 
            // elementHost
            // 
            this.elementHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.elementHost.Location = new System.Drawing.Point(3, 3);
            this.elementHost.Name = "elementHost";
            this.elementHost.Size = new System.Drawing.Size(786, 415);
            this.elementHost.TabIndex = 0;
            this.elementHost.Text = "elementHost";
            this.elementHost.Child = null;
            // 
            // tabTwo
            // 
            this.tabTwo.Controls.Add(this.elementHostTwo);
            this.tabTwo.Location = new System.Drawing.Point(4, 25);
            this.tabTwo.Name = "tabTwo";
            this.tabTwo.Padding = new System.Windows.Forms.Padding(3);
            this.tabTwo.Size = new System.Drawing.Size(792, 421);
            this.tabTwo.TabIndex = 0;
            this.tabTwo.Text = "tabTwo";
            this.tabTwo.UseVisualStyleBackColor = true;
            // 
            // elementHostTwo
            // 
            this.elementHostTwo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.elementHostTwo.Location = new System.Drawing.Point(3, 3);
            this.elementHostTwo.Name = "elementHostTwo";
            this.elementHostTwo.Size = new System.Drawing.Size(786, 415);
            this.elementHostTwo.TabIndex = 0;
            this.elementHostTwo.Text = "elementHostTwo";
            this.elementHostTwo.Child = null;
            // 
            // tabThree
            // 
            this.tabThree.Controls.Add(this.elementHostThree);
            this.tabThree.Location = new System.Drawing.Point(4, 25);
            this.tabThree.Name = "tabThree";
            this.tabThree.Size = new System.Drawing.Size(792, 421);
            this.tabThree.TabIndex = 2;
            this.tabThree.Text = "tabThree";
            this.tabThree.UseVisualStyleBackColor = true;
            // 
            // elementHostThree
            // 
            this.elementHostThree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.elementHostThree.Location = new System.Drawing.Point(0, 0);
            this.elementHostThree.Name = "elementHostThree";
            this.elementHostThree.Size = new System.Drawing.Size(792, 421);
            this.elementHostThree.TabIndex = 0;
            this.elementHostThree.Text = "elementHostThree";
            this.elementHostThree.Child = null;
            // 
            // tabFour
            // 
            this.tabFour.Controls.Add(this.elementHostFour);
            this.tabFour.Location = new System.Drawing.Point(4, 25);
            this.tabFour.Name = "tabFour";
            this.tabFour.Size = new System.Drawing.Size(792, 421);
            this.tabFour.TabIndex = 3;
            this.tabFour.Text = "tabFour";
            this.tabFour.UseVisualStyleBackColor = true;
            // 
            // elementHostFour
            // 
            this.elementHostFour.Dock = System.Windows.Forms.DockStyle.Fill;
            this.elementHostFour.Location = new System.Drawing.Point(0, 0);
            this.elementHostFour.Name = "elementHostFour";
            this.elementHostFour.Size = new System.Drawing.Size(792, 421);
            this.elementHostFour.TabIndex = 0;
            this.elementHostFour.Text = "elementHostFour";
            this.elementHostFour.Child = null;
            // 
            // tabFive
            // 
            this.tabFive.Controls.Add(this.elementHostFive);
            this.tabFive.Location = new System.Drawing.Point(4, 25);
            this.tabFive.Name = "tabFive";
            this.tabFive.Size = new System.Drawing.Size(792, 421);
            this.tabFive.TabIndex = 4;
            this.tabFive.Text = "tabFive";
            this.tabFive.UseVisualStyleBackColor = true;
            // 
            // elementHostFive
            // 
            this.elementHostFive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.elementHostFive.Location = new System.Drawing.Point(0, 0);
            this.elementHostFive.Name = "elementHostFive";
            this.elementHostFive.Size = new System.Drawing.Size(792, 421);
            this.elementHostFive.TabIndex = 0;
            this.elementHostFive.Text = "elementHostFive";
            this.elementHostFive.Child = null;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl.ResumeLayout(false);
            this.tabOne.ResumeLayout(false);
            this.tabTwo.ResumeLayout(false);
            this.tabThree.ResumeLayout(false);
            this.tabFour.ResumeLayout(false);
            this.tabFive.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabTwo;
        private System.Windows.Forms.TabPage tabOne;
        private System.Windows.Forms.TabPage tabThree;
        private System.Windows.Forms.TabPage tabFour;
        private System.Windows.Forms.TabPage tabFive;
        private System.Windows.Forms.Integration.ElementHost elementHost;
        private System.Windows.Forms.Integration.ElementHost elementHostTwo;
        private System.Windows.Forms.Integration.ElementHost elementHostThree;
        private System.Windows.Forms.Integration.ElementHost elementHostFour;
        private System.Windows.Forms.Integration.ElementHost elementHostFive;
    }
}

