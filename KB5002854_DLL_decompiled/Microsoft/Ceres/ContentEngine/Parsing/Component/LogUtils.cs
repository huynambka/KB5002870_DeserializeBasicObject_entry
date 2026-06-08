using System;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

internal class LogUtils
{
	public static string FormatException(Exception exc)
	{
		return exc.ToString();
	}
}
