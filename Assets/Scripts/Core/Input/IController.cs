using UnityEngine;

public interface IController
{
    public bool WorldSpace { get; }
    public float SpeedMultiplier { get; set; }
    public Vector2 Movement { get; set; }

    public void SetPosition(Vector3 position);
}
