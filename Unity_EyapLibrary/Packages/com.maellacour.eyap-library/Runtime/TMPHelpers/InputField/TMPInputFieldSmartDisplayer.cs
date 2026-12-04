namespace EyapLibrary.TMPHelpers
{
	using TMPro;
	using UnityEngine;

	/// <summary>
	/// Displays a value in a TMP input field through a format string, such as "Score: {0:D3}".
	/// </summary>
	public class TMPInputFieldSmartDisplayer : TMPInputFieldDisplayerBase
	{
		/// <summary>
		/// The composite format string, in which {0} is the value.
		/// </summary>
		[SerializeField] protected string _textFormat = "{0}";

		/// <inheritdoc />
		public override void UpdateTextField(string value)
		{
			SetText(string.Format(_textFormat, value));
		}

		/// <inheritdoc />
		public override void UpdateTextField(int value)
		{
			SetText(string.Format(_textFormat, value));
		}

		/// <inheritdoc />
		public override void UpdateTextField(float value)
		{
			SetText(string.Format(_textFormat, value));
		}

		/// <inheritdoc />
		public override void UpdateTextField(bool value)
		{
			SetText(string.Format(_textFormat, value));
		}

		/// <inheritdoc />
		public override void UpdateTextField(Vector3 value)
		{
			SetText(string.Format(_textFormat, value));
		}

		/// <inheritdoc />
		public override void UpdateTextField(Vector2 value)
		{
			SetText(string.Format(_textFormat, value));
		}

		/// <inheritdoc />
		public override void UpdateTextField(object value)
		{
			SetText(string.Format(_textFormat, value));
		}
	}
}
