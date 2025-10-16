using UnityEngine;

public class PlayerState_Aim : PlayerState
{
    public PlayerState_Aim(PlayerController controller, StateMachine machine) : base(controller, machine) {}

    public override void AnimationTriggerEvent(PlayerController.AnimationTriggers trigger)
    {
        if(trigger == PlayerController.AnimationTriggers.RELOAD_COMPLETE)
            m_stateMachine.ChangeState(m_playerContext.GetPlayerState(PlayerController.PlayerStates.IDLE));
    }

    public override void EnterState()
    {
        m_playerContext.PlayerAnimator.SetTrigger("Dart");
        m_playerContext.SetWalkSpeed(0f);
        m_playerContext.Spawndart();
    }

    public override void ExitState()
    {
    }

    public override void Update()
    {
    }
}
