namespace EyapLibrary.TMPHelpers
{
	using TMPro;
	using UnityEngine;

	public abstract class TMPTextDisplayerBase : MonoBehaviour
	{
		[SerializeField] protected TMP_Text _tmpText;

		protected virtual void Awake()
		{
			if (_tmpText == null)
			{
				_tmpText = GetComponent<TMP_Text>();
			}
		}

		/// <summary>
		/// Sets the text of the text component, if there is one.
		/// </summary>
		/// <param name="text">The text to display.</param>
		protected void SetText(string text)
		{
			if (_tmpText != null)
			{
				_tmpText.SetText(text);
			}
		}

		public abstract void UpdateTextField(string value);

		public abstract void UpdateTextField(int value);

		public abstract void UpdateTextField(float value);

		public abstract void UpdateTextField(bool value);

		public abstract void UpdateTextField(Vector3 value);
		public abstract void UpdateTextField(Vector2 value);
		public abstract void UpdateTextField(object value);
	}
}
