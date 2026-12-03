using UnityEngine;

public class PlayerWashed : PlayerState
{
    public GameObject washer;
    public override void Enter()
    {
        base.Enter();
        player.washedTimer = 600 + 120;
        player.moveAccel *= 0.1f;
        player.animator.SetTrigger("Washed");
        player.sprite.color = Color.pink;
    }

    public override void FixedUpdate()
    {
        if (washer != null)
        {
            player.gameObject.transform.position = washer.transform.position;
            Debug.Log("player transform x is " + player.gameObject.transform.position.x);
            Debug.Log("washer transform x is " + washer.transform.position.x);
        }
        if (player.washedTimer <= 600)
        {
            stateMachine.ChangeState(new PlayerIdle());
        }
    }
}