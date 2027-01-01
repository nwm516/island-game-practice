using Godot;

public partial class Beehive : Area3D
{
	private Label _beehiveLabel;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_beehiveLabel = GetNode<Label>("BeehiveLabel");
		AreaEntered += OnAreaEntered;
	}

	private void OnAreaEntered(Area3D area)
	{
		_beehiveLabel.Text = "Bankers & Beehives: A Dreadful Pairing";

		if (area.GetParent() is Banker banker)
		{
			banker.React();
		}
	}
}
