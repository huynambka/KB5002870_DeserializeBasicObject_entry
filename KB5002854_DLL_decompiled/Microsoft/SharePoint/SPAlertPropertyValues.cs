using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPAlertPropertyValues : SPPropertyValues
{
	private SPAlert m_alert;

	internal override string[] FieldNames
	{
		get
		{
			List<string> list = new List<string>();
			foreach (object key in m_alert.Properties.Keys)
			{
				if (key is string item)
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}
	}

	internal SPAlertPropertyValues(SPAlert alert)
	{
		m_alert = alert;
	}

	internal override object GetFieldValue(string fieldName)
	{
		if (!m_alert.Properties.ContainsKey(fieldName))
		{
			throw new ArgumentOutOfRangeException("fieldName");
		}
		return m_alert.Properties[fieldName];
	}

	internal override void SetFieldValue(string fieldName, object value)
	{
		m_alert.Properties[fieldName] = value.ToString();
	}
}
