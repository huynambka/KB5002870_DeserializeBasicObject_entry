namespace System.Web.OData.Query.Expressions;

internal class ClrSafeFunctions
{
	public static string SubstringStart(string str, int startIndex)
	{
		if (startIndex < 0)
		{
			startIndex = 0;
		}
		if (startIndex > str.Length)
		{
			return string.Empty;
		}
		return str.Substring(startIndex);
	}

	public static string SubstringStartAndLength(string str, int startIndex, int length)
	{
		if (startIndex < 0)
		{
			startIndex = 0;
		}
		int length2 = str.Length;
		if (startIndex > length2)
		{
			return string.Empty;
		}
		length = Math.Min(length, length2 - startIndex);
		if (length < 0)
		{
			return string.Empty;
		}
		return str.Substring(startIndex, length);
	}
}
