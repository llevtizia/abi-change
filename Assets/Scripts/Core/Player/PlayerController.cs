using MoreMountains.Tools;
using UnityEngine;

[RequireComponent(typeof(IController))]
public abstract class PlayerController : MMSingleton<PlayerController>
{
	public IController Controller { get; protected set; }

	protected override void Awake()
	{
		base.Awake();
		if (_instance != this) return;

		Controller = GetComponent<IController>();
	}

	protected virtual void OnEnable()
	{
		InputManager.OnInteraction.AddListener(Interact);
	}

	protected virtual void OnDisable()
	{
		InputManager.OnInteraction.RemoveListener(Interact);
	}

	protected virtual void Interact()
	{
		Interactable.HandleInteraction();
	}

	public static bool TryGetController<T>(out T instance) where T : PlayerController
	{
		instance = _instance as T;
		return instance != null;
	}

	public abstract void SetPosition(Vector3 position);

	public abstract void Jump();
}
