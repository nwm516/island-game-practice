using Godot;

public partial class CameraAimer : Camera3D // Script that attaches to the camera
{
    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }
    public override void _UnhandledInput(InputEvent inputEvent) // Godot calls this for each key press, click, or mouse movement that nothing else has already used (like menu); (correlates to event listeners in Java)
    {
        if (inputEvent is InputEventMouseMotion motion) // "is this mouse movement? if so, call it 'motion' (like 'instanceOf InputEventMouseMotion motion' in Java)
        {
            RotateY(-motion.ScreenRelative.X * 0.005f); // Rotates camera along the Y axis
            RotateObjectLocal(Vector3.Right, -motion.ScreenRelative.Y * 0.005f);
        }

        if (inputEvent.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
    }
}