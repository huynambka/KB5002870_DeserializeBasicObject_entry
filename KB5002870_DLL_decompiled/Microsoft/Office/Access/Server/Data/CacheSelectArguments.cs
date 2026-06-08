namespace Microsoft.Office.Access.Server.Data;

public sealed class CacheSelectArguments
{
	private int m_startRowIndex;

	private int m_maximumRows;

	private CacheCommands m_cacheCommands;

	private string m_filter;

	private string m_sort;

	private int m_filteredRowCount;

	public int StartRowIndex
	{
		get
		{
			return m_startRowIndex;
		}
		set
		{
			m_startRowIndex = value;
		}
	}

	public int MaximumRows
	{
		get
		{
			return m_maximumRows;
		}
		set
		{
			m_maximumRows = value;
		}
	}

	public CacheCommands CacheCommands
	{
		get
		{
			return m_cacheCommands;
		}
		set
		{
			m_cacheCommands = value;
		}
	}

	public string Filter
	{
		get
		{
			return m_filter;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_filter = null;
			}
			else
			{
				m_filter = value;
			}
		}
	}

	public string SortExpression
	{
		get
		{
			return m_sort;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_sort = null;
			}
			else
			{
				m_sort = value;
			}
		}
	}

	public int FilteredRowCount
	{
		get
		{
			return m_filteredRowCount;
		}
		set
		{
			m_filteredRowCount = value;
		}
	}
}
