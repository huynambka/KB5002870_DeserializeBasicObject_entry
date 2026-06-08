using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities;

internal class SPBatchXmlWriter : IDisposable
{
	private SPChunkedStringBuffer m_buf;

	private SPXmlTextWriter m_xtw;

	public SPBatchXmlWriter()
	{
		m_buf = new SPChunkedStringBuffer();
		m_xtw = new SPXmlTextWriter(m_buf);
	}

	public void Dispose()
	{
		if (m_xtw != null)
		{
			m_xtw.Close();
		}
		if (m_buf != null)
		{
			m_buf.Dispose();
		}
	}

	public void StartBatch()
	{
		m_xtw.WriteStartElement("ows", "Batch", "http://tempuri.org");
		m_xtw.WriteAttributeString("OnError", "Return");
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

	public void SetStrObjVar(string strName, object objValue)
	{
		if (objValue != null)
		{
			SetVar(strName, Convert.ToString(objValue, CultureInfo.InvariantCulture));
		}
	}

	public void SetDateTimeVar(string strName, DateTime dtValue)
	{
		SetVar(strName, SPUtility.CreateISO8601DateTimeFromSystemDateTime(dtValue));
	}

	public void SetDateTimeObjVar(string strName, object objValue)
	{
		if (objValue != null)
		{
			SetDateTimeVar(strName, (DateTime)objValue);
		}
	}

	public void SetBoolVar(string strName, bool boolValue)
	{
		SetVar(strName, boolValue ? "TRUE" : "FALSE");
	}

	public void SetBoolObjVar(string strName, object objValue)
	{
		if (objValue != null)
		{
			SetBoolVar(strName, (bool)objValue);
		}
	}

	public void SetIntVar(string strName, int intValue)
	{
		SetVar(strName, Convert.ToString(intValue, CultureInfo.InvariantCulture));
	}

	public void SetIntObjVar(string strName, object objValue)
	{
		if (objValue != null)
		{
			SetIntVar(strName, (int)objValue);
		}
	}

	public void SetGuidVar(string strName, Guid guidValue)
	{
		SetVar(strName, Convert.ToString(guidValue, CultureInfo.InvariantCulture));
	}

	public void SetGuidObjVar(string strName, object objValue)
	{
		if (objValue != null)
		{
			SetGuidVar(strName, (Guid)objValue);
		}
	}

	public override string ToString()
	{
		m_xtw.Flush();
		return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + m_buf.ToString();
	}
}
