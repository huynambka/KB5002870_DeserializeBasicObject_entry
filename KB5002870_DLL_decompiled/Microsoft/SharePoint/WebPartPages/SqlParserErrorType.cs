namespace Microsoft.SharePoint.WebPartPages;

internal enum SqlParserErrorType
{
	NoError,
	UnrecognizedToken,
	UnterminatedString,
	InternalInconsistency,
	RightBracketExpected,
	RightParenExpected,
	ColonColonExpected,
	NameOrWildCardExpected,
	LeftBracketExpected,
	OtherError
}
