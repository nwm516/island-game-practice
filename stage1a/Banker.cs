using Godot;

public partial class Banker : Node3D
{
	private bool _isWalking = true;
	public bool IsReacting { get; private set; }
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_isWalking)
		{
			Position += new Vector3(2, 0, 0) * (float)delta;

			if (Position.X >= 4)
			{
				_isWalking = false;
				Position = new Vector3(4, 0, 0);
			}
		}
		
	}

	public void React()
	{
		_isWalking = false;
		IsReacting = true;
		RotateZ(0.5f);
	}
}
