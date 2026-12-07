namespace EyapLibrary.Data.Tests
{
	using System;
	using System.IO;
	using System.Reflection;
	using System.Security.Cryptography;
	using System.Text;
	using NUnit.Framework;
	using EyapLibrary.Data;
	using UnityEngine;

	[TestFixture]
	public class JsonSaverTests
	{
		[Serializable]
		public class TestData : IDataStore
		{
			public int score;
			public string playerName;

			public void PreSave()
			{ }

			public void PostLoad()
			{ }
		}

		/// <summary>
		/// A saver whose save fails after the file was opened for writing.
		/// </summary>
		private class InterruptedJsonSaver : JsonSaver<TestData>
		{
			public InterruptedJsonSaver(string filename)
				: base(filename)
			{
			}

			protected override StreamWriter GetWriteStream()
			{
				base.GetWriteStream().Dispose();
				throw new IOException("Simulated failure");
			}
		}

		/// <summary>
		/// A saver written before the temporary file existed: its write stream writes directly to the save file.
		/// </summary>
		private class DirectJsonSaver : JsonSaver<TestData>
		{
			public DirectJsonSaver(string filename)
				: base(filename)
			{
			}

			protected override StreamWriter GetWriteStream()
			{
				return new StreamWriter(new FileStream(_filePath, FileMode.Create));
			}
		}

		private string _fileName;

		[SetUp]
		public void SetUp()
		{
			_fileName = "EyapLibrary.Data.Tests." + Guid.NewGuid().ToString("N") + ".json";
		}

		[TearDown]
		public void TearDown()
		{
			File.Delete(FileSaver<TestData>.GetFinalSaveFilename(_fileName));
			File.Delete(FileSaver<TestData>.GetFinalSaveFilename(_fileName) + ".tmp");
		}

		[Test]
		public void JsonSaver_SaveThenLoad_ReturnsSameData()
		{
			JsonSaver<TestData> saver = new JsonSaver<TestData>(_fileName);

			saver.Save(new TestData { score = 42, playerName = "Eyap" });

			Assert.IsTrue(saver.Load(out TestData loaded));
			Assert.AreEqual(42, loaded.score);
			Assert.AreEqual("Eyap", loaded.playerName);
		}

		[Test]
		public void JsonSaver_SaveOverExistingFile_ReplacesData()
		{
			JsonSaver<TestData> saver = new JsonSaver<TestData>(_fileName);
			saver.Save(new TestData { score = 1, playerName = "First" });

			saver.Save(new TestData { score = 2, playerName = "Second" });

			Assert.IsTrue(saver.Load(out TestData loaded));
			Assert.AreEqual(2, loaded.score);
			Assert.AreEqual("Second", loaded.playerName);
			Assert.IsFalse(File.Exists(FileSaver<TestData>.GetFinalSaveFilename(_fileName) + ".tmp"));
		}

		[Test]
		public void JsonSaver_FailedSave_KeepsPreviousFile()
		{
			new JsonSaver<TestData>(_fileName).Save(new TestData { score = 42, playerName = "Eyap" });

			Assert.Throws<IOException>(() => new InterruptedJsonSaver(_fileName).Save(new TestData { score = 0, playerName = "Lost" }));

			Assert.IsTrue(new JsonSaver<TestData>(_fileName).Load(out TestData loaded));
			Assert.AreEqual(42, loaded.score);
			Assert.AreEqual("Eyap", loaded.playerName);
		}

		[Test]
		public void JsonSaver_SubclassWritingDirectlyToTheSaveFile_StillSaves()
		{
			DirectJsonSaver saver = new DirectJsonSaver(_fileName);

			saver.Save(new TestData { score = 42, playerName = "Eyap" });

			Assert.IsTrue(saver.Load(out TestData loaded));
			Assert.AreEqual(42, loaded.score);
		}

		[Test]
		public void EncryptedJsonSaver_SaveOverExistingFile_ReplacesData()
		{
			EncryptedJsonSaver<TestData> saver = new EncryptedJsonSaver<TestData>(_fileName);
			saver.Save(new TestData { score = 1, playerName = "First" });

			saver.Save(new TestData { score = 2, playerName = "Second" });

			Assert.IsTrue(saver.Load(out TestData loaded));
			Assert.AreEqual(2, loaded.score);
			Assert.AreEqual("Second", loaded.playerName);
		}

		[Test]
		public void JsonSaver_NoFile_ReturnsFalse()
		{
			JsonSaver<TestData> saver = new JsonSaver<TestData>(_fileName);

			Assert.IsFalse(saver.Load(out TestData loaded));
			Assert.IsNull(loaded);
		}

		[Test]
		public void EncryptedJsonSaver_UnreadableFile_IsNotKeptOpen()
		{
			string path = FileSaver<TestData>.GetFinalSaveFilename(_fileName);
			File.WriteAllBytes(path, new byte[100]);

			Assert.Catch(() => new EncryptedJsonSaver<TestData>(_fileName).Load(out TestData loaded));

			Assert.DoesNotThrow(() => File.Delete(path));
		}

		[Test]
		public void EncryptedJsonSaver_SaveThenLoad_ReturnsSameData()
		{
			EncryptedJsonSaver<TestData> saver = new EncryptedJsonSaver<TestData>(_fileName);

			saver.Save(new TestData { score = 42, playerName = "Eyap" });

			Assert.IsTrue(saver.Load(out TestData loaded));
			Assert.AreEqual(42, loaded.score);
			Assert.AreEqual("Eyap", loaded.playerName);
			StringAssert.DoesNotContain("Eyap", File.ReadAllText(FileSaver<TestData>.GetFinalSaveFilename(_fileName)));
		}

		[Test]
		public void EncryptedJsonSaver_WithPassword_SaveThenLoad_ReturnsSameData()
		{
			new EncryptedJsonSaver<TestData>(_fileName, "password").Save(new TestData { score = 42, playerName = "Eyap" });

			Assert.IsTrue(new EncryptedJsonSaver<TestData>(_fileName, "password").Load(out TestData loaded));
			Assert.AreEqual(42, loaded.score);
			Assert.AreEqual("Eyap", loaded.playerName);
		}

		[Test]
		public void EncryptedJsonSaver_WrongPassword_CannotLoad()
		{
			new EncryptedJsonSaver<TestData>(_fileName, "password").Save(new TestData { score = 42, playerName = "Eyap" });

			Assert.Catch(() => new EncryptedJsonSaver<TestData>(_fileName, "other password").Load(out TestData loaded));
		}

		[Test]
		public void EncryptedJsonSaver_EmptyPassword_Throws()
		{
			Assert.Throws<ArgumentException>(() => new EncryptedJsonSaver<TestData>(_fileName, string.Empty));
		}

		/// <summary>
		/// Save files written before the switch from Rijndael to AES must stay readable.
		/// </summary>
		[Test]
		public void EncryptedJsonSaver_LoadsFileWrittenWithRijndael()
		{
			WriteWithRijndael(new TestData { score = 7, playerName = "Legacy" });
			EncryptedJsonSaver<TestData> saver = new EncryptedJsonSaver<TestData>(_fileName);

			Assert.IsTrue(saver.Load(out TestData loaded));
			Assert.AreEqual(7, loaded.score);
			Assert.AreEqual("Legacy", loaded.playerName);
		}

		/// <summary>
		/// Writes a save file the way EncryptedJsonSaver did up to version 2.4.0.
		/// </summary>
		private void WriteWithRijndael(TestData data)
		{
			byte[] salt = (byte[])typeof(EncryptedJsonSaver<TestData>)
				.GetField("s_Salt", BindingFlags.NonPublic | BindingFlags.Static)
				.GetValue(null);
			byte[] deviceBytes = Encoding.ASCII.GetBytes(SystemInfo.deviceUniqueIdentifier);
			byte[] key = new Rfc2898DeriveBytes(deviceBytes, salt, 1000).GetBytes(32);
			byte[] iv = new byte[16];
			new RNGCryptoServiceProvider().GetBytes(iv);

			Rijndael rijndael = Rijndael.Create();
			rijndael.Key = key;
			rijndael.IV = iv;

			using (FileStream stream = new FileStream(FileSaver<TestData>.GetFinalSaveFilename(_fileName), FileMode.Create))
			{
				stream.Write(iv, 0, iv.Length);
				using (StreamWriter writer = new StreamWriter(new CryptoStream(stream, rijndael.CreateEncryptor(), CryptoStreamMode.Write)))
				{
					writer.Write(JsonUtility.ToJson(data));
				}
			}
		}
	}
}
