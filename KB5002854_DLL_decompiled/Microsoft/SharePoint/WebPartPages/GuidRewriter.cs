using System.Collections.Specialized;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.WebPartPages;

internal class GuidRewriter
{
	private StringDictionary m_dict;

	private static string s_guidPat = "[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}";

	internal GuidRewriter(StringDictionary dict)
	{
		m_dict = dict;
	}

	public string MatchGuid(Match c)
	{
		if (m_dict.ContainsKey(c.Value))
		{
			return m_dict[c.Value];
		}
		return c.Value;
	}

	internal string Rewrite(string str)
	{
		return Regex.Replace(str, s_guidPat, MatchGuid);
	}
}
