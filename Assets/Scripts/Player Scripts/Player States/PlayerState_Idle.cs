using UnityEngine;

public class PlayerState_Idle : PlayerState
{
    public PlayerState_Idle(PlayerController controller, StateMachine machine) : base(controller, machine){}

    public override void AnimationTriggerEvent(PlayerController.AnimationTriggers trigger)
    {

    }

    public override void EnterState()
    {
        m_playerContext.SetWalkSpeed(1);
    }

    public override void ExitState()
    {

    }

    public override void Update()
    {
        if(m_playerContext.InputScript.GetShootInput() > 0)
        {
            m_stateMachine.ChangeState(m_playerContext.GetPlayerState(PlayerController.PlayerStates.AIM));
        }
        else if (m_playerContext.InputScript.GetFlashInput() > 0)
        {
            m_stateMachine.ChangeState(m_playerContext.GetPlayerState(PlayerController.PlayerStates.FLASH));
        }
    }
}
