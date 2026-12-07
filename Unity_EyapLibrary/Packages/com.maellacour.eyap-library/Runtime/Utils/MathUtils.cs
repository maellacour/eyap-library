namespace EyapLibrary.Utils
{
	using System;
	using System.Linq;

	/// <summary>
	/// Math helpers for integers.
	/// </summary>
	public static class MathUtils
	{
		#region Max
		/// <summary>
		/// This method only exists for consistency, so you can *always* call MathUtils.Max
		/// instead of alternating between MathUtils.Max and Math.Max.
		/// </summary>
		/// <param name="x">The first value.</param>
		/// <param name="y">The second value.</param>
		/// <returns>The max number between x and y.</returns>
		public static int Max(int x, int y)
		{
			return Math.Max(x, y);
		}

		/// <summary>
		/// Returns the largest of three values without allocating,
		/// unlike <c>Mathf.Max(x, y, z)</c> which creates an array on each call.
		/// </summary>
		/// <param name="x">The first value.</param>
		/// <param name="y">The second value.</param>
		/// <param name="z">The third value.</param>
		/// <returns>The max number between x, y and z.</returns>
		public static int Max(int x, int y, int z)
		{
			return Max(Max(x, y), z);
		}

		/// <summary>
		/// Returns the largest of four values without allocating,
		/// unlike <c>Mathf.Max(x, y, z, w)</c> which creates an array on each call.
		/// </summary>
		/// <param name="x">The first value.</param>
		/// <param name="y">The second value.</param>
		/// <param name="z">The third value.</param>
		/// <param name="w">The fourth value.</param>
		/// <returns>The max number between x, y, z and w.</returns>
		public static int Max(int x, int y, int z, int w)
		{
			return Max(Max(x, y, z), w);
		}

		/// <summary>
		/// Returns the largest of any number of values. This overload allocates an array on each call.
		/// </summary>
		/// <param name="values">The values, at least one.</param>
		/// <returns>The max number among the values.</returns>
		public static int Max(params int[] values)
		{
			return Enumerable.Max(values);
		}
		#endregion

		/// <summary>
		/// Clamps a value between a minimum int and maximum int value.
		/// </summary>
		/// <param name="value">The value to clamp.</param>
		/// <param name="min">The minimum value.</param>
		/// <param name="max">The maximum value, need to be more than min.</param>
		/// <returns>The clamped value.</returns>
		[Obsolete("Use System.Math.Clamp instead, which also throws when min is greater than max.")]
		public static int Clamp(int value, int min, int max)
		{
			if (min > max)
			{
				throw new ArgumentOutOfRangeException("max", max, "Max is less than min.");
			}
			else if (value < min)
			{
				return min;
			}
			else if (value > max)
			{
				return max;
			}
			else
			{
				return value;
			}
		}

		/// <summary>
		/// Return the modulo of dividend % divisor, even when dividend is negative (which is not the case of native c# modulo operator)
		/// </summary>
		/// <param name="dividend">The dividend</param>
		/// <param name="divisor">The divisor</param>
		/// <returns>dividend % divisor, with the sign of the divisor</returns>
		public static int Modulo(int dividend, int divisor)
		{
			int remainder = dividend % divisor;
			return (remainder != 0 && (remainder < 0) != (divisor < 0)) ? remainder + divisor : remainder;
		}
	}
}
