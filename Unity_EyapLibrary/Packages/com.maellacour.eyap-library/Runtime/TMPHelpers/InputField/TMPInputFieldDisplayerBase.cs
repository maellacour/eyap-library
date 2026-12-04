namespace EyapLibrary.TMPHelpers
{
	using TMPro;
	using UnityEngine;

	public abstract class TMPInputFieldDisplayerBase : MonoBehaviour
	{
		[SerializeField] protected TMP_InputField _tmpInputField;

		protected virtual void Awake()
		{
			if (_tmpInputField == null)
			{
				_tmpInputField = GetComponent<TMP_InputField>();
			}
		}

		/// <summary>
		/// Sets the text of the input field, if there is one, without notifying its listeners.
		/// </summary>
		/// <param name="text">The text to display.</param>
		protected void SetText(string text)
		{
			if (_tmpInputField != null)
			{
				_tmpInputField.SetTextWithoutNotify(text);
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
