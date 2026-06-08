using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPListItemRowset : SPRowset
{
	public uint m_uiRowLimit = 2147483647u;

	public List<int> m_projectedColumns;

	public List<int> m_lookupColumns;

	public List<int> m_urlColumns;

	public override uint ColumnCount
	{
		get
		{
			if (m_projectedColumns != null)
			{
				return (uint)m_projectedColumns.Count;
			}
			return (uint)ColumnNames.Length;
		}
	}

	public override uint RowCount
	{
		get
		{
			if (m_uiRowLimit < int.MaxValue && (uint)Rows.Count >= m_uiRowLimit)
			{
				return m_uiRowLimit;
			}
			return (uint)Rows.Count;
		}
	}

	public List<int> ProjectedColumns
	{
		get
		{
			if (m_projectedColumns == null)
			{
				m_projectedColumns = new List<int>();
			}
			return m_projectedColumns;
		}
	}

	public List<int> LookupColumns
	{
		get
		{
			if (m_lookupColumns == null)
			{
				m_lookupColumns = new List<int>();
			}
			return m_lookupColumns;
		}
	}

	public List<int> UrlColumns
	{
		get
		{
			if (m_urlColumns == null)
			{
				m_urlColumns = new List<int>();
			}
			return m_urlColumns;
		}
	}

	public object this[int rowIndex, int colIndex]
	{
		get
		{
			int num = ((m_projectedColumns == null) ? colIndex : m_projectedColumns[colIndex]);
			return Rows[rowIndex][num];
		}
	}

	public string PagingInfo
	{
		get
		{
			string result = "";
			if (m_uiRowLimit != int.MaxValue && Rows.Count > m_uiRowLimit)
			{
				for (int i = 0; i < ColumnNames.Length; i++)
				{
					if (ColumnNames[i] == "tp_ID")
					{
						result = "Paged=TRUE&p_ID=" + Rows[(int)(m_uiRowLimit - 1)][i].ToString();
						break;
					}
				}
			}
			return result;
		}
	}

	public SPListItemRowset(uint uiRowLimit)
	{
		m_uiRowLimit = uiRowLimit;
	}
}
