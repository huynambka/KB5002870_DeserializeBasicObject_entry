using System;

namespace Microsoft.SharePoint.Deployment;

internal class ListItemField
{
	private int m_Row;

	private int m_Row2;

	private Guid m_Id;

	private string m_SqlColumnName;

	private string m_SqlColumnName2;

	private string m_Alias;

	private string m_Name;

	public int Row
	{
		get
		{
			return m_Row;
		}
		set
		{
			m_Row = value;
		}
	}

	public int Row2
	{
		get
		{
			return m_Row2;
		}
		set
		{
			m_Row2 = value;
		}
	}

	public Guid Id
	{
		get
		{
			return m_Id;
		}
		set
		{
			m_Id = value;
		}
	}

	public string SqlColumnName
	{
		get
		{
			return m_SqlColumnName;
		}
		set
		{
			m_SqlColumnName = value;
		}
	}

	public string SqlAlias
	{
		get
		{
			if (string.IsNullOrEmpty(m_Alias))
			{
				return SqlColumnName;
			}
			return m_Alias;
		}
		set
		{
			m_Alias = value;
		}
	}

	public bool HasSqlColumnName2 => !string.IsNullOrEmpty(SqlColumnName2);

	public string SqlColumnName2
	{
		get
		{
			return m_SqlColumnName2;
		}
		set
		{
			m_SqlColumnName2 = value;
		}
	}

	public string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
		}
	}

	public ListItemField()
		: this(string.Empty, string.Empty, 0)
	{
	}

	public ListItemField(string name, string sqlColumnName)
		: this(name, sqlColumnName, 0)
	{
	}

	public ListItemField(string name, string sqlColumnName, int row)
	{
		m_Name = name;
		m_SqlColumnName = sqlColumnName;
		m_Row = row;
		m_Row2 = m_Row;
	}
}
