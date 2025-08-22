using UnityEngine;

namespace DragFlyRacer.Visual
{
	[RequireComponent(typeof(SpriteRenderer))]
	public class SpeedlinesScroller : MonoBehaviour
	{
		[SerializeField] private SpriteRenderer rendererRef;
		[SerializeField] private float scrollY = 0.3f;
		[SerializeField] private Color color = new Color(1f,1f,1f,0.5f);

		private MaterialPropertyBlock _mpb;
		private static readonly int _ColorProp = Shader.PropertyToID("_Color");
		private static readonly int _ScrollProp = Shader.PropertyToID("_Scroll");

		private void Awake()
		{
			if (rendererRef == null) rendererRef = GetComponent<SpriteRenderer>();
			_mpb = new MaterialPropertyBlock();
		}

		public void SetActive(bool active)
		{
			if (rendererRef != null) rendererRef.enabled = active;
		}

		private void LateUpdate()
		{
			if (rendererRef == null) return;
			rendererRef.GetPropertyBlock(_mpb);
			_mpb.SetColor(_ColorProp, color);
			_mpb.SetVector(_ScrollProp, new Vector4(0f, scrollY, 0f, 0f));
			rendererRef.SetPropertyBlock(_mpb);
		}
	}
}
