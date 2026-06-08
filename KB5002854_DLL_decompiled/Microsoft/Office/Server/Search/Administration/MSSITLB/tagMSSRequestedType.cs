namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

public enum tagMSSRequestedType
{
	MSS_None = 0,
	MSS_SearchResults = 1,
	MSS_SuggestedRefinements = 2,
	MSS_HighConfidence = 4,
	MSS_SpecialTerms = 8,
	MSS_Definition = int.MinValue
}
