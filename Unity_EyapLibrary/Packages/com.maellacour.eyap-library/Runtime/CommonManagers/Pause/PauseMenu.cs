namespace EyapLibrary.CommonManagers.Pause
{
	using UnityEngine;
	using UnityAtoms.BaseAtoms;

	/// <summary>
	/// Shows the pause menu while the game is paused, following a bool Atoms variable and its event.
	/// </summary>
	public class PauseMenu : MonoBehaviour
	{
		[SerializeField] private GameObject _pauseMenu;

		[SerializeField] private BoolVariable _isPausedVariable;
		[SerializeField] private BoolEvent _isPausedEvent;

		/// <summary>
		/// Applies the current pause state and starts listening to the pause event.
		/// </summary>
		protected void OnEnable()
		{
			PauseGame(_isPausedVariable.Value);
			_isPausedEvent.Register(PauseGame);
		}

		/// <summary>
		/// Stops listening to the pause event.
		/// </summary>
		protected void OnDisable()
		{
			_isPausedEvent.Unregister(PauseGame);
		}

		private void PauseGame(bool isPause)
		{
			_pauseMenu.SetActive(isPause);
		}
	}
}
