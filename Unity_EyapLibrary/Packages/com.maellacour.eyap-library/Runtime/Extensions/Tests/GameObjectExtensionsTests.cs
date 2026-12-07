namespace EyapLibrary.Extensions.Tests
{
	using NUnit.Framework;
	using UnityEngine;

	/// <summary>
	/// Tests for <see cref="GameObjectExtensions"/>.
	/// </summary>
	[TestFixture]
	public class GameObjectExtensionsTests
	{
		private const int Layer = 5;

		[Test]
		public void SetLayerRecursively_SetsLayerOnWholeHierarchy()
		{
			GameObject root = new GameObject("Root");
			GameObject childA = CreateChild("A", root);
			GameObject grandChildA = CreateChild("A1", childA);
			GameObject childB = CreateChild("B", root);

			root.SetLayerRecursively(Layer);

			Assert.AreEqual(Layer, root.layer);
			Assert.AreEqual(Layer, childA.layer);
			Assert.AreEqual(Layer, grandChildA.layer);
			Assert.AreEqual(Layer, childB.layer);

			Object.DestroyImmediate(root);
		}

		[Test]
		public void SetLayerRecursively_NoChildren_SetsLayer()
		{
			GameObject root = new GameObject("Root");

			root.SetLayerRecursively(Layer);

			Assert.AreEqual(Layer, root.layer);

			Object.DestroyImmediate(root);
		}

		private static GameObject CreateChild(string name, GameObject parent)
		{
			GameObject child = new GameObject(name);
			child.transform.SetParent(parent.transform);
			return child;
		}
	}
}
