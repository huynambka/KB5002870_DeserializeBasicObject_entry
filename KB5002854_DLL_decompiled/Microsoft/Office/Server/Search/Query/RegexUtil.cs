using System.Text.RegularExpressions;
using System.Threading;

namespace Microsoft.Office.Server.Search.Query;

internal class RegexUtil
{
	private Regex m_pathAndQueryRegex;

	private Regex PathAndQueryRegex
	{
		get
		{
			if (m_pathAndQueryRegex == null)
			{
				Interlocked.CompareExchange(ref m_pathAndQueryRegex, new Regex("([^/]*//[^/]*)/(.*)", RegexOptions.Compiled), null);
			}
			return m_pathAndQueryRegex;
		}
	}

	public string SetPathAndQuery(string baseUrl, string urlWithPathAndQuery)
	{
		string result = baseUrl;
		Regex pathAndQueryRegex = PathAndQueryRegex;
		Match match = pathAndQueryRegex.Match(baseUrl);
		Match match2 = pathAndQueryRegex.Match(urlWithPathAndQuery);
		if (match.Success && match2.Success)
		{
			string text = match.Result("$1");
			string text2 = match2.Result("$2");
			if (!string.IsNullOrEmpty(text2))
			{
				result = text + "/" + text2;
			}
		}
		return result;
	}
}
