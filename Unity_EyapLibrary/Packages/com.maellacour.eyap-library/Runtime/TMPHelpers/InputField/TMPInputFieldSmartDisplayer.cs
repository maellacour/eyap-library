namespace EyapLibrary.TMPHelpers
{
	using TMPro;
	using UnityEngine;

	public class TMPInputFieldSmartDisplayer : TMPInputFieldDisplayerBase
	{
		[SerializeField] protected string _textFormat = "{0}";

		public override void UpdateTextField(string value)
		{
			SetText(string.Format(_textFormat, value));
		}

		public override void UpdateTextField(int value)
		{
			SetText(string.Format(_textFormat, value));
		}

		public override void UpdateTextField(float value)
		{
			SetText(string.Format(_textFormat, value));
		}

		public override void UpdateTextField(bool value)
		{
			SetText(string.Format(_textFormat, value));
		}

		public override void UpdateTextField(Vector3 value)
		{
			SetText(string.Format(_textFormat, value));
		}

		public override void UpdateTextField(Vector2 value)
		{
			SetText(string.Format(_textFormat, value));
		}

		public override void UpdateTextField(object value)
		{
			SetText(string.Format(_textFormat, value));
		}
	}
}
