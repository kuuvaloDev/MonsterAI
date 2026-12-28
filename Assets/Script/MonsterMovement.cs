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
        randomPos = transform.position + UnityEngine.Random.insideUnitSphere * 20f;
        if (NavMesh.SamplePosition(randomPos, out hit, 20f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    void Wait()
    {
        StartCoroutine(WaitAndRun(3f)); // Starts 3 seconds counter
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
        //Listen();
        
        if (!agent.pathPending)
        {
            Wait();
        }
        Debug.Log("MonsterState: "+currentState);
    }
}
