
using Godot;

public partial class Player : CharacterBody3D
{
    [Export] public float MoveSpeed = 4.5f;
    [Export] public float MouseSensitivity = 0.002f;

    private Node3D _head;
    private float _gravity = 9.8f;

    public override void _Ready()
    {
        _head = GetNode<Node3D>("Head");
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion &&
            Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);

            _head.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);

            Vector3 headRotation = _head.Rotation;
            headRotation.X = Mathf.Clamp(
                headRotation.X,
                Mathf.DegToRad(-85),
                Mathf.DegToRad(85)
            );

            _head.Rotation = headRotation;
        }

        if (@event is InputEventKey keyEvent &&
            keyEvent.Pressed &&
            keyEvent.Keycode == Key.Escape)
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }

        if (@event is InputEventMouseButton mouseButton &&
            mouseButton.Pressed &&
            Input.MouseMode == Input.MouseModeEnum.Visible)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 input = Input.GetVector(
            "move_left",
            "move_right",
            "move_forward",
            "move_backward"
        );

        Vector3 direction =
            (Transform.Basis * new Vector3(input.X, 0, input.Y)).Normalized();

        if (direction != Vector3.Zero)
        {
            Velocity = new Vector3(
                direction.X * MoveSpeed,
                Velocity.Y,
                direction.Z * MoveSpeed
            );
        }
        else
        {
            Velocity = new Vector3(
                0,
                Velocity.Y,
                0
            );
        }

        if (!IsOnFloor())
        {
            Velocity = new Vector3(
                Velocity.X,
                Velocity.Y - _gravity * (float)delta,
                Velocity.Z
            );
        }

        MoveAndSlide();
    }
}
