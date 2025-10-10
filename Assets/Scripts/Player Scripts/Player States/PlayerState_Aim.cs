using UnityEngine;

public class PlayerState_Aim : PlayerState
{
    public PlayerState_Aim(PlayerController controller, StateMachine machine) : base(controller, machine) {}

    public override void AnimationTriggerEvent(PlayerController.AnimationTriggers trigger)
    {

    }

    public override void EnterState()
    {
        m_playerContext.SetWalkSpeed(0.33f);
    }

    public override void ExitState()
    {
        m_playerContext.Spawndart();
    }

    public override void Update()
    {
        if (m_playerContext.InputScript.GetShootInput() < 0.5f)
        {
            m_stateMachine.ChangeState(m_playerContext.GetPlayerState(PlayerController.PlayerStates.IDLE));
        }
    }
}
