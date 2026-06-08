using System;
using System.Text.RegularExpressions;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DefaultCommandParser
{
	private const string DefaultCommandTextPattern = "CALCULATE;\\s*\\n?CREATE MEMBER CURRENTCUBE\\.?Measures\\.?[(?<memberName>.*?)]\\.*\\n?";

	private const string DefaultCommandTextPattern2 = "ALTER CUBE CURRENTCUBE UPDATE DIMENSION Measures, Default_Member = [(?<memberName>.*?)]";

	public static bool IsDefaultCommandText(string expression)
	{
		if (expression.StartsWith("CALCULATE; \r\nCREATE MEMBER CURRENTCUBE.Measures.[__No measures defined] AS 1; \r\nALTER CUBE CURRENTCUBE UPDATE DIMENSION Measures, Default_Member = [__No measures defined]; ", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		Regex regex = new Regex("CALCULATE;\\s*\\n?CREATE MEMBER CURRENTCUBE\\.?Measures\\.?[(?<memberName>.*?)]\\.*\\n?", RegexOptions.Multiline);
		Match match = regex.Match(expression);
		new Regex("ALTER CUBE CURRENTCUBE UPDATE DIMENSION Measures, Default_Member = [(?<memberName>.*?)]");
		Match match2 = regex.Match(expression);
		if (match.Success)
		{
			return match2.Success;
		}
		return false;
	}
}
