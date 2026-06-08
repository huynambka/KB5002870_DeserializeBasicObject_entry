using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query;

internal class ParseKeywordsPropertyData
{
	private string m_strProp;

	private ushort m_dbType;

	private uint m_flags;

	private List<ParseValue> m_values;

	internal string Property => m_strProp;

	internal ushort DBTYPE => m_dbType;

	internal uint Flags => m_flags;

	internal List<ParseValue> Values => m_values;

	internal ParseKeywordsPropertyData(string strProp, ushort dbType, uint flags, ParseValue firstValue)
	{
		m_strProp = strProp;
		m_dbType = dbType;
		m_flags = flags;
		m_values = new List<ParseValue>();
		m_values.Add(firstValue);
	}
}
