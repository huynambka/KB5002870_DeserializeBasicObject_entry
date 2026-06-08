using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy;

internal static class ArgumentValidator
{
	public static void ThrowIfNull(string name, object arg)
	{
		if (arg == null)
		{
			throw new ArgumentNullException(name);
		}
	}

	public static void ThrowIfNullOrEmpty(string name, string arg)
	{
		if (string.IsNullOrEmpty(arg))
		{
			throw new ArgumentException(string.Format("The value is set to {0}", (arg == null) ? "null" : "empty"), name);
		}
	}

	public static void ThrowIfNullOrWhiteSpace(string name, string arg)
	{
		if (string.IsNullOrWhiteSpace(arg))
		{
			throw new ArgumentException(string.Format("The value is set to {0}", (arg == null) ? "null" : (arg.Equals(string.Empty) ? "empty" : "whitespace")), name);
		}
	}

	public static void ThrowIfCollectionNullOrEmpty<T>(string name, IEnumerable<T> arg)
	{
		if (arg == null || !arg.Any())
		{
			throw new ArgumentException(string.Format("The collection is set to {0}", (arg == null) ? "null" : "empty"), name);
		}
	}

	public static void ThrowIfZero(string name, uint arg)
	{
		if (arg == 0)
		{
			throw new ArgumentException("The number is set to 0", name);
		}
	}

	public static void ThrowIfZeroOrNegative(string name, int arg)
	{
		if (arg <= 0)
		{
			throw new ArgumentOutOfRangeException(name, arg, $"The value is zero or negative: {arg}");
		}
	}

	public static void ThrowIfNegative(string name, int arg)
	{
		if (arg < 0)
		{
			throw new ArgumentOutOfRangeException(name, arg, $"The value is negative: {arg}");
		}
	}

	public static void ThrowIfNegativeTimeSpan(string name, TimeSpan arg)
	{
		if (arg < TimeSpan.Zero)
		{
			throw new ArgumentException("The time span is set to negative", name);
		}
	}

	public static void ThrowIfWrongType(string name, object arg, Type expectedType)
	{
		if (arg == null || arg.GetType() != expectedType)
		{
			throw new ArgumentException(string.Format("Invalid type for arg:{0}, Expected:{1}, Actual:{2}", name, expectedType.Name, (arg == null) ? "null" : arg.GetType().Name));
		}
	}

	public static void ThrowIfOutOfRange<T>(string name, T arg, T min, T max) where T : struct, IComparable<T>
	{
		if (arg.CompareTo(min) < 0 || arg.CompareTo(max) > 0)
		{
			throw new ArgumentOutOfRangeException(name, arg, $"The value {arg} is out of the valid range {min}:{max}");
		}
	}

	public static void ThrowIfEmpty(string name, Guid arg)
	{
		if (arg == Guid.Empty)
		{
			throw new ArgumentException("The Guid is set to Empty", name);
		}
	}
}
