namespace EyapLibrary.Types
{
	using System;
	using UnityEngine;

	/// <summary>
	/// A 2-dimensional vector with integer components
	/// </summary>
	/// <remarks>
	/// Unlike <see cref="Vector2Int"/>, this type is marked <see cref="SerializableAttribute"/>, so serializers that
	/// require it (such as <c>BinaryFormatter</c>) can save it. It also has a manhattan distance, a truncating
	/// conversion from <see cref="Vector2"/> and a multiplication by a float.
	/// </remarks>
	[Serializable]
	public struct IntVector2 : IEquatable<IntVector2>
	{
		/// <summary>
		/// Vector with both components being 1
		/// </summary>
		public static readonly IntVector2 one = new IntVector2(1, 1);

		/// <summary>
		/// Vector with both components being 0
		/// </summary>
		public static readonly IntVector2 zero = new IntVector2(0, 0);

		/// <summary>
		/// The x component of this vector
		/// </summary>
		public int x;

		/// <summary>
		/// The y component of this vector
		/// </summary>
		public int y;

		/// <summary>
		/// Gets the squared magnitude of this vector
		/// </summary>
		public int sqrMagnitude
		{
			get { return (x * x) + (y * y); }
		}

		/// <summary>
		/// Returns the magnitude of this vector
		/// </summary>
		public float magnitude
		{
			get { return Mathf.Sqrt(sqrMagnitude); }
		}

		/// <summary>
		/// Gets the manhattan distance of this vector
		/// </summary>
		public int manhattanDistance
		{
			get { return Mathf.Abs(x) + Mathf.Abs(y); }
		}

		/// <summary>
		/// Initialize a new vector
		/// </summary>
		public IntVector2(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		/// <inheritdoc />
		public override bool Equals(object other)
		{
			if (ReferenceEquals(null, other))
				return false;
			if (ReferenceEquals(this, other))
				return true;
			if (this.GetType() != other.GetType())
				return false;
			return IsEqual((IntVector2)other);
		}

		/// <inheritdoc />
		public bool Equals(IntVector2 other)
		{
			// if (ReferenceEquals(null, other)) return false; // struct can't be null
			if (ReferenceEquals(this, other))
				return true;
			return IsEqual(other);
		}

		/// <inheritdoc />
		public override int GetHashCode()
		{
			return (x, y).GetHashCode();
		}

		/// <inheritdoc />
		public override string ToString()
		{
			return string.Format("X: {0}, Y: {1}", x, y);
		}

		/// <summary>
		/// Whether both vectors have the same components
		/// </summary>
		public static bool operator ==(IntVector2 left, IntVector2 right)
		{
			return left.Equals(right);
		}

		/// <summary>
		/// Whether the vectors differ by at least one component
		/// </summary>
		public static bool operator !=(IntVector2 left, IntVector2 right)
		{
			return !left.Equals(right);
		}

		/// <summary>
		/// Converts to a Vector2
		/// </summary>
		public static implicit operator Vector2(IntVector2 vector)
		{
			return new Vector2(vector.x, vector.y);
		}

		/// <summary>
		/// Converts from a Vector2, truncating each component towards zero
		/// </summary>
		public static explicit operator IntVector2(Vector2 vector)
		{
			return new IntVector2((int)vector.x, (int)vector.y);
		}

		/// <summary>
		/// Adds two vectors component by component
		/// </summary>
		public static IntVector2 operator +(IntVector2 left, IntVector2 right)
		{
			return new IntVector2(left.x + right.x, left.y + right.y);
		}

		/// <summary>
		/// Subtracts two vectors component by component
		/// </summary>
		public static IntVector2 operator -(IntVector2 left, IntVector2 right)
		{
			return new IntVector2(left.x - right.x, left.y - right.y);
		}

		/// <summary>
		/// Multiplies each component by an integer
		/// </summary>
		public static IntVector2 operator *(int scale, IntVector2 left)
		{
			return new IntVector2(left.x * scale, left.y * scale);
		}

		/// <summary>
		/// Multiplies each component by an integer
		/// </summary>
		public static IntVector2 operator *(IntVector2 left, int scale)
		{
			return new IntVector2(left.x * scale, left.y * scale);
		}

		/// <summary>
		/// Multiplies each component by a float. The result is a Vector2
		/// </summary>
		public static Vector2 operator *(float scale, IntVector2 left)
		{
			return new Vector2(left.x * scale, left.y * scale);
		}

		/// <summary>
		/// Multiplies each component by a float. The result is a Vector2
		/// </summary>
		public static Vector2 operator *(IntVector2 left, float scale)
		{
			return new Vector2(left.x * scale, left.y * scale);
		}

		/// <summary>
		/// Negates each component
		/// </summary>
		public static IntVector2 operator -(IntVector2 left)
		{
			return new IntVector2(-left.x, -left.y);
		}

		/// <summary>
		/// Compare this object with other.
		/// </summary>
		private bool IsEqual(IntVector2 other)
		{
			return other.x == x && other.y == y;
		}
	}
}
