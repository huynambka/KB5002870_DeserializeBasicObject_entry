using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal static class Util
{
	internal static IEnumerable<int[]> CrossProductEnum(int[] lengths)
	{
		if (lengths == null || lengths.Length == 0)
		{
			throw new ArgumentNullException("lengths");
		}
		for (int i = 0; i < lengths.Length; i++)
		{
			if (lengths[i] <= 0)
			{
				throw new ArgumentOutOfRangeException("lengths");
			}
		}
		int lastIndex = lengths.Length - 1;
		int lastLength = lengths[lastIndex];
		int[] result = new int[lengths.Length];
		while (true)
		{
			if (result[lastIndex] >= lastLength)
			{
				for (int num = lastIndex; num > 0; num--)
				{
					result[num] = 0;
					result[num - 1]++;
					if (result[num - 1] < lengths[num - 1])
					{
						break;
					}
				}
				if (result[0] >= lengths[0])
				{
					break;
				}
			}
			yield return result;
			result[lastIndex]++;
		}
	}

	private static double Clamp(double d, double min, double max)
	{
		if (!(d < min))
		{
			if (!(d > max))
			{
				return d;
			}
			return max;
		}
		return min;
	}

	internal static double ClampBetween0And1(double d)
	{
		return Clamp(d, 0.0, 1.0);
	}

	public static void Verify(bool condition, string message = null)
	{
		if (!condition)
		{
			throw new VerificationFailedException(message);
		}
	}

	public static void VerifyArgument(bool condition, string argumentName)
	{
		if (!condition)
		{
			throw new ArgumentException(argumentName);
		}
	}

	public static void DebugVerify(bool condition, string message = null)
	{
	}
}
