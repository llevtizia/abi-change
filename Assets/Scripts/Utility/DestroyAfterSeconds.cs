using UnityEngine;

public class DestroyAfterSeconds : MonoBehaviour
{
    [SerializeField] float seconds = 1f;

    void Start()
    {
        Destroy(gameObject, seconds);
    }
}
