namespace AngleSharp.Parser.Css;

public struct CssParserOptions
{
	public bool IsIncludingUnknownRules { get; set; }

	public bool IsIncludingUnknownDeclarations { get; set; }

	public bool IsToleratingInvalidSelectors { get; set; }

	public bool IsToleratingInvalidValues { get; set; }

	public bool IsToleratingInvalidConstraints { get; set; }

	public bool IsStoringTrivia { get; set; }
}
