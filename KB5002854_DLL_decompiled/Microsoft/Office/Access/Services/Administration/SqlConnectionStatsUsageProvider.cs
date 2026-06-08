using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.Administration;

internal class SqlConnectionStatsUsageProvider : SPUsageProvider
{
	private const string UsageTableName = "SqlConnectionStats";

	private readonly Lazy<List<SPColumnDefinition>> m_columns;

	public override string TableName => "SqlConnectionStats";

	public override IList<SPColumnDefinition> Columns => m_columns.Value;

	public override string Description => StringManager.GetString(StringManager.StringId.Description_SqlConnectionStatsUsageProvider);

	public override string DisplayName => StringManager.GetString(StringManager.StringId.Title_SqlConnectionStatsUsageProvider);

	public override Type UsageEntryType => typeof(SqlConnectionStatsEntry);

	public SqlConnectionStatsUsageProvider()
	{
		m_columns = new Lazy<List<SPColumnDefinition>>(GetColumns);
	}

	public SqlConnectionStatsUsageProvider(SPFarm farm)
		: base(farm)
	{
		m_columns = new Lazy<List<SPColumnDefinition>>(GetColumns);
	}

	private static List<SPColumnDefinition> GetColumns()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		List<SPColumnDefinition> list = new List<SPColumnDefinition>();
		list.Add(new SPColumnDefinition("ServerId", SqlDbType.NVarChar, 128));
		list.Add(new SPColumnDefinition("ServerName", SqlDbType.NVarChar, 128));
		list.Add(new SPColumnDefinition("database_name", SqlDbType.NVarChar, 128));
		list.Add(new SPColumnDefinition("start_time", SqlDbType.DateTime2));
		list.Add(new SPColumnDefinition("end_time", SqlDbType.DateTime2));
		list.Add(new SPColumnDefinition("success_count", SqlDbType.Int));
		list.Add(new SPColumnDefinition("total_failure_count", SqlDbType.Int));
		list.Add(new SPColumnDefinition("connection_failure_count", SqlDbType.Int));
		list.Add(new SPColumnDefinition("terminated_connection_count", SqlDbType.Int));
		list.Add(new SPColumnDefinition("throttled_connection_count", SqlDbType.Int));
		return list;
	}

	public static void WriteUsageEntry(Guid serverId, string serverName, string databaseName, DateTime startTime, DateTime endTime, int successCount, int totalFailureCount, int connectionFailureCount, int terminatedConnectionCount, int throttledConnectionCount)
	{
		SPUsageManager local = SPUsageManager.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			SqlConnectionStatsEntry sqlConnectionStatsEntry = new SqlConnectionStatsEntry();
			sqlConnectionStatsEntry.ServerId = serverId.ToString();
			sqlConnectionStatsEntry.ServerName = serverName;
			sqlConnectionStatsEntry.DatabaseName = databaseName;
			sqlConnectionStatsEntry.StartTime = startTime;
			sqlConnectionStatsEntry.EndTime = endTime;
			sqlConnectionStatsEntry.SuccessCount = successCount;
			sqlConnectionStatsEntry.TotalFailureCount = totalFailureCount;
			sqlConnectionStatsEntry.ConnectionFailureCount = connectionFailureCount;
			sqlConnectionStatsEntry.TerminatedConnectionCount = terminatedConnectionCount;
			sqlConnectionStatsEntry.ThrottledConnectionCount = throttledConnectionCount;
			SqlConnectionStatsEntry sqlConnectionStatsEntry2 = sqlConnectionStatsEntry;
			if (!local.LogUsage((SPUsageEntry)(object)sqlConnectionStatsEntry2))
			{
				ULS.SendTraceTag(2883716u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SQLConnectionStatsUsageProvider: Writing usage log failed.");
			}
		}
	}

	public static void Register()
	{
		ULS.SendTraceTag(2883717u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Enabling SqlConnectionStatsUsageProvider");
		SqlConnectionStatsUsageProvider local = SPUsageDefinition.GetLocal<SqlConnectionStatsUsageProvider>();
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			((SPUsageDefinition)local).Enabled = true;
			((SPPersistedObject)local).Update();
			ULS.SendTraceTag(2883718u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "SqlConnectionStatsUsageProvider succesfully enabled");
		}
		else
		{
			ULS.SendTraceTag(2883719u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "SqlConnectionStatsUsageProvider instance could not be found. Usage Provider could not be enabled.");
		}
	}

	public override SPUsageEntry ParseLogFileEntry(object[] values)
	{
		return (SPUsageEntry)(object)new SqlConnectionStatsEntry(values);
	}
}
