using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPListItemPropertyValues : SPPropertyValues
{
	private SPListItem m_listItem;

	internal override string[] FieldNames
	{
		get
		{
			List<string> list = new List<string>();
			foreach (object key in m_listItem.Properties.Keys)
			{
				if (key is string item)
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}
	}

	internal SPListItemPropertyValues(SPListItem listItem)
	{
		m_listItem = listItem;
	}

	internal override object GetFieldValue(string fieldName)
	{
		if (!m_listItem.Properties.ContainsKey(fieldName))
		{
			throw new ArgumentOutOfRangeException("fieldName");
		}
		return m_listItem.Properties[fieldName];
	}

	internal override void SetFieldValue(string fieldName, object value)
	{
		m_listItem.Properties[fieldName] = value;
	}
}
