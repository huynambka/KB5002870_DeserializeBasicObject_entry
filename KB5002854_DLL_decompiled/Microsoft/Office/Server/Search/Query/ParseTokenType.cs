namespace Microsoft.Office.Server.Search.Query;

internal enum ParseTokenType
{
	EOT,
	LBracket,
	RBracket,
	NOT,
	AND,
	OR,
	Property,
	Freetext
}
