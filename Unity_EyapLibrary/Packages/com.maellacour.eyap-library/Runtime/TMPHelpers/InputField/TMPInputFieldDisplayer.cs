namespace EyapLibrary.TMPHelpers
{
	using System;
	using TMPro;
	using UnityEngine;

	public class TMPInputFieldDisplayer : TMPInputFieldDisplayerBase
	{
		public override void UpdateTextField(string value)
		{
			SetText(value);
		}

		public override void UpdateTextField(int value)
		{
			SetText(value.ToString());
		}

		public override void UpdateTextField(float value)
		{
			SetText(value.ToString());
		}

		public override void UpdateTextField(bool value)
		{
			SetText(value.ToString());
		}

		public override void UpdateTextField(Vector3 value)
		{
			SetText(value.ToString());
		}

		public override void UpdateTextField(Vector2 value)
		{
			SetText(value.ToString());
		}

		public override void UpdateTextField(object value)
		{
			SetText(Convert.ToString(value));
		}
	}
}
