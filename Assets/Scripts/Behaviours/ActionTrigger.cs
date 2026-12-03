using UnityEngine;

[AddComponentMenu("Hero Blocks/Action/Action Trigger")]
public class ActionTrigger : MonoBehaviour, ITrigger
{
    [SerializeField] Action action;

    public void SetAction(Action action)
    {
        this.action = action;
    }

    public void Execute()
    {
        action.Execute();
    }
}
