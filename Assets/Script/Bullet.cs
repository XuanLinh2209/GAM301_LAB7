using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime = 3f;

    void OnEnable()
    {
        Invoke("Disable", lifeTime);
    }

    void Disable()
    {
        gameObject.SetActive(false);
    }

    void OnCollisionEnter(Collision other)
    {
        gameObject.SetActive(false);
    }
}
