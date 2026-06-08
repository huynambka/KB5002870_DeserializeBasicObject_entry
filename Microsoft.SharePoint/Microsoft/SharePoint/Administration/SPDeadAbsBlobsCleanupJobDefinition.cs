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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006FD RID: 1789
	[Guid("440501ED-C539-4DAE-97BC-61B7294188D3")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPDeadAbsBlobsCleanupJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060045B7 RID: 17847 RVA: 0x0022A46B File Offset: 0x0022866B
		public SPDeadAbsBlobsCleanupJobDefinition()
		{
		}

		// Token: 0x060045B8 RID: 17848 RVA: 0x0022A473 File Offset: 0x00228673
		public SPDeadAbsBlobsCleanupJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x060045B9 RID: 17849 RVA: 0x0022A494 File Offset: 0x00228694
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase) || jobState.ShouldStop)
			{
				ULS.SendTraceTag(24147332U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "returning from Execute for content database [{0}] because CanProcessContentDatabase evaluated to false or jobState.ShouldStop was true", new object[] { contentDatabase.Name });
				return;
			}
			if (!contentDatabase.IncrementalBlobDeleteEnableTimerJob)
			{
				ULS.SendTraceTag(24147333U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "returning from Execute for content database [{0}] because IncrementalBlobDeleteEnableTimerJob was set to false", new object[] { contentDatabase.Name });
				return;
			}
			if (!SPRemoteBlobStorageSettings.AbsEnabled)
			{
				ULS.SendTraceTag(24147334U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "returning from Execute for content database [{0}] because SPRemoteBlobStorageSettings.AbsEnabled was set to false", new object[] { contentDatabase.Name });
				return;
			}
			if (AbsHostServices.GetCurrentContentAbsStore() == null)
			{
				ULS.SendTraceTag(24147335U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "returning from Execute for content database [{0}] because we were unable to get an instance of AbsStore", new object[] { contentDatabase.Name });
				return;
			}
			SPDeadAbsBlobsCleanupJobDefinition.DeadAbsBlobsDbHelper deadAbsBlobsDbHelper = new SPDeadAbsBlobsCleanupJobDefinition.DeadAbsBlobsDbHelper(contentDatabase.SqlSession, contentDatabase.SupportsPartitionInDeadAbsBlobs);
			SPDeadAbsBlobsCleanupJobDefinition.DeadAbsBlobsAbsHelper deadAbsBlobsAbsHelper = new SPDeadAbsBlobsCleanupJobDefinition.DeadAbsBlobsAbsHelper(contentDatabase.IncrementalBlobDeleteEnableDeadBlobDeletion, contentDatabase.IncrementalBlobDeleteBatchSize, contentDatabase.Name);
			BlobEvalRequest blobEvalRequest = new BlobEvalRequest(contentDatabase.IncrementalBlobDeleteBatchSize, contentDatabase.IncrementalBlobDeleteIncludeSiteIds, contentDatabase.IncrementalBlobDeleteExcludeSiteIds, DateTime.UtcNow.AddDays((double)(-(double)contentDatabase.IncrementalBlobDeleteEval1PeriodDays)), contentDatabase.IncrementalBlobDeleteKeepSkippedBlobs);
			SPReliabilityMonitorBase.WriteUsageTag(24147336U, "log inputs to DeadAbsBlobsProcessor", null, default(Guid), new Dictionary<string, object>
			{
				{ "maxIterations", base.FetchLimit },
				{ "maxJobRunTimeMinutes", base.JobRunTime },
				{ "batchSize", blobEvalRequest.BatchSize },
				{ "includeSiteIds", blobEvalRequest.IncludeSiteIds },
				{ "excludeSiteIds", blobEvalRequest.ExcludeSiteIds },
				{ "eval1DateUtc", blobEvalRequest.Eval1DateUtc },
				{ "keepSkippedBlobs", blobEvalRequest.KeepSkippedBlobs }
			}, null);
			ULS.SendTraceTag(24147337U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "DeadAbsBlobsProcessor inputs: [maxIterations={0}], [maxJobRunTimeMinutes={1}], [batchSize={2}], [includeSiteIds={3}], [excludeSiteIds={4}], [eval1DateUtc={5}], [keepSkippedBlobs={6}]", new object[]
			{
				base.FetchLimit,
				base.JobRunTime,
				blobEvalRequest.BatchSize,
				(blobEvalRequest.IncludeSiteIds == null) ? "null" : string.Join<Guid>(",", blobEvalRequest.IncludeSiteIds),
				(blobEvalRequest.ExcludeSiteIds == null) ? "null" : string.Join<Guid>(",", blobEvalRequest.ExcludeSiteIds),
				blobEvalRequest.Eval1DateUtc,
				blobEvalRequest.KeepSkippedBlobs
			});
			DeadAbsBlobsProcessor deadAbsBlobsProcessor = new DeadAbsBlobsProcessor(deadAbsBlobsDbHelper, deadAbsBlobsAbsHelper, () => jobState.ShouldStop, base.FetchLimit, base.JobRunTime, blobEvalRequest);
			try
			{
				using (new SPMonitoredScope("DeadAbsBlobsProcessor.Process"))
				{
					deadAbsBlobsProcessor.Process();
				}
				SPReliabilityMonitorBase.WriteSuccessTag(24147338U, "log results of DeadAbsBlobsProcessor", null, default(Guid), SPLogType.Engagement, new Dictionary<string, object>
				{
					{ "DeadBlobCount", deadAbsBlobsProcessor.DeadBlobCount },
					{ "DeadBlobSize", deadAbsBlobsProcessor.DeadBlobSize },
					{ "SkippedBlobCount", deadAbsBlobsProcessor.SkippedBlobCount },
					{ "SkippedBlobSize", deadAbsBlobsProcessor.SkippedBlobSize },
					{ "ClearedBlobCount", deadAbsBlobsProcessor.ClearedBlobCount },
					{ "ClearedBlobSize", deadAbsBlobsProcessor.ClearedBlobSize },
					{ "IterationCount", deadAbsBlobsProcessor.IterationCount }
				}, null, null, null, null);
				ULS.SendTraceTag(24147339U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "DeadAbsBlobsProcessor results: [DeadBlobCount={0}], [DeadBlobSize={1}], [SkippedBlobCount={2}], [SkippedBlobSize={3}], [ClearedBlobCount={4}], [ClearedBlobSize={5}], [IterationCount={6}]", new object[] { deadAbsBlobsProcessor.DeadBlobCount, deadAbsBlobsProcessor.DeadBlobSize, deadAbsBlobsProcessor.SkippedBlobCount, deadAbsBlobsProcessor.SkippedBlobSize, deadAbsBlobsProcessor.ClearedBlobCount, deadAbsBlobsProcessor.ClearedBlobSize, deadAbsBlobsProcessor.IterationCount });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24147340U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "DeadAbsBlobsProcessor threw exception {0}", new object[] { ex });
				SPReliabilityMonitorBase.WriteFailureTag(24147341U, "log failure from DeadAbsBlobsProcessor", null, default(Guid), SPLogType.Diagnostic, new Dictionary<string, object>
				{
					{ "exceptionMessage", ex.Message },
					{ "stackTrace", ex.StackTrace }
				}, null, null, null, null);
				throw;
			}
		}

		// Token: 0x1700130A RID: 4874
		// (get) Token: 0x060045BA RID: 17850 RVA: 0x0022A9A8 File Offset: 0x00228BA8
		public override string DisplayName
		{
			get
			{
				return "Clear dead ABS blobs";
			}
		}

		// Token: 0x1700130B RID: 4875
		// (get) Token: 0x060045BB RID: 17851 RVA: 0x0022A9AF File Offset: 0x00228BAF
		public override string Description
		{
			get
			{
				return "Job to evaluate and clear dead ABS blobs";
			}
		}

		// Token: 0x04002C3F RID: 11327
		private const byte DEADBLOBS_UNPROCESSED = 0;

		// Token: 0x04002C40 RID: 11328
		private const byte DEADBLOBS_DEAD = 1;

		// Token: 0x04002C41 RID: 11329
		private const byte DEADBLOBS_ABSID_IN_DOCSTREAMS = 2;

		// Token: 0x04002C42 RID: 11330
		private const byte DEADBLOBS_SITEID_NOTIN_ALLSITES = 3;

		// Token: 0x04002C43 RID: 11331
		private const byte DEADBLOBS_SITEID_NOTIN_LOCALINCLUDESITEIDS = 4;

		// Token: 0x04002C44 RID: 11332
		private const byte DEADBLOBS_SITEID_IN_LOCALEXCLUDESITEIDS = 5;

		// Token: 0x04002C45 RID: 11333
		private const byte DEADBLOB_CONTENTPARTITION = 0;

		// Token: 0x04002C46 RID: 11334
		public const string DefaultName = "job-DeadAbsBlobs-Cleanup";

		// Token: 0x020006FF RID: 1791
		private class DeadAbsBlobsAbsHelper : IDeadAbsBlobsAbsHelper
		{
			// Token: 0x060045BD RID: 17853 RVA: 0x0022A9B6 File Offset: 0x00228BB6
			public DeadAbsBlobsAbsHelper(bool enableDeadBlobsDeletion, int batchSize, string databaseName)
			{
				this._enableDeadBlobsDeletion = enableDeadBlobsDeletion;
				this._batchSize = batchSize;
				this._databaseName = databaseName;
			}

			// Token: 0x060045BE RID: 17854 RVA: 0x0022A9D4 File Offset: 0x00228BD4
			public bool SendAzureJobsMessage(IEnumerable<BlobRecord> deadBlobs)
			{
				AzureJobsLog.Log = new ABSBlobStoreLog();
				bool flag = false;
				Guid guid = ULS.CorrelationGetVisibleID();
				bool flag2;
				try
				{
					if (this._enableDeadBlobsDeletion)
					{
						BlobStore currentContentAbsStore = AbsHostServices.GetCurrentContentAbsStore();
						AbsHostRuntimeReadOnlyConfig absRuntimeConfig = AbsHostServices.Instance.GetAbsRuntimeConfig(guid);
						List<RemoteFunction> list = new List<RemoteFunction>(this._batchSize);
						if (deadBlobs != null && absRuntimeConfig.AzureJobsConfig != null)
						{
							foreach (BlobRecord blobRecord in deadBlobs)
							{
								if (SPKillSwitch.IsActivated(SPDeadAbsBlobsCleanupJobDefinition.DeadAbsBlobsAbsHelper.IsLocatorInStoreKillswitch, "1/18/2018", "ABS Incremental Delete Timer Job Locator In Store Check"))
								{
									if (currentContentAbsStore.IsLocatorInStore(blobRecord.AbsLocatorId))
									{
										list.Add(new IncrementalBlobDeleteFunction(blobRecord.SiteId, blobRecord.AbsId, blobRecord.AbsLocatorId, blobRecord.Partition, blobRecord.Size));
									}
									else
									{
										ULS.SendTraceTag(24392597U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "IsLocatorInStore() evaluated to false (Not in the current store), blob {0}", new object[] { blobRecord });
									}
								}
								else
								{
									list.Add(new IncrementalBlobDeleteFunction(blobRecord.SiteId, blobRecord.AbsId, blobRecord.AbsLocatorId, blobRecord.Partition, blobRecord.Size));
								}
							}
						}
						flag = AbsHostServices.AddAzureJobFunctions(this._databaseName, guid, absRuntimeConfig.AzureJobsConfig, this._batchSize, list);
					}
					else
					{
						ULS.SendTraceTag(24147328U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "not invoking AzureJob because enableDeadBlobsDeletion evaluated to false");
					}
					flag2 = flag;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24147329U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "invoking AzureJob threw exception: {0}", new object[] { ex });
					flag2 = false;
				}
				return flag2;
			}

			// Token: 0x04002C47 RID: 11335
			private bool _enableDeadBlobsDeletion;

			// Token: 0x04002C48 RID: 11336
			private int _batchSize;

			// Token: 0x04002C49 RID: 11337
			private string _databaseName;

			// Token: 0x04002C4A RID: 11338
			private static readonly Guid IsLocatorInStoreKillswitch = new Guid("ca63b32f-eb72-4d87-aabd-b47637423122");
		}

		// Token: 0x02000701 RID: 1793
		private class DeadAbsBlobsDbHelper : IDeadAbsBlobsDbHelper
		{
			// Token: 0x060045C4 RID: 17860 RVA: 0x0022ABB9 File Offset: 0x00228DB9
			public DeadAbsBlobsDbHelper(SqlSession session, bool SupportsPartitionInDeadAbsBlobs)
			{
				this._session = session;
				this._supportsPartitionInDeadAbsBlobs = SupportsPartitionInDeadAbsBlobs;
			}

			// Token: 0x060045C5 RID: 17861 RVA: 0x0022ABD0 File Offset: 0x00228DD0
			public BlobEvalResult EvalDeadBlobs(BlobEvalRequest request)
			{
				bool flag = false;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				ulong num4 = 0UL;
				ulong num5 = 0UL;
				ulong num6 = 0UL;
				List<BlobRecord> list = new List<BlobRecord>();
				List<BlobRecord> list2 = new List<BlobRecord>();
				List<BlobRecord> list3 = new List<BlobRecord>();
				SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids;
				SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids2;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EvalDeadAbsBlobs(new int?(request.BatchSize), out tvpArrayOfGuids, out tvpArrayOfGuids2, new DateTime?(request.Eval1DateUtc), new bool?(request.KeepSkippedBlobs)))
				{
					if (request.IncludeSiteIds != null)
					{
						foreach (Guid guid in request.IncludeSiteIds)
						{
							tvpArrayOfGuids.Add(guid);
						}
					}
					if (request.ExcludeSiteIds != null)
					{
						foreach (Guid guid2 in request.ExcludeSiteIds)
						{
							tvpArrayOfGuids2.Add(guid2);
						}
					}
					using (SqlDataReader sqlDataReader = this._session.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess))
					{
						while (sqlDataReader.Read())
						{
							Guid guid3 = sqlDataReader.GetGuid(0);
							Guid guid4 = sqlDataReader.GetGuid(1);
							string @string = sqlDataReader.GetString(2);
							int @int = sqlDataReader.GetInt32(3);
							DateTime dateTime = sqlDataReader.GetDateTime(4);
							byte @byte = sqlDataReader.GetByte(5);
							byte b = 0;
							if (this._supportsPartitionInDeadAbsBlobs)
							{
								b = sqlDataReader.GetByte(6);
							}
							BlobRecord blobRecord = new BlobRecord(guid3, guid4, @string, @int, b, dateTime, @byte);
							switch (@byte)
							{
							case 1:
								list.Add(blobRecord);
								num++;
								num4 += (ulong)((long)@int);
								break;
							case 2:
							case 3:
								list3.Add(blobRecord);
								num2++;
								num5 += (ulong)((long)@int);
								break;
							case 4:
							case 5:
								if (request.KeepSkippedBlobs)
								{
									list2.Add(blobRecord);
									num3++;
									num6 += (ulong)((long)@int);
								}
								else
								{
									list3.Add(blobRecord);
									num2++;
									num5 += (ulong)((long)@int);
								}
								break;
							}
						}
						sqlDataReader.NextResult();
						if (sqlDataReader.Read())
						{
							flag = sqlDataReader.GetBoolean(0);
						}
					}
					if (spsqlCommand.ReturnValue != 0)
					{
						throw SPException.FromWin32(spsqlCommand.ReturnValue);
					}
				}
				return new BlobEvalResult(flag, num, num4, list, num3, num6, list2, num2, num5, list3);
			}

			// Token: 0x060045C6 RID: 17862 RVA: 0x0022AE90 File Offset: 0x00229090
			public void ClearDeadBlobs(IEnumerable<BlobRecord> deadBlobs)
			{
				SPStoredProceduresContent.tvpDeadAbsBlobs tvpDeadAbsBlobs;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_ClearDeadAbsBlobs(out tvpDeadAbsBlobs))
				{
					if (deadBlobs != null && deadBlobs.Any<BlobRecord>())
					{
						foreach (BlobRecord blobRecord in deadBlobs)
						{
							tvpDeadAbsBlobs.Add(blobRecord.SiteId, blobRecord.AbsId);
						}
						this._session.ExecuteNonQuery(spsqlCommand);
						if (spsqlCommand.ReturnValue != 0)
						{
							throw SPException.FromWin32(spsqlCommand.ReturnValue);
						}
					}
				}
			}

			// Token: 0x060045C7 RID: 17863 RVA: 0x0022AF34 File Offset: 0x00229134
			public void ProcessSkippedBlobs(IEnumerable<BlobRecord> skippedBlobs)
			{
				if (skippedBlobs != null)
				{
					foreach (BlobRecord blobRecord in skippedBlobs)
					{
						ULS.SendTraceTag(24147330U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "blob skipped {0}", new object[] { blobRecord });
					}
				}
			}

			// Token: 0x060045C8 RID: 17864 RVA: 0x0022AF9C File Offset: 0x0022919C
			public void ProcessClearedBlobs(IEnumerable<BlobRecord> clearedBlobs)
			{
				if (clearedBlobs != null)
				{
					foreach (BlobRecord blobRecord in clearedBlobs)
					{
						ULS.SendTraceTag(24147331U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "blob cleared (ignored and cleared from the database) {0}", new object[] { blobRecord });
					}
				}
			}

			// Token: 0x04002C4B RID: 11339
			private SqlSession _session;

			// Token: 0x04002C4C RID: 11340
			private bool _supportsPartitionInDeadAbsBlobs;
		}
	}
}
