using Godot;

public partial class LeadZone : Area3D
{
    private Label _leadLabel;
    private Label _timeLabel;
    private double _timeLeft = 3;
    private bool _isRunning;
    
    public override void _Ready()
    {
        _leadLabel = GetNode<Label>("LeadLabel");
        _timeLabel = GetNode<Label>("TimeLabel");
        AreaEntered += OnAreaEntered;
    }

    private void OnAreaEntered(Area3D area)
    {
        _leadLabel.Text = area.Name + " walked in!";
        _isRunning = true;
    }

    public override void _Process(double delta)
    {
        if (_isRunning)
        {
            _timeLeft -= delta;
            _timeLabel.Text = _timeLeft.ToString("0.0");

            if (_timeLeft <= 0)
            {
                _leadLabel.Text = "";
                _isRunning = false;
                _timeLabel.Text = "Time's Up!";
            }
        }
    }
}