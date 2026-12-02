namespace EyapLibrary.Utils.Tests
{
	using NUnit.Framework;
	using EyapLibrary.Utils;

	[TestFixture]
	public class MathUtilsTests
	{
		[TestCase(7, 3, ExpectedResult = 1)]
		[TestCase(-7, 3, ExpectedResult = 2)]
		[TestCase(7, -3, ExpectedResult = -2)]
		[TestCase(-7, -3, ExpectedResult = -1)]
		[TestCase(-6, 3, ExpectedResult = 0)]
		[TestCase(0, 5, ExpectedResult = 0)]
		[TestCase(123456789, 10, ExpectedResult = 9)]
		[TestCase(-123456789, 10, ExpectedResult = 1)]
		[TestCase(2000000001, 3, ExpectedResult = 0)]
		public int ModuloTest(int dividend, int divisor)
		{
			return MathUtils.Modulo(dividend, divisor);
		}
	}
}
