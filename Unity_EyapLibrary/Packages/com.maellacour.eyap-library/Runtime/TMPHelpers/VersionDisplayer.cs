namespace EyapLibrary.TMPHelpers
{
	using TMPro;
	using UnityEngine;

	/// <summary>
	/// Displays the version of the application in a text and logs it.
	/// </summary>
	public class VersionDisplayer : MonoBehaviour
	{
		[SerializeField] private TMP_Text _versionText;

		/// <summary>
		/// Displays and logs the version of the application.
		/// </summary>
		public void Start()
		{
			_versionText.text = Application.version;
			Debug.Log(string.Format("App version : {0}", Application.version));
		}
	}
}
