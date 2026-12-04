namespace EyapLibrary.Data
{
	using System.IO;
	using UnityEngine;

	/// <summary>
	/// Json implementation of file saver
	/// </summary>
	public class JsonSaver<T> : FileSaver<T> where T : IDataStore
	{
		/// <summary>
		/// The file the write stream writes to. It replaces the save file once the save is complete.
		/// </summary>
		protected readonly string _tempFilePath;

		/// <summary>
		/// Instantiate a json saver.
		/// </summary>
		/// <param name="filename">The filename (including extension) to use.</param>
		public JsonSaver(string filename)
			: base(filename)
		{
			_tempFilePath = _filePath + ".tmp";
		}

		/// <summary>
		/// Save the specified data store. The data is written to a temporary file which then replaces the save file,
		/// so a crash or an error during the save leaves the previous save file intact.
		/// </summary>
		public override void Save(T data)
		{
			data.PreSave();

			using (StreamWriter writer = GetWriteStream())
			{
				string json = JsonUtility.ToJson(data);
				writer.Write(json);
			}

			// A subclass may still override GetWriteStream to write directly to the save file.
			if (!File.Exists(_tempFilePath))
			{
				return;
			}

			if (File.Exists(_filePath))
			{
				File.Replace(_tempFilePath, _filePath, null);
			}
			else
			{
				File.Move(_tempFilePath, _filePath);
			}
		}

		/// <summary>
		/// Load the specified data store
		/// </summary>
		public override bool Load(out T data)
		{
			if (!File.Exists(_filePath))
			{
				data = default(T);
				return false;
			}

			using (StreamReader reader = GetReadStream())
			{
				data = JsonUtility.FromJson<T>(reader.ReadToEnd());
			}

			data.PostLoad();
			return true;
		}

		/// <summary>
		/// Gets the stream the save is written to. It must write to <see cref="_tempFilePath"/>.
		/// </summary>
		/// <returns>The write stream.</returns>
		protected virtual StreamWriter GetWriteStream()
		{
			return new StreamWriter(new FileStream(_tempFilePath, FileMode.Create));
		}

		/// <summary>
		/// Gets the stream the save file is read from.
		/// </summary>
		/// <returns>The read stream.</returns>
		protected virtual StreamReader GetReadStream()
		{
			return new StreamReader(new FileStream(_filePath, FileMode.Open));
		}
	}
}
