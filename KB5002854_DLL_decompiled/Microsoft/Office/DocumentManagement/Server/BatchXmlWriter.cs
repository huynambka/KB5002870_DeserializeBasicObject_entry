using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Office.DocumentManagement.Server;

internal class BatchXmlWriter : IDisposable
{
	private XmlTextWriter m_xtw;

	private StringBuilder m_sb;

	public BatchXmlWriter()
	{
		m_sb = new StringBuilder();
		m_xtw = new XmlTextWriter(new StringWriter(m_sb, CultureInfo.InvariantCulture));
	}

	~BatchXmlWriter()
	{
		Dispose();
	}

	public void Dispose()
	{
		if (m_xtw != null)
		{
			m_xtw.Close();
		}
		GC.SuppressFinalize(this);
	}

	public void StartBatch()
	{
		m_xtw.WriteStartElement("ows", "Batch", "http://tempuri.org");
		m_xtw.WriteAttributeString("OnError", "Continue");
	}

	public void EndBatch()
	{
		m_xtw.WriteEndElement();
	}

	public void StartMethod(string strID)
	{
		m_xtw.WriteStartElement("Method");
		m_xtw.WriteAttributeString("ID", strID);
	}

	public void EndMethod()
	{
		m_xtw.WriteEndElement();
	}

	public void SetList(Guid guid)
	{
		m_xtw.WriteStartElement("SetList");
		m_xtw.WriteAttributeString("Scope", "Request");
		m_xtw.WriteString(guid.ToString());
		m_xtw.WriteEndElement();
	}

	public void SetVar(string strName, string strValue)
	{
		m_xtw.WriteStartElement("SetVar");
		m_xtw.WriteAttributeString("Name", strName);
		m_xtw.WriteString(strValue);
		m_xtw.WriteEndElement();
	}

	public override string ToString()
	{
		m_xtw.Flush();
		return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + m_sb.ToString();
	}
}
