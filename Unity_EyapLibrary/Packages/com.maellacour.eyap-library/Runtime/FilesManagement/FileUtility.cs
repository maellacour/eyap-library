namespace EyapLibrary.FilesManagement
{
	using System.IO;
	using System.Linq;

	/// <summary>
	/// File system helpers.
	/// </summary>
	public static class FileUtility
	{
		/// <summary>
		/// Gets the most recently written file of a directory among those matching a search pattern.
		/// </summary>
		/// <param name="directoryPath">The directory to search, without its subdirectories.</param>
		/// <param name="pattern">The search pattern, such as "save_*.json".</param>
		/// <returns>The latest file, or null when no file matches.</returns>
		public static FileInfo GetLatestFileMatchingPattern(string directoryPath, string pattern)
		{
			var directory = new DirectoryInfo(directoryPath);
			var files = directory.GetFiles(pattern)
							 .OrderByDescending(f => f.LastWriteTimeUtc);
			return files.FirstOrDefault();
		}
	}
}
