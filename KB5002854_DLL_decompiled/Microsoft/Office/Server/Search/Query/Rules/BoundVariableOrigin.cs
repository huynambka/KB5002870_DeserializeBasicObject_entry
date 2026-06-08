namespace Microsoft.Office.Server.Search.Query.Rules;

public enum BoundVariableOrigin : byte
{
	FullQuery = 1,
	MatchedTerms,
	Remainder,
	CaptureGroup
}
