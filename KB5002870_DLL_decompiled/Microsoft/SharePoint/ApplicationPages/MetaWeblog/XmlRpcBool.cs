using System;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.MetaWeblog;

[Serializable]
public class XmlRpcBool : IXmlSerializable
{
	private bool m_flag;

	public bool Flag => m_flag;

	public XmlRpcBool()
	{
	}

	public XmlRpcBool(bool flag)
	{
		m_flag = flag;
	}

	public static explicit operator bool(XmlRpcBool xmlRpcBool)
	{
		return xmlRpcBool?.m_flag ?? false;
	}

	public static bool Parse(string s)
	{
		if (bool.TryParse(s, out var result))
		{
			return result;
		}
		if (s == "1")
		{
			return true;
		}
		if (s == "0")
		{
			return false;
		}
		throw new FormatException();
	}

	public void WriteXml(XmlWriter writer)
	{
		writer?.WriteString(m_flag ? "1" : "0");
	}

	public void ReadXml(XmlReader reader)
	{
		if (reader != null)
		{
			m_flag = Parse(reader.ReadElementString());
		}
	}

	public XmlSchema GetSchema()
	{
		return null;
	}
}
