using System;
using System.Globalization;
using System.IO;

namespace Microsoft.Spatial;

internal static class ExtensionMethods
{
	public static void WriteRoundtrippable(this TextWriter writer, double d)
	{
		writer.Write(d.ToString("R", CultureInfo.InvariantCulture));
	}

	internal static TResult? IfValidReturningNullable<TArg, TResult>(this TArg arg, Func<TArg, TResult> op) where TArg : class where TResult : struct
	{
		if (arg != null)
		{
			return op(arg);
		}
		return null;
	}

	internal static TResult IfValid<TArg, TResult>(this TArg arg, Func<TArg, TResult> op) where TArg : class where TResult : class
	{
		if (arg != null)
		{
			return op(arg);
		}
		return null;
	}
}
