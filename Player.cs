using Godot;

public partial class Player : CharacterBody3D
{
    [Export]
    private float _walkingSpeed = 4.0f;
    [Export]
    private float _runningSpeed = 7.0f;
    [Export]
    private float _jumpVelocity = 4.5f;
    [Export]
    private float _mouseSensitivity = 0.002f;
    private Camera3D _camera = null!;
    
    public override void _Ready()
    {
        GD.Print("Welcome to Soap Shack Farms!");
        GD.Print("Player is ready.");
        GD.Print("Farm initialization complete.");
        
        GD.Print($"Walking speed: {_walkingSpeed} m/s");
        GD.Print($"Running speed: {_runningSpeed} m/s");
        GD.Print($"Jump velocity: {_jumpVelocity} m/s");
        
        _camera = GetNode<Camera3D>("PlayerCamera");

        Input.MouseMode = Input.MouseModeEnum.Captured;
    }
    
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion
            && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            RotateY(-mouseMotion.Relative.X * _mouseSensitivity);

            _camera.RotateX(-mouseMotion.Relative.Y * _mouseSensitivity);
            Vector3 cameraRotation = _camera.Rotation;

            cameraRotation.X = Mathf.Clamp(
                cameraRotation.X,
                Mathf.DegToRad(-89.0f),
                Mathf.DegToRad(89.0f)
            );

            _camera.Rotation = cameraRotation;
        }

        if (@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
    }
    
    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = Velocity;

        if (!IsOnFloor())
        {
            velocity.Y -= 9.8f * (float)delta;
        }
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            velocity.Y = _jumpVelocity;
        }
        
        Vector2 inputDirection = Input.GetVector(
            "move_left",
            "move_right",
            "move_forward",
            "move_backward"
        );
        
        Vector3 direction = Transform.Basis * new Vector3(
            inputDirection.X,
            0,
            inputDirection.Y
        );
        
        float currentSpeed = _walkingSpeed;

        if (Input.IsActionPressed("sprint"))
        {
            currentSpeed = _runningSpeed;
        }

        velocity.X = direction.X * currentSpeed;
        velocity.Z = direction.Z * currentSpeed;
        Velocity = velocity;

        MoveAndSlide();
    }
}
