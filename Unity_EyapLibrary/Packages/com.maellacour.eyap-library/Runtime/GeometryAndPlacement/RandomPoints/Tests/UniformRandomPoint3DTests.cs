namespace EyapLibrary.GeometryAndPlacement.RandomPoints.Tests
{
	using NUnit.Framework;
	using UnityEngine;

	/// <summary>
	/// Tests for <see cref="UniformRandomPoint3D"/>
	/// </summary>
	public class UniformRandomPoint3DTests
	{
		private const int SampleCount = 2000;
		private const float Tolerance = 0.0001f;

		[TestCase(1f)]
		[TestCase(5f)]
		public void GetInSphereByDiscarding_CoversWholeSphere(float radius)
		{
			System.Random rng = new System.Random(42);
			float maxMagnitude = 0f;

			for (int i = 0; i < SampleCount; i++)
			{
				float magnitude = UniformRandomPoint3D.GetInSphereByDiscarding(radius, rng).magnitude;
				Assert.LessOrEqual(magnitude, radius + Tolerance);
				maxMagnitude = Mathf.Max(maxMagnitude, magnitude);
			}

			// A uniform sampling reaches the outer shell of the sphere.
			Assert.Greater(maxMagnitude, 0.95f * radius);
		}

		[TestCase(1f, 2f)]
		[TestCase(3f, 4f)]
		public void GetInSphericalShellByDiscarding_PointsInsideShell(float internalRadius, float externalRadius)
		{
			System.Random rng = new System.Random(42);

			for (int i = 0; i < SampleCount; i++)
			{
				float magnitude = UniformRandomPoint3D.GetInSphericalShellByDiscarding(internalRadius, externalRadius, rng).magnitude;
				Assert.GreaterOrEqual(magnitude, internalRadius - Tolerance);
				Assert.LessOrEqual(magnitude, externalRadius + Tolerance);
			}
		}

		[TestCase(1f, 2f)]
		[TestCase(3f, 4f)]
		public void GetInSphericalShell_PointsInsideShell(float internalRadius, float externalRadius)
		{
			System.Random rng = new System.Random(42);

			for (int i = 0; i < SampleCount; i++)
			{
				float magnitude = UniformRandomPoint3D.GetInSphericalShell(internalRadius, externalRadius, rng).magnitude;
				Assert.GreaterOrEqual(magnitude, internalRadius - Tolerance);
				Assert.LessOrEqual(magnitude, externalRadius + Tolerance);
			}
		}
	}
}
