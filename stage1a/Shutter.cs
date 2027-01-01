using Godot;

public partial class Shutter : Node
{
    private Camera3D _camera;
    private Banker _banker;
    private Label _photoLabel;

    public override void _Ready()
    {
        _camera = GetNode<Camera3D>("../Camera3D");
        _banker = GetNode<Banker>("../Banker");
        _photoLabel = GetNode<Label>("PhotoLabel");
    }

    public override void _UnhandledInput(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseButton click && click.ButtonIndex == MouseButton.Left  && !click.Pressed)
        {
            if (_camera.IsPositionInFrustum(_banker.GlobalPosition))
            {
                _photoLabel.Text = "The Banker is in the shot.";
                if (_banker.IsReacting)
                {
                    _photoLabel.Text = "The Banker's reacting to his worst fear: bees.";
                }
            }
            else
            {
                _photoLabel.Text = "NO SUBJECT.";
            }
        }
    }
}