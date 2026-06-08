using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPHealthReportFactory
{
	internal sealed class LoadAdapter : DataAdapter
	{
		internal LoadAdapter()
		{
		}

		internal int FillFromReader(DataTable[] dataTables, IDataReader dataReader, int startRecord, int maxRecords)
		{
			return Fill(dataTables, dataReader, startRecord, maxRecords);
		}
	}

	private DateTime m_StartTime = DateTime.Now.AddDays(-1.0);

	private DateTime m_EndTime = DateTime.Now;

	private Guid m_ScopeId;

	private SPHealthReportScope m_Scope = SPHealthReportScope.WebApplication;

	private string m_ServerName;

	private long m_MaxReturnItems = 100L;

	private SPUsageDatabase m_UsageDataBase;

	private string[] m_UrlFields;

	private bool m_PerformUrlTrimming;

	public DateTime StartTime
	{
		get
		{
			return m_StartTime.ToUniversalTime();
		}
		set
		{
			m_StartTime = value;
		}
	}

	public DateTime EndTime
	{
		get
		{
			return m_EndTime.ToUniversalTime();
		}
		set
		{
			m_EndTime = value;
		}
	}

	public Guid ScopeId
	{
		get
		{
			return m_ScopeId;
		}
		set
		{
			m_ScopeId = value;
		}
	}

	public SPHealthReportScope Scope
	{
		get
		{
			return m_Scope;
		}
		set
		{
			m_Scope = value;
		}
	}

	public string ServerName
	{
		get
		{
			return m_ServerName;
		}
		set
		{
			m_ServerName = value;
		}
	}

	public long MaxReturnItems
	{
		get
		{
			return m_MaxReturnItems;
		}
		set
		{
			m_MaxReturnItems = value;
		}
	}

	public SPUsageDatabase Database
	{
		get
		{
			if (m_UsageDataBase != null)
			{
				return m_UsageDataBase;
			}
			if (SPUsageApplication.DefaultApplication != null)
			{
				m_UsageDataBase = SPUsageApplication.DefaultApplication.UsageDatabase;
			}
			return m_UsageDataBase;
		}
	}

	public static SPHealthReportStore ReportCreationData
	{
		get
		{
			SPHealthReportStore result = null;
			if (SPFarm.Local != null)
			{
				result = SPFarm.Local.GetChild<SPHealthReportStore>("HealthReportSQL");
			}
			return result;
		}
	}

	public bool PerformUrlTrimming
	{
		get
		{
			return m_PerformUrlTrimming;
		}
		set
		{
			m_PerformUrlTrimming = value;
		}
	}

	public string[] UrlFields
	{
		get
		{
			return m_UrlFields;
		}
		set
		{
			m_UrlFields = value;
		}
	}

	public SPHealthReportFactory()
	{
		m_Scope = SPHealthReportScope.Farm;
	}

	public SPHealthReportFactory(SPWebApplication application)
	{
		if (application == null)
		{
			throw new ArgumentNullException("application");
		}
		m_ScopeId = application.Id;
		m_Scope = SPHealthReportScope.WebApplication;
	}

	public SPHealthReportFactory(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_ScopeId = site.ID;
		m_Scope = SPHealthReportScope.SiteCollection;
	}

	public SPHealthReportFactory(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_ScopeId = web.ID;
		m_Scope = SPHealthReportScope.Site;
	}

	public DataTable GetReportData(string reportName)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		int maxRows = 100;
		using (SPSqlCommand sPSqlCommand = CreateCommand(reportName, ref maxRows))
		{
			using SqlDataReader dataReader = Database.SqlSession.ExecuteReader(sPSqlCommand);
			LoadAdapter loadAdapter = new LoadAdapter();
			loadAdapter.FillFromReader(new DataTable[1] { dataTable }, dataReader, 0, maxRows);
		}
		if (dataTable == null)
		{
			dataTable = new DataTable(reportName);
			dataTable.Locale = CultureInfo.InvariantCulture;
		}
		if (PerformUrlTrimming)
		{
			CreateTrimUrlField(dataTable);
		}
		LocalizeTime(dataTable);
		return dataTable;
	}

	internal SPSqlCommand CreateCommand(string name, ref int maxRows)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		SPHealthReportStore reportCreationData = ReportCreationData;
		if (reportCreationData != null && reportCreationData.Contains(name))
		{
			SPHealthReportCreationData reportCreationData2 = reportCreationData.GetReportCreationData(name);
			maxRows = reportCreationData2.RowLimit;
			if (reportCreationData2.IsStoreProcedure)
			{
				sPSqlCommand.SetStoredProcedure(reportCreationData2.Query);
			}
			else
			{
				sPSqlCommand.SetQuery(reportCreationData2.Query);
			}
			BindParameters(reportCreationData2, sPSqlCommand);
		}
		return sPSqlCommand;
	}

	internal void BindParameters(SPHealthReportCreationData creationData, SPSqlCommand command)
	{
		if (creationData.SupportLogTime)
		{
			command.Parameters.Add(new SqlParameter("@StartTime", SqlDbType.DateTime)).Value = StartTime;
			command.Parameters.Add(new SqlParameter("@EndTime", SqlDbType.DateTime)).Value = EndTime;
		}
		if (creationData.SupportSelectWebApplication && Scope == SPHealthReportScope.WebApplication)
		{
			if (ScopeId.Equals(Guid.Empty))
			{
				command.Parameters.Add(new SqlParameter("@WebApplicationId", SqlDbType.UniqueIdentifier)).Value = DBNull.Value;
			}
			else
			{
				command.Parameters.Add(new SqlParameter("@WebApplicationId", SqlDbType.UniqueIdentifier)).Value = ScopeId;
			}
		}
		if (creationData.SupportMachineName)
		{
			if (ServerName == null)
			{
				command.Parameters.Add(new SqlParameter("@MachineName", SqlDbType.NChar)).Value = DBNull.Value;
			}
			else
			{
				command.Parameters.Add(new SqlParameter("@MachineName", SqlDbType.NChar)).Value = ServerName;
			}
		}
		if (creationData.SupportMaxRows)
		{
			command.Parameters.Add(new SqlParameter("@MaxRows", SqlDbType.BigInt)).Value = ((MaxReturnItems < 0) ? long.MaxValue : MaxReturnItems);
		}
	}

	internal void CreateTrimUrlField(DataTable table)
	{
		if (m_UrlFields == null)
		{
			return;
		}
		string[] urlFields = UrlFields;
		foreach (string text in urlFields)
		{
			DataColumn column = table.Columns.Add(text + "_TrimmedUrl", typeof(string));
			foreach (DataRow row in table.Rows)
			{
				row[column] = TrimUrl((string)row[table.Columns[text]]);
			}
		}
	}

	private static string TrimUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return url;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (url.Length > 80 && url.IndexOf("//", StringComparison.OrdinalIgnoreCase) != -1)
		{
			int num = url.IndexOf("?", StringComparison.OrdinalIgnoreCase);
			if (num > 0)
			{
				stringBuilder.Append(url.Substring(0, num + 1));
				stringBuilder.Append("...");
			}
			else
			{
				stringBuilder.Append(url);
			}
		}
		else
		{
			stringBuilder.Append(url);
		}
		return stringBuilder.ToString();
	}

	internal static void LocalizeTime(DataTable table)
	{
		if (table == null)
		{
			return;
		}
		foreach (DataColumn column in table.Columns)
		{
			if (!column.DataType.Equals(typeof(DateTime)))
			{
				continue;
			}
			column.ReadOnly = false;
			foreach (DataRow row in table.Rows)
			{
				row[column] = ((DateTime)row[column]).ToLocalTime();
			}
			column.ReadOnly = true;
		}
	}
}
