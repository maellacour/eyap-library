namespace EyapLibrary.Extensions
{
	using System.Collections.Generic;
	using UnityEngine;

	/// <summary>
	/// Extension methods for <see cref="Transform" />.
	/// </summary>
	public static class TransformExtensions
	{
		/// <summary>
		/// Calls GameObject.Destroy on all children of transform.
		/// </summary>
		/// <param name="transform"></param>
		public static void DestroyChildren(this Transform transform)
		{
			int childCount = transform.childCount;
			if (childCount > 0)
			{
				for (int i = childCount - 1; i >= 0; --i)
				{
					GameObject.Destroy(transform.GetChild(i).gameObject);
				}
			}
		}

		/// <summary>
		/// Calls GameObject.Destroy on all children of transform.
		/// </summary>
		/// <param name="transform"></param>
		public static void DestroyImmediateChildren(this Transform transform)
		{
			int childCount = transform.childCount;
			if (childCount > 0)
			{
				for (int i = childCount - 1; i >= 0; --i)
				{
					GameObject.DestroyImmediate(transform.GetChild(i).gameObject);
				}
			}
		}
	}
}
