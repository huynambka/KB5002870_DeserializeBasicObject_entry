namespace Microsoft.Office.Server.Search.Query;

internal class ParseToken
{
	private ParseTokenType m_tokenType;

	private ParseTokenCategory m_tokenCategory;

	private string m_rawString;

	internal string RawString => m_rawString;

	internal ParseTokenType TokenType => m_tokenType;

	internal ParseTokenCategory TokenCategory
	{
		get
		{
			return m_tokenCategory;
		}
		set
		{
			m_tokenCategory = value;
		}
	}

	internal ParseToken(string rawString, ParseTokenType tokenType)
		: this(rawString, tokenType, ParseTokenCategory.Undefined)
	{
	}

	protected ParseToken(string rawString, ParseTokenType tokenType, ParseTokenCategory tokenCategory)
	{
		m_tokenType = tokenType;
		m_tokenCategory = tokenCategory;
		m_rawString = rawString;
	}
}
