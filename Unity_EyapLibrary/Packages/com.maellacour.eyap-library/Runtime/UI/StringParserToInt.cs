namespace EyapLibrary.UI
{
	using UnityEngine;
	using UnityEngine.Events;

	/// <summary>
	/// Parses a text into an integer and sends it to a Unity Event,
	/// for example between an input field and a listener that takes an int.
	/// </summary>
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
