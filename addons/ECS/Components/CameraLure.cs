using Godot;

namespace ECS.Components;

/// <summary>
/// // TODO: document this.
/// </summary>
[GlobalClass]
public partial class CameraLure : Node3D
{
    /// <summary>
    /// // TODO: document this.
    /// </summary>
    public event Action<float>? DurationChanged;

    /// <summary>
    /// // TODO: document this.
    /// </summary>
    [Export(PropertyHint.Range, "0,100,or_greater,hide_control,suffix:s")]
    public float Duration
    {
        get;
        set
        {
            field = value;
            this.DurationChanged?.Invoke(field);
        }
    }
}