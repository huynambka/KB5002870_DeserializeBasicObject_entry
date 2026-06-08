using System;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Server.Data.WebService;

public class FieldValue
{
	private string m_columnName;

	private string m_value;

	[XmlAttribute("n")]
	public string FieldName
	{
		get
		{
			return m_columnName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_columnName = value;
		}
	}

	[XmlAttribute("v")]
	public string Value
	{
		get
		{
			return m_value;
		}
		set
		{
			m_value = value;
		}
	}

	public FieldValue()
	{
	}

	internal FieldValue(string columnName, string value)
	{
		if (columnName == null)
		{
			throw new ArgumentNullException("columnName");
		}
		m_columnName = columnName;
		m_value = value;
	}
}
