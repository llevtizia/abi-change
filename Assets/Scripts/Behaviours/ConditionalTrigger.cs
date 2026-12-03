using UnityEngine;

[AddComponentMenu("Hero Blocks/Action/Conditional Trigger")]
public class ConditionalTrigger : MonoBehaviour, ITrigger
{
    [SerializeField] Condition condition;
    [SerializeField] ActionTrigger actionTrue;
    [SerializeField] ActionTrigger actionFalse;

    public void Execute()
    {
        if (condition.Evaluate())
        {
            actionTrue?.Execute();
        }
        else
        {
            actionFalse?.Execute();
        }
    }
}