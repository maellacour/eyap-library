namespace EyapLibrary.TMPHelpers
{
	using TMPro;
	using UnityEngine;

	/// <summary>
	/// Base class of the components that display a value in a TMP text.
	/// The UpdateTextField methods are meant to be used as listeners of Unity Events or Atoms events.
	/// </summary>
	public abstract class TMPTextDisplayerBase : MonoBehaviour
	{
		/// <summary>
		/// The text to update. When it is not set, the text of the same GameObject is used.
		/// </summary>
		[SerializeField] protected TMP_Text _tmpText;

		/// <summary>
		/// Uses the text of the same GameObject when no text is set.
		/// </summary>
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
