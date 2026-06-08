using System;
using System.Collections.Generic;

namespace Microsoft.OData;

internal static class ExceptionUtils
{
	private sealed class ValidatedNotNullAttribute : Attribute
	{
	}

	private static readonly Type OutOfMemoryType = typeof(OutOfMemoryException);

	internal static bool IsCatchableExceptionType(Exception e)
	{
		Type type = ((object)e).GetType();
		return (object)type != OutOfMemoryType;
	}

	internal static T CheckArgumentNotNull<T>([ValidatedNotNull] T value, string parameterName) where T : class
	{
		if (value == null)
		{
			throw Error.ArgumentNull(parameterName);
		}
		return value;
	}

	internal static void CheckArgumentStringNotEmpty(string value, string parameterName)
	{
		if (value != null && value.Length == 0)
		{
			throw new ArgumentException(Strings.ExceptionUtils_ArgumentStringEmpty, parameterName);
		}
	}

	internal static void CheckArgumentStringNotNullOrEmpty([ValidatedNotNull] string value, string parameterName)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentNullException(parameterName, Strings.ExceptionUtils_ArgumentStringNullOrEmpty);
		}
	}

	internal static void CheckIntegerNotNegative(int value, string parameterName)
	{
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException(parameterName, Strings.ExceptionUtils_CheckIntegerNotNegative(value));
		}
	}

	internal static void CheckIntegerPositive(int value, string parameterName)
	{
		if (value <= 0)
		{
			throw new ArgumentOutOfRangeException(parameterName, Strings.ExceptionUtils_CheckIntegerPositive(value));
		}
	}

	internal static void CheckLongPositive(long value, string parameterName)
	{
		if (value <= 0)
		{
			throw new ArgumentOutOfRangeException(parameterName, Strings.ExceptionUtils_CheckLongPositive(value));
		}
	}

	internal static void CheckArgumentCollectionNotNullOrEmpty<T>(ICollection<T> value, string parameterName)
	{
		if (value == null)
		{
			throw Error.ArgumentNull(parameterName);
		}
		if (value.Count == 0)
		{
			throw new ArgumentException(Strings.ExceptionUtils_ArgumentStringEmpty, parameterName);
		}
	}
}
