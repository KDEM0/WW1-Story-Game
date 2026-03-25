using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{
    private LayerMask targetMask = 6;
    private int bulletDamage = 25;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Destroy(gameObject, 3f);
    }
    private void OnCollisionEnter(Collision collision)
    {
        //detects a layer between the bullet and enemy causing a collision and calling OnHit hitting dealing the amount of damage the bullet is supposed to
        if (collision.gameObject.layer == targetMask)
        {
            collision.gameObject.GetComponent<TargetBehaviour>().OnHit(bulletDamage);
        }
        //destroys bullet if it collides (bullet is so fast that it doesnt work most of the times)
        Destroy(gameObject);
    }
}
