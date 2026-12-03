using UnityEngine;

public class BillboardCanvas : MonoBehaviour
{
    Camera _camera;
    void Start()
    {
        _camera = Camera.main;
        var canvas = GetComponent<Canvas>();
        if (canvas != null)
        {
            canvas.worldCamera = _camera;
        }
    }

    void Update()
    {
        transform.LookAt(transform.position + _camera.transform.rotation * Vector3.forward, _camera.transform.rotation * Vector3.up);
    }
}
