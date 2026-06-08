using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

public class SPAuditEventData
{
	private enum Mode
	{
		XmlMultiValue = 1,
		SingleValue
	}

	private Mode m_Mode;

	private string m_SingleValue;

	private IDictionary<string, string> m_Properties;

	private IDictionary<string, string> Properties
	{
		get
		{
			if (m_Properties == null)
			{
				m_Properties = new Dictionary<string, string>();
			}
			return m_Properties;
		}
	}

	private string Xml
	{
		get
		{
			string empty = string.Empty;
			if (m_Properties == null || !m_Properties.Any())
			{
				return empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string key in m_Properties.Keys)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<{0}>{1}</{0}>", new object[2]
				{
					HttpUtility.HtmlEncode(key),
					HttpUtility.HtmlEncode(m_Properties[key])
				});
			}
			return stringBuilder.ToString();
		}
	}

	internal string Result
	{
		get
		{
			string empty = string.Empty;
			return m_Mode switch
			{
				Mode.SingleValue => m_SingleValue ?? string.Empty, 
				Mode.XmlMultiValue => Xml, 
				_ => throw new InvalidOperationException("Mode not supported"), 
			};
		}
	}

	public SPAuditEventData()
	{
		m_Mode = Mode.XmlMultiValue;
	}

	private SPAuditEventData(string singleValue)
	{
		m_Mode = Mode.SingleValue;
		m_SingleValue = singleValue;
	}

	public void Add(string propertyName, string valueName)
	{
		if (m_Mode == Mode.XmlMultiValue && !Properties.ContainsKey(propertyName))
		{
			Properties.Add(propertyName, valueName);
		}
	}
}
