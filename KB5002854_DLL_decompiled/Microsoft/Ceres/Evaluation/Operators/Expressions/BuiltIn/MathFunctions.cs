using System;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

public static class MathFunctions
{
	[ConstantInfo("Value of PI.")]
	public const double PI = Math.PI;

	[FunctionInfo("Absolute value of a number.")]
	[Groups("Math")]
	public static decimal? Abs(decimal? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Abs(number.Value);
	}

	[FunctionInfo("Absolute value of a number.")]
	[Groups("Math")]
	public static double? Abs(double? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Abs(number.Value);
	}

	[FunctionInfo("Absolute value of a number.")]
	[Groups("Math")]
	public static float? Abs(float? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Abs(number.Value);
	}

	[FunctionInfo("Absolute value of a number.")]
	[Groups("Math")]
	public static long? Abs(long? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Abs(number.Value);
	}

	[FunctionInfo("Absolute value of a number.")]
	[Groups("Math")]
	public static int? Abs(int? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Abs(number.Value);
	}

	[FunctionInfo("Larger amoung two numbers.")]
	[Groups("Math")]
	public static decimal? Max(decimal? first, decimal? second)
	{
		if (!first.HasValue || !second.HasValue)
		{
			return null;
		}
		return Math.Max(first.Value, second.Value);
	}

	[FunctionInfo("Larger amoung two numbers.")]
	[Groups("Math")]
	public static double? Max(double? first, double? second)
	{
		if (!first.HasValue || !second.HasValue)
		{
			return null;
		}
		return Math.Max(first.Value, second.Value);
	}

	[FunctionInfo("Larger amoung two numbers.")]
	[Groups("Math")]
	public static double? Max(float? first, float? second)
	{
		if (!first.HasValue || !second.HasValue)
		{
			return null;
		}
		return Math.Max(first.Value, second.Value);
	}

	[FunctionInfo("Larger amoung two numbers.")]
	[Groups("Math")]
	public static long? Max(long? first, long? second)
	{
		if (!first.HasValue || !second.HasValue)
		{
			return null;
		}
		return Math.Max(first.Value, second.Value);
	}

	[FunctionInfo("Larger amoung two numbers.")]
	[Groups("Math")]
	public static int? Max(int? first, int? second)
	{
		if (!first.HasValue || !second.HasValue)
		{
			return null;
		}
		return Math.Max(first.Value, second.Value);
	}

	[FunctionInfo("Larger amoung two numbers.")]
	[Groups("Math")]
	public static short? Max(short? first, short? second)
	{
		if (!((int?)first).HasValue || !((int?)second).HasValue)
		{
			return null;
		}
		return Math.Max(first.Value, second.Value);
	}

	[FunctionInfo("Larger amoung two numbers.")]
	[Groups("Math")]
	public static byte? Max(byte? first, byte? second)
	{
		if (!((int?)first).HasValue || !((int?)second).HasValue)
		{
			return null;
		}
		return Math.Max(first.Value, second.Value);
	}

	[FunctionInfo("Smaller amoung two numbers.")]
	[Groups("Math")]
	public static decimal? Min(decimal? first, decimal? second)
	{
		if (!first.HasValue || !second.HasValue)
		{
			return null;
		}
		return Math.Min(first.Value, second.Value);
	}

	[FunctionInfo("Smaller amoung two numbers.")]
	[Groups("Math")]
	public static double? Min(double? first, double? second)
	{
		if (!first.HasValue || !second.HasValue)
		{
			return null;
		}
		return Math.Min(first.Value, second.Value);
	}

	[FunctionInfo("Smaller amoung two numbers.")]
	[Groups("Math")]
	public static double? Min(float? first, float? second)
	{
		if (!first.HasValue || !second.HasValue)
		{
			return null;
		}
		return Math.Min(first.Value, second.Value);
	}

	[FunctionInfo("Smaller amoung two numbers.")]
	[Groups("Math")]
	public static long? Min(long? first, long? second)
	{
		if (!first.HasValue || !second.HasValue)
		{
			return null;
		}
		return Math.Min(first.Value, second.Value);
	}

	[FunctionInfo("Smaller amoung two numbers.")]
	[Groups("Math")]
	public static int? Min(int? first, int? second)
	{
		if (!first.HasValue || !second.HasValue)
		{
			return null;
		}
		return Math.Min(first.Value, second.Value);
	}

	[FunctionInfo("Smaller amoung two numbers.")]
	[Groups("Math")]
	public static short? Min(short? first, short? second)
	{
		if (!((int?)first).HasValue || !((int?)second).HasValue)
		{
			return null;
		}
		return Math.Min(first.Value, second.Value);
	}

	[FunctionInfo("Smaller amoung two numbers.")]
	[Groups("Math")]
	public static byte? Min(byte? first, byte? second)
	{
		if (!((int?)first).HasValue || !((int?)second).HasValue)
		{
			return null;
		}
		return Math.Min(first.Value, second.Value);
	}

	[FunctionInfo("Number raised to a given power.")]
	[Groups("Math")]
	public static double? Pow(double? radix, double? power)
	{
		if (!radix.HasValue || !power.HasValue)
		{
			return null;
		}
		return Math.Pow(radix.Value, power.Value);
	}

	[FunctionInfo("The e raised to a given power.")]
	[Groups("Math")]
	public static double? Exp(double? power)
	{
		if (!power.HasValue)
		{
			return null;
		}
		return Math.Exp(power.Value);
	}

	[FunctionInfo("The sing of a number.")]
	[Groups("Math")]
	public static int? Sign(decimal? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Sign(number.Value);
	}

	[FunctionInfo("The sing of a number.")]
	[Groups("Math")]
	public static int? Sign(double? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Sign(number.Value);
	}

	[FunctionInfo("The sing of a number.")]
	[Groups("Math")]
	public static int? Sign(float? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Sign(number.Value);
	}

	[FunctionInfo("The sing of a number.")]
	[Groups("Math")]
	public static int? Sign(int? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Sign(number.Value);
	}

	[FunctionInfo("The sing of a number.")]
	[Groups("Math")]
	public static int? Sign(short? number)
	{
		if (!((int?)number).HasValue)
		{
			return null;
		}
		return Math.Sign(number.Value);
	}

	[FunctionInfo("The sine of the given number.")]
	[Groups("Math")]
	public static double? Sin(double? angle)
	{
		if (!angle.HasValue)
		{
			return null;
		}
		return Math.Sin(angle.Value);
	}

	[FunctionInfo("The hyperbolic sine of a given number.")]
	[Groups("Math")]
	public static double? Sinh(double? angle)
	{
		if (!angle.HasValue)
		{
			return null;
		}
		return Math.Sinh(angle.Value);
	}

	[FunctionInfo("The angle whose sine is the given number.")]
	[Groups("Math")]
	public static double? Asin(double? sine)
	{
		if (!sine.HasValue)
		{
			return null;
		}
		return Math.Asin(sine.Value);
	}

	[FunctionInfo("The cosine of a given number.")]
	[Groups("Math")]
	public static double? Cos(double? angle)
	{
		if (!angle.HasValue)
		{
			return null;
		}
		return Math.Cos(angle.Value);
	}

	[FunctionInfo("The hyperbolic cosine of a given number.")]
	[Groups("Math")]
	public static double? Cosh(double? angle)
	{
		if (!angle.HasValue)
		{
			return null;
		}
		return Math.Cosh(angle.Value);
	}

	[FunctionInfo("The angle whose cosine is the given number.")]
	[Groups("Math")]
	public static double? Acos(double? cosine)
	{
		if (!cosine.HasValue)
		{
			return null;
		}
		return Math.Acos(cosine.Value);
	}

	[FunctionInfo("The tangent of a given number.")]
	[Groups("Math")]
	public static double? Tan(double? angle)
	{
		if (!angle.HasValue)
		{
			return null;
		}
		return Math.Tan(angle.Value);
	}

	[FunctionInfo("The hyperbolic tangent of a given number.")]
	[Groups("Math")]
	public static double? Tanh(double? angle)
	{
		if (!angle.HasValue)
		{
			return null;
		}
		return Math.Tanh(angle.Value);
	}

	[FunctionInfo("The angle whose tangent is the given number.")]
	[Groups("Math")]
	public static double? Atan(double? tangent)
	{
		if (!tangent.HasValue)
		{
			return null;
		}
		return Math.Atan(tangent.Value);
	}

	[FunctionInfo("The angle whose tangent is the quotient of two given numbers.")]
	[Groups("Math")]
	public static double? Atan2(double? first, double? second)
	{
		if (!first.HasValue || !second.HasValue)
		{
			return null;
		}
		return Math.Atan2(first.Value, second.Value);
	}

	[FunctionInfo("The square root of a number.")]
	[Groups("Math")]
	public static double? Sqrt(double? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Sqrt(number.Value);
	}

	[FunctionInfo("The integral part of a number.")]
	[Groups("Math")]
	public static double? Truncate(double? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Truncate(number.Value);
	}

	[FunctionInfo("The integral part of a number.")]
	[Groups("Math")]
	public static decimal? Truncate(decimal? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Truncate(number.Value);
	}

	[FunctionInfo("The full product of two numbers.")]
	[Groups("Math")]
	public static long? BigMul(int? first, int? second)
	{
		if (!first.HasValue || !second.HasValue)
		{
			return null;
		}
		return Math.BigMul(first.Value, second.Value);
	}

	[FunctionInfo("The remainder value after dividing a number by another.")]
	[Groups("Math")]
	public static double? IEEERemainder(float? dividend, float? divisor)
	{
		if (!dividend.HasValue || !divisor.HasValue)
		{
			return null;
		}
		return Math.IEEERemainder(dividend.Value, divisor.Value);
	}

	[FunctionInfo("The ceiling value of a given number.")]
	[Groups("Math")]
	public static double? Ceiling(double? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Ceiling(number.Value);
	}

	[FunctionInfo("The ceiling value of a given number.")]
	[Groups("Math")]
	public static decimal? Ceiling(decimal? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Ceiling(number.Value);
	}

	[FunctionInfo("The floor value of a given number.")]
	[Groups("Math")]
	public static double? Floor(double? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Floor(number.Value);
	}

	[FunctionInfo("The floor value of a given number.")]
	[Groups("Math")]
	public static decimal? Floor(decimal? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Floor(number.Value);
	}

	[FunctionInfo("Logarithm of a number in a specified base.")]
	[Groups("Math")]
	public static double? Log(double? number, double? baseNumber)
	{
		if (!number.HasValue || !baseNumber.HasValue)
		{
			return null;
		}
		return Math.Log(number.Value, baseNumber.Value);
	}

	[FunctionInfo("Natural logarithm.")]
	[Groups("Math")]
	public static double? Log(double? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Log(number.Value);
	}

	[FunctionInfo("Base 10 logarithm.")]
	[Groups("Math")]
	public static double? Log10(double? number)
	{
		if (!number.HasValue)
		{
			return null;
		}
		return Math.Log10(number.Value);
	}
}
