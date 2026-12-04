namespace EyapLibrary.UI
{
	using UnityEngine;
	using UnityEngine.Events;

	public class StringParserToInt : MonoBehaviour
	{
		[SerializeField] private UnityEvent<int> _unityEventResponse;

		/// <summary>
		/// Parses the value and invokes the response with the result.
		/// A value that is not an integer, such as the empty text of an input field, is ignored.
		/// </summary>
		/// <param name="value">The text to parse.</param>
		public void ParseFromString(string value)
		{
			if (int.TryParse(value, out int newValue))
			{
				_unityEventResponse.Invoke(newValue);
			}
		}
	}
}
