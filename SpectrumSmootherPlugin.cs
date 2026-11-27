using SDRSharp.Common;
using SDRSharp.PanView;
using SDRSharp.Radio;
using System.ComponentModel;
using System.Windows.Forms;

namespace SDRSharp.SpectrumSmoother
{
    public class SpectrumSmootherPlugin : ISharpPlugin, ICanLazyLoadGui, ISupportStatus, IExtendedNameProvider
    {
        private ISharpControl _control;
        private SpectrumSmootherProcessor _processor;
        private ProcessorPanel _configGui;

        public UserControl Gui
        {
            get
            {
                LoadGui();
                return _configGui;
            }
        }

        public bool IsActive => _processor.Enabled;

        public string DisplayName => "Spectrum Smoother";

        public string Category => SharpConstants.CategoryNameFFT;

        public string MenuItemName => "Spectrum Smoother";

        public void Initialize(ISharpControl control)
        {
            _control = control;

            _processor = new SpectrumSmootherProcessor();
            _processor.Attack = (float)Utils.GetDoubleSetting("plugin.smooth.attack", _control.SAttack);
            _processor.Decay = (float)Utils.GetDoubleSetting("plugin.smooth.decay", _control.SDecay);
            _processor.Enabled = Utils.GetBooleanSetting("plugin.smooth.enabled");

            _control.SpectrumAnalyzerCustomPaint += spectrumAnalyzer_CustomPaint;
            _control.PropertyChanged += control_PropertyChanged;
        }

        public void Close()
        {
            Utils.SaveSetting("plugin.smooth.enabled", _processor.Enabled);
            Utils.SaveSetting("plugin.smooth.attack", _processor.Attack);
            Utils.SaveSetting("plugin.smooth.decay", _processor.Decay);
            _processor.Enabled = false;
        }

        public void LoadGui()
        {
            if (_configGui == null)
            {
                _configGui = new ProcessorPanel(_processor);
            }
        }

        // Paint thread: hands the host's spectrum control to the processor (a store, also while disabled: upkeep). Draws nothing.
        private void spectrumAnalyzer_CustomPaint(object sender, CustomPaintEventArgs e)
        {
            _processor.SetSpectrum((SpectrumAnalyzer)sender);
        }

        private void control_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            _processor.HostChanged();
        }
    }
}
