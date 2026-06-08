namespace Microsoft.Office.Server.Search.Query;

internal class ParseValue
{
	private ParseValueType m_type;

	private string m_value;

	internal ParseValueType Type => m_type;

	internal string Value => m_value;

	internal ParseValue(ParseValueType type, string value)
	{
		m_type = type;
		m_value = value;
	}
}
