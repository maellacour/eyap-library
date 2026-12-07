namespace EyapLibrary.Data
{
	/// <summary>
	/// Interface for saving data
	/// </summary>
	public interface IDataSaver<T> where T : IDataStore
	{
		/// <summary>
		/// Saves the data store.
		/// </summary>
		/// <param name="data">The data store to save.</param>
		void Save(T data);

		/// <summary>
		/// Loads the data store.
		/// </summary>
		/// <param name="data">The loaded data store, or its default value when nothing was saved.</param>
		/// <returns>True if a data store was loaded, false when nothing was saved.</returns>
		bool Load(out T data);

		/// <summary>
		/// Deletes the saved data.
		/// </summary>
		void Delete();
	}
}
