namespace EyapLibrary.UI.Tests
{
	using System.Collections.Generic;
	using System.Reflection;
	using NUnit.Framework;
	using EyapLibrary.UI;
	using UnityEngine;
	using UnityEngine.Events;

	[TestFixture]
	public class StringParserToIntTests
	{
		private GameObject _gameObject;
		private StringParserToInt _parser;
		private List<int> _received;

		[SetUp]
		public void SetUp()
		{
			_gameObject = new GameObject("StringParserToIntTests");
			_parser = _gameObject.AddComponent<StringParserToInt>();
			_received = new List<int>();

			UnityEvent<int> response = new UnityEvent<int>();
			response.AddListener(_received.Add);
			typeof(StringParserToInt)
				.GetField("_unityEventResponse", BindingFlags.NonPublic | BindingFlags.Instance)
				.SetValue(_parser, response);
		}

		[TearDown]
		public void TearDown()
		{
			Object.DestroyImmediate(_gameObject);
		}

		[TestCase("42", 42)]
		[TestCase("-7", -7)]
		[TestCase(" 3 ", 3)]
		public void ParseFromString_Integer_InvokesResponse(string value, int expected)
		{
			_parser.ParseFromString(value);

			CollectionAssert.AreEqual(new[] { expected }, _received);
		}

		[TestCase("")]
		[TestCase(" ")]
		[TestCase(null)]
		[TestCase("-")]
		[TestCase("abc")]
		[TestCase("1.5")]
		public void ParseFromString_NotAnInteger_IsIgnored(string value)
		{
			Assert.DoesNotThrow(() => _parser.ParseFromString(value));

			CollectionAssert.IsEmpty(_received);
		}
	}
}
