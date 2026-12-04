namespace EyapLibrary.TMPHelpers
{
	using TMPro;
	using UnityEngine;

	/// <summary>
	/// Base class of the components that display a value in a TMP input field, without notifying its listeners.
	/// The UpdateTextField methods are meant to be used as listeners of Unity Events or Atoms events.
	/// </summary>
	public abstract class TMPInputFieldDisplayerBase : MonoBehaviour
	{
		/// <summary>
		/// The input field to update. When it is not set, the input field of the same GameObject is used.
		/// </summary>
		[SerializeField] protected TMP_InputField _tmpInputField;

		/// <summary>
		/// Uses the input field of the same GameObject when no input field is set.
		/// </summary>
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

		/// <summary>
		/// Displays the given value.
		/// </summary>
		/// <param name="value">The value to display.</param>
		public abstract void UpdateTextField(string value);

		/// <summary>
		/// Displays the given value.
		/// </summary>
		/// <param name="value">The value to display.</param>
		public abstract void UpdateTextField(int value);

		/// <summary>
		/// Displays the given value.
		/// </summary>
		/// <param name="value">The value to display.</param>
		public abstract void UpdateTextField(float value);

		/// <summary>
		/// Displays the given value.
		/// </summary>
		/// <param name="value">The value to display.</param>
		public abstract void UpdateTextField(bool value);

		/// <summary>
		/// Displays the given value.
		/// </summary>
		/// <param name="value">The value to display.</param>
		public abstract void UpdateTextField(Vector3 value);

		/// <summary>
		/// Displays the given value.
		/// </summary>
		/// <param name="value">The value to display.</param>
		public abstract void UpdateTextField(Vector2 value);

		/// <summary>
		/// Displays the given value.
		/// </summary>
		/// <param name="value">The value to display.</param>
		public abstract void UpdateTextField(object value);
	}
}
