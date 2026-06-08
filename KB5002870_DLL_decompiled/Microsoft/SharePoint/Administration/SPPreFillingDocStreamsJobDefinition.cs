using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("d77a0ee2-c351-4c70-b913-25d7fb04ed3f")]
internal class SPPreFillingDocStreamsJobDefinition : SPContentDatabaseJobDefinition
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

	internal const string DefaultName = "job-replaydrain-docstreams-abs";

	internal const string DatabaseInformationString = "c_PreFillAbsJobStatus_{0}";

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

	[Persisted]
	internal int _maxThreads;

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

	public int MaxThreads
	{
		get
		{
			return _maxThreads;
		}
		set
		{
			_maxThreads = value;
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
			if (_SqlMetadataDatabaseConnectionString != null)
			{
				return SPSecureString.ToString(_SqlMetadataDatabaseConnectionString.SecureStringValue);
			}
			return null;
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

	public override string DisplayName => "Pre-Filling Process for Abs for DvNext Migrations";

	public override string Description => "job to fill ABSInfo without talking to azure blob";

	public SPPreFillingDocStreamsJobDefinition()
	{
	}

	public SPPreFillingDocStreamsJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		ULS.SendTraceTag(19994398u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Starting the execution of Replay Drain job ");
		if (jobState.ShouldStop)
		{
			ULS.SendTraceTag(19994399u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Timer job is returning because it was asked to stop");
			return;
		}
		if (!SPRemoteBlobStorageSettings.AbsEnabled)
		{
			ULS.SendTraceTag(19994400u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "ABS Pre-Draining job enabled, but we are unable to get an AbsBlobStore.");
			throw new SPException("Abs is not enabled on this farm.");
		}
		if (!SPFarm.Local.ServerDebugFlags.Contains(6014))
		{
			ULS.SendTraceTag(19994401u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "The Server Debug Flag for Pre-Drain is not enabled.");
			throw new SPException("Pre-Drain server debug flag is not enabled");
		}
		if (SPFarm.Local.ServerDebugFlags.Contains(6015))
		{
			ULS.SendTraceTag(19994402u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Debug Flag to leave content inline has to be disabled.");
			throw new SPException("Debug Flag to leave content inline has to be disabled.");
		}
		if (!SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase) || !contentDatabase.SupportsWholeDBForABSDraining)
		{
			ULS.SendTraceTag(19994403u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Current content database doesn't support ABS Draining");
			throw new SPException("Current content database doesn't support ABS Draining");
		}
		if (!contentDatabase.DrainingToAbsTimerJobEnabled)
		{
			ULS.SendTraceTag(19994432u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "drain product job is enabled on thsi content db");
			throw new SPException("drain product job is enabled on thsi content db");
		}
		if (DbMode == MetadataDbMode.DedicatedDb)
		{
			ULS.SendTraceTag(20063938u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Update the connection string as we need to store ABS in its dedicated SQL Azure DB ");
			SqlMetadataDatabaseConnectionString = PreDrainHelper.BuildSqlConnectionString(SqlAzureServers, contentDatabase.Id.ToString(), contentDatabase.Name, CustomerName, SqlMetadataDatabaseConnectionString);
		}
		int maxDegreeOfParallelism = 100;
		if (MaxThreads != 0)
		{
			maxDegreeOfParallelism = MaxThreads;
		}
		SPSiteCollection sites = contentDatabase.Sites;
		Parallel.ForEach(sites, new ParallelOptions
		{
			MaxDegreeOfParallelism = maxDegreeOfParallelism
		}, delegate(SPSite site)
		{
			ULS.SendTraceTag(20526624u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Writing rows for Site {0}", site.SiteId);
			FillDatabaseFromAzure(contentDatabase, jobState, site.SiteId);
			ULS.SendTraceTag(20526625u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Writing rows for Site {0} done", site.SiteId);
		});
	}

	internal bool FillDatabaseFromAzure(SPContentDatabase contentDatabase, SPJobState jobState, Guid site)
	{
		int num = 0;
		int num2 = 0;
		string text = $"c_PreFillAbsJobStatus_{site}";
		ULS.SendTraceTag(20526626u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Getting last poistion for using name {0}", text);
		CurrentPositionOnDocStreams currentPostion = GenerateCurrentPositionOnContentDatabase(contentDatabase, text, site);
		for (int i = 0; i < base.FetchLimit; i++)
		{
			if (jobState.ShouldStop)
			{
				break;
			}
			try
			{
				ULS.SendTraceTag(19994433u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Current position from the content database is siteId [{0}] docId [{1}] partition [{2}] bsn [{3}]", currentPostion.SiteId, currentPostion.DocId, currentPostion.Partition, currentPostion.Bsn);
				using SqlCommand command = GenerateGetBlobsCommandForMetadataDatabase(contentDatabase, currentPostion);
				SPStoredProceduresContent.tvpABSPreDrainStreamData newStreamData;
				using SqlCommand command2 = (SqlCommand)SPStoredProceduresContent.proc_PutDocStreamsForABSPreDrain(out newStreamData);
				CurrentPositionOnDocStreams currentPositionOnDocStreams = CurrentPositionOnDocStreams.Empty();
				using (SqlDataReader sqlDataReader = SqlMetadataDatabaseSession.ExecuteReader(command))
				{
					while (sqlDataReader.Read())
					{
						newStreamData.Add((Guid)sqlDataReader["SiteId"], (Guid)sqlDataReader["DocId"], (long)sqlDataReader["Bsn"], (byte)sqlDataReader["Partition"], (int)sqlDataReader["Size"], (byte)sqlDataReader["Type"], (Guid)sqlDataReader["AbsId"], (byte[])sqlDataReader["AbsInfo"], (byte[])sqlDataReader["HashValue"]);
						currentPositionOnDocStreams.SiteId = (Guid)sqlDataReader["SiteId"];
						currentPositionOnDocStreams.DocId = (Guid)sqlDataReader["DocId"];
						currentPositionOnDocStreams.Bsn = (long)sqlDataReader["Bsn"];
						currentPositionOnDocStreams.Partition = (byte)sqlDataReader["Partition"];
						num2++;
					}
				}
				if (currentPositionOnDocStreams.SiteId == Guid.Empty)
				{
					ULS.SendTraceTag(19994434u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "We finished filling the database");
					return true;
				}
				contentDatabase.SqlSession.ExecuteNonQuery(command2);
				currentPostion = currentPositionOnDocStreams;
			}
			catch (Exception ex)
			{
				num++;
				ULS.SendTraceTag(19994435u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "We had {0} failures and exception {1}", num, ex);
				if (num > 5)
				{
					throw ex;
				}
			}
		}
		ULS.SendTraceTag(19994436u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "We had processed {0} blobs", num2);
		return false;
	}

	internal CurrentPositionOnDocStreams GenerateCurrentPositionOnContentDatabase(SPContentDatabase contentDatabase, string dbInformationString, Guid site)
	{
		string databaseInformation = contentDatabase.GetDatabaseInformation(dbInformationString);
		if (databaseInformation == null)
		{
			return new CurrentPositionOnDocStreams
			{
				SiteId = site,
				DocId = Guid.Empty,
				Partition = 0,
				Bsn = 0L
			};
		}
		ULS.SendTraceTag(19994437u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "The Last Updated postion was {0}", databaseInformation);
		string[] array = databaseInformation.Split(';');
		return new CurrentPositionOnDocStreams
		{
			SiteId = Guid.Parse(array[0]),
			DocId = Guid.Parse(array[1]),
			Partition = byte.Parse(array[2]),
			Bsn = long.Parse(array[3])
		};
	}

	internal SqlCommand GenerateGetBlobsCommandForMetadataDatabase(SPContentDatabase contentDatabase, CurrentPositionOnDocStreams currentPostion)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_GetDocStreamsAbsInfoForABSPreDrain");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@BatchSize", SqlDbType.Int);
		sqlCommand.Parameters.Add("@FromSiteId", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters.Add("@FromDocId", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters.Add("@FromPartition", SqlDbType.TinyInt);
		sqlCommand.Parameters.Add("@FromBSN", SqlDbType.BigInt);
		sqlCommand.Parameters.Add("@DatabaseId", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters["@BatchSize"].Value = base.FetchLimit;
		sqlCommand.Parameters["@FromSiteId"].Value = currentPostion.SiteId;
		sqlCommand.Parameters["@FromDocId"].Value = currentPostion.DocId;
		sqlCommand.Parameters["@FromPartition"].Value = currentPostion.Partition;
		sqlCommand.Parameters["@FromBSN"].Value = currentPostion.Bsn;
		sqlCommand.Parameters["@DatabaseId"].Value = contentDatabase.Id;
		ULS.SendTraceTag(19994438u, ULSCat.msoulscat_wss_ABSPreDrain, ULSTraceLevel.Medium, "Batch size [{0}], FromSiteId [{1}], FromDocId [{2}], FromPartition [{3}], FromBSN [{4}], DatabaseId [{5}]", base.FetchLimit, currentPostion.SiteId, currentPostion.DocId, currentPostion.Partition, currentPostion.Bsn, contentDatabase.Id);
		return sqlCommand;
	}
}
