using Godot;

public partial class LeadZone : Area3D
{

    private Label _leadLabel;
    
    public override void _Ready()
    {
        _leadLabel = GetNode<Label>("LeadLabel");
        AreaEntered += OnAreaEntered;
    }

    private void OnAreaEntered(Area3D area)
    {
        _leadLabel.Text = area.Name + " walked in!";
    }
}