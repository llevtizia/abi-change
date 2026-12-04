using UnityEngine;

/// <summary>
/// A small swarm of butterflies that wander around this object's position.
/// Each butterfly is built at Start from two quads (the wings) that flap.
/// Tune count, area and size from the Inspector.
/// </summary>
[AddComponentMenu("ABI/Butterflies")]
public class Butterflies : MonoBehaviour
{
    public Material wingMaterial;
    public int count = 12;
    [Tooltip("Horizontal wander radius around this object.")]
    public float radius = 6f;
    [Tooltip("Average flying height above this object.")]
    public float height = 1.5f;
    public float wingSize = 0.3f;
    public float wanderSpeed = 0.08f;
    public float flapSpeed = 18f;

    struct Fly
    {
        public Transform root, leftHinge, rightHinge;
        public Vector3 seed;
        public float speed, phase;
    }

    Fly[] _flies;

    void Start()
    {
        _flies = new Fly[count];
        for (int i = 0; i < count; i++)
        {
            var root = new GameObject("Butterfly_" + i).transform;
            root.SetParent(transform, false);

            _flies[i] = new Fly
            {
                root = root,
                leftHinge = Wing(root, -1f),
                rightHinge = Wing(root, 1f),
                seed = new Vector3(Random.value * 100f, Random.value * 100f, Random.value * 100f),
                speed = wanderSpeed * Random.Range(0.7f, 1.3f),
                phase = Random.value * 10f
            };
            root.localPosition = Target(_flies[i], 0f);
        }
    }

    Transform Wing(Transform root, float side)
    {
        var hinge = new GameObject(side < 0f ? "LeftWing" : "RightWing").transform;
        hinge.SetParent(root, false);

        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(quad.GetComponent<Collider>());
        quad.transform.SetParent(hinge, false);
        quad.transform.localPosition = new Vector3(side * wingSize * 0.5f, 0f, 0f);
        quad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); // lie flat
        quad.transform.localScale = new Vector3(wingSize, wingSize * 0.8f, 1f);
        quad.GetComponent<Renderer>().sharedMaterial = wingMaterial;
        return hinge;
    }

    Vector3 Target(Fly f, float t)
    {
        float k = t * f.speed;
        return new Vector3(
            (Mathf.PerlinNoise(f.seed.x, k) - 0.5f) * 2f * radius,
            height + (Mathf.PerlinNoise(f.seed.y, k) - 0.5f) * height,
            (Mathf.PerlinNoise(f.seed.z, k) - 0.5f) * 2f * radius);
    }

    void Update()
    {
        if (_flies == null) return;
        float t = Time.time;
        for (int i = 0; i < _flies.Length; i++)
        {
            var f = _flies[i];
            Vector3 previous = f.root.localPosition;
            Vector3 next = Target(f, t);
            f.root.localPosition = next;

            Vector3 dir = transform.TransformDirection(next - previous);
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.000001f)
                f.root.rotation = Quaternion.Slerp(f.root.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 6f);

            float angle = Mathf.Sin(t * flapSpeed + f.phase) * 60f;
            f.leftHinge.localRotation = Quaternion.Euler(0f, 0f, -angle);
            f.rightHinge.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
