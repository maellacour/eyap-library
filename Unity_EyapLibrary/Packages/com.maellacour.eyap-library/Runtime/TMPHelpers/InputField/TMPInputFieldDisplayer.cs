namespace EyapLibrary.TMPHelpers
{
	using System;
	using TMPro;
	using UnityEngine;

	/// <summary>
	/// Displays a value as it is in a TMP input field.
	/// </summary>
	public class TMPInputFieldDisplayer : TMPInputFieldDisplayerBase
	{
		/// <inheritdoc />
		public override void UpdateTextField(string value)
		{
			SetText(value);
		}

		/// <inheritdoc />
		public override void UpdateTextField(int value)
		{
			SetText(value.ToString());
		}

		/// <inheritdoc />
		public override void UpdateTextField(float value)
		{
			SetText(value.ToString());
		}

		/// <inheritdoc />
		public override void UpdateTextField(bool value)
		{
			SetText(value.ToString());
		}

		/// <inheritdoc />
		public override void UpdateTextField(Vector3 value)
		{
			SetText(value.ToString());
		}

		/// <inheritdoc />
		public override void UpdateTextField(Vector2 value)
		{
			SetText(value.ToString());
		}

		/// <inheritdoc />
		public override void UpdateTextField(object value)
		{
			SetText(Convert.ToString(value));
		}
	}
}
