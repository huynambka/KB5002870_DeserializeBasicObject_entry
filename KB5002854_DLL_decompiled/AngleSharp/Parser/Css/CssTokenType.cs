namespace AngleSharp.Parser.Css;

internal enum CssTokenType
{
	String,
	Url,
	Color,
	Hash,
	Comment,
	AtKeyword,
	Ident,
	Function,
	Number,
	Percentage,
	Dimension,
	Range,
	Cdo,
	Cdc,
	Column,
	Delim,
	Match,
	RoundBracketOpen,
	RoundBracketClose,
	CurlyBracketOpen,
	CurlyBracketClose,
	SquareBracketOpen,
	SquareBracketClose,
	Colon,
	Comma,
	Semicolon,
	Whitespace,
	EndOfFile
}
