namespace Microsoft.Office.Server.Search.Query;

internal class DerivedMatch
{
	internal enum MatchType
	{
		IN,
		OUT,
		NOTDEF,
		DEF
	}

	internal string MatchVariable;

	internal string DependentVariable;

	internal string MatchListName;

	internal string MatchValue;
}
