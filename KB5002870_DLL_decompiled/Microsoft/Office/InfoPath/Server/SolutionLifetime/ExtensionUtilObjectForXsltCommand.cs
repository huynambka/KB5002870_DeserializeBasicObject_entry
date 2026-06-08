namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionUtilObjectForXsltCommand
{
	internal ExtensionUtilObjectForXsltCommand()
	{
	}

	public static object match(string value, string pattern)
	{
		return MatchInternal(value, pattern);
	}

	internal static bool MatchInternal(string value, string pattern)
	{
		return PatternCondition.IsMatch(value, pattern);
	}
}
