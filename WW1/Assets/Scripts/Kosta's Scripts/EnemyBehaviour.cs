using UnityEngine;
using UnityEngine.AI;

public class EnemyBehaviour : MonoBehaviour
{
    private NavMeshAgent agent;
    public Transform Player;
    private Vector3 lastDestination;
    public PlayerActions playerScript;
    private float hitTime = .5f;
    private float hitTimer;
    public int attackDamage = 10;
    public int damage = 10;


    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        playerScript = Player.GetComponent<PlayerActions>();
    }

    // Update is called once per frame
    void Update()
    {
        //Enemy moving randomly and following when within range`1
        if (Vector3.Distance(Player.position, transform.position) < 8f)
        {
            agent.destination = Player.position;
        }
        else
        {
            //agent.remainingDistance represents how far the NavMeshAgent still has to travel to reach its destination
            //agent.stoppingDistance is the distance from the destination at which the agent will stop moving
            //agent.pathPending is true if the NavMeshAgent is still calculating a new path
            //The ! makes sure the agent only picks a new destination after it has finished pathfinding.
            if (agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending)
            {
                //"box" around the enemy where the enemy can choose a random location in it to move
                agent.destination = new Vector3(Random.Range(-16, 16), 0, Random.Range(-16, 16));
            }
        }



        //Returns the distance between player and enemy
        if (Vector3.Distance(Player.position, transform.position) < 2f)
        {
            //tells navmeshagent to move towards a specific position
            agent.SetDestination(transform.position);

            //gives the time passed since the last frame update
            hitTimer += Time.deltaTime;


            if (hitTimer > hitTime)
            {
                Debug.Log("Hit");
                //when the hitTimer hits 0, the player takes damage
                hitTimer = 0;
                playerScript.GotHit(attackDamage);
            }
        }


    }
}

