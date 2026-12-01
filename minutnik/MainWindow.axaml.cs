using System;
using System.Collections.Generic;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private enum Phase
    {
        Work,
        Break
    }

    private const int DefaultWorkMinutes = 25;
    private const int DefaultBreakMinutes = 5;

    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(100) };

    // Measures time since the last start/resume; monotonic, unaffected by system clock changes.
    private readonly Stopwatch _runClock = new();

    private Phase _phase = Phase.Work;

    // Time left in the current phase at the moment _runClock was last (re)started.
    private TimeSpan _remainingAtResume;

    private bool _isRunning;

    // True once the current phase has been started at least once (so a duration change
    // no longer overwrites its remaining time).
    private bool _phaseStarted;
    private readonly List<string> _history = new();
    private int _completedCycles;

    public MainWindow()
    {
        InitializeComponent();

        _timer.Tick += OnTimerTick;
        WorkMinutesInput.ValueChanged += OnDurationChanged;
        BreakMinutesInput.ValueChanged += OnDurationChanged;

        _remainingAtResume = GetDuration(_phase);
        UpdateDisplay();
    }

    private TimeSpan Remaining => _remainingAtResume - _runClock.Elapsed;

    private void OnStartPauseClick(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
            Pause();
        else
            Start();

        UpdateDisplay();
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        StopClock();
        _phase = Phase.Work;
        _phaseStarted = false;
        _completedCycles = 0;
        _remainingAtResume = GetDuration(_phase);
        UpdateDisplay();
    }

    private void OnDurationChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        // A phase already in progress keeps its time; the new length applies to the next one.
        if (_phaseStarted)
            return;

        _remainingAtResume = GetDuration(_phase);
        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        // Loop in case the app was suspended long enough to skip past a whole phase.
        while (_isRunning && Remaining <= TimeSpan.Zero)
            FinishPhase();

        UpdateDisplay();
    }

    private void Start()
    {
        _isRunning = true;
        _phaseStarted = true;
        _runClock.Restart();
        _timer.Start();
    }

    private void Pause()
    {
        _remainingAtResume = Remaining;
        StopClock();
    }

    private void StopClock()
    {
        _isRunning = false;
        _timer.Stop();
        _runClock.Reset();
    }

    private void FinishPhase()
    {
        if (_phase == Phase.Work)
        {
            // Break starts on its own; carry over the few milliseconds the tick overshot.
            var overshoot = Remaining;
            _phase = Phase.Break;
            _remainingAtResume = GetDuration(Phase.Break) + overshoot;
            _runClock.Restart();
        }
        else
        {
            _completedCycles++;
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_completedCycles}");
            HistoryList.ItemsSource = _history.ToArray();
            StopClock();
            _phase = Phase.Work;
            _phaseStarted = false;
            _remainingAtResume = GetDuration(Phase.Work);
        }
    }

    private TimeSpan GetDuration(Phase phase)
    {
        var minutes = phase == Phase.Work
            ? WorkMinutesInput.Value ?? DefaultWorkMinutes
            : BreakMinutesInput.Value ?? DefaultBreakMinutes;

        return TimeSpan.FromMinutes((double)minutes);
    }

    private void UpdateDisplay()
    {
        var remaining = Remaining < TimeSpan.Zero ? TimeSpan.Zero : Remaining;
        // Round up so the display starts at the full length (25:00) and reaches 00:00 at the end.
        var totalSeconds = (int)Math.Ceiling(remaining.TotalSeconds);

        TimeText.Text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
        PhaseText.Text = _phase == Phase.Work ? "Praca" : "Przerwa";
        CyclesText.Text = _completedCycles.ToString();
        StartPauseButton.Content = _isRunning ? "Pauza" : "Start";
    }
}
