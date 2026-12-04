namespace EyapLibrary.Data
{
	/// <summary>
	/// Interface for data store
	/// </summary>
	public interface IDataStore
	{
		/// <summary>
		/// Called just before the data store is saved.
		/// </summary>
		void PreSave();

		/// <summary>
		/// Called just after the data store is loaded.
		/// </summary>
		void PostLoad();
	}
}
