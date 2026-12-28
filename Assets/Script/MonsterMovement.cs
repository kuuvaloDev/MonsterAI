using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
public class MonsterMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    Vector3 randomPos;
    public readonly bool isReverse = true;
    private GameObject player;
    private Player_control Pc; //PlayerControl
    private NavMeshHit hit;
    private MonsterState currentState = MonsterState.None;

    private bool Waiting = false;
    public enum MonsterState
{
    None,
    Wandering,
    Investigating,
    Waiting
}

    void FacePlayer()
    {
        if (Camera.main) 
        {
		Transform cameraTransform = Camera.main.transform;
        Vector3 camPos = cameraTransform.position; //Didnt
        camPos.y = transform.position.y; //Make this
        cameraTransform.position = camPos; //Part
		transform.LookAt(cameraTransform);
		if (isReverse) transform.forward *= -1;
	    }
    }

    void Wander()
    {
        bool foundPath = false;
        while (!foundPath)
        {
            randomPos = transform.position + UnityEngine.Random.insideUnitSphere * 20f;
            if (NavMesh.SamplePosition(randomPos, out hit, 2f, NavMesh.AllAreas))
            {
                Waiting = false;
                foundPath = true;
                Debug.Log("Wandering");
                agent.SetDestination(hit.position);
            }
        }
    }

    void Wait()
    {
        Debug.Log("Waiting");
        StartCoroutine(WaitAndRun(1f)); // Starts 3 seconds counter
    }

    private IEnumerator WaitAndRun(float delay) //Wtf is this
    {
        yield return new WaitForSeconds(delay); //Idk
        Wander(); //Runs After Wait
    }

    void Listen()
    {
        Vector3 monsterPos = transform.position;
        Vector3 playerPos = player.transform.position;
        float distance = Vector3.Distance(playerPos, monsterPos);
        if (Pc.Walking && distance <= 20f)
        {
            agent.SetDestination(playerPos);
            currentState = MonsterState.Investigating;
        }
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.Find("Player");
        Pc = player.GetComponent<Player_control>();
        Wander();
        currentState = MonsterState.Wandering;
    }

    void Update()
    {
        FacePlayer();
        Listen();
        
        if (!agent.pathPending &&
            agent.hasPath &&
            agent.remainingDistance <= agent.stoppingDistance &&
            !Waiting)
        {
            Wait();
            Waiting = true;
        }
    }
}
