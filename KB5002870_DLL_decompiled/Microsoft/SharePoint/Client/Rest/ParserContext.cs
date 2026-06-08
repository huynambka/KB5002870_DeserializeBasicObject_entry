namespace Microsoft.SharePoint.Client.Rest;

internal class ParserContext
{
	public int LastTokenPosition { get; set; }

	public Tokens LastTokenType { get; set; }

	public string LastTokenValue { get; set; }

	public Tokens Type { get; set; }

	public string Value { get; set; }

	public int Position { get; set; }
}
