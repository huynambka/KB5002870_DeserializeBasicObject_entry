using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C11 RID: 3089
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPUsageDataProcessor
	{
		// Token: 0x06008546 RID: 34118 RVA: 0x003B5A99 File Offset: 0x003B3C99
		internal SPUsageDataProcessor(SPUsageApplication usageApplication)
		{
			if (null == usageApplication)
			{
				throw new ArgumentNullException("usageApplication");
			}
			this.m_UsageApplication = usageApplication;
		}

		// Token: 0x170027B2 RID: 10162
		// (get) Token: 0x06008547 RID: 34119 RVA: 0x003B5ABC File Offset: 0x003B3CBC
		internal string DatabaseConnectionString
		{
			get
			{
				if (this.m_UsageApplication == null || this.m_UsageApplication.UsageDatabase == null)
				{
					return null;
				}
				return this.m_UsageApplication.UsageDatabase.DatabaseConnectionString;
			}
		}

		// Token: 0x170027B3 RID: 10163
		// (get) Token: 0x06008548 RID: 34120 RVA: 0x003B5AF4 File Offset: 0x003B3CF4
		internal SqlSession SqlSession
		{
			get
			{
				SqlSession sqlSession = this.m_SqlSession;
				if (sqlSession == null && this.m_UsageApplication != null && this.m_UsageApplication.UsageDatabase != null)
				{
					sqlSession = (this.m_SqlSession = this.m_UsageApplication.UsageDatabase.SqlSession);
				}
				return sqlSession;
			}
		}

		// Token: 0x06008549 RID: 34121 RVA: 0x003B5B48 File Offset: 0x003B3D48
		internal void ProcessImportData()
		{
			if (!this.m_UsageApplication.LoggingEnabled)
			{
				ULS.SendTraceTag(943009899U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Skipping usage data processing because usage logging is disabled.");
				return;
			}
			SPUsageManager local = SPUsageManager.Local;
			if (null == local)
			{
				ULS.SendTraceTag(943009900U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to get registered usage types because SPUsageManager.Local == null.");
				throw new InvalidOperationException(SPResource.GetString("SPUsageManagerNotFoundExceptionMessage", new object[0]));
			}
			foreach (SPUsageDefinition spusageDefinition in local.RegisteredUsageDefinitions)
			{
				if (!spusageDefinition.Enabled)
				{
					ULS.SendTraceTag(943009901U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Skipping usage processing because usage definition '{0}' is disabled.", new object[] { spusageDefinition.TypeName });
				}
				else
				{
					ULS.SendTraceTag(943009902U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Calling ProcessData method for usage definition '{0}'.", new object[] { spusageDefinition.TypeName });
					try
					{
						spusageDefinition.ProcessData();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943023668U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Call to ProcessData method failed for usage definition '{0}'. Error Message: '{1}'", new object[]
						{
							spusageDefinition.TypeName,
							ex.ToString()
						});
						ULSEvent.eventWSSUsageWarning_ss.Send("The Usage Data Processing timer job failed. You can rerun this job using the Timer Job Status page in the SharePoint Central Administration site.");
					}
					ULS.SendTraceTag(943009904U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Called ProcessData method for usage definition '{0}'.", new object[] { spusageDefinition.TypeName });
				}
			}
		}

		// Token: 0x0600854A RID: 34122 RVA: 0x003B5CD8 File Offset: 0x003B3ED8
		internal void TruncateUsageData()
		{
			if (!this.m_UsageApplication.LoggingEnabled)
			{
				ULS.SendTraceTag(943009905U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Skipping usage data expiration because usage logging is disabled.");
				return;
			}
			SPUsageManager local = SPUsageManager.Local;
			if (null == local)
			{
				ULS.SendTraceTag(943009906U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to get registered usage types because SPUsageManager.Local == null.");
				throw new InvalidOperationException(SPResource.GetString("SPUsageManagerNotFoundExceptionMessage", new object[0]));
			}
			foreach (SPUsageDefinition spusageDefinition in local.RegisteredUsageDefinitions)
			{
				if (!spusageDefinition.Enabled)
				{
					ULS.SendTraceTag(943009907U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Skipping usage expiration because usage definition '{0}' is disabled.", new object[] { spusageDefinition.TypeName });
				}
				else
				{
					ULS.SendTraceTag(943009908U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Calling TruncateData method for usage definition '{0}'.", new object[] { spusageDefinition.TypeName });
					try
					{
						spusageDefinition.TruncateData();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943023669U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Call to TruncateData method failed for usage definition '{0}'. Error Message: '{1}'", new object[]
						{
							spusageDefinition.TypeName,
							ex.ToString()
						});
					}
					ULS.SendTraceTag(943009910U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Called TruncateData method for usage definition '{0}'.", new object[] { spusageDefinition.TypeName });
				}
			}
		}

		// Token: 0x0600854B RID: 34123 RVA: 0x003B5E5C File Offset: 0x003B405C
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
			ULS.SendTraceTag(943023670U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Beging deployment of usage definition '{0}'.", new object[] { provider.TypeName });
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
				this.SqlSession.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(943023671U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended deployment of usage definition '{0}'.", new object[] { provider.TypeName });
		}

		// Token: 0x0600854C RID: 34124 RVA: 0x003B603C File Offset: 0x003B423C
		public void BulkWriteEntries(SPUsageProvider provider, IEnumerator<SPUsageEntry> usageEntries)
		{
			using (SPUsageProviderBulkProcessor spusageProviderBulkProcessor = new SPUsageProviderBulkProcessor(provider, this.SqlSession))
			{
				spusageProviderBulkProcessor.WriteData(usageEntries);
			}
		}

		// Token: 0x0600854D RID: 34125 RVA: 0x003B607C File Offset: 0x003B427C
		public void WriteEntry(SPUsageProvider provider, SPUsageEntry usageEntry)
		{
			ISerializableUsageEntry serializableUsageEntry = usageEntry as ISerializableUsageEntry;
			if (serializableUsageEntry == null)
			{
				return;
			}
			SPKeyValuePairSerializationInfo spkeyValuePairSerializationInfo = new SPKeyValuePairSerializationInfo();
			serializableUsageEntry.GetObjectData(spkeyValuePairSerializationInfo);
			using (SqlCommand sqlCommand = new SqlCommand())
			{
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
						sqlParameter7.Value = SPUsageDatabaseSchema.GetTrimmedValue(spkeyValuePairSerializationInfo.GetRawValue(provider.Columns[i].Name) as string, provider.Columns[i].Size);
					}
					else
					{
						sqlParameter7.Value = spkeyValuePairSerializationInfo.GetRawValue(provider.Columns[i].Name);
					}
					sqlCommand.Parameters.Add(sqlParameter7);
				}
				ULS.SendTraceTag(1680894070U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Inserting Usage entry to database of type {0} with correlationID {1}", new object[] { provider.Name, usageEntry.CorrelationId });
				this.SqlSession.ExecuteNonQuery(sqlCommand);
				ULS.SendTraceTag(1680894071U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Finished inserting Usage entry to database of type {0} with correlationID {1}", new object[] { provider.Name, usageEntry.CorrelationId });
			}
		}

		// Token: 0x0600854E RID: 34126 RVA: 0x003B638C File Offset: 0x003B458C
		internal void UpdateRetentionPolicy(SPUsageProvider provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			ULS.SendTraceTag(1630876025U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Updating retention policy for provider '{0}'...", new object[] { provider.Description });
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandText = "dbo.proc_AlterRetentionForType";
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = provider.TableName;
				sqlCommand.Parameters.Add(new SqlParameter("@RetentionPeriod", SqlDbType.TinyInt)).Value = provider.RetentionPeriod;
				this.SqlSession.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(1630876026U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Updated retention policy for provider '{0}'.", new object[] { provider.Description });
		}

		// Token: 0x04004ABD RID: 19133
		private const int InitialBackOff = 500;

		// Token: 0x04004ABE RID: 19134
		private const int MaxTries = 8;

		// Token: 0x04004ABF RID: 19135
		private SPUsageApplication m_UsageApplication;

		// Token: 0x04004AC0 RID: 19136
		private SqlSession m_SqlSession;
	}
}
