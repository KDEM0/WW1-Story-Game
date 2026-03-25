using UnityEngine;

public class TargetBehaviour : MonoBehaviour
{
    //allows you to use script from PlayerActions
    public PlayerActions playerScript;
    //Enemy Hp (buggy)
    public int hp = 100;


    // Start is called before the first frame update
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {

    }


    public void OnHit(int damage)
    {
        // -= is shorter for hp = hp - damage
        hp -= damage;
        if (hp <= 0)
        {
            Debug.Log("Kill");
            //gives the player a kill to display the game over screen
            PlayerActions.kill++;
            //destroys the enemy
            Destroy(gameObject);
        }
    }

}
