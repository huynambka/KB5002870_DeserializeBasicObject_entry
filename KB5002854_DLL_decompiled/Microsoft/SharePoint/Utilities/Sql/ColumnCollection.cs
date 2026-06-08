using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal class ColumnCollection
{
	private static ColumnCollection s_columnsAll = new ColumnCollection();

	private IList<string> m_columns;

	public IList<string> Columns => m_columns;

	public static ColumnCollection AllColumns => s_columnsAll;

	public ColumnCollection(params string[] columns)
	{
		if (columns != null && columns.Length > 0)
		{
			m_columns = new List<string>(columns).AsReadOnly();
		}
	}

	public override string ToString()
	{
		IList<string> columns = Columns;
		if (columns != null && columns.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string item in columns)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",\r\n        ");
				}
				stringBuilder.Append(item);
			}
			return stringBuilder.ToString();
		}
		return "*";
	}
}
