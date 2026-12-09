namespace MarathonSoundGen.Controls
{
    partial class SoundSourceControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            outer_SplitContainer = new SplitContainer();
            sub_SplitContainer = new SplitContainer();
            effects_TabControl = new TabControl();
            ((System.ComponentModel.ISupportInitialize)outer_SplitContainer).BeginInit();
            outer_SplitContainer.Panel2.SuspendLayout();
            outer_SplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)sub_SplitContainer).BeginInit();
            sub_SplitContainer.Panel2.SuspendLayout();
            sub_SplitContainer.SuspendLayout();
            SuspendLayout();
            // 
            // outer_SplitContainer
            // 
            outer_SplitContainer.Dock = DockStyle.Fill;
            outer_SplitContainer.Location = new Point(0, 0);
            outer_SplitContainer.Name = "outer_SplitContainer";
            outer_SplitContainer.Orientation = Orientation.Horizontal;
            // 
            // outer_SplitContainer.Panel2
            // 
            outer_SplitContainer.Panel2.Controls.Add(sub_SplitContainer);
            outer_SplitContainer.Size = new Size(946, 605);
            outer_SplitContainer.SplitterDistance = 315;
            outer_SplitContainer.TabIndex = 0;
            // 
            // sub_SplitContainer
            // 
            sub_SplitContainer.Dock = DockStyle.Fill;
            sub_SplitContainer.Location = new Point(0, 0);
            sub_SplitContainer.Name = "sub_SplitContainer";
            // 
            // sub_SplitContainer.Panel2
            // 
            sub_SplitContainer.Panel2.Controls.Add(effects_TabControl);
            sub_SplitContainer.Size = new Size(946, 286);
            sub_SplitContainer.SplitterDistance = 470;
            sub_SplitContainer.TabIndex = 0;
            // 
            // effects_TabControl
            // 
            effects_TabControl.Dock = DockStyle.Fill;
            effects_TabControl.Location = new Point(0, 0);
            effects_TabControl.Name = "effects_TabControl";
            effects_TabControl.SelectedIndex = 0;
            effects_TabControl.Size = new Size(472, 286);
            effects_TabControl.TabIndex = 0;
            // 
            // SoundSourceControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(outer_SplitContainer);
            Name = "SoundSourceControl";
            Size = new Size(946, 605);
            outer_SplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)outer_SplitContainer).EndInit();
            outer_SplitContainer.ResumeLayout(false);
            sub_SplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)sub_SplitContainer).EndInit();
            sub_SplitContainer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer outer_SplitContainer;
        private SplitContainer sub_SplitContainer;
        private TabControl effects_TabControl;
    }
}
