using UnityEngine;

public class PlayerState_Flash : PlayerState
{
    public PlayerState_Flash(PlayerController controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(PlayerController.AnimationTriggers trigger)
    {

    }

    public override void EnterState()
    {
        m_playerContext.SetWalkSpeed(0.66f);
        m_playerContext.SetConeActive(true);
        m_playerContext.PlayerAnimator.SetFloat("Flashlight", 1);
    }

    public override void ExitState()
    {
        m_playerContext.SetConeActive(false);
        m_playerContext.PlayerAnimator.SetFloat("Flashlight", -1);
    }

    public override void Update()
    {
        m_playerContext.SetConeAngle();

        if (m_playerContext.InputScript.GetFlashInput() < 0.5f)
        {
            m_stateMachine.ChangeState(m_playerContext.GetPlayerState(PlayerController.PlayerStates.IDLE));
        }
    }
}
