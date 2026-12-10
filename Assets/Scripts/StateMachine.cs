using UnityEngine;

public class StateMachine : MonoBehaviour
{
    GameObject myObject;
    [SerializeField] State currentState;
    //public State startState;

    void Start()
    {
        myObject = this.gameObject;
    }

    public void StateInit(State startState)
    {
        
            currentState = startState;
        
        startState.myObject = this.gameObject;
        startState.stateMachine = this;
        startState.Enter();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ChangeState(State state)
    {
        currentState.Exit();
        currentState = state;
        currentState.myObject = myObject;
        currentState.stateMachine = this;
        currentState.Enter();

    }

    public void TakeDamage(Damager damage)
    {
        currentState.TakeDamage(damage);
        SoundEffectManager.Play("PlayerHurt");

    }
    // Update is called once per frame
    void Update()
    {
            //Debug.Log("Updating current state.");
            currentState.Update();
    }
    void FixedUpdate()
    {
        if (currentState != null)
        {
            currentState.FixedUpdate();
        }
    }
}
