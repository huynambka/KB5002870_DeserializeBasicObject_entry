using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Security.Principal;
using System.Xml;
using Microsoft.Office.ConversionServices.Service.Messages;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Word.Server;
using Microsoft.Office.Word.Server.Conversions;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.ConversionServices.Service;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class QueueDatabase : SPDatabase, IFormattable
{
	private SqlSession m_sqlSession;

	private SqlSession SqlSession
	{
		get
		{
			if (m_sqlSession == null)
			{
				m_sqlSession = new SqlSession(((SPDatabase)this).DatabaseConnectionString);
			}
			return m_sqlSession;
		}
	}

	internal QueueDatabase()
	{
	}

	internal QueueDatabase(string name, SPDatabaseServiceInstance serviceInstance)
		: base(name, serviceInstance)
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
	}

	internal static Microsoft.Office.Word.Server.Service.QueueDatabase Create(SPDatabaseParameters dbParams)
	{
		return Create(dbParams, fDeferUpgradeActions: false);
	}

	internal static Microsoft.Office.Word.Server.Service.QueueDatabase Create(SPDatabaseParameters dbParams, bool fDeferUpgradeActions)
	{
		Log.TraceTag(1832021868u, Log.Category.ServiceInit, Log.Level.Info, "Creating database '{0}' with on server '{1}'", dbParams.Database, dbParams.Server);
		SPDatabaseServiceInstance serviceInstance = dbParams.EnsureServiceInstance();
		Log.TraceTag(1832021869u, Log.Category.ServiceInit, Log.Level.Verbose, "Database service instance verified.");
		Microsoft.Office.Word.Server.Service.QueueDatabase queueDatabase = new Microsoft.Office.Word.Server.Service.QueueDatabase(dbParams.Database, serviceInstance);
		if (!string.IsNullOrEmpty(dbParams.Username) || !string.IsNullOrEmpty(dbParams.Password))
		{
			((SPDatabase)queueDatabase).Username = dbParams.Username;
			((SPDatabase)queueDatabase).Password = dbParams.Password;
		}
		SqlDatabaseManager sqlDatabaseManager = SqlDatabaseManager.FromConnectionString(((SPDatabase)queueDatabase).DatabaseConnectionString);
		if (!sqlDatabaseManager.Exists || sqlDatabaseManager.IsEmpty)
		{
			Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
			dictionary.Add((DatabaseOptions)2, value: false);
			SPDatabase.Provision(((SPDatabase)queueDatabase).DatabaseConnectionString, SPUtility.GetCurrentGenericSetupPath("Template\\sql\\WordServer.sql"), dictionary);
		}
		else
		{
			((SPPersistedUpgradableObject)queueDatabase).ShouldDeferUpgradeActions = fDeferUpgradeActions;
			if (((SPPersistedUpgradableObject)queueDatabase).NeedsUpgrade && !((SPPersistedUpgradableObject)queueDatabase).ShouldDeferUpgradeActions && !((SPDatabase)queueDatabase).ShouldSkipUpgradeForHigherSchemaVersion)
			{
				queueDatabase.DoUpgrade();
			}
		}
		((SPPersistedObject)queueDatabase).Status = (SPObjectStatus)4;
		((SPPersistedObject)queueDatabase).Update();
		Log.TraceTag(1832021870u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: created", queueDatabase);
		return queueDatabase;
	}

	internal void DoUpgrade()
	{
		((SPPersistedUpgradableObject)this).NeedsUpgrade = true;
		Log.TraceTag(1832021871u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}:  Begin upgrading the database", this);
		if (!SPManager.PeekIsUpgradeRunning())
		{
			SPManager.Instance.RunUpgradeSession((IUpgradable)(object)this, false);
		}
		else
		{
			((SPPersistedUpgradableObject)this).Upgrade(false);
		}
		Log.TraceTag(1832021872u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}:  Finished upgrading the database", this);
	}

	public override void Provision()
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)4;
		Log.TraceTag(1832021873u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Provisioning Database", this);
		SPProcessAccount defaultServiceAccount = SPFarm.Local.DefaultServiceAccount;
		EnsureApplicationAccess(defaultServiceAccount.SecurityIdentifier);
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPPersistedObject)this).Update();
	}

	internal void EnsureApplicationAccess(SecurityIdentifier securityIdentifier)
	{
		Log.TraceTag(1832021874u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Granting database access.", this);
		((SPDatabase)this).GrantAccess(securityIdentifier, "SPDataAccess");
		Log.TraceTag(1832021875u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Database access granted.", this);
	}

	[Conditional("DEBUG")]
	private void DebugCheckBatchItem(BatchItem cur, bool curInProgress, IEnumerable<BatchItem> batchItems)
	{
		BatchItem batchItem = batchItems.LastOrDefault();
		if (batchItem != null && (!batchItem.StartTime.HasValue || !cur.StartTime.HasValue) && !batchItem.StartTime.HasValue)
		{
			_ = cur.StartTime.HasValue;
		}
	}

	internal List<BatchItem> GetBatch(int count, TimeSpan jobTimeout, bool interleaved)
	{
		string cmdText = (interleaved ? "dbo.proc_GetConversionBatchInterleaved" : "dbo.proc_GetConversionBatch");
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@NumberOfConversionsInBatch", count));
		sqlCommand.Parameters.Add(new SqlParameter("@InProgressThreshold", DateTime.Now - jobTimeout));
		try
		{
			TraceConnectionString(Log.Category.TimerJob);
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			List<BatchItem> list = new List<BatchItem>();
			if (!sqlDataReader.HasRows)
			{
				return null;
			}
			try
			{
				int ordinal = sqlDataReader.GetOrdinal("JobId");
				int ordinal2 = sqlDataReader.GetOrdinal("GroupId");
				int ordinal3 = sqlDataReader.GetOrdinal("ItemId");
				int ordinal4 = sqlDataReader.GetOrdinal("InputFile");
				int ordinal5 = sqlDataReader.GetOrdinal("OutputFile");
				int ordinal6 = sqlDataReader.GetOrdinal("AttemptsRemaining");
				int ordinal7 = sqlDataReader.GetOrdinal("WorkerServerInstance");
				int ordinal8 = sqlDataReader.GetOrdinal("StartTime");
				int ordinal9 = sqlDataReader.GetOrdinal("CreateTime");
				while (sqlDataReader.Read())
				{
					BatchItem batchItem = new BatchItem();
					batchItem.JobId = (ulong)sqlDataReader.GetInt64(ordinal);
					batchItem.GroupId = sqlDataReader.GetInt16(ordinal2);
					batchItem.ItemId = sqlDataReader.GetInt32(ordinal3);
					batchItem.InputFile = sqlDataReader.GetString(ordinal4);
					if (!sqlDataReader.IsDBNull(ordinal5))
					{
						batchItem.OutputFile = sqlDataReader.GetString(ordinal5);
					}
					batchItem.AttemptsRemaining = sqlDataReader.GetByte(ordinal6);
					batchItem.CreateTime = sqlDataReader.GetDateTime(ordinal9);
					if (!sqlDataReader.IsDBNull(ordinal7))
					{
						batchItem.WorkerServerInstanceId = sqlDataReader.GetGuid(ordinal7);
					}
					if (!sqlDataReader.IsDBNull(ordinal8))
					{
						batchItem.StartTime = sqlDataReader.GetDateTime(ordinal8);
					}
					list.Add(batchItem);
				}
			}
			catch (Exception ex)
			{
				Log.TraceTag(2143109u, Log.Category.TimerJob, Log.Level.Error, "{0:T}: exception reading batch: {1}", this, ex);
				throw;
			}
			return list;
		}
		catch (SqlException sqlException)
		{
			Log.SendSqlExceptionTag(1832021882u, Log.Category.TimerJob, sqlException, "{0:T} exception retrieving batch.", this);
			throw;
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832022064u, Log.Category.TimerJob, exc, "{0:T} exception retrieving batch.", this);
			throw;
		}
	}

	internal IDictionary<Ucid, BatchJob> UpdateBatch(string batchXml)
	{
		Log.TraceTag(1832022065u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Begin updating batch of conversion items in queue", this);
		Log.TraceTag(1832022066u, Log.Category.DatabaseInteraction, Log.Level.Verbose, "{0:T}: update batch xml: {1}", this, batchXml);
		Log.TraceTag(1832022067u, Log.Category.DatabaseInteraction, Log.Level.Verbose, "{0:T}: update batch xml: {1}", this, batchXml);
		Dictionary<Ucid, BatchJob> dictionary = new Dictionary<Ucid, BatchJob>();
		TraceConnectionString(Log.Category.TimerJob);
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_UpdateConversionBatch");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@BatchXml", batchXml));
		try
		{
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader != null && sqlDataReader.HasRows)
			{
				int ordinal = sqlDataReader.GetOrdinal("JobId");
				int ordinal2 = sqlDataReader.GetOrdinal("GroupId");
				int ordinal3 = sqlDataReader.GetOrdinal("InputRoot");
				int ordinal4 = sqlDataReader.GetOrdinal("OutputRoot");
				int ordinal5 = sqlDataReader.GetOrdinal("Settings");
				int ordinal6 = sqlDataReader.GetOrdinal("UserTokenHeader");
				int ordinal7 = sqlDataReader.GetOrdinal("UserTokenSid");
				int ordinal8 = sqlDataReader.GetOrdinal("UserTokenGroups");
				while (sqlDataReader.Read())
				{
					BatchJob batchJob = new BatchJob();
					string xml = sqlDataReader.GetString(ordinal5);
					if (!sqlDataReader.IsDBNull(ordinal6) && !sqlDataReader.IsDBNull(ordinal7) && !sqlDataReader.IsDBNull(ordinal8))
					{
						byte[] value = sqlDataReader.GetSqlBinary(ordinal6).Value;
						byte[] value2 = sqlDataReader.GetSqlBinary(ordinal7).Value;
						byte[] value3 = sqlDataReader.GetSqlBinary(ordinal8).Value;
						batchJob.UserToken = Helper.ConcatUserToken(value, value2, value3);
					}
					Ucid key = new Ucid
					{
						JobId = (ulong)sqlDataReader.GetInt64(ordinal),
						GroupId = sqlDataReader.GetInt16(ordinal2),
						ItemId = 0
					};
					if (!sqlDataReader.IsDBNull(ordinal3))
					{
						batchJob.InputRoot = sqlDataReader.GetString(ordinal3);
					}
					if (!sqlDataReader.IsDBNull(ordinal4))
					{
						batchJob.OutputRoot = sqlDataReader.GetString(ordinal4);
					}
					batchJob.Settings = ConversionJobSettings.CreateFromXml(xml);
					dictionary.Add(key, batchJob);
				}
			}
		}
		catch (SqlException sqlException)
		{
			Log.SendSqlExceptionTag(1832022068u, Log.Category.TimerJob, sqlException, "{0:T}: Exception in batch update.", this);
			throw;
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832022069u, Log.Category.TimerJob, exc, "{0:T}: Exception in batch update.", this);
			throw;
		}
		Log.TraceTag(1832022070u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: End updating a batch of conversion items in queue", this);
		return dictionary;
	}

	private void TraceConnectionString(ULSCatBase category)
	{
		Log.TraceTag(1832022071u, category, Log.Level.Verbose, "{0:T}: Connecting with connection string '{1}'", this, SqlSession.GetConnectionStringForLogging(((SPDatabase)this).DatabaseConnectionString));
	}

	internal void UpdateSucceededItem(Ucid ucid)
	{
		Log.TraceTag(1832022072u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: Begin updating item state after successful conversion", this);
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_UpdateSucceededItem"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@JobId", (long)ucid.JobId));
			sqlCommand.Parameters.Add(new SqlParameter("@GroupId", ucid.GroupId));
			sqlCommand.Parameters.Add(new SqlParameter("@ItemId", ucid.ItemId));
			try
			{
				TraceConnectionString(Log.Category.TimerJob);
				SqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException sqlException)
			{
				Log.SendSqlExceptionTag(1832022073u, Log.Category.TimerJob, sqlException, "{0:T}: Exception occurred while attempting to update a job item's state.", this);
				throw;
			}
			catch (Exception exc)
			{
				Log.SendExceptionTag(1832022113u, Log.Category.TimerJob, exc, "{0:T}: Exception occurred while attempting to update a job item's state.", this);
				throw;
			}
		}
		Log.TraceTag(1832022114u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: End updating item state after successful conversion", this);
	}

	internal void UpdateFailedItem(Ucid ucid, Result messageId, bool allowMoreAttempts)
	{
		Log.TraceTag(1832022115u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: Begin updating item state after failed conversion", this);
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_UpdateFailedItem"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@JobId", (long)ucid.JobId));
			sqlCommand.Parameters.Add(new SqlParameter("@GroupId", ucid.GroupId));
			sqlCommand.Parameters.Add(new SqlParameter("@ItemId", ucid.ItemId));
			sqlCommand.Parameters.Add(new SqlParameter("@NoRetry", !allowMoreAttempts));
			sqlCommand.Parameters.Add(new SqlParameter("@ErrorCode", messageId));
			try
			{
				TraceConnectionString(Log.Category.TimerJob);
				SqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException sqlException)
			{
				Log.SendSqlExceptionTag(1832022116u, Log.Category.TimerJob, sqlException, "{0:T}: Exception occurred while attempting to update a failed item's state.", this);
				throw;
			}
			catch (Exception exc)
			{
				Log.SendExceptionTag(1832022117u, Log.Category.TimerJob, exc, "{0:T}: Exception occurred while attempting to update a failed item's state.", this);
				throw;
			}
		}
		Log.TraceTag(1832022118u, Log.Category.SaveDocument, Log.Level.Verbose, "{0:T}: End updating item state after failed conversion", this);
	}

	internal void CancelJob(Ucid ucid, Guid? partitionId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_CancelJob");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@JobId", (long)ucid.JobId));
		if (partitionId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("PartitionId", partitionId.Value));
		}
		try
		{
			TraceConnectionString(Log.Category.ObjectModel);
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException sqlException)
		{
			Log.SendSqlExceptionTag(1832022119u, Log.Category.ObjectModel, sqlException, "{0:T}: Exception occurred while attempting to cancel a job.", this);
			throw;
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832022120u, Log.Category.ObjectModel, exc, "{0:T}: Exception occurred while attempting to cancel a job.", this);
			throw;
		}
	}

	internal void ExpireConversionItems(Ucid? ucid, Guid? partitionId, bool allPartitions, DateTime? createTimeThreshold, bool includeActiveJobs)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_JobsExpire");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		if (partitionId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("PartitionId", partitionId.Value));
		}
		sqlCommand.Parameters.Add(new SqlParameter("@AllPartitions", allPartitions ? 1 : 0));
		if (ucid.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@JobId", (long)ucid.Value.JobId));
		}
		sqlCommand.Parameters.Add(new SqlParameter("@IncludeActiveJobs", includeActiveJobs ? 1 : 0));
		if (createTimeThreshold.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@TimeThreshold", createTimeThreshold));
		}
		try
		{
			TraceConnectionString(Log.Category.PowerShell);
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException sqlException)
		{
			Log.SendSqlExceptionTag(1832022121u, Log.Category.PowerShell, sqlException, "{0:T}:  Exception occurred while attempting to expire conversion items", this);
			throw;
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832022122u, Log.Category.PowerShell, exc, "{0:T}:  Exception occurred while attempting to expire conversion items", this);
			throw;
		}
	}

	internal int GetJobStatus(Ucid ucid, Guid? partitionId, out int notSubmitted, out int notStarted, out int inProgress, out int canceled, out int succeeded, out int failed, out string name)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetJobStatus");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@JobId", (long)ucid.JobId));
		if (partitionId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("PartitionId", partitionId.Value));
		}
		try
		{
			TraceConnectionString(Log.Category.ObjectModel);
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			int result;
			if (sqlDataReader.Read())
			{
				result = (int)sqlDataReader["Total"];
				notSubmitted = (int)sqlDataReader["NotSubmitted"];
				notStarted = (int)sqlDataReader["NotStarted"];
				inProgress = (int)sqlDataReader["InProgress"];
				succeeded = (int)sqlDataReader["Succeeded"];
				failed = (int)sqlDataReader["Failed"];
				canceled = (int)sqlDataReader["Canceled"];
				if (sqlDataReader["Name"] == DBNull.Value)
				{
					name = null;
				}
				else
				{
					name = (string)sqlDataReader["Name"];
				}
			}
			else
			{
				result = (notSubmitted = (notStarted = (inProgress = (succeeded = (failed = (canceled = 0))))));
				name = null;
			}
			return result;
		}
		catch (SqlException sqlException)
		{
			Log.SendSqlExceptionTag(1832022123u, Log.Category.ObjectModel, sqlException, "{0:T}: Exception occurred while attempting to retrieve a conversion job's state.", this);
			throw;
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832022124u, Log.Category.ObjectModel, exc, "{0:T}: Exception occurred while attempting to retrieve a conversion job's state.", this);
			throw;
		}
	}

	internal static string GetJobXml(ICollection<string> inputFiles, ICollection<string> outputFiles)
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
		{
			xmlTextWriter.WriteStartElement("group");
			xmlTextWriter.WriteAttributeString("xmlns", null, "http://schemas.microsoft.com/office/server/word/2009/08/databaseJobAdd");
			IEnumerator<string> enumerator = inputFiles.GetEnumerator();
			IEnumerator<string> enumerator2 = outputFiles?.GetEnumerator();
			int num = 1;
			while (enumerator.MoveNext())
			{
				xmlTextWriter.WriteStartElement("item");
				xmlTextWriter.WriteAttributeString("id", num.ToString(CultureInfo.InvariantCulture));
				xmlTextWriter.WriteAttributeString("in", enumerator.Current);
				if (outputFiles != null && enumerator2.MoveNext())
				{
					xmlTextWriter.WriteAttributeString("out", enumerator2.Current);
				}
				xmlTextWriter.WriteEndElement();
				num++;
			}
			xmlTextWriter.WriteEndElement();
		}
		return stringWriter.ToString();
	}

	internal int AddJob(Ucid ucid, ConversionJobSettings settings, Guid? partitionId, byte[] userToken, string name, int itemCount, int maxItemsPerDay, int maxItemsPerPartitionPerDay)
	{
		Log.TraceTag(1832022125u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddJob enter", this);
		Stopwatch stopwatch = Log.StartPerfStopwatch();
		SqlParameter sqlParameter = null;
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_AddJob"))
		{
			string value = null;
			if (settings != null)
			{
				value = settings.ToXml();
			}
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@JobId", (long)ucid.JobId));
			sqlCommand.Parameters.Add(new SqlParameter("@Settings", value));
			if (partitionId.HasValue)
			{
				sqlCommand.Parameters.Add(new SqlParameter("PartitionId", partitionId.Value));
			}
			if (userToken != null)
			{
				sqlCommand.Parameters.Add(new SqlParameter("UserTokenHeader", Helper.GetUserTokenHeader(userToken)));
				sqlCommand.Parameters.Add(new SqlParameter("UserTokenSid", Helper.GetUserTokenSid(userToken)));
				sqlCommand.Parameters.Add(new SqlParameter("UserTokenGroups", Helper.GetUserTokenGroups(userToken)));
			}
			if (!string.IsNullOrEmpty(name))
			{
				sqlCommand.Parameters.Add(new SqlParameter("@Name", name));
			}
			if (maxItemsPerDay != 0 || maxItemsPerPartitionPerDay != 0)
			{
				sqlCommand.Parameters.Add(new SqlParameter("@ItemCount", itemCount));
				if (maxItemsPerDay != 0)
				{
					sqlCommand.Parameters.Add(new SqlParameter("@MaxItemsPerDay", maxItemsPerDay));
				}
				if (maxItemsPerPartitionPerDay != 0)
				{
					sqlCommand.Parameters.Add(new SqlParameter("@MaxItemsPerPartitionPerDay", maxItemsPerPartitionPerDay));
				}
				sqlParameter = new SqlParameter();
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add(sqlParameter);
			}
			try
			{
				TraceConnectionString(Log.Category.ObjectModel);
				SqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException sqlException)
			{
				Log.SendSqlExceptionTag(1832022126u, Log.Category.ObjectModel, sqlException, "{0:T}: Exception occurred while attempting to submit a conversion job.", this);
				throw;
			}
			catch (Exception exc)
			{
				Log.SendExceptionTag(1832022127u, Log.Category.ObjectModel, exc, "{0:T}: Exception occurred while attempting to submit a conversion job.", this);
				throw;
			}
		}
		stopwatch.Stop();
		Log.TraceTag(1832022128u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddJob exit: time={1:N} ms", this, stopwatch.ElapsedMilliseconds);
		if (sqlParameter != null)
		{
			return (int)sqlParameter.Value;
		}
		return 0;
	}

	internal void AddGroup(Ucid ucid, string inputRoot, string outputRoot, ICollection<string> inputFiles, ICollection<string> outputFiles, int maxConversionAttempts)
	{
		Log.TraceTag(1832022129u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddGroup enter", this);
		Stopwatch stopwatch = Log.StartPerfStopwatch();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_AddGroup"))
		{
			string jobXml = GetJobXml(inputFiles, outputFiles);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@JobId", (long)ucid.JobId));
			sqlCommand.Parameters.Add(new SqlParameter("@GroupId", ucid.GroupId));
			if (inputRoot != null)
			{
				sqlCommand.Parameters.Add(new SqlParameter("@InputRoot", inputRoot));
			}
			if (outputRoot != null)
			{
				sqlCommand.Parameters.Add(new SqlParameter("@OutputRoot", outputRoot));
			}
			sqlCommand.Parameters.Add(new SqlParameter("@JobXml", jobXml));
			sqlCommand.Parameters.Add(new SqlParameter("@MaxAttemptsCount", (byte)maxConversionAttempts));
			try
			{
				TraceConnectionString(Log.Category.ObjectModel);
				SqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException sqlException)
			{
				Log.SendSqlExceptionTag(1832022130u, Log.Category.ObjectModel, sqlException, "{0:T}: AddGroup: Unhandled exception", this);
				throw;
			}
			catch (Exception exc)
			{
				Log.SendExceptionTag(1832022131u, Log.Category.ObjectModel, exc, "{0:T}: AddGroup: Unhandled exception", this);
				throw;
			}
		}
		stopwatch.Stop();
		Log.TraceTag(1832022132u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: AddGroup exit: time={1:N} ms", this, stopwatch.ElapsedMilliseconds);
	}

	internal void SubmitJob(Ucid ucid)
	{
		Log.TraceTag(1832022133u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: SubmitJob enter", this);
		Stopwatch stopwatch = Log.StartPerfStopwatch();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_SubmitJob"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@JobId", (long)ucid.JobId));
			try
			{
				TraceConnectionString(Log.Category.ObjectModel);
				SqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException sqlException)
			{
				Log.SendSqlExceptionTag(1832022134u, Log.Category.ObjectModel, sqlException, "{0:T}: SubmitJob: Unhandled exception", this);
				throw;
			}
			catch (Exception exc)
			{
				Log.SendExceptionTag(1832022135u, Log.Category.ObjectModel, exc, "{0:T}: SubmitJob: Unhandled exception", this);
				throw;
			}
		}
		stopwatch.Stop();
		Log.TraceTag(1832022136u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: SubmitJob exit: time={1:N} ms", this, stopwatch.ElapsedMilliseconds);
	}

	internal ICollection<GetJobsJob> GetJobs(Guid? partitionId, byte[] userToken, bool activeOnly, bool submittedOnly)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetJobs");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		if (partitionId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("PartitionId", partitionId.Value));
		}
		if (userToken != null && userToken.Length != 0)
		{
			sqlCommand.Parameters.Add(new SqlParameter("UserTokenSid", Helper.GetUserTokenSid(userToken)));
			sqlCommand.Parameters.Add(new SqlParameter("UserTokenGroups", Helper.GetUserTokenGroups(userToken)));
		}
		sqlCommand.Parameters.Add(new SqlParameter("@ActiveOnly", activeOnly));
		sqlCommand.Parameters.Add(new SqlParameter("@SubmittedOnly", submittedOnly));
		try
		{
			TraceConnectionString(Log.Category.ObjectModel);
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			LinkedList<GetJobsJob> linkedList = new LinkedList<GetJobsJob>();
			int ordinal = sqlDataReader.GetOrdinal("JobId");
			int ordinal2 = sqlDataReader.GetOrdinal("CreateTime");
			int ordinal3 = sqlDataReader.GetOrdinal("CancelTime");
			int ordinal4 = sqlDataReader.GetOrdinal("Submitted");
			int ordinal5 = sqlDataReader.GetOrdinal("Name");
			while (sqlDataReader.Read())
			{
				GetJobsJob getJobsJob = new GetJobsJob();
				getJobsJob.JobId = (ulong)sqlDataReader.GetInt64(ordinal);
				getJobsJob.CreateTime = sqlDataReader.GetDateTime(ordinal2);
				if (!sqlDataReader.IsDBNull(ordinal3))
				{
					getJobsJob.CancelTime = sqlDataReader.GetDateTime(ordinal3);
				}
				getJobsJob.NotSubmitted = !sqlDataReader.GetBoolean(ordinal4);
				if (!sqlDataReader.IsDBNull(ordinal5))
				{
					getJobsJob.Name = sqlDataReader.GetString(ordinal5);
				}
				linkedList.AddLast(getJobsJob);
			}
			return linkedList;
		}
		catch (SqlException sqlException)
		{
			Log.SendSqlExceptionTag(1832022137u, Log.Category.ObjectModel, sqlException, "{0:T}: Exception occurred while attempting to retrieve a conversion job's state.", this);
			throw;
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832022138u, Log.Category.ObjectModel, exc, "{0:T}: Exception occurred while attempting to retrieve a conversion job's state.", this);
			throw;
		}
	}

	internal ICollection<GetGroupsGroup> GetGroups(Ucid ucid, Guid? partitionId, out DateTime createTime, out DateTime? cancelTime, out bool notSubmitted, out ConversionJobSettings settings)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetGroups");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@JobId", (long)ucid.JobId));
		if (partitionId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("PartitionId", partitionId.Value));
		}
		createTime = DateTime.MinValue;
		cancelTime = null;
		notSubmitted = false;
		settings = null;
		try
		{
			TraceConnectionString(Log.Category.ObjectModel);
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			LinkedList<GetGroupsGroup> linkedList = new LinkedList<GetGroupsGroup>();
			int ordinal = sqlDataReader.GetOrdinal("CreateTime");
			int ordinal2 = sqlDataReader.GetOrdinal("CancelTime");
			int ordinal3 = sqlDataReader.GetOrdinal("Submitted");
			int ordinal4 = sqlDataReader.GetOrdinal("GroupId");
			int ordinal5 = sqlDataReader.GetOrdinal("InputRoot");
			int ordinal6 = sqlDataReader.GetOrdinal("OutputRoot");
			int ordinal7 = sqlDataReader.GetOrdinal("Settings");
			bool flag = false;
			while (sqlDataReader.Read())
			{
				if (!flag)
				{
					createTime = sqlDataReader.GetDateTime(ordinal);
					if (!sqlDataReader.IsDBNull(ordinal2))
					{
						cancelTime = sqlDataReader.GetDateTime(ordinal2);
					}
					notSubmitted = !sqlDataReader.GetBoolean(ordinal3);
					flag = true;
				}
				GetGroupsGroup getGroupsGroup = new GetGroupsGroup();
				getGroupsGroup.Id = sqlDataReader.GetInt16(ordinal4);
				if (!sqlDataReader.IsDBNull(ordinal5))
				{
					getGroupsGroup.InputRoot = sqlDataReader.GetString(ordinal5);
				}
				if (!sqlDataReader.IsDBNull(ordinal6))
				{
					getGroupsGroup.OutputRoot = sqlDataReader.GetString(ordinal6);
				}
				if (!sqlDataReader.IsDBNull(ordinal7))
				{
					string xml = sqlDataReader.GetString(ordinal7);
					settings = ConversionJobSettings.CreateFromXml(xml);
				}
				linkedList.AddLast(getGroupsGroup);
			}
			return linkedList;
		}
		catch (SqlException sqlException)
		{
			Log.SendSqlExceptionTag(1832022320u, Log.Category.ObjectModel, sqlException, "{0:T}: GetGroups {1} Exception", this, ucid);
			throw;
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832022321u, Log.Category.ObjectModel, exc, "{0:T}: GetGroups {1} Exception", this, ucid);
			throw;
		}
	}

	internal ICollection<GetItemsItem> GetItems(Ucid ucid, Guid? partitionId, bool notSubmitted, bool notStarted, bool inProgress, bool succeeded, bool failed, bool canceled)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetItems");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@JobId", (long)ucid.JobId));
		sqlCommand.Parameters.Add(new SqlParameter("@GroupId", ucid.GroupId));
		if (partitionId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("PartitionId", partitionId.Value));
		}
		sqlCommand.Parameters.Add(new SqlParameter("@NotSubmitted", notSubmitted));
		sqlCommand.Parameters.Add(new SqlParameter("@NotStarted", notStarted));
		sqlCommand.Parameters.Add(new SqlParameter("@InProgress", inProgress));
		sqlCommand.Parameters.Add(new SqlParameter("@Succeeded", succeeded));
		sqlCommand.Parameters.Add(new SqlParameter("@Failed", failed));
		sqlCommand.Parameters.Add(new SqlParameter("@Canceled", canceled));
		try
		{
			TraceConnectionString(Log.Category.ObjectModel);
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			LinkedList<GetItemsItem> linkedList = new LinkedList<GetItemsItem>();
			int ordinal = sqlDataReader.GetOrdinal("ItemId");
			int ordinal2 = sqlDataReader.GetOrdinal("StartTime");
			int ordinal3 = sqlDataReader.GetOrdinal("StopTime");
			int ordinal4 = sqlDataReader.GetOrdinal("ErrorCode");
			int ordinal5 = sqlDataReader.GetOrdinal("InputFile");
			int ordinal6 = sqlDataReader.GetOrdinal("OutputFile");
			while (sqlDataReader.Read())
			{
				GetItemsItem getItemsItem = new GetItemsItem();
				getItemsItem.Id = sqlDataReader.GetInt32(ordinal);
				if (!sqlDataReader.IsDBNull(ordinal2))
				{
					getItemsItem.StartTime = sqlDataReader.GetDateTime(ordinal2);
				}
				if (!sqlDataReader.IsDBNull(ordinal3))
				{
					getItemsItem.StopTime = sqlDataReader.GetDateTime(ordinal3);
				}
				if (!sqlDataReader.IsDBNull(ordinal4))
				{
					getItemsItem.ErrorCode = sqlDataReader.GetInt32(ordinal4);
				}
				if (!sqlDataReader.IsDBNull(ordinal5))
				{
					getItemsItem.InputFile = sqlDataReader.GetString(ordinal5);
				}
				if (!sqlDataReader.IsDBNull(ordinal6))
				{
					getItemsItem.OutputFile = sqlDataReader.GetString(ordinal6);
				}
				linkedList.AddLast(getItemsItem);
			}
			return linkedList;
		}
		catch (SqlException sqlException)
		{
			Log.SendSqlExceptionTag(1832022322u, Log.Category.ObjectModel, sqlException, "{0:T}: GetItems {1} Exception", this, ucid);
			throw;
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832022323u, Log.Category.ObjectModel, exc, "{0:T}: GetItems {1} Exception", this, ucid);
			throw;
		}
	}

	internal bool HasActiveJobs()
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_HasActiveJobs");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		try
		{
			TraceConnectionString(Log.Category.DatabaseInteraction);
			int num = SqlSession.ExecuteNonQuery(sqlCommand);
			return num != 0;
		}
		catch (SqlException sqlException)
		{
			Log.SendSqlExceptionTag(1832022324u, Log.Category.DatabaseInteraction, sqlException, "{0:T}: HasActiveJobs Exception", this);
			throw;
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832022325u, Log.Category.DatabaseInteraction, exc, "{0:T}: HasActiveJobs Exception", this);
			throw;
		}
	}

	internal static SPDatabaseParameters CreateDatabaseParams(string serviceAppname, string databaseName, string databaseServer, string databaseUsername, string databasePassword)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		SPDatabaseParameterOptions val = (SPDatabaseParameterOptions)0;
		if (string.IsNullOrEmpty(databaseName))
		{
			databaseName = serviceAppname;
			val = (SPDatabaseParameterOptions)1;
		}
		if (string.IsNullOrEmpty(databaseServer))
		{
			databaseServer = SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource;
		}
		return SPDatabaseParameters.CreateParameters(databaseName, databaseServer, databaseUsername, databasePassword, (string)null, val);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return ((SPPersistedObject)(object)this).ToTraceString(format, "Database", formatProvider);
	}

	internal void CancelUnfinishedJobs()
	{
		Log.TraceTag(1832022326u, Log.Category.BackupRestore, Log.Level.Info, "{0:T}: Marking not-started and in-progress jobs as canceled", this);
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_CancelAllActiveJobs"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			try
			{
				TraceConnectionString(Log.Category.ServiceInit);
				SqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException sqlException)
			{
				Log.SendSqlExceptionTag(1832022327u, Log.Category.BackupRestore, sqlException, "{0:T}: Exception occurred canceling unfinished jobs", this);
				throw;
			}
			catch (Exception exc)
			{
				Log.SendExceptionTag(1832022328u, Log.Category.BackupRestore, exc, "{0:T}: Exception occurred canceling unfinished jobs", this);
				throw;
			}
		}
		Log.TraceTag(1832022329u, Log.Category.BackupRestore, Log.Level.Verbose, "{0:T}: Successfully canceled unfinished jobs", this);
	}

	public override bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (!((SPDatabase)this).OnPostRestore(sender, info))
		{
			return false;
		}
		((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, "{0:T}: Begin canceling unfinished jobs", new object[1] { this }));
		CancelUnfinishedJobs();
		((SPBackupRestoreInformation)info).Log((SPBackupRestoreLogSeverity)7, string.Format(CultureInfo.InvariantCulture, "{0:T}: End canceling unfinished jobs", new object[1] { this }));
		return true;
	}
}
