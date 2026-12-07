namespace EyapLibrary.Data
{
	using System.IO;
	using UnityEngine;

	/// <summary>
	/// Base class of the savers that keep the data in a file of <see cref="Application.persistentDataPath" />.
	/// </summary>
	/// <typeparam name="T">Type of the data store to save.</typeparam>
	public abstract class FileSaver<T> : IDataSaver<T> where T : IDataStore
	{
		/// <summary>
		/// The full path of the save file.
		/// </summary>
		protected readonly string _filePath;

		/// <summary>
		/// Instantiate a file saver, for managing save/load.
		/// PlayersPrefs are also easy to use, but should not be used according to unity forum.
		/// </summary>
		/// <param name="filename">The filename (including extension) to use.</param>
		/// <remarks><paramref name="filename" /> is relative to <see cref="Application.persistentDataPath" /></remarks>
		protected FileSaver(string filename)
		{
			_filePath = GetFinalSaveFilename(filename);
		}

		/// <inheritdoc />
		public abstract void Save(T data);

		/// <inheritdoc />
		public abstract bool Load(out T data);

		/// <inheritdoc />
		public void Delete()
		{
			File.Delete(_filePath);
		}

		/// <summary>
		/// Gets the full path of a save file.
		/// </summary>
		/// <param name="filename">The filename (including extension) of the save file.</param>
		/// <returns>The path of the file inside <see cref="Application.persistentDataPath" />.</returns>
		public static string GetFinalSaveFilename(string filename)
		{
			return Path.Combine(Application.persistentDataPath, filename);
		}
	}
}
