using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal abstract class SqlDataAccessReadWrite : SqlDataAccessReadOnly
{
	private const string SqlContextPartialWrite = "0x02";

	private const string SqlContextFullWrite = "0x04";

	private const string CreateTempTable = "\r\nIF OBJECT_ID('tempdb..#GroupIds') IS NOT NULL\r\n    DROP TABLE #GroupIds\r\nCREATE TABLE #GroupIds(OldId int PRIMARY KEY, NewId int)\r\n\r\nIF OBJECT_ID('tempdb..#TermSetIds') IS NOT NULL\r\n    DROP TABLE #TermSetIds\r\nCREATE TABLE #TermSetIds(OldId int PRIMARY KEY, NewId int)\r\n\r\nIF OBJECT_ID('tempdb..#TermIds') IS NOT NULL\r\n    DROP TABLE #TermIds\r\nCREATE TABLE #TermIds(OldId int PRIMARY KEY, NewId int)\r\n\r\nIF OBJECT_ID('tempdb..#ChangeCache') IS NOT NULL\r\n    DROP TABLE #ChangeCache\r\nCREATE TABLE #ChangeCache\r\n(PartitionId uniqueidentifier NOT NULL\r\n,GroupUniqueId uniqueidentifier\r\n,TermSetUniqueId uniqueidentifier\r\n,ObjectUniqueId uniqueidentifier\r\n,ObjectId int\r\n,ObjectType int NOT NULL\r\n,ChangeType int NOT NULL\r\n,ChangeTime datetime NOT NULL\r\n,ChangeData nvarchar(max) NULL  \r\n,ModifiedBy nvarchar(255) NULL)";

	private const string CreateContextTempTable = "\r\nIF OBJECT_ID('tempdb..#ContextInfo') IS NOT NULL\r\n    DROP TABLE #ContextInfo\r\nCREATE TABLE #ContextInfo(Rights varbinary(128))\r\n";

	private const string InsertContextInfoPartialWrite = "INSERT INTO #ContextInfo(Rights) VALUES(0x02)";

	private const string InsertContextInfoFullWrite = "INSERT INTO #ContextInfo(Rights) VALUES(0x04)";

	private const int MAX_RETRY = 3;

	private const int RETRY_SLEEP_COUNT = 500;

	private const int DEADLOCK_NUMBER = 1205;

	internal SqlDataAccessReadWrite(ITaxonomyDatabaseConnectionInfo connectionInfo)
		: base(connectionInfo)
	{
	}

	internal void WritePermission(Guid resolvedPartitionId, int groupId, string principalName, string displayName, TaxonomyRights taxonomyRights)
	{
		ULS.SendTraceTag(1714971247u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Adding permission to term store");
		List<SqlParameter> list = new List<SqlParameter>();
		StringBuilder stringBuilder = new StringBuilder();
		SetContextInfo(stringBuilder, isRestrictedWrite: false);
		string value = "EXEC ";
		stringBuilder.Append(value);
		SqlDefinition.DeletePermission.CreateCommand(this, stringBuilder, list, resolvedPartitionId, groupId, principalName, addToLog: false);
		SqlCommand cmdDelete = new SqlCommand();
		cmdDelete.CommandText = stringBuilder.ToString();
		cmdDelete.Parameters.Clear();
		foreach (SqlParameter item in list)
		{
			cmdDelete.Parameters.Add(item);
		}
		list = new List<SqlParameter>();
		stringBuilder = new StringBuilder();
		SetContextInfo(stringBuilder, isRestrictedWrite: false);
		stringBuilder.Append(value);
		SqlDefinition.CreatePermission.CreateCommand(this, stringBuilder, list, resolvedPartitionId, groupId, principalName, displayName, (ulong)taxonomyRights, addToLog: false);
		SqlCommand cmdCreate = new SqlCommand();
		cmdCreate.CommandText = stringBuilder.ToString();
		cmdCreate.Parameters.Clear();
		foreach (SqlParameter item2 in list)
		{
			cmdCreate.Parameters.Add(item2);
		}
		TaxonomyTransactionalSqlSession session = CreateTransactionalSqlSession(TaxonomyDatabaseConnectionType.ReadCommitted);
		ULS.ShipAssertTag(1714971248u, ULSCat.msoulscat_OSRV_Taxonomy, session != null);
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
		{
			try
			{
				ExecuteNonQuery(session, cmdDelete);
				ExecuteNonQuery(session, cmdCreate);
			}
			finally
			{
				if (cmdCreate != null)
				{
					cmdCreate.Dispose();
				}
				if (cmdDelete != null)
				{
					cmdDelete.Dispose();
				}
				if (session != null)
				{
					session.Dispose();
				}
			}
		});
		ULS.SendTraceTag(1714971249u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Added permission to term store");
	}

	internal void Write(Guid resolvedPartitionId, string xmlData, bool isRestrictedWrite, ITaxonomyDatabaseMapperContext databaseMapperContext)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyMinDbPreMigrationUnexperiment))
		{
			WriteOld(resolvedPartitionId, xmlData, isRestrictedWrite, databaseMapperContext);
		}
		else
		{
			WriteNew(resolvedPartitionId, xmlData, isRestrictedWrite, databaseMapperContext);
		}
	}

	private void WriteOld(Guid resolvedPartitionId, string xmlData, bool isRestrictedWrite, ITaxonomyDatabaseMapperContext databaseMapperContext)
	{
		ULS.SendTraceTag(825506161u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Writing changes to Term store");
		SqlCommand cmd = new SqlCommand();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("\r\nIF OBJECT_ID('tempdb..#GroupIds') IS NOT NULL\r\n    DROP TABLE #GroupIds\r\nCREATE TABLE #GroupIds(OldId int PRIMARY KEY, NewId int)\r\n\r\nIF OBJECT_ID('tempdb..#TermSetIds') IS NOT NULL\r\n    DROP TABLE #TermSetIds\r\nCREATE TABLE #TermSetIds(OldId int PRIMARY KEY, NewId int)\r\n\r\nIF OBJECT_ID('tempdb..#TermIds') IS NOT NULL\r\n    DROP TABLE #TermIds\r\nCREATE TABLE #TermIds(OldId int PRIMARY KEY, NewId int)\r\n\r\nIF OBJECT_ID('tempdb..#ChangeCache') IS NOT NULL\r\n    DROP TABLE #ChangeCache\r\nCREATE TABLE #ChangeCache\r\n(PartitionId uniqueidentifier NOT NULL\r\n,GroupUniqueId uniqueidentifier\r\n,TermSetUniqueId uniqueidentifier\r\n,ObjectUniqueId uniqueidentifier\r\n,ObjectId int\r\n,ObjectType int NOT NULL\r\n,ChangeType int NOT NULL\r\n,ChangeTime datetime NOT NULL\r\n,ChangeData nvarchar(max) NULL  \r\n,ModifiedBy nvarchar(255) NULL)");
		stringBuilder.AppendLine();
		TaxonomyTransactionalSqlSession session = CreateTransactionalSqlSession(TaxonomyDatabaseConnectionType.ReadCommitted);
		SetContextInfo(stringBuilder, isRestrictedWrite);
		cmd.CommandText = stringBuilder.ToString();
		ULS.ShipAssertTag(1868986488u, ULSCat.msoulscat_OSRV_Taxonomy, session != null);
		int retryCount = 0;
		bool retry = false;
		bool batched = false;
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(checked(delegate
		{
			do
			{
				try
				{
					retry = false;
					retryCount++;
					using StringReader input = new StringReader(xmlData);
					using XmlTextReader xmlReader = new XmlTextReader(input)
					{
						DtdProcessing = DtdProcessing.Prohibit
					};
					using XmlDataReader xmlDataReader = new XmlDataReader(xmlReader);
					session.BeginTransaction();
					ExecuteNonQuery(session, cmd);
					SqlCommandFactory sqlCommandFactory = new SqlCommandFactory(this, resolvedPartitionId);
					cmd.CommandTimeout = base.CommandTimeOut;
					while (xmlDataReader.Read())
					{
						if (sqlCommandFactory.Process(xmlDataReader, isRestrictedWrite, databaseMapperContext) && sqlCommandFactory.IsBatchFull)
						{
							batched = true;
							cmd.CommandText = sqlCommandFactory.CurrentBatch;
							sqlCommandFactory.GetCurrentParameters(cmd.Parameters);
							ULS.SendTraceTag(825506162u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Sending command to SQL: {0}. Number of Parameters: {1} ", cmd.CommandText, cmd.Parameters.Count);
							ExecuteNonQuery(session, cmd);
							sqlCommandFactory.ClearBatch();
						}
					}
					cmd.CommandText = sqlCommandFactory.CurrentBatch + "EXEC " + GetScopedProcedureName("proc_ECM_LogChange");
					sqlCommandFactory.GetCurrentParameters(cmd.Parameters);
					ULS.SendTraceTag(825506163u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Sending command to SQL: {0}. Number of Parameters: {1} ", cmd.CommandText, cmd.Parameters.Count);
					ExecuteNonQuery(session, cmd);
					session.CommitTransaction();
					sqlCommandFactory.FlushEngagementLogQueue();
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(2020571747u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Sql exception raw message: " + ex.Message + " " + ex.ToString());
					if (batched || ex.Number != 1205 || retryCount >= 3)
					{
						if (SqlErrorConverter.IsUnexpectedError(ex))
						{
							ULS.SendTraceTag(4814283u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Unexpected SQL Error: " + ex);
						}
						throw new TermStoreOperationException(SqlErrorConverter.MapErrorMessage(ex.Message), ex);
					}
					retryCount++;
					retry = true;
					Thread.Sleep(500);
				}
				finally
				{
					if (cmd != null)
					{
						cmd.Dispose();
					}
					if (session != null)
					{
						session.Dispose();
					}
				}
			}
			while (retry);
		}));
	}

	internal void WriteNew(Guid resolvedPartitionId, string xmlData, bool isRestrictedWrite, ITaxonomyDatabaseMapperContext databaseMapperContext)
	{
		ULS.SendTraceTag(825506161u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Writing changes to Term store");
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
		{
			using TaxonomyTransactionalSqlSession taxonomyTransactionalSqlSession = CreateTransactionalSqlSession(TaxonomyDatabaseConnectionType.ReadCommitted);
			using SqlCommand sqlCommand = new SqlCommand();
			taxonomyTransactionalSqlSession.BeginTransaction();
			sqlCommand.Transaction = taxonomyTransactionalSqlSession.Transaction;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("\r\nIF OBJECT_ID('tempdb..#GroupIds') IS NOT NULL\r\n    DROP TABLE #GroupIds\r\nCREATE TABLE #GroupIds(OldId int PRIMARY KEY, NewId int)\r\n\r\nIF OBJECT_ID('tempdb..#TermSetIds') IS NOT NULL\r\n    DROP TABLE #TermSetIds\r\nCREATE TABLE #TermSetIds(OldId int PRIMARY KEY, NewId int)\r\n\r\nIF OBJECT_ID('tempdb..#TermIds') IS NOT NULL\r\n    DROP TABLE #TermIds\r\nCREATE TABLE #TermIds(OldId int PRIMARY KEY, NewId int)\r\n\r\nIF OBJECT_ID('tempdb..#ChangeCache') IS NOT NULL\r\n    DROP TABLE #ChangeCache\r\nCREATE TABLE #ChangeCache\r\n(PartitionId uniqueidentifier NOT NULL\r\n,GroupUniqueId uniqueidentifier\r\n,TermSetUniqueId uniqueidentifier\r\n,ObjectUniqueId uniqueidentifier\r\n,ObjectId int\r\n,ObjectType int NOT NULL\r\n,ChangeType int NOT NULL\r\n,ChangeTime datetime NOT NULL\r\n,ChangeData nvarchar(max) NULL  \r\n,ModifiedBy nvarchar(255) NULL)");
			stringBuilder.AppendLine();
			SetContextInfo(stringBuilder, isRestrictedWrite);
			sqlCommand.CommandTimeout = base.CommandTimeOut;
			sqlCommand.CommandText = stringBuilder.ToString();
			ExecuteNonQueryWithUls(sqlCommand, taxonomyTransactionalSqlSession);
			using StringReader input = new StringReader(xmlData);
			using XmlTextReader xmlReader = new XmlTextReader(input)
			{
				DtdProcessing = DtdProcessing.Prohibit
			};
			using XmlDataReader xmlDataReader = new XmlDataReader(xmlReader);
			SqlCommandFactory sqlCommandFactory = new SqlCommandFactory(this, resolvedPartitionId);
			while (xmlDataReader.Read())
			{
				if (sqlCommandFactory.Process(xmlDataReader, isRestrictedWrite, databaseMapperContext) && sqlCommandFactory.IsBatchFull)
				{
					sqlCommand.CommandText = sqlCommandFactory.CurrentBatch;
					sqlCommandFactory.GetCurrentParameters(sqlCommand.Parameters);
					ExecuteNonQueryWithUls(sqlCommand, taxonomyTransactionalSqlSession);
					sqlCommandFactory.ClearBatch();
				}
			}
			sqlCommand.CommandText = sqlCommandFactory.CurrentBatch + "EXEC " + GetScopedProcedureName("proc_ECM_LogChange");
			sqlCommandFactory.GetCurrentParameters(sqlCommand.Parameters);
			ExecuteNonQueryWithUls(sqlCommand, taxonomyTransactionalSqlSession);
			if (base.DatabaseSprocsVersion >= new Version(16, 0, 6, 0))
			{
				CheckPartitionReadOnly(resolvedPartitionId, taxonomyTransactionalSqlSession);
			}
			taxonomyTransactionalSqlSession.CommitTransaction();
			sqlCommandFactory.FlushEngagementLogQueue();
		});
	}

	private void CheckPartitionReadOnly(Guid resolvedPartitionId, TaxonomyTransactionalSqlSession session)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.Transaction = session.Transaction;
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_CheckPartitionReadOnly");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier);
		sqlParameter.Value = resolvedPartitionId;
		SqlParameter value = sqlParameter;
		sqlCommand.Parameters.Add(value);
		ExecuteNonQueryWithUls(sqlCommand, session);
	}

	private static void ExecuteNonQueryWithUls(SqlCommand command, TaxonomyTransactionalSqlSession session)
	{
		ULS.SendTraceTag(825506163u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Sending command to SQL: {0}. Number of Parameters: {1} ", command.CommandText, command.Parameters.Count);
		session.ExecuteNonQuery(command);
	}

	private static void SetContextInfo(StringBuilder textBuilder, bool isRestrictedWrite)
	{
		textBuilder.AppendLine("\r\nIF OBJECT_ID('tempdb..#ContextInfo') IS NOT NULL\r\n    DROP TABLE #ContextInfo\r\nCREATE TABLE #ContextInfo(Rights varbinary(128))\r\n");
		if (isRestrictedWrite)
		{
			textBuilder.AppendLine("INSERT INTO #ContextInfo(Rights) VALUES(0x02)");
		}
		else
		{
			textBuilder.AppendLine("INSERT INTO #ContextInfo(Rights) VALUES(0x04)");
		}
	}

	public void RemoveUsedTermSet(Guid partitionId, Guid termSetId)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		StringBuilder stringBuilder = new StringBuilder();
		SqlDefinition.RemoveUsedTermSet.CreateCommand(this, stringBuilder, partitionId, termSetId);
		sqlCommand.CommandText = stringBuilder.ToString();
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: true);
	}

	public void WriteUsedTerm(Guid partitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId, Guid termSetId, Guid termId)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		StringBuilder stringBuilder = new StringBuilder();
		SqlDefinition.AddUsedTerm.CreateCommand(this, stringBuilder, partitionId, webAppId, contentDatabaseId, siteId, termSetId, termId);
		sqlCommand.CommandText = stringBuilder.ToString();
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: true);
	}

	public void WriteUsedTerms(Guid partitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId, List<Guid> termSetIds, List<Guid> termIds)
	{
		if (termSetIds.Count != termIds.Count)
		{
			throw new ArgumentException();
		}
		for (int i = 0; i < termSetIds.Count; i = checked(i + 1))
		{
			using SqlCommand sqlCommand = new SqlCommand();
			StringBuilder stringBuilder = new StringBuilder();
			SqlDefinition.AddUsedTerm.CreateCommand(this, stringBuilder, partitionId, webAppId, contentDatabaseId, siteId, termSetIds[i], termIds[i]);
			sqlCommand.CommandText = stringBuilder.ToString();
			sqlCommand.CommandTimeout = base.CommandTimeOut;
			ExecuteTransactionalNonQuery(sqlCommand, canRetry: true);
		}
	}

	public void WriteClearUsedTerms(Guid partitionId, Guid webAppId, Guid contentDatabaseId, Guid siteId)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		StringBuilder stringBuilder = new StringBuilder();
		SqlDefinition.ClearUsedTerms.CreateCommand(this, stringBuilder, partitionId, webAppId, contentDatabaseId, siteId);
		sqlCommand.CommandText = stringBuilder.ToString();
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: true);
	}

	public void CleanUpECMChangeLog()
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_CleanupChangeLog");
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: true);
	}

	internal void SetReadOnlyMode(Guid partitionId, bool isReadOnly)
	{
		try
		{
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_SetPartitionReadOnly");
				sqlCommand.CommandTimeout = base.CommandTimeOut;
				sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier)
				{
					Value = partitionId
				});
				sqlCommand.Parameters.Add(new SqlParameter("@IsReadOnly", SqlDbType.Bit)
				{
					Value = isReadOnly
				});
				ExecuteTransactionalNonQuery(sqlCommand, canRetry: false);
			}
			ULS.SendTraceTag(7909855u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Read Only mode for partition {0} set to {1}", partitionId, isReadOnly);
		}
		catch (TermStoreOperationException ex)
		{
			SqlException ex2 = ex.InnerException as SqlException;
			if (ex.InnerException != null && ex2.Number == 2812)
			{
				ULS.SendTraceTag(6112611u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Attempted to set Read Only mode without stored procedure installed");
				return;
			}
			throw;
		}
	}

	internal void DeleteServiceSettings(Guid partitionId)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		StringBuilder stringBuilder = new StringBuilder();
		SqlDefinition.DeleteServiceSettings.CreateCommand(this, stringBuilder, partitionId);
		sqlCommand.CommandText = stringBuilder.ToString();
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: false);
	}

	internal void SetServiceSettings(Guid partitionId, string settingsXml)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_SetServiceSettings");
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.AddWithValue("@Settings", settingsXml);
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: true);
	}

	internal void SetPackage(Guid partitionId, string packageId, Guid packageType, bool isPublished, int contentSize, byte[] packageContent)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_SetPackage");
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add("@Id", SqlDbType.VarChar, 512);
		sqlCommand.Parameters["@Id"].Value = packageId;
		sqlCommand.Parameters.Add("@Type", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters["@Type"].Value = packageType;
		sqlCommand.Parameters.Add("@IsPublished", SqlDbType.Bit);
		sqlCommand.Parameters["@IsPublished"].Value = isPublished;
		sqlCommand.Parameters.Add("@ContentSize", SqlDbType.Int);
		sqlCommand.Parameters["@ContentSize"].Value = contentSize;
		sqlCommand.Parameters.Add("@Content", SqlDbType.VarBinary);
		sqlCommand.Parameters["@Content"].Value = packageContent;
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: false);
	}

	internal void LogRestore(bool isFullFarm)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_LogRestore");
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@IsFullFarm", SqlDbType.Bit));
		sqlCommand.Parameters["@IsFullFarm"].Value = (isFullFarm ? 1 : 0);
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: false);
	}

	internal void AddChangeLog(Guid partitionId, ChangedItemType objectType, ChangedOperationType operationType)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_AddChangeLog");
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@ObjectType", SqlDbType.Int));
		sqlCommand.Parameters["@ObjectType"].Value = (int)objectType;
		sqlCommand.Parameters.Add(new SqlParameter("@ChangeType", SqlDbType.Int));
		sqlCommand.Parameters["@ChangeType"].Value = (int)operationType;
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: false);
	}

	internal void UnpublishAllPackages(Guid partitionId)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_UnpublishAllPackages");
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: false);
	}

	internal void AddApplicationLogEntry(Guid partitionId, string siteUrl, string objectName, SyndicationStatus status, string message)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_AddApplicationLogEntry");
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add("@SiteUrl", SqlDbType.NVarChar, 2000);
		sqlCommand.Parameters["@SiteUrl"].Value = siteUrl;
		sqlCommand.Parameters.Add("@ObjectName", SqlDbType.NVarChar);
		sqlCommand.Parameters["@ObjectName"].Value = objectName;
		sqlCommand.Parameters.Add("@Stage", SqlDbType.VarChar, 100);
		sqlCommand.Parameters["@Stage"].Value = status.ToString();
		sqlCommand.Parameters.Add("@Message", SqlDbType.NVarChar);
		sqlCommand.Parameters["@Message"].Value = message;
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: true);
	}

	internal void ClearApplicationLog(Guid partitionId, DateTime endTime)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_RemoveApplicationLog");
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime);
		sqlCommand.Parameters["@EndTime"].Value = endTime;
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: false);
	}

	internal void DisablePartitionQuota()
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_DisablePartitionQuota");
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: false);
	}

	internal void EnableAndUpdatePartitionQuota(int groupsPerPartition, int termSetsPerPartition, int termsPerPartition, int labelsPerPartition, int propertiesPerPartition)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_UpdatePartitionQuota");
		sqlCommand.CommandTimeout = base.CommandTimeOut;
		SqlParameter sqlParameter = new SqlParameter("@GroupsPerPartition", SqlDbType.Int);
		sqlParameter.Value = groupsPerPartition;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@TermSetsPerPartition", SqlDbType.Int);
		sqlParameter.Value = termSetsPerPartition;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@TermsPerPartition", SqlDbType.Int);
		sqlParameter.Value = termsPerPartition;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@LabelsPerPartition", SqlDbType.Int);
		sqlParameter.Value = labelsPerPartition;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@PropertiesPerPartition", SqlDbType.Int);
		sqlParameter.Value = propertiesPerPartition;
		sqlCommand.Parameters.Add(sqlParameter);
		ExecuteTransactionalNonQuery(sqlCommand, canRetry: false);
	}

	protected void ExecuteTransactionalNonQuery(SqlCommand command, bool canRetry)
	{
		TaxonomyTransactionalSqlSession session = CreateTransactionalSqlSession(TaxonomyDatabaseConnectionType.ReadCommitted);
		ULS.ShipAssertTag(1630562165u, ULSCat.msoulscat_OSRV_Taxonomy, session != null);
		int retryCount = 0;
		bool retry = false;
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(checked(delegate
		{
			do
			{
				try
				{
					retry = false;
					retryCount++;
					session.BeginTransaction();
					ExecuteNonQuery(session, command);
					session.CommitTransaction();
				}
				catch (SqlException ex)
				{
					if (!canRetry || ex.Number != 1205 || retryCount >= 3)
					{
						throw;
					}
					retryCount++;
					retry = true;
					Thread.Sleep(500);
				}
				finally
				{
					if (command != null)
					{
						command.Dispose();
					}
					if (session != null)
					{
						session.Dispose();
					}
				}
			}
			while (retry);
		}));
	}

	private static void ExecuteNonQuery(TaxonomyTransactionalSqlSession sqlSession, SqlCommand command)
	{
		command.Transaction = sqlSession.Transaction;
		sqlSession.ExecuteNonQuery(command);
	}
}
