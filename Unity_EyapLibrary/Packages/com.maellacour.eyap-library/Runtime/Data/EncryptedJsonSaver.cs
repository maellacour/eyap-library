#if !NETFX_CORE
namespace EyapLibrary.Data
{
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

        public EncryptedJsonSaver(string filename)
            : base(filename)
        {
        }

        /// <summary>
        /// Get device bytes to prevent copying save file to different device
        /// </summary>
        static byte[] GetUniqueDeviceBytes()
        {
            byte[] deviceIdentifier = Encoding.ASCII.GetBytes(SystemInfo.deviceUniqueIdentifier);

            return deviceIdentifier;
        }

        /// <summary>
        /// Gets encrypted write stream
        /// </summary>
        /// <returns>The write stream.</returns>
        protected override StreamWriter GetWriteStream()
        {
            FileStream underlyingStream = new FileStream(_filePath, FileMode.Create);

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
            FileStream underlyingStream = new FileStream(_filePath, FileMode.Open);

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
        static ICryptoTransform CreateTransform(byte[] iv, bool isEncrypting)
        {
            byte[] key;
            using (Rfc2898DeriveBytes byteGenerator = new Rfc2898DeriveBytes(GetUniqueDeviceBytes(), s_Salt, 1000, HashAlgorithmName.SHA1))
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
