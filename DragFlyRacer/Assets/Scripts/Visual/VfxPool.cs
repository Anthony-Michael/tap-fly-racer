using UnityEngine;

namespace DragFlyRacer.Visual
{
	public class VfxPool : MonoBehaviour
	{
		[SerializeField] private GameObject prefab;
		[SerializeField] private int capacity = 16;

		private GameObject[] _pool;
		private int _index;

		private void Awake()
		{
			_pool = new GameObject[Mathf.Max(1, capacity)];
			for (int i = 0; i < _pool.Length; i++)
			{
				_pool[i] = Instantiate(prefab, transform);
				_pool[i].SetActive(false);
			}
		}

		public GameObject Play(Vector3 position, float duration = 0.5f)
		{
			var go = _pool[_index++]; if (_index >= _pool.Length) _index = 0;
			go.transform.position = position;
			go.SetActive(true);
			CancelInvoke(nameof(DeactivateNext));
			Invoke(nameof(DeactivateNext), duration);
			return go;
		}

		private void DeactivateNext()
		{
			// Deactivate last activated
			int last = _index - 1; if (last < 0) last = _pool.Length - 1;
			_pool[last].SetActive(false);
		}
	}
}
