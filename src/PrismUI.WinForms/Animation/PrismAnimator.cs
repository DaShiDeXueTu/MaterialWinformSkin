using System;
using Timer = System.Windows.Forms.Timer;

namespace PrismUI.WinForms.Animation;

public static class PrismEasing
{
    public static float Standard(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        // Smooth cubic ease-in-out approximation of M3 standard (0.2, 0, 0, 1)
        return t < 0.5f
            ? 4f * t * t * t
            : 1f - (float)Math.Pow(-2f * t + 2f, 3) / 2f;
    }

    public static float Decelerate(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return 1f - (float)Math.Pow(1f - t, 3);
    }

    public static float SpringOvershoot(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        const float c1 = 1.4f;
        const float c3 = c1 + 1f;
        return 1f + c3 * (float)Math.Pow(t - 1f, 3) + c1 * (float)Math.Pow(t - 1f, 2);
    }
}

public sealed class PrismAnimator : IDisposable
{
    private readonly Timer _timer;
    private DateTime _startTime;
    private float _from;
    private float _to;
    private int _durationMs;
    private Func<float, float> _easing = PrismEasing.Standard;

    public float Value { get; private set; }
    public bool IsRunning => _timer.Enabled;

    public event Action<float>? Updated;
    public event Action? Completed;

    public PrismAnimator(float initialValue = 0f)
    {
        Value = initialValue;
        _timer = new Timer { Interval = 16 };
        _timer.Tick += OnTick;
    }

    public void AnimateTo(float target, int durationMs = 200, Func<float, float>? easing = null)
    {
        if (Math.Abs(Value - target) < 0.001f)
        {
            Value = target;
            _timer.Stop();
            Updated?.Invoke(Value);
            return;
        }

        _from = Value;
        _to = target;
        _durationMs = Math.Max(16, durationMs);
        _easing = easing ?? PrismEasing.Standard;
        _startTime = DateTime.UtcNow;
        if (!_timer.Enabled)
            _timer.Start();
    }

    public void SetImmediate(float value)
    {
        _timer.Stop();
        Value = value;
        Updated?.Invoke(Value);
    }

    private void OnTick(object? sender, EventArgs e)
    {
        double elapsed = (DateTime.UtcNow - _startTime).TotalMilliseconds;
        float t = Math.Clamp((float)(elapsed / _durationMs), 0f, 1f);
        float eased = _easing(t);
        Value = _from + (_to - _from) * eased;
        Updated?.Invoke(Value);

        if (t >= 1f)
        {
            Value = _to;
            _timer.Stop();
            Completed?.Invoke();
        }
    }

    public void Dispose()
    {
        _timer.Stop();
        _timer.Dispose();
    }
}
