using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class XmlAmpersandEncoder
{
	private readonly string _stringToEncode;

	private const string AmpersandPattern = "&";

	private const string EntityPattern = "&amp;|&quot;|&apos;|&lt;|&gt;|&#[0-9]+;|&#x[A-Fa-f0-9]+;";

	public XmlAmpersandEncoder(string stringToEncode)
	{
		_stringToEncode = stringToEncode;
	}

	public string EncodeAmpersands()
	{
		HashSet<int> indices = GetIndices("&");
		HashSet<int> indices2 = GetIndices("&amp;|&quot;|&apos;|&lt;|&gt;|&#[0-9]+;|&#x[A-Fa-f0-9]+;");
		indices.ExceptWith(indices2);
		return ReplaceAmpersands(indices);
	}

	private string ReplaceAmpersands(HashSet<int> ampersandSet)
	{
		MatchEvaluator evaluator = (Match match) => (!ampersandSet.Contains(match.Index)) ? "&" : "&amp;";
		return Regex.Replace(_stringToEncode, "&", evaluator);
	}

	private HashSet<int> GetIndices(string pattern)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (Match item in Regex.Matches(_stringToEncode, pattern))
		{
			hashSet.Add(item.Index);
		}
		return hashSet;
	}
}
