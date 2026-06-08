using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPFilePropertyValues : SPPropertyValues
{
	private SPFile m_file;

	internal override string[] FieldNames
	{
		get
		{
			List<string> list = new List<string>();
			foreach (object key in m_file.Properties.Keys)
			{
				if (key is string item)
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}
	}

	internal SPFilePropertyValues(SPFile file)
	{
		m_file = file;
	}

	internal override object GetFieldValue(string fieldName)
	{
		if (!m_file.Properties.ContainsKey(fieldName))
		{
			throw new ArgumentOutOfRangeException("fieldName");
		}
		return m_file.Properties[fieldName];
	}

	internal override void SetFieldValue(string fieldName, object value)
	{
		m_file.Properties[fieldName] = value;
	}
}
