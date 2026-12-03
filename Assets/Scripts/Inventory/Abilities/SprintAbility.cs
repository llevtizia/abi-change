using System;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Sprint", menuName = "Hero Blocks/Abilities/Sprint Ability")]
public class SprintAbility : ItemData
{
    public override ItemType Type => ItemType.Ability;
    public override bool Equippable => true;

    [SerializeField] float sprintMultiplier;
    [SerializeField] float sprintDuration;
    [SerializeField] float recoveryDuration;

    [field: NonSerialized]
    public float NormalizedBar { get; protected set; } = 1;

    [NonSerialized]
    Coroutine _sprintCo;

    [NonSerialized]
    PlayerController _player;

    protected override void OnEquip()
    {
        InputManager.OnSprint.AddListener(HandleSprint);
        _player = PlayerController.Instance;
        GameplayUI.Instance.SetSprintUI(this);

        _sprintCo = _player.StartCoroutine(RecoverCo());
    }

    protected override void OnUnequip()
    {
        InputManager.OnSprint.RemoveListener(HandleSprint);
        GameplayUI.Instance.SetSprintUI(null);

        if (_player != null && _sprintCo != null)
        {
            _player.StopCoroutine(_sprintCo);
            _player.Controller.SpeedMultiplier = 1;
        }
    }

    void HandleSprint(bool started)
    {
        if (_sprintCo != null) _player.StopCoroutine(_sprintCo);

        _sprintCo = _player.StartCoroutine(started ? SprintCo() : RecoverCo());
    }

    IEnumerator SprintCo()
    {
        _player.Controller.SpeedMultiplier = sprintMultiplier;
        while (NormalizedBar > 0f && _player.Controller.Movement.magnitude > 0)
        {
            yield return new WaitForFixedUpdate();
            NormalizedBar = Mathf.Clamp01(NormalizedBar - Time.fixedDeltaTime / sprintDuration);
        }

        yield return RecoverCo();
    }

    IEnumerator RecoverCo()
    {
        _player.Controller.SpeedMultiplier = 1;
        while (NormalizedBar < 1f)
        {
            yield return new WaitForFixedUpdate();
            NormalizedBar = Mathf.Clamp01(NormalizedBar + Time.fixedDeltaTime / recoveryDuration);
        }

        _sprintCo = null;
    }
}
