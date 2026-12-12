using UnityEngine;

public class PlayerWashed : PlayerState
{
    public GameObject washer;
    public override void Enter()
    {
        base.Enter();
        player.playerRigid.useGravity = false;
        player.washedTimer = 300 + 120;
        //movement changes are set in the player script, not here, for parity with puddled
        player.animator.SetTrigger("Washed");
        player.sprite.color = Color.pink;
    }

    public override void FixedUpdate()
    {
        if (washer != null)
        {
            Vector3 washy = new Vector3(
                washer.transform.position.x - 0.25f,
                washer.transform.position.y - 0.25f,
                player.transform.position.z
                );
            player.gameObject.transform.position = washy;
            Debug.Log("player transform x is " + player.gameObject.transform.position.x);
            Debug.Log("washer transform x is " + washer.transform.position.x);
        }
        if (player.washedTimer <= 300)
        {
            GameObject.Destroy(washer);
            stateMachine.ChangeState(new PlayerIdle());
        }
    }

    public override void Exit()
    {
        
            player.playerRigid.useGravity = true;
    }

    public override void TakeDamage(Damager damager)
    {
        //don't do that;
    }
}