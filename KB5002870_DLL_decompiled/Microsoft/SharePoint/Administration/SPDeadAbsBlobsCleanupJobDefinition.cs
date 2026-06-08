using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using AbsBlobStore;
using AzureJobs.Logging;
using AzureJobs.RemoteFunctions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("440501ED-C539-4DAE-97BC-61B7294188D3")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPDeadAbsBlobsCleanupJobDefinition : SPContentDatabaseJobDefinition
{
	private class DeadAbsBlobsAbsHelper : IDeadAbsBlobsAbsHelper
	{
		private bool _enableDeadBlobsDeletion;

		private int _batchSize;

		private string _databaseName;

		private static readonly Guid IsLocatorInStoreKillswitch = new Guid("ca63b32f-eb72-4d87-aabd-b47637423122");

		public DeadAbsBlobsAbsHelper(bool enableDeadBlobsDeletion, int batchSize, string databaseName)
		{
			_enableDeadBlobsDeletion = enableDeadBlobsDeletion;
			_batchSize = batchSize;
			_databaseName = databaseName;
		}

		public bool SendAzureJobsMessage(IEnumerable<BlobRecord> deadBlobs)
		{
			AzureJobsLog.Log = new ABSBlobStoreLog();
			bool result = false;
			Guid guid = ULS.CorrelationGetVisibleID();
			try
			{
				if (_enableDeadBlobsDeletion)
				{
					BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
					AbsHostRuntimeReadOnlyConfig absRuntimeConfig = AbsHostServices.Instance.GetAbsRuntimeConfig(guid);
					List<RemoteFunction> list = new List<RemoteFunction>(_batchSize);
					if (deadBlobs != null && absRuntimeConfig.AzureJobsConfig != null)
					{
						foreach (BlobRecord deadBlob in deadBlobs)
						{
							if (SPKillSwitch.IsActivated(IsLocatorInStoreKillswitch, "1/18/2018", "ABS Incremental Delete Timer Job Locator In Store Check"))
							{
								if (currentContentAbsStore.IsLocatorInStore(deadBlob.AbsLocatorId))
								{
									list.Add(new IncrementalBlobDeleteFunction(deadBlob.SiteId, deadBlob.AbsId, deadBlob.AbsLocatorId, deadBlob.Partition, deadBlob.Size));
									continue;
								}
								ULS.SendTraceTag(24392597u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "IsLocatorInStore() evaluated to false (Not in the current store), blob {0}", deadBlob);
							}
							else
							{
								list.Add(new IncrementalBlobDeleteFunction(deadBlob.SiteId, deadBlob.AbsId, deadBlob.AbsLocatorId, deadBlob.Partition, deadBlob.Size));
							}
						}
					}
					result = AbsHostServices.AddAzureJobFunctions(_databaseName, guid, absRuntimeConfig.AzureJobsConfig, _batchSize, list);
				}
				else
				{
					ULS.SendTraceTag(24147328u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "not invoking AzureJob because enableDeadBlobsDeletion evaluated to false");
				}
				return result;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24147329u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "invoking AzureJob threw exception: {0}", ex);
				return false;
			}
		}
	}

	private class DeadAbsBlobsDbHelper : IDeadAbsBlobsDbHelper
	{
		private SqlSession _session;

		private bool _supportsPartitionInDeadAbsBlobs;

		public DeadAbsBlobsDbHelper(SqlSession session, bool SupportsPartitionInDeadAbsBlobs)
		{
			_session = session;
			_supportsPartitionInDeadAbsBlobs = SupportsPartitionInDeadAbsBlobs;
		}

		public BlobEvalResult EvalDeadBlobs(BlobEvalRequest request)
		{
			bool hasMoreBlobs = false;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			ulong num4 = 0uL;
			ulong num5 = 0uL;
			ulong num6 = 0uL;
			List<BlobRecord> list = new List<BlobRecord>();
			List<BlobRecord> list2 = new List<BlobRecord>();
			List<BlobRecord> list3 = new List<BlobRecord>();
			SPStoredProceduresContent.tvpArrayOfGuids IncludeSiteIds;
			SPStoredProceduresContent.tvpArrayOfGuids ExcludeSiteIds;
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EvalDeadAbsBlobs(request.BatchSize, out IncludeSiteIds, out ExcludeSiteIds, request.Eval1DateUtc, request.KeepSkippedBlobs))
			{
				if (request.IncludeSiteIds != null)
				{
					foreach (Guid includeSiteId in request.IncludeSiteIds)
					{
						IncludeSiteIds.Add(includeSiteId);
					}
				}
				if (request.ExcludeSiteIds != null)
				{
					foreach (Guid excludeSiteId in request.ExcludeSiteIds)
					{
						ExcludeSiteIds.Add(excludeSiteId);
					}
				}
				using (SqlDataReader sqlDataReader = _session.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						Guid guid2 = sqlDataReader.GetGuid(1);
						string absLocatorId = sqlDataReader.GetString(2);
						int @int = sqlDataReader.GetInt32(3);
						DateTime dateTime = sqlDataReader.GetDateTime(4);
						byte b = sqlDataReader.GetByte(5);
						byte partition = 0;
						if (_supportsPartitionInDeadAbsBlobs)
						{
							partition = sqlDataReader.GetByte(6);
						}
						BlobRecord item = new BlobRecord(guid, guid2, absLocatorId, @int, partition, dateTime, b);
						switch (b)
						{
						case 1:
							list.Add(item);
							num++;
							num4 += (ulong)@int;
							break;
						case 4:
						case 5:
							if (request.KeepSkippedBlobs)
							{
								list2.Add(item);
								num3++;
								num6 += (ulong)@int;
							}
							else
							{
								list3.Add(item);
								num2++;
								num5 += (ulong)@int;
							}
							break;
						case 2:
						case 3:
							list3.Add(item);
							num2++;
							num5 += (ulong)@int;
							break;
						}
					}
					sqlDataReader.NextResult();
					if (sqlDataReader.Read())
					{
						hasMoreBlobs = sqlDataReader.GetBoolean(0);
					}
				}
				if (sPSqlCommand.ReturnValue != 0)
				{
					throw SPException.FromWin32(sPSqlCommand.ReturnValue);
				}
			}
			return new BlobEvalResult(hasMoreBlobs, num, num4, list, num3, num6, list2, num2, num5, list3);
		}

		public void ClearDeadBlobs(IEnumerable<BlobRecord> deadBlobs)
		{
			SPStoredProceduresContent.tvpDeadAbsBlobs DeadBlobs;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_ClearDeadAbsBlobs(out DeadBlobs);
			if (deadBlobs == null || !deadBlobs.Any())
			{
				return;
			}
			foreach (BlobRecord deadBlob in deadBlobs)
			{
				DeadBlobs.Add(deadBlob.SiteId, deadBlob.AbsId);
			}
			_session.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				throw SPException.FromWin32(sPSqlCommand.ReturnValue);
			}
		}

		public void ProcessSkippedBlobs(IEnumerable<BlobRecord> skippedBlobs)
		{
			if (skippedBlobs == null)
			{
				return;
			}
			foreach (BlobRecord skippedBlob in skippedBlobs)
			{
				ULS.SendTraceTag(24147330u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "blob skipped {0}", skippedBlob);
			}
		}

		public void ProcessClearedBlobs(IEnumerable<BlobRecord> clearedBlobs)
		{
			if (clearedBlobs == null)
			{
				return;
			}
			foreach (BlobRecord clearedBlob in clearedBlobs)
			{
				ULS.SendTraceTag(24147331u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "blob cleared (ignored and cleared from the database) {0}", clearedBlob);
			}
		}
	}

	private const byte DEADBLOBS_UNPROCESSED = 0;

	private const byte DEADBLOBS_DEAD = 1;

	private const byte DEADBLOBS_ABSID_IN_DOCSTREAMS = 2;

	private const byte DEADBLOBS_SITEID_NOTIN_ALLSITES = 3;

	private const byte DEADBLOBS_SITEID_NOTIN_LOCALINCLUDESITEIDS = 4;

	private const byte DEADBLOBS_SITEID_IN_LOCALEXCLUDESITEIDS = 5;

	private const byte DEADBLOB_CONTENTPARTITION = 0;

	public const string DefaultName = "job-DeadAbsBlobs-Cleanup";

	public override string DisplayName => "Clear dead ABS blobs";

	public override string Description => "Job to evaluate and clear dead ABS blobs";

	public SPDeadAbsBlobsCleanupJobDefinition()
	{
	}

	public SPDeadAbsBlobsCleanupJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase) || jobState.ShouldStop)
		{
			ULS.SendTraceTag(24147332u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "returning from Execute for content database [{0}] because CanProcessContentDatabase evaluated to false or jobState.ShouldStop was true", contentDatabase.Name);
			return;
		}
		if (!contentDatabase.IncrementalBlobDeleteEnableTimerJob)
		{
			ULS.SendTraceTag(24147333u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "returning from Execute for content database [{0}] because IncrementalBlobDeleteEnableTimerJob was set to false", contentDatabase.Name);
			return;
		}
		if (!SPRemoteBlobStorageSettings.AbsEnabled)
		{
			ULS.SendTraceTag(24147334u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "returning from Execute for content database [{0}] because SPRemoteBlobStorageSettings.AbsEnabled was set to false", contentDatabase.Name);
			return;
		}
		BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
		if (currentContentAbsStore == null)
		{
			ULS.SendTraceTag(24147335u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "returning from Execute for content database [{0}] because we were unable to get an instance of AbsStore", contentDatabase.Name);
			return;
		}
		DeadAbsBlobsDbHelper dbHelper = new DeadAbsBlobsDbHelper(contentDatabase.SqlSession, contentDatabase.SupportsPartitionInDeadAbsBlobs);
		DeadAbsBlobsAbsHelper absHelper = new DeadAbsBlobsAbsHelper(contentDatabase.IncrementalBlobDeleteEnableDeadBlobDeletion, contentDatabase.IncrementalBlobDeleteBatchSize, contentDatabase.Name);
		BlobEvalRequest blobEvalRequest = new BlobEvalRequest(contentDatabase.IncrementalBlobDeleteBatchSize, contentDatabase.IncrementalBlobDeleteIncludeSiteIds, contentDatabase.IncrementalBlobDeleteExcludeSiteIds, DateTime.UtcNow.AddDays(-contentDatabase.IncrementalBlobDeleteEval1PeriodDays), contentDatabase.IncrementalBlobDeleteKeepSkippedBlobs);
		SPReliabilityMonitorBase.WriteUsageTag(24147336u, "log inputs to DeadAbsBlobsProcessor", null, default(Guid), new Dictionary<string, object>
		{
			{ "maxIterations", base.FetchLimit },
			{ "maxJobRunTimeMinutes", base.JobRunTime },
			{ "batchSize", blobEvalRequest.BatchSize },
			{ "includeSiteIds", blobEvalRequest.IncludeSiteIds },
			{ "excludeSiteIds", blobEvalRequest.ExcludeSiteIds },
			{ "eval1DateUtc", blobEvalRequest.Eval1DateUtc },
			{ "keepSkippedBlobs", blobEvalRequest.KeepSkippedBlobs }
		});
		ULS.SendTraceTag(24147337u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "DeadAbsBlobsProcessor inputs: [maxIterations={0}], [maxJobRunTimeMinutes={1}], [batchSize={2}], [includeSiteIds={3}], [excludeSiteIds={4}], [eval1DateUtc={5}], [keepSkippedBlobs={6}]", base.FetchLimit, base.JobRunTime, blobEvalRequest.BatchSize, (blobEvalRequest.IncludeSiteIds == null) ? "null" : string.Join(",", blobEvalRequest.IncludeSiteIds), (blobEvalRequest.ExcludeSiteIds == null) ? "null" : string.Join(",", blobEvalRequest.ExcludeSiteIds), blobEvalRequest.Eval1DateUtc, blobEvalRequest.KeepSkippedBlobs);
		DeadAbsBlobsProcessor deadAbsBlobsProcessor = new DeadAbsBlobsProcessor(dbHelper, absHelper, () => jobState.ShouldStop, base.FetchLimit, base.JobRunTime, blobEvalRequest);
		try
		{
			using (new SPMonitoredScope("DeadAbsBlobsProcessor.Process"))
			{
				deadAbsBlobsProcessor.Process();
			}
			SPReliabilityMonitorBase.WriteSuccessTag(24147338u, "log results of DeadAbsBlobsProcessor", null, default(Guid), SPLogType.Engagement, new Dictionary<string, object>
			{
				{ "DeadBlobCount", deadAbsBlobsProcessor.DeadBlobCount },
				{ "DeadBlobSize", deadAbsBlobsProcessor.DeadBlobSize },
				{ "SkippedBlobCount", deadAbsBlobsProcessor.SkippedBlobCount },
				{ "SkippedBlobSize", deadAbsBlobsProcessor.SkippedBlobSize },
				{ "ClearedBlobCount", deadAbsBlobsProcessor.ClearedBlobCount },
				{ "ClearedBlobSize", deadAbsBlobsProcessor.ClearedBlobSize },
				{ "IterationCount", deadAbsBlobsProcessor.IterationCount }
			});
			ULS.SendTraceTag(24147339u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "DeadAbsBlobsProcessor results: [DeadBlobCount={0}], [DeadBlobSize={1}], [SkippedBlobCount={2}], [SkippedBlobSize={3}], [ClearedBlobCount={4}], [ClearedBlobSize={5}], [IterationCount={6}]", deadAbsBlobsProcessor.DeadBlobCount, deadAbsBlobsProcessor.DeadBlobSize, deadAbsBlobsProcessor.SkippedBlobCount, deadAbsBlobsProcessor.SkippedBlobSize, deadAbsBlobsProcessor.ClearedBlobCount, deadAbsBlobsProcessor.ClearedBlobSize, deadAbsBlobsProcessor.IterationCount);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24147340u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "DeadAbsBlobsProcessor threw exception {0}", ex);
			SPReliabilityMonitorBase.WriteFailureTag(24147341u, "log failure from DeadAbsBlobsProcessor", null, default(Guid), SPLogType.Diagnostic, new Dictionary<string, object>
			{
				{ "exceptionMessage", ex.Message },
				{ "stackTrace", ex.StackTrace }
			});
			throw;
		}
	}
}
