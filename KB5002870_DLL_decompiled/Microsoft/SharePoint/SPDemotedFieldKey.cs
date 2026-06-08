using System;
using System.Xml;

namespace Microsoft.SharePoint;

internal sealed class SPDemotedFieldKey
{
	private string m_DecodedKey;

	public string Value => m_DecodedKey;

	public SPDemotedFieldKey(string key)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		m_DecodedKey = XmlConvert.DecodeName(key);
	}

	public override bool Equals(object obj)
	{
		if (!(obj is SPDemotedFieldKey sPDemotedFieldKey))
		{
			return false;
		}
		return m_DecodedKey == sPDemotedFieldKey.Value;
	}

	public override int GetHashCode()
	{
		return m_DecodedKey.GetHashCode();
	}

	public override string ToString()
	{
		return m_DecodedKey;
	}
}
