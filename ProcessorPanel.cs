using SDRSharp.Common;
using System;
using System.Windows.Forms;

namespace SDRSharp.SpectrumSmoother
{
    public partial class ProcessorPanel : UserControl
    {
        private SpectrumSmootherProcessor _processor;

        public ProcessorPanel(SpectrumSmootherProcessor processor)
        {
            _processor = processor;

            InitializeComponent();

            this.AutoSize = true;
            this.Dock = DockStyle.Top;

            var attack = _processor.Attack;
            var decay = _processor.Decay;
            var steps = (double)SharpConstants.SmoothingSteps;
            var maximum = (int)Math.Round((double)SharpConstants.MaxSmoothing * steps);
            var minimum = (int)Math.Round((double)SharpConstants.MinSmoothing * steps);
            attackTrackBar.Maximum = maximum;
            attackTrackBar.Minimum = minimum;
            decayTrackBar.Maximum = maximum;
            decayTrackBar.Minimum = minimum;

            enableCheckBox.Checked = _processor.Enabled;
            attackTrackBar.Value = Math.Min(Math.Max((int)Math.Round(attack * steps), attackTrackBar.Minimum), attackTrackBar.Maximum);
            decayTrackBar.Value = Math.Min(Math.Max((int)Math.Round(decay * steps), decayTrackBar.Minimum), decayTrackBar.Maximum);

            enableCheckBox_ValueChanged(null, null);
            attackTrackBar_Scroll(null, null);
            decayTrackBar_Scroll(null, null);
        }

        private void enableCheckBox_ValueChanged(object sender, EventArgs e)
        {
            _processor.Enabled = enableCheckBox.Checked;
        }

        private void attackTrackBar_Scroll(object sender, EventArgs e)
        {
            _processor.Attack = (float)(attackTrackBar.Value / (double)SharpConstants.SmoothingSteps);
            attackLabel.Text = _processor.Attack.ToString("0.000") + " /frame";
        }

        private void decayTrackBar_Scroll(object sender, EventArgs e)
        {
            _processor.Decay = (float)(decayTrackBar.Value / (double)SharpConstants.SmoothingSteps);
            decayLabel.Text = _processor.Decay.ToString("0.000") + " /frame";
        }
    }
}
