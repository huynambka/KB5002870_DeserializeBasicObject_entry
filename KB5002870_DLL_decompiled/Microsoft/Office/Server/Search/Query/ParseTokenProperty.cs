namespace Microsoft.Office.Server.Search.Query;

internal class ParseTokenProperty : ParseToken
{
	private bool m_excluded;

	private string m_strProp;

	private ushort m_dbType;

	private uint m_flags;

	private ParseOperation m_op;

	private ParseValue m_value;

	private PropertyInformation m_propertyInfo;

	internal bool Excluded => m_excluded;

	internal string Property => m_strProp;

	internal ushort DBTYPE => m_dbType;

	internal uint Flags => m_flags;

	internal ParseOperation Op => m_op;

	internal ParseValue Value => m_value;

	internal PropertyInformation PropertyInformation => m_propertyInfo;

	internal ParseTokenProperty(string rawString, bool excluded, string strProp, ushort dbType, uint flags, ParseOperation op, ParseValue value)
		: base(rawString, ParseTokenType.Property, ParseTokenCategory.ForProperties)
	{
		m_excluded = excluded;
		m_strProp = strProp;
		m_dbType = dbType;
		m_flags = flags;
		m_op = op;
		m_value = value;
	}

	internal ParseTokenProperty(string rawString, bool excluded, string strProp, PropertyInformation propertyInfo, ParseOperation op, ParseValue value)
		: base(rawString, ParseTokenType.Property, ParseTokenCategory.ForProperties)
	{
		m_excluded = excluded;
		m_strProp = strProp;
		m_propertyInfo = propertyInfo;
		m_op = op;
		m_value = value;
	}
}
