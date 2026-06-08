using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Client;

internal class SPWebPartPropertyValues : SPPropertyValues
{
	private System.Web.UI.WebControls.WebParts.WebPart m_part;

	private Dictionary<string, SPPersonalizablePropertyEntry> m_personalProps;

	internal override string[] FieldNames
	{
		get
		{
			Dictionary<string, SPPersonalizablePropertyEntry> propertyEntries = GetPropertyEntries();
			List<string> list = new List<string>();
			foreach (string key in propertyEntries.Keys)
			{
				list.Add(key);
			}
			return list.ToArray();
		}
	}

	internal SPWebPartPropertyValues(System.Web.UI.WebControls.WebParts.WebPart webpart)
	{
		m_part = webpart;
	}

	internal override object GetFieldValue(string fieldName)
	{
		Dictionary<string, SPPersonalizablePropertyEntry> propertyEntries = GetPropertyEntries();
		if (!propertyEntries.TryGetValue(fieldName, out var value))
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartClientOM_PropertyDoesNotExist", fieldName));
		}
		return value.GetPropertyExportValue(m_part);
	}

	internal override void SetFieldValue(string fieldName, object value)
	{
		Dictionary<string, SPPersonalizablePropertyEntry> propertyEntries = GetPropertyEntries();
		if (propertyEntries.TryGetValue(fieldName, out var value2))
		{
			value2.SetPropertyImportValue(m_part, value);
			return;
		}
		throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartClientOM_PropertyDoesNotExist", fieldName));
	}

	private Dictionary<string, SPPersonalizablePropertyEntry> GetPropertyEntries()
	{
		if (m_personalProps == null)
		{
			BinaryWebPartSerializer binaryWebPartSerializer = BinaryWebPartSerializer.CreateBinaryWebPartSerializer(null, m_part);
			Dictionary<string, SPPersonalizablePropertyEntry> dictionary = new Dictionary<string, SPPersonalizablePropertyEntry>();
			Dictionary<string, SPPersonalizablePropertyEntry>[] personalizableProperties = binaryWebPartSerializer.GetPersonalizableProperties();
			if (personalizableProperties != null && personalizableProperties.Length > 0)
			{
				Dictionary<string, SPPersonalizablePropertyEntry>[] array = personalizableProperties;
				foreach (Dictionary<string, SPPersonalizablePropertyEntry> dictionary2 in array)
				{
					foreach (SPPersonalizablePropertyEntry value in dictionary2.Values)
					{
						if (ODataUtility.IsODataPrimitive(value.GetTypeForExport(m_part)))
						{
							dictionary.Add(value.Name, value);
						}
					}
				}
			}
			m_personalProps = dictionary;
		}
		return m_personalProps;
	}
}
