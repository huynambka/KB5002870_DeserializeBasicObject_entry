using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUsageDataProcessor
{
	private const int InitialBackOff = 500;

	private const int MaxTries = 8;

	private SPUsageApplication m_UsageApplication;

	private SqlSession m_SqlSession;

	internal string DatabaseConnectionString
	{
		get
		{
			if (m_UsageApplication == null || m_UsageApplication.UsageDatabase == null)
			{
				return null;
			}
			return m_UsageApplication.UsageDatabase.DatabaseConnectionString;
		}
	}

	internal SqlSession SqlSession
	{
		get
		{
			SqlSession sqlSession = m_SqlSession;
			if (sqlSession == null && m_UsageApplication != null && m_UsageApplication.UsageDatabase != null)
			{
				sqlSession = (m_SqlSession = m_UsageApplication.UsageDatabase.SqlSession);
			}
			return sqlSession;
		}
	}

	internal SPUsageDataProcessor(SPUsageApplication usageApplication)
	{
		if (null == usageApplication)
		{
			throw new ArgumentNullException("usageApplication");
		}
		m_UsageApplication = usageApplication;
	}

	internal void ProcessImportData()
	{
		if (!m_UsageApplication.LoggingEnabled)
		{
			ULS.SendTraceTag(943009899u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Skipping usage data processing because usage logging is disabled.");
			return;
		}
		SPUsageManager local = SPUsageManager.Local;
		if (null == local)
		{
			ULS.SendTraceTag(943009900u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to get registered usage types because SPUsageManager.Local == null.");
			throw new InvalidOperationException(SPResource.GetString("SPUsageManagerNotFoundExceptionMessage"));
		}
		foreach (SPUsageDefinition registeredUsageDefinition in local.RegisteredUsageDefinitions)
		{
			if (!registeredUsageDefinition.Enabled)
			{
				ULS.SendTraceTag(943009901u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Skipping usage processing because usage definition '{0}' is disabled.", registeredUsageDefinition.TypeName);
				continue;
			}
			ULS.SendTraceTag(943009902u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Calling ProcessData method for usage definition '{0}'.", registeredUsageDefinition.TypeName);
			try
			{
				registeredUsageDefinition.ProcessData();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943023668u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Call to ProcessData method failed for usage definition '{0}'. Error Message: '{1}'", registeredUsageDefinition.TypeName, ex.ToString());
				ULSEvent.eventWSSUsageWarning_ss.Send("The Usage Data Processing timer job failed. You can rerun this job using the Timer Job Status page in the SharePoint Central Administration site.");
			}
			ULS.SendTraceTag(943009904u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Called ProcessData method for usage definition '{0}'.", registeredUsageDefinition.TypeName);
		}
	}

	internal void TruncateUsageData()
	{
		if (!m_UsageApplication.LoggingEnabled)
		{
			ULS.SendTraceTag(943009905u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Skipping usage data expiration because usage logging is disabled.");
			return;
		}
		SPUsageManager local = SPUsageManager.Local;
		if (null == local)
		{
			ULS.SendTraceTag(943009906u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to get registered usage types because SPUsageManager.Local == null.");
			throw new InvalidOperationException(SPResource.GetString("SPUsageManagerNotFoundExceptionMessage"));
		}
		foreach (SPUsageDefinition registeredUsageDefinition in local.RegisteredUsageDefinitions)
		{
			if (!registeredUsageDefinition.Enabled)
			{
				ULS.SendTraceTag(943009907u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Skipping usage expiration because usage definition '{0}' is disabled.", registeredUsageDefinition.TypeName);
				continue;
			}
			ULS.SendTraceTag(943009908u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Calling TruncateData method for usage definition '{0}'.", registeredUsageDefinition.TypeName);
			try
			{
				registeredUsageDefinition.TruncateData();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943023669u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Call to TruncateData method failed for usage definition '{0}'. Error Message: '{1}'", registeredUsageDefinition.TypeName, ex.ToString());
			}
			ULS.SendTraceTag(943009910u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Called TruncateData method for usage definition '{0}'.", registeredUsageDefinition.TypeName);
		}
	}

	internal void InstallProvider(SPUsageProvider provider)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		if (string.IsNullOrEmpty(provider.TableName))
		{
			throw new ArgumentNullException("provider.TableName");
		}
		if (provider.Columns == null || provider.Columns.Count == 0)
		{
			throw new ArgumentNullException("provider.Columns");
		}
		ULS.SendTraceTag(943023670u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Beging deployment of usage definition '{0}'.", provider.TypeName);
		List<SPColumnDefinition> list = new List<SPColumnDefinition>();
		list.Add(new SPColumnDefinition("FarmId", SqlDbType.UniqueIdentifier));
		list.Add(new SPColumnDefinition("SiteSubscriptionId", SqlDbType.UniqueIdentifier));
		list.Add(new SPColumnDefinition("UserLogin", SqlDbType.NVarChar, 300));
		list.Add(new SPColumnDefinition("CorrelationId", SqlDbType.UniqueIdentifier));
		list.AddRange(provider.Columns);
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandText = "prc_CreateObjectsHelper";
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = provider.TableName;
			sqlCommand.Parameters.Add(new SqlParameter("@Columns", SqlDbType.NVarChar, 3800)).Value = SPUsageDatabaseSchema.FormatTableColumns(list);
			sqlCommand.Parameters.Add(new SqlParameter("@RetentionPeriod", SqlDbType.TinyInt)).Value = provider.RetentionPeriod;
			sqlCommand.Parameters.Add(new SqlParameter("@MaxTotalBytes", SqlDbType.BigInt)).Value = provider.MaxTotalSizeInBytes;
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		ULS.SendTraceTag(943023671u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended deployment of usage definition '{0}'.", provider.TypeName);
	}

	public void BulkWriteEntries(SPUsageProvider provider, IEnumerator<SPUsageEntry> usageEntries)
	{
		using SPUsageProviderBulkProcessor sPUsageProviderBulkProcessor = new SPUsageProviderBulkProcessor(provider, SqlSession);
		sPUsageProviderBulkProcessor.WriteData(usageEntries);
	}

	public void WriteEntry(SPUsageProvider provider, SPUsageEntry usageEntry)
	{
		if (!(usageEntry is ISerializableUsageEntry serializableUsageEntry))
		{
			return;
		}
		SPKeyValuePairSerializationInfo sPKeyValuePairSerializationInfo = new SPKeyValuePairSerializationInfo();
		serializableUsageEntry.GetObjectData(sPKeyValuePairSerializationInfo);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "prc_Insert" + provider.TableName;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@FarmId", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = usageEntry.FarmId;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@SiteSubscriptionId", SqlDbType.UniqueIdentifier);
		sqlParameter2.Value = usageEntry.SiteSubscriptionId;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@UserLogin", SqlDbType.NVarChar, 300);
		sqlParameter3.Value = SPUsageDatabaseSchema.GetTrimmedValue(usageEntry.User, 300);
		sqlCommand.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@CorrelationId", SqlDbType.UniqueIdentifier);
		sqlParameter4.Value = usageEntry.CorrelationId;
		sqlCommand.Parameters.Add(sqlParameter4);
		SqlParameter sqlParameter5 = new SqlParameter("@LogTime", SqlDbType.DateTime);
		sqlParameter5.Value = usageEntry.TimestampUtc;
		sqlCommand.Parameters.Add(sqlParameter5);
		SqlParameter sqlParameter6 = new SqlParameter("@MachineName", SqlDbType.NVarChar, 128);
		sqlParameter6.Value = SPUsageDatabaseSchema.GetTrimmedValue(usageEntry.MachineName, 128);
		sqlCommand.Parameters.Add(sqlParameter6);
		for (int i = 0; i < provider.Columns.Count; i++)
		{
			SqlParameter sqlParameter7 = new SqlParameter("@" + provider.Columns[i].Name, provider.Columns[i].Type);
			if (sqlParameter7.SqlDbType == SqlDbType.NVarChar)
			{
				sqlParameter7.Size = provider.Columns[i].Size;
				sqlParameter7.Value = SPUsageDatabaseSchema.GetTrimmedValue(sPKeyValuePairSerializationInfo.GetRawValue(provider.Columns[i].Name) as string, provider.Columns[i].Size);
			}
			else
			{
				sqlParameter7.Value = sPKeyValuePairSerializationInfo.GetRawValue(provider.Columns[i].Name);
			}
			sqlCommand.Parameters.Add(sqlParameter7);
		}
		ULS.SendTraceTag(1680894070u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Inserting Usage entry to database of type {0} with correlationID {1}", provider.Name, usageEntry.CorrelationId);
		SqlSession.ExecuteNonQuery(sqlCommand);
		ULS.SendTraceTag(1680894071u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Finished inserting Usage entry to database of type {0} with correlationID {1}", provider.Name, usageEntry.CorrelationId);
	}

	internal void UpdateRetentionPolicy(SPUsageProvider provider)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		ULS.SendTraceTag(1630876025u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Updating retention policy for provider '{0}'...", provider.Description);
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandText = "dbo.proc_AlterRetentionForType";
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = provider.TableName;
			sqlCommand.Parameters.Add(new SqlParameter("@RetentionPeriod", SqlDbType.TinyInt)).Value = provider.RetentionPeriod;
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		ULS.SendTraceTag(1630876026u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Updated retention policy for provider '{0}'.", provider.Description);
	}
}
