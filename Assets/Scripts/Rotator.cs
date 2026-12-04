using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] float speed = 180f; // градусов в секунду

    void Update()
    {
        transform.Rotate(0f, speed * Time.deltaTime, 0f, Space.Self);
    }
}