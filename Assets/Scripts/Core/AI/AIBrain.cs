using System;
using System.Collections.Generic;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public enum AIBehavior
{
    Targets,
    FollowPlayer
}

public enum TargetType
{
    PingPong,
    Queue,
    Random
}

[AddComponentMenu("Hero Blocks/AI/AI Brain")]
[RequireComponent(typeof(NavMeshAgent))]
public class AIBrain : MonoBehaviour
{
    [field: SerializeField]
    public AIBehavior Behavior { get; private set; }

    [field: MMEnumCondition("<Behavior>k__BackingField", (int)AIBehavior.Targets)]
    [field: SerializeField]
    public TargetType TargetType { get; private set; }

    [MMEnumCondition("<Behavior>k__BackingField", (int)AIBehavior.Targets)]
    [SerializeField] public bool updateEachFrame;

    [SerializeField] float distanceFromTarget;

    public List<Transform> targets;

    NavMeshAgent _agent;

    IController _controller;

    Transform _cTarget;
    public Transform CurrentTarget
    {
        get
        {
            return _cTarget;
        }
        set
        {
            _cTarget = value;

            if (_cTarget == null)
                return;

            _agent.SetDestination(_cTarget.position);
        }
    }

    int CurrentTargetIndex;
    bool _isReturning;

    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _controller = GetComponent<IController>();
        _agent.updatePosition = false;
        _agent.updateRotation = false;
    }

    void Start()
    {
        CurrentTargetIndex = 0;
        PickNextTarget();
    }

    bool PickNextTarget()
    {
        if (Behavior == AIBehavior.FollowPlayer)
        {
            CurrentTarget = PlayerController.Instance.transform;
            return true;
        }

        switch (TargetType)
        {
            case TargetType.PingPong:
                if (CurrentTarget == null)
                {
                    CurrentTarget = targets[0];
                    _isReturning = false;
                    CurrentTargetIndex = 0;
                }
                else
                {
                    if (_isReturning)
                    {
                        CurrentTargetIndex--;
                        if (CurrentTargetIndex < 0)
                        {
                            CurrentTargetIndex = 1;
                            _isReturning = false;
                        }
                    }
                    else
                    {
                        CurrentTargetIndex++;
                        if (CurrentTargetIndex >= targets.Count)
                        {
                            CurrentTargetIndex = targets.Count - 2;
                            _isReturning = true;
                        }
                    }
                    CurrentTarget = targets[CurrentTargetIndex];
                }
                return true;
            case TargetType.Queue:
                if (CurrentTarget == null)
                {
                    CurrentTarget = targets[0];
                    CurrentTargetIndex = 0;
                }
                else
                {
                    CurrentTargetIndex++;
                    if (CurrentTargetIndex >= targets.Count)
                    {
                        CurrentTarget = null;
                        return false;
                    }
                    CurrentTarget = targets[CurrentTargetIndex];
                }
                return true;
            case TargetType.Random:
                var possibleTargets = targets.FindAll(t => t != CurrentTarget);
                if (possibleTargets.Count > 0)
                {
                    CurrentTarget = possibleTargets[Random.Range(0, possibleTargets.Count)];
                    return true;
                }

                return false;
        }
        return false;
    }

    void HandleToTarget(out bool needUpdate)
    {
        needUpdate = false;

        if (Behavior == AIBehavior.FollowPlayer)
        {
            _controller.Movement = Vector2.zero;
            return;
        }

        if (!PickNextTarget())
        {
            _controller.Movement = Vector2.zero;
            return;
        }
    }

    void Update()
    {
        if (CurrentTarget == null || !_agent.isOnNavMesh)
            return;

        bool needUpdate = false;

        if (IsAtTarget())
        {
            HandleToTarget(out needUpdate);
            return;
        }

        if (needUpdate || updateEachFrame || Behavior == AIBehavior.FollowPlayer)
            _agent.SetDestination(CurrentTarget.position);

        Vector3 direction = _controller.WorldSpace ? _agent.desiredVelocity : transform.InverseTransformDirection(_agent.desiredVelocity);

        Vector2 input = new Vector2(
            Mathf.Clamp(direction.x, -1f, 1f),
            Mathf.Clamp(direction.z, -1f, 1f)
        );


        input = Vector2.ClampMagnitude(input, 1f);

        _controller.Movement = input;
    }

    void LateUpdate()
    {
        if (_agent.isOnNavMesh)
        {
            _agent.nextPosition = transform.position;
        }
    }

    bool IsAtTarget()
    {
        if (CurrentTarget == null)
            return false;

        var flattenedPosition = new Vector3(CurrentTarget.position.x, transform.position.y, CurrentTarget.position.z);

        float distance = Vector3.Distance(transform.position, flattenedPosition);
        return distance <= Mathf.Max(distanceFromTarget, 0.1f);
    }
}
