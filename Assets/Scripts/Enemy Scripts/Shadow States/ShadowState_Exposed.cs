using UnityEngine;

public class ShadowState_Exposed : ShadowState
{
    public ShadowState_Exposed(ShadowController controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(ShadowController.AnimationTriggers trigger)
    {
        //When animation finishes, destory the shadow
    }

    public override void EnterState()
    {
        m_shadowContext.ToggleCollider(false);
        GameManager.Instance.AwardPoints(m_shadowContext.PointValue);
    }

    public override void ExitState()
    {
    }

    public override void Update()
    {
        //Temporary until animations are impemented
        m_shadowContext.Die();
    }
}
