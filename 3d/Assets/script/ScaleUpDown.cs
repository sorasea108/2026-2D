
using UnityEngine;

public class ScaleUpDown : MonoBehaviour
{
    public float amount = 0.05f;
    public float speed = 3f;

    private Vector3 baseScale;

    private void Start()
    {
        baseScale = transform.localScale;
    }

    private void Update()
    {
        transform.localScale = baseScale *
            (1f + Mathf.Sin(Time.time * speed) * amount);
    }
}
