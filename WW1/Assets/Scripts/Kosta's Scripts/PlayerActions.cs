using UnityEngine;

public class PlayerActions : MonoBehaviour
{
    private bool instantiateShooting = true;
    public GameObject bulletPrefab;
    public Transform cameraTransform;
    public Transform shootPoint;
    private float bulletSpeed = 25f;
    public static float health;
    private float maxHealth = 100f;
    public static int kill;
    public RectTransform healthbar;
    // Start is called before the first frame update
    void Start()
    {
        health = maxHealth;
        kill = 0;
    }

    // Update is called once per frame
    void Update()
    {
        //allows player to switch weapon using tab(not added)
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            SwitchWeapon();
        }
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            ShootWeapon();
        }

    }

    private void SwitchWeapon()
    {

    }

    public void GotHit(int damage)
    //taking damage
    {
        Debug.Log("got hit");
        health = health - damage;
        //makes sure the health bar doesnt go below 0
        health = Mathf.Clamp(health, 0, maxHealth);
        //removes hp based on how much damage the enemy did in percentages so the healthbar knows how much to go down
        healthbar.localScale = new Vector3((float)health / maxHealth, 1f, 1f);
    }

    private void ShootWeapon()
    {
        //shooting
        if (instantiateShooting == true)

        {
            //Object of type T that you want to clone, clones the bulletprefab everytime you shoot
            GameObject Bullet = Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
            //gives the bullet physics
            Rigidbody rb = Bullet.GetComponent<Rigidbody>();
            //Forcemode.impulse shoots the bullet instantly 
            rb.AddForce(Bullet.transform.up * bulletSpeed, ForceMode.Impulse);
        }
    }
}
