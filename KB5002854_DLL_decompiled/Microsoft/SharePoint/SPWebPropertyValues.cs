using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPWebPropertyValues : SPPropertyValues
{
	private SPWeb m_web;

	internal override string[] FieldNames
	{
		get
		{
			List<string> list = new List<string>();
			foreach (object key in m_web.AllProperties.Keys)
			{
				if (key is string item)
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}
	}

	internal SPWebPropertyValues(SPWeb web)
	{
		m_web = web;
	}

	internal override object GetFieldValue(string fieldName)
	{
		if (!m_web.AllProperties.ContainsKey(fieldName))
		{
			throw new ArgumentOutOfRangeException("fieldName");
		}
		return m_web.AllProperties[fieldName];
	}

	internal override void SetFieldValue(string fieldName, object value)
	{
		m_web.AllProperties[fieldName] = value;
	}
}
