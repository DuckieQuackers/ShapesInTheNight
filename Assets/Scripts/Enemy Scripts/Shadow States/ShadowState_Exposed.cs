using UnityEngine;

public class ShadowState_Exposed : ShadowState
{
    public ShadowState_Exposed(ShadowController controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(ShadowController.AnimationTriggers trigger)
    {
        if(trigger == ShadowController.AnimationTriggers.FINISHED_EXPOSED)
            m_shadowContext.Die();
    }

    public override void EnterState()
    {
        m_shadowContext.ToggleCollider(false);
        GameManager.Instance.AwardPoints(m_shadowContext.PointValue);
        GameManager.Instance.ReportShadowDeath();
    }

    public override void ExitState()
    {
    }

    public override void Update()
    {
    }
}
