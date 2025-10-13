using System.Threading;
using UnityEngine;

public class ShadowState_Spawning : ShadowState
{
    float _timer = 0.75f;

    public ShadowState_Spawning(ShadowController controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(ShadowController.AnimationTriggers trigger)
    {
        //When spawning animation is finished, go to roaming state
    }

    public override void EnterState()
    {
    }

    public override void ExitState()
    {
        m_shadowContext.ToggleCollider(true);
    }

    public override void Update()
    {
        //Temporary until animations are implemented
        _timer -= Time.deltaTime;

        if (_timer < 0) 
            m_stateMachine.ChangeState(m_shadowContext.GetShadowState(ShadowController.ShadowStates.ROAMING));
    }
}

