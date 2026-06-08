using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHealthReportCreationData : SPAutoSerializingObject
{
	[Persisted]
	private string m_Name;

	[Persisted]
	private List<string> m_ColumnNames;

	[Persisted]
	private string m_Query;

	[Persisted]
	private bool m_IsStoreProcedure;

	[Persisted]
	private bool m_SupportSelectWebApplication;

	[Persisted]
	private bool m_SupportLogTime;

	[Persisted]
	private bool m_SupportMachineName;

	[Persisted]
	private bool m_SupportMaxRows;

	[Persisted]
	private int m_RowLimit = 100;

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

	public string Query
	{
		get
		{
			return m_Query;
		}
		set
		{
			m_Query = value;
		}
	}

	public bool IsStoreProcedure
	{
		get
		{
			return m_IsStoreProcedure;
		}
		set
		{
			m_IsStoreProcedure = value;
		}
	}

	public bool SupportSelectWebApplication
	{
		get
		{
			return m_SupportSelectWebApplication;
		}
		set
		{
			m_SupportSelectWebApplication = value;
		}
	}

	public bool SupportLogTime
	{
		get
		{
			return m_SupportLogTime;
		}
		set
		{
			m_SupportLogTime = value;
		}
	}

	public bool SupportMaxRows
	{
		get
		{
			return m_SupportMaxRows;
		}
		set
		{
			m_SupportMaxRows = value;
		}
	}

	public int RowLimit
	{
		get
		{
			return m_RowLimit;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_RowLimit = value;
		}
	}

	public bool SupportMachineName
	{
		get
		{
			return m_SupportMachineName;
		}
		set
		{
			m_SupportMachineName = value;
		}
	}

	public IList<string> ColumnNames
	{
		get
		{
			return m_ColumnNames;
		}
		set
		{
			m_ColumnNames = new List<string>(value);
		}
	}

	public SPHealthReportCreationData()
	{
	}

	public SPHealthReportCreationData(string name, string sql)
		: this(name, sql, isStoreProcedure: false, supportSelectWebApplication: false, supportLogTime: false, supportMachineName: false, supportMaxRows: false, null)
	{
	}

	public SPHealthReportCreationData(string name, string sql, bool isStoreProcedure)
		: this(name, sql, isStoreProcedure, supportSelectWebApplication: false, supportLogTime: false, supportMachineName: false, supportMaxRows: false, null)
	{
	}

	public SPHealthReportCreationData(string name, string sql, bool isStoreProcedure, bool supportSelectWebApplication, bool supportLogTime, bool supportMachineName, bool supportMaxRows)
		: this(name, sql, isStoreProcedure, supportSelectWebApplication, supportLogTime, supportMachineName, supportMaxRows, null)
	{
	}

	public SPHealthReportCreationData(string name, string sql, bool isStoreProcedure, bool supportSelectWebApplication, bool supportLogTime, bool supportMachineName, bool supportMaxRows, List<string> columnNames)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (sql == null)
		{
			throw new ArgumentNullException("sql");
		}
		m_Name = name;
		m_Query = sql;
		m_IsStoreProcedure = isStoreProcedure;
		m_SupportSelectWebApplication = supportSelectWebApplication;
		m_SupportLogTime = supportLogTime;
		m_SupportMaxRows = supportMaxRows;
		m_SupportMachineName = supportMachineName;
		m_ColumnNames = columnNames;
	}
}
