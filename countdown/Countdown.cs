using Godot;

public partial class Countdown : Node
{
    private double _timeLeft = 5;
    private bool _isRunning = true;
    private Label _timeLabel;

    public override void _Ready()
    {
        _timeLabel = GetNode<Label>("TimeLabel");
    }

    public override void _Process(double delta)
    {
        if (_isRunning)
        {
            _timeLeft -= delta;
            _timeLabel.Text = _timeLeft.ToString("0.0");

            if (_timeLeft <= 0)
            {
                _isRunning = false;
                _timeLabel.Text = "Time's Up!";
            }
        }
    }
}