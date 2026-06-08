using System.Text.RegularExpressions;

namespace Microsoft.Office.Web.Common;

public static class PiiHelper
{
	private const RegexOptions PiiRegexOptions = RegexOptions.Compiled | RegexOptions.Singleline;

	private const string PiiString = "<PII:";

	private static readonly Regex PiiRegex = new Regex("(?<ignore><PII:.*?=*?.*?=*?\\s*?)<PII:O\\((?<opart>.*?)\\)>\\s*=\\s*<PII:H\\d*\\((?<hash>.*?)\\):E\\d*\\((?<encryption>.*?)\\)>", RegexOptions.Compiled | RegexOptions.Singleline);

	public static string GetPiiHash(string input)
	{
		MatchCollection matchCollection = PiiRegex.Matches(input);
		if (matchCollection.Count == 0)
		{
			return null;
		}
		return matchCollection[0].Groups["hash"].Value;
	}
}
