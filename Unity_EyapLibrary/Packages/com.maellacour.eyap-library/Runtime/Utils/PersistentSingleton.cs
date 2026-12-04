namespace EyapLibrary.Utils
{
	/// <summary>
	/// Singleton that persists across multiple scenes
	/// </summary>
	public class PersistentSingleton<T> : Singleton<T> where T : Singleton<T>
	{
		/// <summary>
		/// Awake method to associate singleton with instance and keep it across scenes
		/// </summary>
		protected override void Awake()
		{
			base.Awake();
			if (instance == this)
			{
				DontDestroyOnLoad(gameObject);
			}
		}
	}
}
