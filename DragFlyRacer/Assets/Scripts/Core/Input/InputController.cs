using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
#endif

namespace DragFlyRacer.Core
{
	public class InputController : MonoBehaviour
	{
		private static InputController _instance;

		public static InputController Ensure()
		{
			if (_instance != null) return _instance;
			var go = new GameObject("InputController");
			_instance = go.AddComponent<InputController>();
			DontDestroyOnLoad(go);
			return _instance;
		}

		public event Action<Vector2> OnTap;
		public event Action<Vector2> OnHold;
		public event Action<Vector2> OnQuickPress;

#if ENABLE_INPUT_SYSTEM
		private InputAction _tapAction;
		private InputAction _holdAction;
		private InputAction _quickPressAction;
		private Camera _camera;
#endif

		private void Awake()
		{
			if (_instance != null && _instance != this)
			{
				Destroy(gameObject);
				return;
			}
			_instance = this;
		}

		private void OnEnable()
		{
#if ENABLE_INPUT_SYSTEM
			// Ensure touch systems are enabled for desktop+mobile
			EnhancedTouchSupport.Enable();
			InputSystem.EnableDevice(Mouse.current);
			if (Touchscreen.current != null) InputSystem.EnableDevice(Touchscreen.current);

			_camera = Camera.main;

			_tapAction = new InputAction(name: "Tap", type: InputActionType.Button);
			_tapAction.AddBinding("<Pointer>/press").WithInteraction("tap");
			_tapAction.AddBinding("<Touchscreen>/primaryTouch/press").WithInteraction("tap");
			_tapAction.performed += ctx => InvokePointerEvent(OnTap);

			_holdAction = new InputAction(name: "Hold", type: InputActionType.Button);
			_holdAction.AddBinding("<Pointer>/press").WithInteraction("hold(duration=0.4)");
			_holdAction.AddBinding("<Touchscreen>/primaryTouch/press").WithInteraction("hold(duration=0.4)");
			_holdAction.performed += ctx => InvokePointerEvent(OnHold);

			_quickPressAction = new InputAction(name: "QuickPress", type: InputActionType.Button);
			_quickPressAction.AddBinding("<Pointer>/press").WithInteraction("tap(duration=0.15)");
			_quickPressAction.AddBinding("<Touchscreen>/primaryTouch/press").WithInteraction("tap(duration=0.15)");
			_quickPressAction.performed += ctx => InvokePointerEvent(OnQuickPress);

			_tapAction.Enable();
			_holdAction.Enable();
			_quickPressAction.Enable();
#endif
		}

		private void OnDisable()
		{
#if ENABLE_INPUT_SYSTEM
			_tapAction?.Disable();
			_holdAction?.Disable();
			_quickPressAction?.Disable();
			EnhancedTouchSupport.Disable();
#endif
		}

#if ENABLE_INPUT_SYSTEM
		private void InvokePointerEvent(Action<Vector2> evt)
		{
			if (evt == null) return;
			var screen = GetCurrentPointerPosition();
			if (_camera == null) _camera = Camera.main;
			var world = _camera != null ? _camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, Mathf.Abs(_camera.transform.position.z))) : (Vector3)screen;
			evt?.Invoke(world);
		}

		private static Vector2 GetCurrentPointerPosition()
		{
			if (Mouse.current != null) return Mouse.current.position.ReadValue();
			if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
			{
				return Touchscreen.current.primaryTouch.position.ReadValue();
			}
			return Vector2.zero;
		}
#endif
	}
}
