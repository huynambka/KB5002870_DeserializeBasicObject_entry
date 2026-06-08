using System.Reflection;

namespace System.Web.OData.Query.Expressions;

internal static class Linq2ObjectsComparisonMethods
{
	public static readonly MethodInfo AreByteArraysEqualMethodInfo = typeof(Linq2ObjectsComparisonMethods).GetMethod("AreByteArraysEqual");

	public static readonly MethodInfo AreByteArraysNotEqualMethodInfo = typeof(Linq2ObjectsComparisonMethods).GetMethod("AreByteArraysNotEqual");

	public static bool AreByteArraysEqual(byte[] left, byte[] right)
	{
		if (object.ReferenceEquals(left, right))
		{
			return true;
		}
		if (left == null || right == null)
		{
			return false;
		}
		if (left.Length != right.Length)
		{
			return false;
		}
		for (int i = 0; i < left.Length; i++)
		{
			if (left[i] != right[i])
			{
				return false;
			}
		}
		return true;
	}

	public static bool AreByteArraysNotEqual(byte[] left, byte[] right)
	{
		return !AreByteArraysEqual(left, right);
	}
}
