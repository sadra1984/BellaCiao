
using Godot;

public partial class Main : Node3D
{
    private int _playerHealth = 75;
    public override void _Ready()
    {
        GD.Print(_playerHealth);

        _playerHealth -= 20;

        GD.Print(_playerHealth);

        _playerHealth -= 15;

        GD.Print(_playerHealth);
    }
}
