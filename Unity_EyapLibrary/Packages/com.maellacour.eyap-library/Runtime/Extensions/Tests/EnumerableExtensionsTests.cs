namespace EyapLibrary.Extensions.Tests
{
	using System.Collections.Generic;
	using NUnit.Framework;

	/// <summary>
	/// Tests for <see cref="EnumerableExtensions"/>.
	/// </summary>
	[TestFixture]
	public class EnumerableExtensionsTests
	{
		private const int Iterations = 200;

		[Test]
		public void RandomWeighted_DuplicateElements_DoesNotThrow()
		{
			int[] values = { 1, 1, 2 };

			for (int i = 0; i < Iterations; i++)
			{
				CollectionAssert.Contains(values, values.RandomWeighted(_ => 1.0));
			}
		}

		[Test]
		public void RandomWeighted_ZeroWeight_IsNeverSelected()
		{
			string[] values = { "never", "always" };

			for (int i = 0; i < Iterations; i++)
			{
				Assert.AreEqual("always", values.RandomWeighted(v => v == "never" ? 0.0 : 1.0));
			}
		}

		[Test]
		public void RandomWeighted_DictionaryWithExtraKeys_OnlyUsesEnumerableElements()
		{
			string[] values = { "a" };
			Dictionary<string, double> weights = new Dictionary<string, double> { { "a", 1.0 }, { "b", 1000.0 } };

			for (int i = 0; i < Iterations; i++)
			{
				Assert.AreEqual("a", values.RandomWeighted(weights));
			}
		}

		[Test]
		public void RandomWeightedOrDefault_Empty_ReturnsDefault()
		{
			Assert.IsNull(new string[0].RandomWeightedOrDefault(_ => 1.0));
		}
	}
}
