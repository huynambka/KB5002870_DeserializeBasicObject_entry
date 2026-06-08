using System;

namespace Microsoft.Office.Visio.Server;

internal static class ETagHelper
{
	public const char ETagItemSeparator = '_';

	public static string CreateETag()
	{
		return Guid.NewGuid().ToString("N");
	}

	public static bool MatchETags(string first, string second)
	{
		if (first != null && second != null)
		{
			return string.Compare(first, second, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}

	public static string AddQuotes(string etag)
	{
		if (string.IsNullOrEmpty(etag))
		{
			return null;
		}
		if (etag[0] == '"' || etag[checked(etag.Length - 1)] == '"')
		{
			throw new ArgumentException(null, "etag");
		}
		return "\"" + etag + "\"";
	}

	public static string RemoveQuotes(string etag)
	{
		if (string.IsNullOrEmpty(etag))
		{
			return null;
		}
		int num = 0;
		int num2 = etag.Length;
		checked
		{
			if (etag[num2 - 1] == '"')
			{
				num2--;
			}
			if (etag[num] == '"')
			{
				num++;
				num2--;
			}
			return etag.Substring(num, num2);
		}
	}
}
