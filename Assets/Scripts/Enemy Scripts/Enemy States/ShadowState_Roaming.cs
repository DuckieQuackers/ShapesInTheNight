using UnityEngine;

public class ShadowState_Roaming : ShadowState
{
    Vector3 _targetPosition;
    Vector3 _velocity;

    public ShadowState_Roaming(ShadowController controller, StateMachine machine) : base(controller, machine) { }

    public override void AnimationTriggerEvent(ShadowController.AnimationTriggers trigger)
    {
    }

    public override void EnterState()
    {
    }

    public override void ExitState()
    {
    }

    public override void Update()
    {

        if (_targetPosition == Vector3.zero || Vector3.Distance(m_shadowContext.transform.position, _targetPosition) < 0.5)
        {
            _targetPosition = Camera.main.ViewportToWorldPoint(new Vector2(Random.value, Random.value));
            _targetPosition.z = 0;

            _velocity = (_targetPosition - m_shadowContext.transform.position).normalized * m_shadowContext.MoveSpeed;
            Debug.Log(_targetPosition);
            Debug.Log(_velocity);
        }

        m_shadowContext.transform.position = m_shadowContext.transform.position + _velocity * Time.deltaTime;
    }
}
