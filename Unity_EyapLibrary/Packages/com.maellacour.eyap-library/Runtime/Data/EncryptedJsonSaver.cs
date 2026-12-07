#if !NETFX_CORE
namespace EyapLibrary.Data
{
	using System;
	using System.IO;
	using System.Security.Cryptography;
	using System.Text;
	using UnityEngine;

	/// <summary>
	/// Encryption extension to Json Saver
	/// </summary>
	public class EncryptedJsonSaver<T> : JsonSaver<T> where T : IDataStore
	{
		/// <summary>
		/// IV length for AES (128-bit block)
		/// </summary>
		const int k_InitializationVectorLength = 16;

		/// <summary>
		/// Longest supported key length for AES is 256 bits (32 bytes)
		/// Other supported values are 128 or 192 bits
		/// </summary>
		const int k_KeyLength = 32;

		/// <summary>
		/// Salt for encryption
		/// </summary>
		static readonly byte[] s_Salt =
		{
			0x6b, 0xb0, 0xa1, 0x65, 0x08, 0xf8, 0xe6, 0x47, 0x4d, 0x9e, 0x2f, 0x19, 0x97, 0xec, 0x0d, 0x6e,
			0xe7, 0xec, 0xe2, 0x0a, 0xd9, 0xe8, 0xa7, 0x8d, 0xff, 0x3d, 0xe1, 0x65, 0x4f, 0x46, 0x00, 0x22
		};

		/// <summary>
		/// The bytes the encryption key is derived from
		/// </summary>
		readonly byte[] _password;

		/// <summary>
		/// Instantiate a saver whose key comes from the device identifier, to prevent copying save file to different device.
		/// </summary>
		/// <param name="filename">The filename (including extension) to use.</param>
		/// <remarks>
		/// <see cref="SystemInfo.deviceUniqueIdentifier" /> can change on the same device, for example when the
		/// application is reinstalled on iOS or Android. The save file can then no longer be read.
		/// Use the constructor taking a password to keep it readable.
		/// </remarks>
		public EncryptedJsonSaver(string filename)
			: this(filename, SystemInfo.deviceUniqueIdentifier)
		{
		}

		/// <summary>
		/// Instantiate a saver whose key comes from the given password.
		/// </summary>
		/// <param name="filename">The filename (including extension) to use.</param>
		/// <param name="password">The text the encryption key is derived from. The same password is needed to load the file.</param>
		public EncryptedJsonSaver(string filename, string password)
			: base(filename)
		{
			if (string.IsNullOrEmpty(password))
			{
				throw new ArgumentException("The password cannot be null or empty.", nameof(password));
			}

			_password = Encoding.UTF8.GetBytes(password);
		}

		/// <summary>
		/// Gets encrypted write stream
		/// </summary>
		/// <returns>The write stream.</returns>
		protected override StreamWriter GetWriteStream()
		{
			FileStream underlyingStream = new FileStream(_tempFilePath, FileMode.Create);

			byte[] iv = new byte[k_InitializationVectorLength];
			using (RandomNumberGenerator random = RandomNumberGenerator.Create())
			{
				random.GetBytes(iv);
			}

			underlyingStream.Write(iv, 0, k_InitializationVectorLength);
			CryptoStream encryptedStream = new CryptoStream(underlyingStream, CreateTransform(iv, true), CryptoStreamMode.Write);

			return new StreamWriter(encryptedStream);
		}

		/// <summary>
		/// Gets decrypted read stream
		/// </summary>
		/// <returns>The read stream.</returns>
		protected override StreamReader GetReadStream()
		{
			// The file is read at once: a CryptoStream does not close its underlying stream when the decryption fails,
			// which kept the save file open.
			MemoryStream underlyingStream = new MemoryStream(File.ReadAllBytes(_filePath));

			byte[] iv = new byte[k_InitializationVectorLength];
			underlyingStream.Read(iv, 0, k_InitializationVectorLength);

			CryptoStream encryptedStream = new CryptoStream(underlyingStream, CreateTransform(iv, false), CryptoStreamMode.Read);

			return new StreamReader(encryptedStream);
		}

		/// <summary>
		/// Creates the AES transform used to encrypt or decrypt the save file.
		/// AES is Rijndael with a 128-bit block, the block size used since the first version, so older files stay readable.
		/// </summary>
		/// <param name="iv">The initialization vector stored at the start of the file.</param>
		/// <param name="isEncrypting">True to create an encryptor, false to create a decryptor.</param>
		/// <returns>The transform.</returns>
		ICryptoTransform CreateTransform(byte[] iv, bool isEncrypting)
		{
			byte[] key;
			using (Rfc2898DeriveBytes byteGenerator = new Rfc2898DeriveBytes(_password, s_Salt, 1000, HashAlgorithmName.SHA1))
			{
				key = byteGenerator.GetBytes(k_KeyLength);
			}

			using (Aes aes = Aes.Create())
			{
				return isEncrypting ? aes.CreateEncryptor(key, iv) : aes.CreateDecryptor(key, iv);
			}
		}
	}
}
#endif
