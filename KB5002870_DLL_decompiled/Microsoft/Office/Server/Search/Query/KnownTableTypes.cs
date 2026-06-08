namespace Microsoft.Office.Server.Search.Query;

public static class KnownTableTypes
{
	public static readonly string RelevantResults = "RelevantResults";

	public static readonly string SpecialTermResults = "SpecialTermResults";

	public static readonly string DefinitionResults = "DefinitionResults";

	public static readonly string RefinementResults = "RefinementResults";

	public static readonly string InterleavingInformation = "InterleavingInformation";

	public static readonly string PersonalFavoriteResults = "PersonalFavoriteResults";

	public static bool IsKnownTableType(string tableType)
	{
		if (!(tableType == RelevantResults) && !(tableType == SpecialTermResults) && !(tableType == DefinitionResults) && !(tableType == RefinementResults) && !(tableType == InterleavingInformation))
		{
			return tableType == PersonalFavoriteResults;
		}
		return true;
	}
}
