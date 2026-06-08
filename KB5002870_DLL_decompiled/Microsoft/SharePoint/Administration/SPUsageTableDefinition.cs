using System;
using System.Collections;
using System.Data;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPUsageTableDefinition : IEnumerable
{
	private string m_name;

	private ArrayList m_columns;

	public string Name => m_name;

	public SPUsageColumnDefinition this[string columnName] => GetColumnByColumnName(columnName);

	public SPUsageTableDefinition(string tableName)
	{
		if (string.IsNullOrEmpty(tableName))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7648274u, ULSCat.msoulscat_WSS_General, "tableName", typeof(ArgumentNullException));
		}
		m_name = tableName;
	}

	public void AddColumn(string columnName, SqlDbType columnType)
	{
		AddColumn(columnName, columnType, -1);
	}

	public void AddColumn(string name, SqlDbType type, int length)
	{
		int num = 0;
		if (string.IsNullOrEmpty(name))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7648275u, ULSCat.msoulscat_WSS_General, "name", typeof(ArgumentNullException));
		}
		if (m_columns == null)
		{
			m_columns = new ArrayList();
		}
		if ((object)GetColumnByColumnName(name) != null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(7648276u, ULSCat.msoulscat_WSS_General, "name", typeof(ArgumentException));
		}
		num = m_columns.Count;
		SPUsageColumnDefinition value = new SPUsageColumnDefinition(name, type, length, num);
		m_columns.Add(value);
	}

	public IEnumerator GetEnumerator()
	{
		return m_columns.GetEnumerator();
	}

	private SPUsageColumnDefinition GetColumnByColumnName(string columnName)
	{
		if (m_columns == null || m_columns.Count == 0)
		{
			return null;
		}
		foreach (SPUsageColumnDefinition column in m_columns)
		{
			if (column.Equals(columnName))
			{
				return column;
			}
		}
		return null;
	}
}
