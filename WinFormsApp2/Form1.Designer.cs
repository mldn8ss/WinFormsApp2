namespace WinFormsApp2
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            TSMI_English = new ToolStripDropDownButton();
            TSMI_Ukrainian = new ToolStripMenuItem();
            TSDD_Language = new StatusStrip();
            TSDD_Language.SuspendLayout();
            SuspendLayout();
            // 
            // TSMI_English
            // 
            TSMI_English.DisplayStyle = ToolStripItemDisplayStyle.Image;
            TSMI_English.DropDownItems.AddRange(new ToolStripItem[] { TSMI_Ukrainian });
            TSMI_English.Image = (Image)resources.GetObject("TSMI_English.Image");
            TSMI_English.ImageTransparentColor = Color.Magenta;
            TSMI_English.Name = "TSMI_English";
            TSMI_English.Size = new Size(34, 24);
            TSMI_English.Text = "English";
            TSMI_English.Click += TSMI_English_Click;
            // 
            // TSMI_Ukrainian
            // 
            TSMI_Ukrainian.Name = "TSMI_Ukrainian";
            TSMI_Ukrainian.Size = new Size(224, 26);
            TSMI_Ukrainian.Text = "Українська";
            TSMI_Ukrainian.Click += TSMI_Ukrainian_Click;
            // 
            // TSDD_Language
            // 
            TSDD_Language.ImageScalingSize = new Size(20, 20);
            TSDD_Language.Items.AddRange(new ToolStripItem[] { TSMI_English });
            TSDD_Language.Location = new Point(0, 424);
            TSDD_Language.Name = "TSDD_Language";
            TSDD_Language.Size = new Size(800, 26);
            TSDD_Language.TabIndex = 0;
            TSDD_Language.Text = "Language";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TSDD_Language);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            TSDD_Language.ResumeLayout(false);
            TSDD_Language.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripDropDownButton TSMI_English;
        private ToolStripMenuItem TSMI_Ukrainian;
        private StatusStrip TSDD_Language;
    }
}
