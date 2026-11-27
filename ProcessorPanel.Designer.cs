namespace SDRSharp.SpectrumSmoother
{
    partial class ProcessorPanel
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
            enableCheckBox = new System.Windows.Forms.CheckBox();
            attackCaptionLabel = new System.Windows.Forms.Label();
            attackLabel = new System.Windows.Forms.Label();
            attackTrackBar = new SDRSharp.PanView.DoubleBufferedTrackBar();
            decayCaptionLabel = new System.Windows.Forms.Label();
            decayLabel = new System.Windows.Forms.Label();
            decayTrackBar = new SDRSharp.PanView.DoubleBufferedTrackBar();
            mainTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)attackTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)decayTrackBar).BeginInit();
            mainTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            //
            // enableCheckBox
            //
            enableCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            enableCheckBox.AutoSize = true;
            enableCheckBox.Location = new System.Drawing.Point(3, 3);
            enableCheckBox.Name = "enableCheckBox";
            enableCheckBox.Size = new System.Drawing.Size(68, 19);
            enableCheckBox.TabIndex = 0;
            enableCheckBox.Text = "Enabled";
            enableCheckBox.CheckedChanged += enableCheckBox_ValueChanged;
            //
            // attackCaptionLabel
            //
            attackCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            attackCaptionLabel.AutoSize = true;
            attackCaptionLabel.Location = new System.Drawing.Point(3, 31);
            attackCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            attackCaptionLabel.Name = "attackCaptionLabel";
            attackCaptionLabel.Size = new System.Drawing.Size(41, 15);
            attackCaptionLabel.TabIndex = 1;
            attackCaptionLabel.Text = "Attack";
            //
            // attackLabel
            //
            attackLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            attackLabel.AutoSize = true;
            attackLabel.Location = new System.Drawing.Point(164, 31);
            attackLabel.Margin = new System.Windows.Forms.Padding(3);
            attackLabel.Name = "attackLabel";
            attackLabel.Size = new System.Drawing.Size(66, 15);
            attackLabel.TabIndex = 2;
            attackLabel.Text = "1.000 /frame";
            attackLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // attackTrackBar
            //
            attackTrackBar.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            mainTableLayoutPanel.SetColumnSpan(attackTrackBar, 2);
            attackTrackBar.Location = new System.Drawing.Point(3, 52);
            attackTrackBar.Name = "attackTrackBar";
            attackTrackBar.Size = new System.Drawing.Size(227, 45);
            attackTrackBar.TabIndex = 3;
            attackTrackBar.TickFrequency = 10;
            attackTrackBar.ValueChanged += attackTrackBar_Scroll;
            //
            // decayCaptionLabel
            //
            decayCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            decayCaptionLabel.AutoSize = true;
            decayCaptionLabel.Location = new System.Drawing.Point(3, 103);
            decayCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            decayCaptionLabel.Name = "decayCaptionLabel";
            decayCaptionLabel.Size = new System.Drawing.Size(39, 15);
            decayCaptionLabel.TabIndex = 4;
            decayCaptionLabel.Text = "Decay";
            //
            // decayLabel
            //
            decayLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            decayLabel.AutoSize = true;
            decayLabel.Location = new System.Drawing.Point(164, 103);
            decayLabel.Margin = new System.Windows.Forms.Padding(3);
            decayLabel.Name = "decayLabel";
            decayLabel.Size = new System.Drawing.Size(66, 15);
            decayLabel.TabIndex = 5;
            decayLabel.Text = "1.000 /frame";
            decayLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // decayTrackBar
            //
            decayTrackBar.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            mainTableLayoutPanel.SetColumnSpan(decayTrackBar, 2);
            decayTrackBar.Location = new System.Drawing.Point(3, 124);
            decayTrackBar.Name = "decayTrackBar";
            decayTrackBar.Size = new System.Drawing.Size(227, 45);
            decayTrackBar.TabIndex = 6;
            decayTrackBar.TickFrequency = 10;
            decayTrackBar.ValueChanged += decayTrackBar_Scroll;
            //
            // mainTableLayoutPanel
            //
            mainTableLayoutPanel.AutoSize = true;
            mainTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            mainTableLayoutPanel.ColumnCount = 2;
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.Controls.Add(enableCheckBox, 0, 0);
            mainTableLayoutPanel.Controls.Add(attackCaptionLabel, 0, 1);
            mainTableLayoutPanel.Controls.Add(attackLabel, 1, 1);
            mainTableLayoutPanel.Controls.Add(attackTrackBar, 0, 2);
            mainTableLayoutPanel.Controls.Add(decayCaptionLabel, 0, 3);
            mainTableLayoutPanel.Controls.Add(decayLabel, 1, 3);
            mainTableLayoutPanel.Controls.Add(decayTrackBar, 0, 4);
            mainTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
            mainTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 5;
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.Size = new System.Drawing.Size(233, 172);
            mainTableLayoutPanel.TabIndex = 0;
            //
            // ProcessorPanel
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(mainTableLayoutPanel);
            Name = "ProcessorPanel";
            Size = new System.Drawing.Size(233, 176);
            ((System.ComponentModel.ISupportInitialize)attackTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)decayTrackBar).EndInit();
            mainTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.CheckBox enableCheckBox;
        private System.Windows.Forms.Label attackCaptionLabel;
        private System.Windows.Forms.Label attackLabel;
        private SDRSharp.PanView.DoubleBufferedTrackBar attackTrackBar;
        private System.Windows.Forms.Label decayCaptionLabel;
        private System.Windows.Forms.Label decayLabel;
        private SDRSharp.PanView.DoubleBufferedTrackBar decayTrackBar;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel mainTableLayoutPanel;
    }
}
