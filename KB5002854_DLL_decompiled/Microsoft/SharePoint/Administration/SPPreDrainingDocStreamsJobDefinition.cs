using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("001a7ca8-ccdc-435d-9b89-00ce5f885e4f")]
internal class SPPreDrainingDocStreamsJobDefinition : SPContentDatabaseJobDefinition
{
	internal struct CurrentPositionOnDocStreams
	{
		public Guid SiteId;

		public Guid DocId;

		public byte Partition;

		public long Bsn;

		public static CurrentPositionOnDocStreams Empty()
		{
			return new CurrentPositionOnDocStreams
			{
				SiteId = Guid.Empty,
				DocId = Guid.Empty,
				Partition = 0,
				Bsn = 0L
			};
		}
	}

	internal const string DefaultName = "job-predrain-docstreams-abs";

	private SPABSHashChecker _absHashChecker;

	internal SqlSession _SqlMetadataDatabaseSession;

	[Persisted]
	internal SPEncryptedString _SqlMetadataDatabaseConnectionString;

	[Persisted]
	public Guid CurrentRunId = Guid.Empty;

	[Persisted]
	internal MetadataDbMode _DbMode;

	[Persisted]
	internal string _sqlAzureServers;

	[Persisted]
	internal string _customerName;

	public string CustomerName
	{
		get
		{
			return _customerName;
		}
		set
		{
			_customerName = value;
		}
	}

	public string SqlAzureServers
	{
		get
		{
			return _sqlAzureServers;
		}
		set
		{
			_sqlAzureServers = value;
		}
	}

	public MetadataDbMode DbMode
	{
		get
		{
			return _DbMode;
		}
		set
		{
			_DbMode = value;
		}
	}

	public SqlSession SqlMetadataDatabaseSession
	{
		get
		{
			if (_SqlMetadataDatabaseSession == null)
			{
				_SqlMetadataDatabaseSession = new SqlSession(SPSecureString.ToString(_SqlMetadataDatabaseConnectionString.SecureStringValue));
			}
			return _SqlMetadataDatabaseSession;
		}
	}

	public string SqlMetadataDatabaseConnectionString
	{
		get
		{
			if (!(_SqlMetadataDatabaseConnectionString != null))
			{
				return null;
			}
			return SPSecureString.ToString(_SqlMetadataDatabaseConnectionString.SecureStringValue);
		}
		set
		{
			if (_SqlMetadataDatabaseConnectionString == null)
			{
				_SqlMetadataDatabaseConnectionString = new SPEncryptedString(null, this);
			}
			if (_SqlMetadataDatabaseConnectionString != null)
			{
				_SqlMetadataDatabaseConnectionString.UpdateSecureStringValue(SPSecureString.FromString(value));
				return;
			}
			throw new InvalidOperationException("Failed to create the SPEncryptedString object for connection string");
		}
	}

	public override string DisplayName => "Pre-Drain Process for Abs for DvNext Migrations";

	public override string Description => "job to move the inline streams to abs without talking to abs";

	public SPPreDrainingDocStreamsJobDefinition()
	{
	}

	public SPPreDrainingDocStreamsJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		try
		{
			if (!SPRemoteBlobStorageSettings.AbsEnabled)
			{
				ULS.SendTraceTag(19994382u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "ABS Pre-Draining job enabled, but we are unable to get an AbsBlobStore.");
				throw new SPException("Abs is not enabled on this farm.");
			}
			if (!SPFarm.Local.ServerDebugFlags.Contains(6014))
			{
				ULS.SendTraceTag(19994383u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "The Server Debug Flag for Pre-Drain is not enabled.");
				throw new SPException("Pre-Drain server debug flag is not enabled");
			}
			if (!SPFarm.Local.ServerDebugFlags.Contains(6015))
			{
				ULS.SendTraceTag(19994384u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Debug Flag to leave content inline has to be enabled.");
				throw new SPException("Debug Flag to leave content inline has to be enabled.");
			}
			using (_absHashChecker = new SPABSHashChecker())
			{
				base.Execute(jobState);
			}
			_absHashChecker = null;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19994385u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "PreDrain failed because of {0}", ex);
			throw ex;
		}
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		ULS.SendTraceTag(19994386u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Starting the execution of pre Drain job");
		if (jobState.ShouldStop)
		{
			ULS.SendTraceTag(20063905u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "pre drain timer job is signaled for stop");
			return;
		}
		if (!SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase) || !contentDatabase.SupportsWholeDBForABSDraining)
		{
			ULS.SendTraceTag(20063906u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Abs pre draining is disabled on this database");
			return;
		}
		if (!contentDatabase.DrainingToAbsTimerJobEnabled)
		{
			ULS.SendTraceTag(20063907u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Draining to ABS timer job has been disabled on this database");
			return;
		}
		SPDrainingDocStreamsJobDefinition sPDrainingDocStreamsJobDefinition = (SPDrainingDocStreamsJobDefinition)contentDatabase.WebApplication.JobDefinitions.GetValue(typeof(SPDrainingDocStreamsJobDefinition), "job-drain-docstreams-abs");
		if (sPDrainingDocStreamsJobDefinition != null && !sPDrainingDocStreamsJobDefinition.IsDisabled)
		{
			throw new SPException("The draining timerjob is on, so this can't run.");
		}
		jobState["PreDrain"] = true;
		if (DbMode == MetadataDbMode.DedicatedDb)
		{
			ULS.SendTraceTag(20063936u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Update the connection string as we need to store ABS in its dedicated SQL Azure DB ");
			SqlMetadataDatabaseConnectionString = PreDrainHelper.BuildSqlConnectionString(SqlAzureServers, contentDatabase.Id.ToString(), contentDatabase.Name, CustomerName, SqlMetadataDatabaseConnectionString);
		}
		if (!DrainContentDatabase(contentDatabase, jobState))
		{
			ULS.SendTraceTag(19994387u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "DrainContentDatabase returned that it is not complete, so will wait until next run to finish");
		}
		else if (!UpdateAzureDatabaseWithAbsInfoFromContentDatabase(contentDatabase, jobState))
		{
			ULS.SendTraceTag(19994388u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "UpdateAzureDatabaseWithAbsInfoFromContentDatabase returned that it is not complete, so will wait until next run to finish");
		}
	}

	internal bool DrainContentDatabase(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		long num = contentDatabase.DrainStreamsToABSStore(_absHashChecker, base.FetchLimit, jobState);
		ULS.SendTraceTag(19994389u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "We drained {0} bytes of blobs", num);
		return num < 1073741824;
	}

	internal bool UpdateAzureDatabaseWithAbsInfoFromContentDatabase(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (jobState.ShouldStop)
		{
			ULS.SendTraceTag(20063937u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "pre drain timer job is signaled for stop");
			return false;
		}
		CurrentPositionOnDocStreams lastEntryInAzureDatabase = GetLastEntryInAzureDatabase(contentDatabase);
		int num = 0;
		int num2 = 0;
		ULS.SendTraceTag(19994390u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Last entry from Azure database is siteid [{0}] docId [{1}] partition [{2}] bsn [{3}]", lastEntryInAzureDatabase.SiteId, lastEntryInAzureDatabase.DocId, lastEntryInAzureDatabase.Partition, lastEntryInAzureDatabase.Bsn);
		for (int i = 0; i < base.FetchLimit; i++)
		{
			if (jobState.ShouldStop)
			{
				break;
			}
			try
			{
				using SqlCommand command = (SqlCommand)SPStoredProceduresContent.proc_GetDocStreamsAbsInfoForABSPreDrain((int)base.FetchLimit, lastEntryInAzureDatabase.SiteId, lastEntryInAzureDatabase.DocId, lastEntryInAzureDatabase.Partition, lastEntryInAzureDatabase.Bsn);
				DataTable tvp_DocStreamsAbsInfo;
				using SqlCommand command2 = GenerateSqlCommandForInsertIntoAzureDatabase(contentDatabase.Id, out tvp_DocStreamsAbsInfo);
				using SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(command);
				ULS.SendTraceTag(19994391u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Get Blobs command is Batch size [{0}] FromsiteId [{1}], FromDocId [{2}] FromPartition [{3}] from Bsn [{4}] ", new int?((int)base.FetchLimit), lastEntryInAzureDatabase.SiteId, lastEntryInAzureDatabase.DocId, lastEntryInAzureDatabase.Partition, lastEntryInAzureDatabase.Bsn);
				ULS.SendTraceTag(19994392u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Put blobs command run for DB [{0}]", contentDatabase.Id);
				while (sqlDataReader.Read())
				{
					DataRow dataRow = tvp_DocStreamsAbsInfo.NewRow();
					dataRow["SiteId"] = (Guid)sqlDataReader["SiteId"];
					dataRow["DocId"] = (Guid)sqlDataReader["DocId"];
					dataRow["Partition"] = (byte)sqlDataReader["Partition"];
					dataRow["Bsn"] = (long)sqlDataReader["Bsn"];
					dataRow["Size"] = (int)sqlDataReader["Size"];
					dataRow["Type"] = (byte)sqlDataReader["Type"];
					dataRow["AbsId"] = (Guid)sqlDataReader["AbsId"];
					dataRow["AbsInfo"] = (byte[])sqlDataReader["AbsInfo"];
					dataRow["HashValue"] = (byte[])sqlDataReader["HashValue"];
					tvp_DocStreamsAbsInfo.Rows.Add(dataRow);
					num2++;
				}
				if (tvp_DocStreamsAbsInfo.Rows.Count <= 0)
				{
					ULS.SendTraceTag(19994393u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "No rows were returned by get blob, so we are done");
					return true;
				}
				SqlMetadataDatabaseSession.ExecuteNonQuery(command2);
				lastEntryInAzureDatabase.SiteId = (Guid)tvp_DocStreamsAbsInfo.Rows[tvp_DocStreamsAbsInfo.Rows.Count - 1]["SiteId"];
				lastEntryInAzureDatabase.DocId = (Guid)tvp_DocStreamsAbsInfo.Rows[tvp_DocStreamsAbsInfo.Rows.Count - 1]["DocId"];
				lastEntryInAzureDatabase.Partition = (byte)tvp_DocStreamsAbsInfo.Rows[tvp_DocStreamsAbsInfo.Rows.Count - 1]["Partition"];
				lastEntryInAzureDatabase.Bsn = (long)tvp_DocStreamsAbsInfo.Rows[tvp_DocStreamsAbsInfo.Rows.Count - 1]["Bsn"];
			}
			catch (Exception ex)
			{
				num++;
				ULS.SendTraceTag(19994394u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "We had {0} failures and exception {1}", num, ex);
				if (num > 5)
				{
					throw ex;
				}
			}
		}
		return false;
	}

	internal CurrentPositionOnDocStreams GetLastEntryInAzureDatabase(SPContentDatabase contentDatabase)
	{
		using SqlCommand sqlCommand = new SqlCommand("proc_GetLastEntryForDatabase");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.AddWithValue("@CurrentRunId", CurrentRunId);
		sqlCommand.Parameters.AddWithValue("@DatabaseId", contentDatabase.Id);
		using SqlDataReader sqlDataReader = SqlMetadataDatabaseSession.ExecuteReader(sqlCommand);
		if (!sqlDataReader.Read())
		{
			ULS.SendTraceTag(19994395u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "No value back from the SQL Azure table, return empty");
			return CurrentPositionOnDocStreams.Empty();
		}
		Guid guid = (Guid)sqlDataReader["LastScanSiteId"];
		Guid guid2 = (Guid)sqlDataReader["LastScanDocId"];
		byte b = (byte)sqlDataReader["LastScanPartition"];
		long num = (long)sqlDataReader["LastScanBSN"];
		ULS.SendTraceTag(19994396u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Returning siteid [{0}] docId [{1}] partition [{2}] bsn [{3}]", guid, guid2, b, num);
		return new CurrentPositionOnDocStreams
		{
			SiteId = guid,
			DocId = guid2,
			Partition = b,
			Bsn = num
		};
	}

	internal SqlCommand GenerateSqlCommandForInsertIntoAzureDatabase(Guid databaseId, out DataTable tvp_DocStreamsAbsInfo)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_PutAbsInfoInformation");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		tvp_DocStreamsAbsInfo = new DataTable();
		tvp_DocStreamsAbsInfo.Columns.Add("SiteId", typeof(Guid));
		tvp_DocStreamsAbsInfo.Columns.Add("DocId", typeof(Guid));
		tvp_DocStreamsAbsInfo.Columns.Add("Partition", typeof(byte));
		tvp_DocStreamsAbsInfo.Columns.Add("Bsn", typeof(long));
		tvp_DocStreamsAbsInfo.Columns.Add("Size", typeof(int));
		tvp_DocStreamsAbsInfo.Columns.Add("Type", typeof(byte));
		tvp_DocStreamsAbsInfo.Columns.Add("AbsId", typeof(Guid));
		tvp_DocStreamsAbsInfo.Columns.Add("AbsInfo", typeof(byte[]));
		tvp_DocStreamsAbsInfo.Columns.Add("HashValue", typeof(byte[]));
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@newStreams", SqlDbType.Structured);
		sqlParameter.Value = tvp_DocStreamsAbsInfo;
		sqlParameter.TypeName = "dbo.tvp_DocStreamsAbsInfo";
		sqlCommand.Parameters.AddWithValue("@CurrentRunId", CurrentRunId);
		sqlCommand.Parameters.AddWithValue("@DatabaseId", databaseId);
		ULS.SendTraceTag(19994397u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "GenerateSqlCommandForInsertIntoAzureDatabase values are CurrentRunId [{0}], Database ID [{1}]", CurrentRunId, databaseId);
		return sqlCommand;
	}
}
