using System.Text;

namespace Microsoft.Office.Server.Search.Query;

internal class FullTextParseToken
{
	internal string RawString { get; set; }

	internal FullTextParseTokenType TokenType { get; set; }

	internal bool Included { get; set; }

	internal bool Excluded { get; set; }

	internal FullTextParseToken(string rawString, FullTextParseTokenType tokenType, bool excluded = false, bool included = false)
	{
		TokenType = tokenType;
		RawString = rawString;
		Included = included;
		Excluded = excluded;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder("TokenType = [ ");
		stringBuilder.Append(TokenType);
		stringBuilder.Append(" ], Value = <");
		stringBuilder.Append(RawString);
		stringBuilder.Append(">");
		if (Excluded)
		{
			stringBuilder.Append(" Excluded");
		}
		else if (Included)
		{
			stringBuilder.Append(" Included");
		}
		return stringBuilder.ToString();
	}
}
