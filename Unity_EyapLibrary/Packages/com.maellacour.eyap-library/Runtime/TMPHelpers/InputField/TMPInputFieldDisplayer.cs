namespace EyapLibrary.TMPHelpers
{
	using System;
	using TMPro;
	using UnityEngine;

	public class TMPInputFieldDisplayer : TMPInputFieldDisplayerBase
	{
		public override void UpdateTextField(string value)
		{
			_tmpInputField?.SetTextWithoutNotify(value);
		}

		public override void UpdateTextField(int value)
		{
			_tmpInputField?.SetTextWithoutNotify(value.ToString());
		}

		public override void UpdateTextField(float value)
		{
			_tmpInputField?.SetTextWithoutNotify(value.ToString());
		}

		public override void UpdateTextField(bool value)
		{
			_tmpInputField?.SetTextWithoutNotify(value.ToString());
		}

		public override void UpdateTextField(Vector3 value)
		{
			_tmpInputField?.SetTextWithoutNotify(value.ToString());
		}

		public override void UpdateTextField(Vector2 value)
		{
			_tmpInputField?.SetTextWithoutNotify(value.ToString());
		}

		public override void UpdateTextField(object value)
		{
			_tmpInputField?.SetTextWithoutNotify(Convert.ToString(value));
		}
	}
}
