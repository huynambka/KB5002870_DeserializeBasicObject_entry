namespace Microsoft.Office.Server.Search.Query;

internal enum FullTextParseTokenType
{
	EOT,
	LBracket,
	RBracket,
	NOT,
	AND,
	OR,
	WORDS,
	NEAR,
	ALL,
	ANY,
	NONE,
	Word,
	Phrase,
	Prefix
}
