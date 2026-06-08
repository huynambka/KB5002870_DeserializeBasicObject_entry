using System;

namespace Microsoft.Office.Server.Utilities;

internal class StringSupport
{
	public static int StringCompareInvariantCulture(string firstString, string secondString, bool ignoreCase)
	{
		if (ignoreCase)
		{
			return string.Compare(firstString, secondString, StringComparison.OrdinalIgnoreCase);
		}
		return string.Compare(firstString, secondString, StringComparison.Ordinal);
	}
}
