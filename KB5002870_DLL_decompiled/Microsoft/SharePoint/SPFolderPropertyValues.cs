using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPFolderPropertyValues : SPPropertyValues
{
	private SPFolder m_folder;

	internal override string[] FieldNames
	{
		get
		{
			List<string> list = new List<string>();
			foreach (object key in m_folder.Properties.Keys)
			{
				if (key is string item)
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}
	}

	internal SPFolderPropertyValues(SPFolder folder)
	{
		m_folder = folder;
	}

	internal override object GetFieldValue(string fieldName)
	{
		if (!m_folder.Properties.ContainsKey(fieldName))
		{
			throw new ArgumentOutOfRangeException("fieldName");
		}
		return m_folder.Properties[fieldName];
	}

	internal override void SetFieldValue(string fieldName, object value)
	{
		m_folder.Properties[fieldName] = value;
	}
}
