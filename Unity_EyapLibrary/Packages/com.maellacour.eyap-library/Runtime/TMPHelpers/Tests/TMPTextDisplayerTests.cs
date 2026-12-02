namespace EyapLibrary.TMPHelpers.Tests
{
	using NUnit.Framework;
	using EyapLibrary.TMPHelpers;
	using TMPro;
	using UnityEditor;
	using UnityEngine;

	[TestFixture]
	public class TMPTextDisplayerTests
	{
		private GameObject _gameObject;
		private TextMeshProUGUI _tmpText;
		private TMPTextDisplayer _displayer;

		[SetUp]
		public void SetUp()
		{
			_gameObject = new GameObject("TMPTextDisplayerTests");
			_tmpText = _gameObject.AddComponent<TextMeshProUGUI>();
			_displayer = _gameObject.AddComponent<TMPTextDisplayer>();

			// Awake is not called in edit mode, so the text field is assigned here.
			SerializedObject serializedDisplayer = new SerializedObject(_displayer);
			serializedDisplayer.FindProperty("_tmpText").objectReferenceValue = _tmpText;
			serializedDisplayer.ApplyModifiedPropertiesWithoutUndo();
		}

		[TearDown]
		public void TearDown()
		{
			Object.DestroyImmediate(_gameObject);
		}

		[Test]
		public void UpdateTextField_Int_DisplaysValue()
		{
			_displayer.UpdateTextField(42);

			Assert.AreEqual("42", _tmpText.text);
		}

		[Test]
		public void UpdateTextField_NullObject_DisplaysEmptyText()
		{
			_displayer.UpdateTextField("previous");

			_displayer.UpdateTextField((object)null);

			Assert.AreEqual(string.Empty, _tmpText.text);
		}
	}
}
