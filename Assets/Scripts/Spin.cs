using UnityEngine;

public class Spin : MonoBehaviour
{
    void Update() => transform.Rotate(0f, 120f * Time.deltaTime, 0f);
}
