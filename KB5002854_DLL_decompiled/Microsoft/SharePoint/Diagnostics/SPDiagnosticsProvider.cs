using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics;

[Guid("3E322B8A-078C-4df1-9196-002C4D4CAA46")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDiagnosticsProvider : SPDiagnosticsProviderJobDefinition, ILoggingProvider
{
	[Persisted]
	private byte m_RetentionPeriod = 7;

	private SqlSession m_SqlSession;

	private bool m_UpdateRetentionPolicy;

	[Persisted]
	private long m_MaxTotalSizeInBytes = 10000000000000L;

	private DateTime m_NextRunTime = DateTime.MinValue;

	public long MaxTotalSizeInBytes
	{
		get
		{
			return m_MaxTotalSizeInBytes;
		}
		set
		{
			m_MaxTotalSizeInBytes = value;
		}
	}

	internal SqlSession SqlSession
	{
		get
		{
			SqlSession sqlSession = m_SqlSession;
			if (sqlSession == null)
			{
				try
				{
					SPUsageApplicationProxy sPUsageApplicationProxy = SPUsageApplicationProxy.Default;
					if (sPUsageApplicationProxy != null && sPUsageApplicationProxy.UsageDataProcessor != null)
					{
						sqlSession = (m_SqlSession = sPUsageApplicationProxy.UsageApplication.UsageDatabase.SqlSession);
					}
				}
				catch
				{
				}
			}
			return sqlSession;
		}
	}

	public abstract string TableName { get; }

	public byte RetentionPeriod
	{
		get
		{
			return m_RetentionPeriod;
		}
		set
		{
			if (value <= 0 || value > 31)
			{
				throw new ArgumentOutOfRangeException("value", value, SPResource.GetString("ValueOutOfRange", "RetentionPeriod", 1, (byte)31));
			}
			if (m_RetentionPeriod != value)
			{
				m_UpdateRetentionPolicy = true;
				m_RetentionPeriod = value;
			}
		}
	}

	public abstract IList<SPColumnDefinition> Columns { get; }

	protected SPDiagnosticsProvider()
	{
	}

	protected SPDiagnosticsProvider(string title, string name, string schedule, SPService service, SPJobLockType lockType)
		: base(name, service, lockType)
	{
		base.Title = title;
		base.Schedule = SPSchedule.FromString(schedule);
		base.IsDisabled = true;
	}

	protected SPDiagnosticsProvider(string title, string name, string schedule, SPWebApplication webApplication, SPJobLockType lockType)
		: base(name, webApplication, null, lockType)
	{
		base.Title = title;
		base.Schedule = SPSchedule.FromString(schedule);
		base.IsDisabled = true;
	}

	public abstract void Sync();

	public DateTime GetLastSyncUtc(string machineName)
	{
		return GetLastSyncUtc(TableName, machineName);
	}

	public DateTime GetLastSyncUtc(string tableName, string machineName)
	{
		using SqlCommand sqlCommand = new SqlCommand("prc_GetLastUTCDate");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MinUTCDate", SqlDbType.DateTime);
		if (base.LockType == SPJobLockType.Job)
		{
			if ((base.Flags & 8) == 0)
			{
				DateTime dateTime = base.LastRunTime.ToUniversalTime();
				DateTime dateTime2 = DateTime.UtcNow.Subtract(TimeSpan.FromDays((int)RetentionPeriod));
				if (dateTime > dateTime2)
				{
					sqlParameter.Value = dateTime;
				}
				else
				{
					sqlParameter.Value = dateTime2;
				}
			}
			else
			{
				sqlParameter.Value = DateTime.UtcNow.Subtract(TimeSpan.FromSeconds(15.0));
			}
		}
		else
		{
			sqlParameter.Value = DateTime.UtcNow.Subtract(TimeSpan.FromDays((int)RetentionPeriod));
		}
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@MachineName", SqlDbType.NVarChar, SPConstants.ServerAddressMaxLength);
		sqlParameter2.Value = machineName;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@TypeName", SqlDbType.NVarChar, SPConstants.DisplayNameMaxLength);
		sqlParameter3.Value = tableName;
		sqlCommand.Parameters.Add(sqlParameter3);
		using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
		if (sqlDataReader.Read())
		{
			return sqlDataReader.GetDateTime(0);
		}
		return DateTime.UtcNow.AddDays(-1.0);
	}

	public void WriteDataRowToServer(DateTime logTime, string machineName, params object[] row)
	{
		WriteDataRowToServer(TableName, Columns, logTime, machineName, row);
	}

	internal void CreateIndex(string tableName, string indexName, IList<SPColumnDefinition> columns)
	{
		CreateIndex(tableName, indexName, columns, isClustered: false);
	}

	internal void CreateIndex(string tableName, string indexName, IList<SPColumnDefinition> columns, bool isClustered)
	{
		if (tableName == null)
		{
			throw new ArgumentNullException("tableName");
		}
		if (indexName == null)
		{
			throw new ArgumentNullException("indexName");
		}
		if (columns == null)
		{
			throw new ArgumentNullException("columns");
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.prc_EnsureIndexHelper";
		sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 128)).Value = tableName;
		sqlCommand.Parameters.Add(new SqlParameter("@IndexName", SqlDbType.NVarChar)).Value = indexName;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPColumnDefinition column in columns)
		{
			stringBuilder.Append(column.Name);
			if (column.IndexInASC)
			{
				stringBuilder.Append(" ASC,");
			}
			else
			{
				stringBuilder.Append(" DESC,");
			}
		}
		sqlCommand.Parameters.Add(new SqlParameter("@Columns", SqlDbType.NVarChar, 3000)).Value = stringBuilder.ToString();
		if (isClustered)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@Clustered", SqlDbType.Bit)).Value = 1;
		}
		ULS.SendTraceTag(1802057777u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Create Index for Usage Report with name ({0}) columns ({1}).", indexName, stringBuilder.ToString());
		try
		{
			if (SqlSession != null)
			{
				SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(1802057778u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create Index failed with {0}.", ex.Message);
		}
	}

	public static void ProvisionAll(SPFarm farm)
	{
		EnsureDefaultProviders(farm);
	}

	public static void EnableAll(SPFarm farm)
	{
		EnsureDefaultProviders(farm);
		SetAllEnabled(farm, enabled: true);
	}

	public static void EnableProvider<TProvider>(SPFarm farm) where TProvider : SPDiagnosticsProvider
	{
		if (farm == null)
		{
			throw new ArgumentNullException("farm");
		}
		SPPersistedTypeCollection sPPersistedTypeCollection = new SPPersistedTypeCollection(farm, typeof(SPDiagnosticsProvider));
		foreach (SPDiagnosticsProvider item in sPPersistedTypeCollection)
		{
			if (item is TProvider)
			{
				item.IsDisabled = false;
				item.Update();
			}
		}
	}

	public static void DisableProvider<TProvider>(SPFarm farm) where TProvider : SPDiagnosticsProvider
	{
		if (farm == null)
		{
			throw new ArgumentNullException("farm");
		}
		SPPersistedTypeCollection sPPersistedTypeCollection = new SPPersistedTypeCollection(farm, typeof(SPDiagnosticsProvider));
		foreach (SPDiagnosticsProvider item in sPPersistedTypeCollection)
		{
			if (item is TProvider)
			{
				item.IsDisabled = true;
				item.Update();
			}
		}
	}

	public static void DisableAll(SPFarm farm)
	{
		SetAllEnabled(farm, enabled: false);
	}

	public override void Execute(Guid targetInstanceId)
	{
		if (SqlSession != null)
		{
			if (DateTime.Now > m_NextRunTime)
			{
				Sync();
				return;
			}
			ULS.SendTraceTag(1718448184u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "The {0} will not execute because a database full error was encountered in the last hour.  Clear or archive the usage database.  Data collection will resume at {1}.", Name, m_NextRunTime);
		}
	}

	public override void Delete()
	{
		base.Delete();
		Unprovision();
	}

	public override void Update()
	{
		if (!base.WasCreated)
		{
			try
			{
				Ensure();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19673569u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error ensuring Diagnostics Provider {0} : {1}", TableName, ex);
			}
		}
		if (m_UpdateRetentionPolicy && !base.WasCreated)
		{
			UpdateRetentionPeriod();
			m_UpdateRetentionPolicy = false;
		}
		base.Update();
	}

	private void EnsureDataStore()
	{
		CreateTable(TableName, Columns);
		OnProvisioning();
	}

	internal static void EnsureDiagnosticsProviders()
	{
		SPUsageManager local = SPUsageManager.Local;
		if (!(local != null) || !(local.Farm != null) || local.Farm.DiagnosticsProviders == null)
		{
			return;
		}
		foreach (SPDiagnosticsProvider diagnosticsProvider in local.Farm.DiagnosticsProviders)
		{
			try
			{
				if (diagnosticsProvider != null)
				{
					diagnosticsProvider.Ensure();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19673570u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error ensuring Diagnostics Provider {0} : {1}", diagnosticsProvider.TableName, ex);
			}
		}
	}

	public override void Unprovision()
	{
		OnUnprovisioning();
		DropTable(TableName);
	}

	private static void EnsureDefaultProviders(SPFarm farm)
	{
		if (farm == null)
		{
			throw new ArgumentNullException("farm");
		}
		SPTimerService timerService = farm.TimerService;
		new SPDiagnosticsEventLogProvider(timerService).Update(ensure: true);
		new SPDiagnosticsSqlDmvProvider(timerService).Update(ensure: true);
		new SPWebFrontEndDiagnosticsPerformanceCounterProvider(timerService).Update(ensure: true);
		new SPDiagnosticsSqlMemoryProvider(timerService).Update(ensure: true);
		new SPDiagnosticsULSProvider(timerService).Update(ensure: true);
		new SPDatabaseServerDiagnosticsPerformanceCounterProvider(timerService).Update(ensure: true);
		new SPDatabaseIOSqlDiagnosticsProvider(timerService).Update(ensure: true);
		new SPSiteSizeDiagnosticProvider(timerService).Update(ensure: true);
		new SPIOIntensiveQueryDiagnosticProvider(timerService).Update(ensure: true);
		new SPSqlDeadlockDiagnosticProvider(timerService).Update(ensure: true);
		new SPSqlBlockingReportDiagnosticProvider(timerService).Update(ensure: true);
		new SPDiagnosticsBlockingQueryProvider(timerService).Update(ensure: true);
		SPDiagnosticsMetricsProvider sPDiagnosticsMetricsProvider = new SPDiagnosticsMetricsProvider(timerService);
		sPDiagnosticsMetricsProvider.IsDisabled = false;
		sPDiagnosticsMetricsProvider.Update(ensure: true);
		SPDiagnosticsXEventQueryDataProvider sPDiagnosticsXEventQueryDataProvider = new SPDiagnosticsXEventQueryDataProvider(timerService);
		sPDiagnosticsXEventQueryDataProvider.IsDisabled = false;
		sPDiagnosticsXEventQueryDataProvider.Update(ensure: true);
		EnsureDefaultOverrideProviders(farm);
	}

	private static void EnsureDefaultOverrideProviders(SPFarm farm)
	{
		string[] array = farm.InitializationSettings.GetValueOrDefault("DiagnosticProviderJobOverrideAssemblies", string.Empty).Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				Assembly assembly = Assembly.Load(text);
				Type[] types = assembly.GetTypes();
				foreach (Type type in types)
				{
					if (!type.IsSubclassOf(typeof(SPDiagnosticsProvider)) || type.IsAbstract)
					{
						continue;
					}
					bool flag = false;
					foreach (SPDiagnosticsProvider diagnosticsProvider in farm.DiagnosticsProviders)
					{
						if (type == diagnosticsProvider.GetType())
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						continue;
					}
					Type[] types2 = new Type[1] { typeof(SPService) };
					Type[] types3 = new Type[1] { typeof(SPWebApplication) };
					bool flag2 = true;
					ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, types2, null);
					if (constructor == null)
					{
						flag2 = false;
						constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, types3, null);
					}
					if (constructor == null)
					{
						continue;
					}
					if (flag2)
					{
						object[] parameters = new object[1] { farm.TimerService };
						SPDiagnosticsProvider sPDiagnosticsProvider = constructor.Invoke(parameters) as SPDiagnosticsProvider;
						sPDiagnosticsProvider.Update(ensure: true);
						continue;
					}
					SPWebApplicationCollection webApplications = SPWebService.ContentService.WebApplications;
					foreach (SPWebApplication item in webApplications)
					{
						object[] parameters2 = new object[1] { item };
						SPDiagnosticsProvider sPDiagnosticsProvider2 = constructor.Invoke(parameters2) as SPDiagnosticsProvider;
						sPDiagnosticsProvider2.Update(ensure: true);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6878608u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "The override diagnostic provider job assembly [{0}] contained in unattend.txt could not be loaded: {1}", text, ex);
			}
		}
	}

	private static void SetAllEnabled(SPFarm farm, bool enabled)
	{
		if (farm == null)
		{
			throw new ArgumentNullException("farm");
		}
		SPPersistedTypeCollection sPPersistedTypeCollection = new SPPersistedTypeCollection(farm, typeof(SPDiagnosticsProvider));
		foreach (SPDiagnosticsProvider item in sPPersistedTypeCollection)
		{
			if (!(item is SPDatabaseServerDiagnosticsPerformanceCounterProvider))
			{
				item.IsDisabled = !enabled;
				item.Update();
			}
		}
	}

	protected virtual void Ensure()
	{
		EnsureDataStore();
	}

	private void UpdateRetentionPeriod()
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetStoredProcedure("dbo.proc_AlterRetentionForType");
		sPSqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = TableName;
		sPSqlCommand.Parameters.Add(new SqlParameter("@RetentionPeriod", SqlDbType.TinyInt)).Value = RetentionPeriod;
		SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	private static bool TypeIsVariable(SqlDbType type)
	{
		return type.ToString().ToUpperInvariant().Contains("VAR");
	}

	public virtual void OnProvisioning()
	{
	}

	public virtual void OnUnprovisioning()
	{
	}

	public virtual int ExecuteNonQuery(SqlCommand command)
	{
		if (SqlSession == null)
		{
			throw new InvalidOperationException(SPResource.GetString("SPUsageApplicationNotFoundExceptionMessage"));
		}
		return SqlSession.ExecuteNonQuery(command);
	}

	public virtual SqlDataReader ExecuteReader(SqlCommand command)
	{
		if (SqlSession == null)
		{
			throw new InvalidOperationException(SPResource.GetString("SPUsageApplicationNotFoundExceptionMessage"));
		}
		return SqlSession.ExecuteReader(command);
	}

	public virtual void CreateTable(string tableName, IList<SPColumnDefinition> columnDefs)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetStoredProcedure("dbo.prc_CreateObjectsHelper");
		sPSqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = tableName;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPColumnDefinition columnDef in columnDefs)
		{
			stringBuilder.AppendFormat("{0} {1} , ", columnDef.Name, columnDef.TypeName);
		}
		sPSqlCommand.Parameters.Add(new SqlParameter("@Columns", SqlDbType.NVarChar, 3800)).Value = stringBuilder.ToString();
		sPSqlCommand.Parameters.Add(new SqlParameter("@RetentionPeriod", SqlDbType.TinyInt)).Value = RetentionPeriod;
		if (MaxTotalSizeInBytes > 0)
		{
			sPSqlCommand.Parameters.Add(new SqlParameter("@MaxTotalBytes", SqlDbType.BigInt)).Value = MaxTotalSizeInBytes;
		}
		SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	public virtual void DropTable(string tableName)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetStoredProcedure("dbo.prc_CleanObjectsHelper");
		sPSqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = tableName;
		SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	protected void CreateHelperTable(string name, IList<SPColumnDefinition> columnDefs)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		if (TableExists(name))
		{
			return;
		}
		sPSqlCommand.SetQuery("CREATE TABLE [dbo].[");
		sPSqlCommand.AppendQuery(name);
		sPSqlCommand.AppendQuery("] (");
		int num = 0;
		foreach (SPColumnDefinition columnDef in columnDefs)
		{
			sPSqlCommand.AppendQuery(columnDef.Name);
			sPSqlCommand.AppendQuery(" ");
			sPSqlCommand.AppendQuery(columnDef.TypeName);
			if (++num < columnDefs.Count)
			{
				sPSqlCommand.AppendQuery(", ");
			}
		}
		sPSqlCommand.AppendQuery(") ");
		SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal void CreateHelperIndex(string tableName, string indexName, IList<SPColumnDefinition> columns, bool isClustered)
	{
		if (tableName == null)
		{
			throw new ArgumentNullException("tableName");
		}
		if (indexName == null)
		{
			throw new ArgumentNullException("indexName");
		}
		if (columns == null)
		{
			throw new ArgumentNullException("columns");
		}
		if (columns.Count <= 0)
		{
			throw new ArgumentOutOfRangeException("columns");
		}
		if (!TableExists(tableName))
		{
			ULS.SendTraceTag(9192418u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Usage table ({0}) does not exist.", tableName);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPColumnDefinition column in columns)
		{
			stringBuilder.Append(column.Name);
			if (column.IndexInASC)
			{
				stringBuilder.Append(" ASC,");
			}
			else
			{
				stringBuilder.Append(" DESC,");
			}
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		string commandText = string.Format(CultureInfo.InvariantCulture, "\r\nDECLARE @SQL nvarchar(MAX)\r\nSET @SQL = [dbo].[fn_EnsureIndexHelper]('{0}', '{1}', '{2}', {3})\r\nEXEC sp_executesql @SQL\r\n", tableName, indexName, stringBuilder.ToString(), isClustered ? "1" : "0");
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = commandText;
		ULS.SendTraceTag(9192419u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Create Index for Usage table ({0}) with name ({1}) columns ({2}).", tableName, indexName, stringBuilder.ToString());
		try
		{
			if (SqlSession != null)
			{
				SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(9192448u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create Index failed with {0}.", ex.Message);
		}
	}

	protected void DropHelperTable(string tableName)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetQuery(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[{0}]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) DROP TABLE [dbo].[{0}]", new object[1] { tableName }));
		SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	protected void CreateStoredProcedure(string name, IList<SqlParameter> parameters, string body)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		if (!StoredProcedureExists(name))
		{
			sPSqlCommand.SetQuery("CREATE");
		}
		else
		{
			sPSqlCommand.SetQuery("ALTER");
		}
		sPSqlCommand.AppendQuery(" PROCEDURE [dbo].[");
		sPSqlCommand.AppendQuery(name);
		sPSqlCommand.AppendQuery("]");
		sPSqlCommand.AppendQuery(" (");
		int num = 0;
		foreach (SqlParameter parameter in parameters)
		{
			sPSqlCommand.AppendQuery(GenerateParameterDefinition(parameter));
			if (++num < parameters.Count)
			{
				sPSqlCommand.AppendQuery(", ");
			}
		}
		sPSqlCommand.AppendQuery(") ");
		sPSqlCommand.AppendQuery(body);
		SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	protected void DropStoredProcedure(string storedProcedureName)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetQuery(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sysobjects WHERE name = '{0}' AND type = 'P') DROP PROCEDURE [dbo].[{0}]", new object[1] { storedProcedureName }));
		SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	public virtual void WriteDataRowToServer(string tableName, IList<SPColumnDefinition> columns, DateTime logTime, string machineName, params object[] row)
	{
		using SqlCommand sqlCommand = new SqlCommand("prc_Insert" + tableName);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@LogTime", SqlDbType.DateTime);
		sqlParameter.Value = logTime;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@MachineName", SqlDbType.NVarChar, SPConstants.ServerAddressMaxLength);
		sqlParameter2.Value = machineName;
		sqlCommand.Parameters.Add(sqlParameter2);
		for (int i = 0; i < columns.Count; i++)
		{
			SqlParameter sqlParameter3 = new SqlParameter("@" + columns[i].Name, row[i]);
			sqlParameter3.SqlDbType = columns[i].Type;
			sqlCommand.Parameters.Add(sqlParameter3);
		}
		try
		{
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 1105)
			{
				m_NextRunTime = DateTime.Now.AddHours(1.0);
				throw;
			}
		}
	}

	private bool TableExists(string storedProcedureName)
	{
		return HelperObjectExists(storedProcedureName, 'U');
	}

	private bool StoredProcedureExists(string storedProcedureName)
	{
		return HelperObjectExists(storedProcedureName, 'P');
	}

	private bool HelperObjectExists(string objectName, char objectType)
	{
		return DatabaseObjectExists(objectName, objectType, SqlSession);
	}

	internal static bool DatabaseObjectExists(string objectName, char objectType, SqlSession session)
	{
		bool result = false;
		using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
		{
			sPSqlCommand.SetQuery(string.Format(CultureInfo.InvariantCulture, "SELECT COUNT(*) FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[{0}]') AND type in (N'{1}')", new object[2] { objectName, objectType }));
			using SqlDataReader sqlDataReader = session.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.Read() && sqlDataReader.GetInt32(0) > 0)
			{
				result = true;
			}
		}
		return result;
	}

	private static string GenerateParameterDefinition(SqlParameter parameter)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("@{0} ", parameter.ParameterName);
		stringBuilder.AppendFormat("{0} ", parameter.SqlDbType.ToString().ToLowerInvariant());
		if (parameter.Size != 0)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "({0}) ", new object[1] { parameter.Size });
		}
		if (parameter.Direction == ParameterDirection.Output)
		{
			stringBuilder.Append("OUTPUT ");
		}
		if (parameter.IsNullable)
		{
			stringBuilder.Append(" = NULL ");
		}
		return stringBuilder.ToString();
	}
}
