using SDRSharp.Common;
using SDRSharp.PanView;
using System;

namespace SDRSharp.SpectrumSmoother
{
    // Drives the smoothing of the host's spectrum control (SpectrumAnalyzer.UseSmoothing / Attack / Decay: public members
    // of SDRSharp.PanView, not described in docs\). In SpyServer IF+VFO mode the host writes Attack 0.6 / Decay 0.4 to the
    // control before it raises the notifications of a change (measured), so the plugin writes its values back on every
    // notification. UI thread only, except SetSpectrum (paint thread).
    public class SpectrumSmootherProcessor
    {
        private const int HandOverInterval = 500; // ms

        private readonly System.Windows.Forms.Timer _handOverTimer;
        private volatile SpectrumAnalyzer _spectrum;
        private SpectrumAnalyzer _appliedSpectrum;
        private bool _enabled;
        private float _attack = (float)SharpConstants.MaxSmoothing;
        private float _decay = (float)SharpConstants.MaxSmoothing;
        private bool _hostUseSmoothing;
        private float _hostAttack;
        private float _hostDecay;
        private float _writtenAttack;
        private float _writtenDecay;

        public SpectrumSmootherProcessor()
        {
            _handOverTimer = new System.Windows.Forms.Timer();
            _handOverTimer.Interval = HandOverInterval;
            _handOverTimer.Tick += handOverTimer_Tick;
        }

        public bool Enabled
        {
            get { return _enabled; }
            set
            {
                if (value)
                {
                    if (!_enabled)
                    {
                        _enabled = true;
                        _handOverTimer.Enabled = true;
                        Apply();
                    }
                }
                else
                {
                    _enabled = false;
                    _handOverTimer.Enabled = false;
                    Restore();
                }
            }
        }

        public float Attack
        {
            get { return _attack; }
            set
            {
                _attack = Quantize(value);
                if (_enabled)
                {
                    Apply();
                }
            }
        }

        public float Decay
        {
            get { return _decay; }
            set
            {
                _decay = Quantize(value);
                if (_enabled)
                {
                    Apply();
                }
            }
        }

        // Paint thread: the host's spectrum control, from the sender of SpectrumAnalyzerCustomPaint.
        public void SetSpectrum(SpectrumAnalyzer spectrum)
        {
            _spectrum = spectrum;
        }

        // UI thread, every host notification: the host may have written its own smoothing to the control.
        public void HostChanged()
        {
            if (_enabled)
            {
                Apply();
            }
        }

        private static float Quantize(float value)
        {
            var steps = (double)SharpConstants.SmoothingSteps;
            var quantized = Math.Round(value * steps) / steps;
            return (float)Math.Min(Math.Max(quantized, (double)SharpConstants.MinSmoothing), (double)SharpConstants.MaxSmoothing);
        }

        private void handOverTimer_Tick(object sender, EventArgs e)
        {
            if (_enabled && _spectrum != _appliedSpectrum)
            {
                Apply();
            }
        }

        private void Apply()
        {
            var spectrum = _spectrum;
            if (spectrum == null)
            {
                return;
            }
            if (spectrum != _appliedSpectrum)
            {
                Restore();
                _hostUseSmoothing = spectrum.UseSmoothing;
                _hostAttack = spectrum.Attack;
                _hostDecay = spectrum.Decay;
                _appliedSpectrum = spectrum;
            }
            else
            {
                var useSmoothing = spectrum.UseSmoothing;
                var attack = spectrum.Attack;
                var decay = spectrum.Decay;
                if (useSmoothing && attack == _attack && decay == _decay)
                {
                    return;
                }
                if (!useSmoothing || attack != _writtenAttack || decay != _writtenDecay)
                {
                    // The host wrote its own values since the plugin's last write: they are what it wants once the
                    // plugin is disabled.
                    _hostUseSmoothing = useSmoothing;
                    _hostAttack = attack;
                    _hostDecay = decay;
                }
            }
            spectrum.UseSmoothing = true;
            spectrum.Attack = _attack;
            spectrum.Decay = _decay;
            _writtenAttack = spectrum.Attack;
            _writtenDecay = spectrum.Decay;
        }

        private void Restore()
        {
            var spectrum = _appliedSpectrum;
            if (spectrum == null)
            {
                return;
            }
            spectrum.UseSmoothing = _hostUseSmoothing;
            spectrum.Attack = _hostAttack;
            spectrum.Decay = _hostDecay;
            _appliedSpectrum = null;
        }
    }
}
