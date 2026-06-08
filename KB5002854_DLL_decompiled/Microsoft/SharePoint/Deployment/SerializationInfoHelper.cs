using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment;

internal class SerializationInfoHelper
{
	private SerializationInfo m_info;

	private List<string> m_infoEntries;

	public SerializationInfo Info => m_info;

	private SerializationInfoHelper()
	{
	}

	public SerializationInfoHelper(SerializationInfo info)
	{
		m_info = info;
	}

	public void AddValue(string entryName, object entryValue)
	{
		m_info.AddValue(entryName, entryValue);
	}

	public void AddValue(string entryName, int column, DataRow row, bool nullable)
	{
		if (!(row.ItemArray[column] is DBNull))
		{
			AddValue(entryName, row.ItemArray[column]);
		}
	}

	public void AddValue(string entryName, int column, DataRow row, int defaultValue)
	{
		if (!(row.ItemArray[column] is DBNull))
		{
			AddValue(entryName, row.ItemArray[column]);
		}
		else
		{
			AddValue(entryName, defaultValue);
		}
	}

	public bool Contains(string entryName)
	{
		if (m_infoEntries == null)
		{
			PopulateEntriesList();
		}
		return m_infoEntries.BinarySearch(entryName) >= 0;
	}

	private void PopulateEntriesList()
	{
		m_infoEntries = new List<string>(m_info.MemberCount);
		SerializationInfoEnumerator enumerator = m_info.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SerializationEntry current = enumerator.Current;
			m_infoEntries.Add(current.Name);
		}
		m_infoEntries.Sort();
	}
}
