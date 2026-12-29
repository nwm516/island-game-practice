using Godot;

public partial class Countdown : Node
{
    private double _timeLeft = 5;
    private bool _isRunning = true;

    public override void _Process(double delta)
    {
        if (_isRunning)
        {
            _timeLeft -= delta;
            GD.Print(_timeLeft);

            if (_timeLeft <= 0)
            {
                _isRunning = false;
                GD.Print("Time's Up!");
            }
        }
    }
}