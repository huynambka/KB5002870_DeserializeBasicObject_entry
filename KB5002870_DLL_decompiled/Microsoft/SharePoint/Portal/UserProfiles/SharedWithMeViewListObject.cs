using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SharedWithMeViewListObject
{
	protected Dictionary<string, string> m_fieldValuePairs = new Dictionary<string, string>();

	private Dictionary<string, SharedWithMeViewListObject[]> m_fieldArrayPairs = new Dictionary<string, SharedWithMeViewListObject[]>();

	public void AddField(string field, string value)
	{
		m_fieldValuePairs.Add(field, value);
	}

	public void AddFieldAsBoolean(string field, string value)
	{
		string value2 = (value.ToUpperInvariant().Contains("TRUE") ? "1" : "0");
		AddField(field + ".value", value2);
	}

	public void AddFieldAsArray(string field, SharedWithMeViewListObject[] array)
	{
		m_fieldArrayPairs.Add(field, array);
	}

	public void Write(SharedWithMeViewJsonWriterBase writer)
	{
		int num = 0;
		checked
		{
			int num2 = m_fieldValuePairs.Count + m_fieldArrayPairs.Count - 1;
			foreach (KeyValuePair<string, string> fieldValuePair in m_fieldValuePairs)
			{
				writer.WriteFieldValuePair(fieldValuePair.Key, fieldValuePair.Value, num == num2);
				num++;
			}
			foreach (KeyValuePair<string, SharedWithMeViewListObject[]> fieldArrayPair in m_fieldArrayPairs)
			{
				writer.WriteFieldAsArray(fieldArrayPair.Key, fieldArrayPair.Value, num == num2);
				num++;
			}
		}
	}

	public string GetValue(string key)
	{
		if (!m_fieldValuePairs.ContainsKey(key))
		{
			return null;
		}
		return m_fieldValuePairs[key];
	}

	public SharedWithMeViewListObject[] GetArrayValue(string key)
	{
		return m_fieldArrayPairs[key];
	}

	public Dictionary<string, string>.KeyCollection GetValueFields()
	{
		return m_fieldValuePairs.Keys;
	}

	public Dictionary<string, SharedWithMeViewListObject[]>.KeyCollection GetArrayFields()
	{
		return m_fieldArrayPairs.Keys;
	}

	public bool ContainsValueField(string key)
	{
		return m_fieldValuePairs.ContainsKey(key);
	}

	public bool ContainsArrayField(string key)
	{
		return m_fieldArrayPairs.ContainsKey(key);
	}
}
