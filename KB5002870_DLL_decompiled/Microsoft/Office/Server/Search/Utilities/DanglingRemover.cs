using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Utilities;

internal static class DanglingRemover
{
	internal static string TrimDangling(string inputString, string propertyName)
	{
		string[] source = new string[2] { " AND", " OR" };
		if (string.IsNullOrEmpty(inputString))
		{
			return inputString;
		}
		string text = inputString.TrimEnd(' ');
		using IEnumerator<string> enumerator = source.Where(inputString.EndsWith).GetEnumerator();
		if (enumerator.MoveNext())
		{
			string current = enumerator.Current;
			ULS.SendTraceTag(6100564u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "DanglingRemover: Invalid syntax in {0}. Rewrite by removing trailing '{1}'.", propertyName, current);
			return text.Substring(0, text.Length - current.Length);
		}
		return inputString;
	}
}
