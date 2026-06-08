using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics;

[Guid("06B10257-9F4B-43b9-84B8-1EC26320EECD")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDiagnosticsSqlProvider : SPDiagnosticsProvider
{
	private int? m_LastExecutionTimeIndex = -1;

	private static string s_LastExecutionTimeUTCConversionQueryPrefix = "            \r\nDECLARE @LastExecutionTime datetime;\r\nSET @LastExecutionTime = \r\n\tDATEADD(HOUR, DATEDIFF(HOUR, GetUTCDate(), GetDate()), @LastExecutionTimeUTC);\r\n";

	protected abstract string Query { get; }

	private int? LastExecutionTimeIndex
	{
		get
		{
			if (!m_LastExecutionTimeIndex.HasValue)
			{
				int num = 0;
				foreach (SPColumnDefinition column in Columns)
				{
					if (column.Name.Equals("Last_Execution_Time", StringComparison.OrdinalIgnoreCase))
					{
						m_LastExecutionTimeIndex = num;
						break;
					}
					num++;
				}
				if (!m_LastExecutionTimeIndex.HasValue)
				{
					m_LastExecutionTimeIndex = -2;
				}
			}
			return m_LastExecutionTimeIndex;
		}
	}

	public virtual bool RunOnLocalSQL => true;

	public virtual bool RunOnAzureSql => false;

	public virtual bool PerDatabaseInstanceAzureSql => false;

	public virtual bool PerDatabaseInstanceLocalSql => true;

	protected SPDiagnosticsSqlProvider()
	{
	}

	protected SPDiagnosticsSqlProvider(string displayTitle, string name, string schedule, SPService service)
		: base(displayTitle, name, schedule, service, SPJobLockType.Job)
	{
	}

	public override void Sync()
	{
		foreach (SPDatabaseServiceInstance instance in base.Farm.Services.GetValue<SPDatabaseService>().Instances)
		{
			if (!EnabledForSqlType(instance.Server.IsSqlAzure))
			{
				continue;
			}
			if (PerDatabaseInstance(instance.Server.IsSqlAzure))
			{
				ULS.SendTraceTag(942963043u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.VerboseEx, "SPDiagnosticsSqlProvider: Sync() for sql instance {0}", instance.NormalizedDataSource);
				try
				{
					CollectData(instance.GetMasterSession(), instance.NormalizedDataSource);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(942963046u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "SPDiagnosticsSqlProvider: Sync() failed. {0}", ex.Message);
				}
				continue;
			}
			ULS.SendTraceTag(3540934u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.VerboseEx, "SPDiagnosticsSqlProvider: Sync() per database for sql instance {0}", instance.NormalizedDataSource);
			foreach (SPDatabase database in instance.Databases)
			{
				try
				{
					CollectData(database.SqlSession, instance.NormalizedDataSource + ":" + database.Name);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(3540935u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "SPDiagnosticsSqlProvider: Sync() failed {0} for database {1}", ex2.Message, database);
				}
			}
		}
	}

	protected override void Validate()
	{
		base.Validate();
	}

	private void CollectData(SqlSession session, string serverName)
	{
		using SPBulkUsageDBProcessor sPBulkUsageDBProcessor = new SPBulkUsageDBProcessor(TableName, base.SqlSession);
		using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
		{
			sPSqlCommand.SetQuery(s_LastExecutionTimeUTCConversionQueryPrefix);
			sPSqlCommand.AppendQuery(Query);
			sPSqlCommand.Parameters.AddWithValue("@LastExecutionTimeUTC", GetLastSyncUtc(serverName));
			using SqlDataReader sqlDataReader = session.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader.HasRows)
			{
				DateTime logTime = DateTime.UtcNow;
				object[] array = new object[Columns.Count];
				while (sqlDataReader.Read())
				{
					for (int i = 0; i < sqlDataReader.FieldCount; i++)
					{
						if (i == LastExecutionTimeIndex)
						{
							logTime = sqlDataReader.GetDateTime(i);
						}
						else
						{
							array[i] = sqlDataReader.GetValue(i);
						}
					}
					sPBulkUsageDBProcessor.WriteToCache(logTime, Columns, serverName, array);
				}
			}
		}
		sPBulkUsageDBProcessor.SubmitCacheDataToDatabase();
	}

	private bool PerDatabaseInstance(bool IsSqlAzure)
	{
		if (!IsSqlAzure)
		{
			return PerDatabaseInstanceLocalSql;
		}
		return PerDatabaseInstanceAzureSql;
	}

	private bool EnabledForSqlType(bool IsSqlAzure)
	{
		if (!IsSqlAzure)
		{
			return RunOnLocalSQL;
		}
		return RunOnAzureSql;
	}
}
