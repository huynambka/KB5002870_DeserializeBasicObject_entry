namespace Microsoft.AnalysisServices.Common;

public static class StringUtils
{
	public static string QuoteIdentifier(string identifier)
	{
		return Quote(identifier, '[', ']');
	}

	public static string Quote(string identifier, char startQuote, char endQuote)
	{
		return startQuote + identifier.Replace(endQuote.ToString(), endQuote.ToString() + endQuote) + endQuote;
	}
}
