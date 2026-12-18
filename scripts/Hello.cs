using Godot;

namespace NationWar;

public partial class Hello : Node
{
    public override void _Ready()
    {
        GD.Print("Hello from C#");
    }
}
