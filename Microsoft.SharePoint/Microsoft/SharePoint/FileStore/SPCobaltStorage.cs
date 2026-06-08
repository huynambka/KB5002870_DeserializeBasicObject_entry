using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using CellStorage;
using Cobalt;
using Cobalt.Base;
using Cobalt.BlobStorage;
using Cobalt.ProgressReporting;
using Cobalt.StreamStorage;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation.Resources;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x02001121 RID: 4385
	internal sealed class SPCobaltStorage : CobaltStorageWithCustomCommit
	{
		// Token: 0x0600B025 RID: 45093 RVA: 0x0046DCC0 File Offset: 0x0046BEC0
		public SPCobaltStorage(ConciseFileInfo conciseFileInfo, SqlSession sqlSession, SPWeb web, SPFile spFileForExceptionInfo)
		{
			this._conciseFileInfo = conciseFileInfo;
			this._sqlSession = sqlSession;
			this._web = web;
			this._fileForExceptionInfo = spFileForExceptionInfo;
		}

		// Token: 0x1700351B RID: 13595
		// (get) Token: 0x0600B026 RID: 45094 RVA: 0x0046DCE5 File Offset: 0x0046BEE5
		public override ArrayGuid UniqueId
		{
			get
			{
				return this._conciseFileInfo.DocId;
			}
		}

		// Token: 0x0600B027 RID: 45095 RVA: 0x0046DCF8 File Offset: 0x0046BEF8
		protected override IList<StorageAnalysis> OnGetStorageAnalysis(ScopePath path, Progress progress)
		{
			IList<StorageAnalysis> storageAnalysis = base.GetStorageAnalysis(path, progress);
			if (storageAnalysis.Count != 1)
			{
				throw new InvalidOperationException();
			}
			StorageAnalysis storageAnalysis2 = storageAnalysis[0];
			bool flag = this.StreamStorage.GetStreamInfo(StreamPath.Content).Length == (ulong)this._fileForExceptionInfo.Length;
			return new SPCobaltStorage.SPContentStorageAnalysis[]
			{
				new SPCobaltStorage.SPContentStorageAnalysis(storageAnalysis2.ScopePath, storageAnalysis2.Dump, storageAnalysis2.DumpAnalysis, flag)
			};
		}

		// Token: 0x0600B028 RID: 45096 RVA: 0x0046DD6C File Offset: 0x0046BF6C
		protected override HostBlobStore GetHostBlobStore(ScopePath path)
		{
			ConciseFileStateInfo conciseFileStateInfo = this._conciseFileInfo.GetConciseFileStateInfo(PartitionDefinition.Get(path.PartitionId.GuidId));
			if (SPBITSSession.IsParallelFileUploadEnabled)
			{
				if (this._hostBlobStore == null)
				{
					this._hostBlobStore = new CacheHostBlobStore(new ParallelHostBlobStore(new SPHostBlobStoreNew(conciseFileStateInfo)), BlobTagExcludeFilter.ExcludeLeafOrOdbData);
				}
				return this._hostBlobStore;
			}
			return new SPHostBlobStoreNew(conciseFileStateInfo);
		}

		// Token: 0x0600B029 RID: 45097 RVA: 0x0046DDD0 File Offset: 0x0046BFD0
		protected override bool ShouldBuffer(ScopePath path)
		{
			return path == ScopePath.Content;
		}

		// Token: 0x0600B02A RID: 45098 RVA: 0x0046DE00 File Offset: 0x0046C000
		protected override void DoCommit(WriteBufferedCobaltStorageOnHostBlobStore bufferedCobaltStorage)
		{
			SPFileSaveBinaryParameters spfileSaveBinaryParameters = null;
			SPHostBlobStoreNew sphostBlobStoreNew = bufferedCobaltStorage.HostBlobStore as SPHostBlobStoreNew;
			if (sphostBlobStoreNew == null)
			{
				throw new ShipAssertFailedException("Unexpected base store");
			}
			ConciseFileStateInfo conciseFileStateInfo = sphostBlobStoreNew.ConciseFileStateInfo;
			SPFileSaveBinaryParameters spfileSaveBinaryParameters2;
			if ((spfileSaveBinaryParameters2 = spfileSaveBinaryParameters) == null)
			{
				spfileSaveBinaryParameters2 = new SPFileSaveBinaryParameters
				{
					AutoCheckoutOnInvalidData = false
				};
			}
			spfileSaveBinaryParameters = spfileSaveBinaryParameters2;
			Hashtable hashtable = SPUtility.HashtableFromArray(spfileSaveBinaryParameters.Properties);
			if (spfileSaveBinaryParameters.FileFormatMetaInfo != null)
			{
				throw new ArgumentException("FileFormatMetaInfo is not supported", "parameters");
			}
			if (spfileSaveBinaryParameters.FileStreamManager != null)
			{
				throw new ArgumentException("FileStreamManager is not supported", "parameters");
			}
			if (spfileSaveBinaryParameters.FileSizeToSave != -1L)
			{
				throw new ArgumentException("FileSizeToSave is not supported", "parameters");
			}
			if (spfileSaveBinaryParameters.NewDocId != Guid.Empty)
			{
				throw new ArgumentException("NewDocId is not supported", "parameters");
			}
			if (spfileSaveBinaryParameters.CellStoragePartitionsToDelete != null)
			{
				int count = spfileSaveBinaryParameters.CellStoragePartitionsToDelete.Count;
				if (count > 0)
				{
					throw new ArgumentException("CellStoragePartitionsToDelete with more than 0 items is not supported", "parameters");
				}
				spfileSaveBinaryParameters.FragmentPartitionsToDelete = new SPFileFragmentPartition[1];
				spfileSaveBinaryParameters.FragmentPartitionsToDelete[0] = new SPFileFragmentPartition(new byte[] { byte.MaxValue });
			}
			string text = null;
			if (spfileSaveBinaryParameters.PartitionsToDelete != null)
			{
				text = string.Empty;
				foreach (string text2 in spfileSaveBinaryParameters.PartitionsToDelete)
				{
					if (text.Length != 0)
					{
						text += ",";
					}
					text += PartitionDefinition.Get(text2).SqlId.ToString(CultureInfo.InvariantCulture);
				}
			}
			StoreUpdateOptions storeUpdateOptions = bufferedCobaltStorage.GetBufferedUpdateOptions() ?? StoreUpdateOptions.Default;
			if (storeUpdateOptions.LockRequest != null)
			{
				spfileSaveBinaryParameters.NewLockId = storeUpdateOptions.LockRequest.LockId.ToString();
				switch (storeUpdateOptions.LockRequest.Type)
				{
				case LockType.SchemaLock:
					spfileSaveBinaryParameters.NewLockType = SPFile.SPLockType.Shared;
					break;
				case LockType.ExclusiveLock:
					spfileSaveBinaryParameters.NewLockType = SPFile.SPLockType.Exclusive;
					break;
				default:
					throw new NotSupportedException("Unknown lock type");
				}
				if (storeUpdateOptions.LockRequest.Timeout != null)
				{
					spfileSaveBinaryParameters.NewLockTimeout = storeUpdateOptions.LockRequest.Timeout.Value;
				}
			}
			if (storeUpdateOptions.RequiredExistingEtag != null)
			{
				spfileSaveBinaryParameters.ETagMatch = storeUpdateOptions.RequiredExistingEtag;
			}
			if (storeUpdateOptions.LockId != null && string.IsNullOrEmpty(spfileSaveBinaryParameters.LockIdMatch))
			{
				spfileSaveBinaryParameters.LockIdMatch = storeUpdateOptions.LockId.Value.ToString();
			}
			if (storeUpdateOptions.LastModifiedTime != null)
			{
				spfileSaveBinaryParameters.TimeLastModified = storeUpdateOptions.LastModifiedTime.Value;
				spfileSaveBinaryParameters.UseTimeLastModified = true;
			}
			spfileSaveBinaryParameters.CreateVersion |= storeUpdateOptions.VersioningBehavior == VersioningBehavior.VersionedChange;
			if (!spfileSaveBinaryParameters.CreateVersion)
			{
				if (bufferedCobaltStorage.IsOneNote)
				{
					if (!conciseFileStateInfo.Exists)
					{
						spfileSaveBinaryParameters.CreateVersion = true;
					}
					else
					{
						spfileSaveBinaryParameters.CreateVersion = false;
					}
				}
				else if (conciseFileStateInfo.Exists)
				{
					spfileSaveBinaryParameters.CreateVersion = this._fileForExceptionInfo.Properties["vti_TimeOfLastCobaltVersionCreation"] == null || DateTime.UtcNow.Subtract((DateTime)this._fileForExceptionInfo.Properties["vti_TimeOfLastCobaltVersionCreation"]).TotalMinutes > 10.0;
				}
			}
			if (spfileSaveBinaryParameters.CreateVersion && bufferedCobaltStorage.IsOneNote)
			{
				hashtable["vti_TimeOfLastOneNoteVersionCreation"] = DateTime.UtcNow;
			}
			else if (spfileSaveBinaryParameters.CreateVersion)
			{
				hashtable["vti_TimeOfLastCobaltVersionCreation"] = DateTime.UtcNow;
			}
			spfileSaveBinaryParameters.BypassVirusScan |= bufferedCobaltStorage.IsOneNote;
			spfileSaveBinaryParameters.PartitionsToDelete = new HashSet<string>(PartitionDefinition.PartitionsToDeleteOnContentUpdate.Select<PartitionDefinition, string>((PartitionDefinition x) => x.Id.ToString("D")));
			spfileSaveBinaryParameters.CellStoragePartitionsToDelete = new List<string>();
			spfileSaveBinaryParameters.FailIfRequiredCheckout = bufferedCobaltStorage.IsOneNote;
			spfileSaveBinaryParameters.ThrowOnVirusFound = true;
			spfileSaveBinaryParameters.NewDocId = this._conciseFileInfo.DocId;
			if (!bufferedCobaltStorage.IsOneNote)
			{
				spfileSaveBinaryParameters.CheckRequiredFields = false;
			}
			if (this._fileForExceptionInfo.Exists && (spfileSaveBinaryParameters.IsBackgroundSave || spfileSaveBinaryParameters.BypassVirusScan))
			{
				spfileSaveBinaryParameters.NewVirusVendorId = this._fileForExceptionInfo.VirusVendorId;
				spfileSaveBinaryParameters.NewVirusStatus = this._fileForExceptionInfo.VirusStatus;
				spfileSaveBinaryParameters.NewVirusInfo = this._fileForExceptionInfo.VirusInfo;
				if (bufferedCobaltStorage.IsOneNote)
				{
					spfileSaveBinaryParameters.NewVirusInfoEx = this._fileForExceptionInfo.VirusInfoEx;
				}
			}
			AvStatus avStatus = null;
			if (avStatus != null && avStatus.HaveUpdate)
			{
				spfileSaveBinaryParameters.NewVirusInfoEx = avStatus.PruneAndSerialize();
				spfileSaveBinaryParameters.NewVirusVendorId = avStatus.CurrentSignature;
				spfileSaveBinaryParameters.NewVirusStatus = avStatus.OverallStatus;
				spfileSaveBinaryParameters.NewVirusInfo = avStatus.OverallMessage;
				if (avStatus.HaveNonODBUpdate)
				{
					hashtable[AvStatus.TimeOfLastOneNoteNonODBAVScanOnUpload] = DateTime.UtcNow;
				}
			}
			if (this._fileForExceptionInfo.Exists && this._fileForExceptionInfo.Properties.ContainsKey("vti_LastPutErrorValue"))
			{
				hashtable["vti_LastPutErrorValue"] = null;
				hashtable["vti_PutErrorCount"] = null;
				hashtable["vti_LastFailedPutUtcTicks"] = null;
			}
			hashtable["vti_ZeroByteFileIsOverwriteable"] = "false";
			if (hashtable.Count > 0)
			{
				object obj = null;
				SPUtility.UpdateArrayFromHashtable(ref obj, hashtable);
				spfileSaveBinaryParameters.Properties = obj;
			}
			bool flag;
			if (!string.IsNullOrEmpty(spfileSaveBinaryParameters.ETagMatch) && (!SPFile.CompareETags(this._fileForExceptionInfo.ETag, spfileSaveBinaryParameters.ETagMatch, out flag) || !flag))
			{
				throw new ErrorException(ErrorValue.CoherencyFailure, 0U);
			}
			try
			{
				long num = 1L;
				if (spfileSaveBinaryParameters.IsMigrate)
				{
					num |= 8L;
					if (spfileSaveBinaryParameters.IsPublish)
					{
						num |= 16L;
					}
				}
				else
				{
					if (spfileSaveBinaryParameters.CheckRequiredFields)
					{
						num |= 2097152L;
					}
					if (spfileSaveBinaryParameters.AutoCheckoutOnInvalidData)
					{
						num |= 268435456L;
					}
				}
				if (spfileSaveBinaryParameters.CreateVersion)
				{
					num |= 4096L;
				}
				if (spfileSaveBinaryParameters.SyncUpdate)
				{
					num |= 536870912L;
				}
				if (!spfileSaveBinaryParameters.RequireWebFilePermissions)
				{
					num |= (long)((ulong)int.MinValue);
				}
				if (spfileSaveBinaryParameters.FailIfRequiredCheckout)
				{
					num |= 4L;
				}
				if (spfileSaveBinaryParameters.UseTimeLastModified)
				{
					num |= 32L;
				}
				if (spfileSaveBinaryParameters.UseTimeCreated)
				{
					num |= 64L;
				}
				if (spfileSaveBinaryParameters.IsBackgroundSave)
				{
					num |= 4294967296L;
				}
				if (spfileSaveBinaryParameters.BypassMaximumFileSizeCheck)
				{
					num |= 8589934592L;
				}
				if (spfileSaveBinaryParameters.BypassSiteQuotaCheck)
				{
					num |= 17179869184L;
				}
				if (spfileSaveBinaryParameters.BypassVirusScan)
				{
					num |= 34359738368L;
				}
				if (spfileSaveBinaryParameters.PersistBITSStreamInfo)
				{
					num |= 137438953472L;
				}
				SPFileSaveParams spfileSaveParams = new SPFileSaveParams
				{
					PutFileOpt = num,
					bstrCreatedBy = null,
					bstrModifiedBy = ((spfileSaveBinaryParameters.ModifiedBy == null) ? null : spfileSaveBinaryParameters.ModifiedBy.LoginName),
					iCreatedByID = 0,
					iModifiedByID = ((spfileSaveBinaryParameters.ModifiedBy == null) ? 0 : spfileSaveBinaryParameters.ModifiedBy.ID),
					varTimeCreated = ((spfileSaveBinaryParameters.TimeCreated == DateTime.MinValue) ? null : ((ulong)spfileSaveBinaryParameters.TimeCreated.Ticks)),
					varTimeLastModified = ((spfileSaveBinaryParameters.TimeLastModified == DateTime.MinValue) ? null : ((ulong)spfileSaveBinaryParameters.TimeLastModified.Ticks)),
					varProperties = spfileSaveBinaryParameters.Properties,
					bstrCheckinComment = (spfileSaveBinaryParameters.CheckInComment ?? string.Empty),
					bstrLockIdMatch = spfileSaveBinaryParameters.LockIdMatch,
					bstrEtagToMatch = spfileSaveBinaryParameters.ETagMatch,
					lockType = (int)spfileSaveBinaryParameters.NewLockType,
					lockId = spfileSaveBinaryParameters.NewLockId,
					minutes = (int)spfileSaveBinaryParameters.NewLockTimeout.TotalMinutes,
					fRefreshLock = (spfileSaveBinaryParameters.RefreshLock ? 1 : 0),
					bValidateReqFields = (spfileSaveBinaryParameters.ValidateRequiredFields ? 1 : 0),
					gNewDocId = (sphostBlobStoreNew.ConciseFileStateInfo.IsNewFile ? sphostBlobStoreNew.ConciseFileStateInfo.ConciseFileInfo.DocId : Guid.Empty),
					PartitionsToDelete = text,
					PartitionIdToCheck = ((spfileSaveBinaryParameters.FragmentPartitionToCheck == null) ? byte.MaxValue : spfileSaveBinaryParameters.FragmentPartitionToCheck.privateToByte()),
					FileFragmentPartitionsToDelete = ((spfileSaveBinaryParameters.FragmentPartitionsToDelete == null) ? null : SPFileFragmentPartition.ArrayToString(spfileSaveBinaryParameters.FragmentPartitionsToDelete)),
					FileFragmentIdToCheck = ((spfileSaveBinaryParameters.FragmentIdToCheck == null) ? (-1L) : spfileSaveBinaryParameters.FragmentIdToCheck.privateToInt64()),
					virusStatus = (byte)spfileSaveBinaryParameters.NewVirusStatus,
					VirusVendorId = spfileSaveBinaryParameters.NewVirusVendorId,
					VirusInfo = spfileSaveBinaryParameters.NewVirusInfo,
					VirusInfoEx = spfileSaveBinaryParameters.NewVirusInfoEx,
					BITSSessionId = spfileSaveBinaryParameters.BITSSessionId,
					OriginatorId = spfileSaveBinaryParameters.OriginatorId
				};
				int num2 = -1;
				SPFileStreamReaderWriter spfileStreamReaderWriter = new SPFileStreamReaderWriter(sphostBlobStoreNew.ConciseFileStateInfo, this._sqlSession, bufferedCobaltStorage);
				SPFileInfo spfileInfo;
				uint num3;
				string text3;
				string text4;
				byte b;
				int num4;
				this._web.Request.PutFile(this._web.Url, SPResourcePath.ToStorePath(sphostBlobStoreNew.ConciseFileStateInfo.WebRelativePath), null, spfileStreamReaderWriter.GetOutputLength(), spfileStreamReaderWriter, null, spfileSaveParams, out spfileInfo, out num3, out text3, out text4, out b, out num4, out num2);
				spfileSaveBinaryParameters.OutVirusCheckStatus = (SPVirusCheckStatus)num3;
				spfileSaveBinaryParameters.OutVirusCheckMessage = text3;
				spfileSaveBinaryParameters.OutETagNew = text4;
				spfileSaveBinaryParameters.OutIgnoredRequiredProperties = num4 != 0;
				spfileSaveBinaryParameters.OutNextBSN = spfileInfo.nextBSN;
				spfileSaveBinaryParameters.OutBITSStreamInfo = (string.IsNullOrEmpty(spfileInfo.strBITSInfo) ? null : SPFileBITSStreamInfo.FromString(spfileInfo.strBITSInfo));
				if (spfileSaveBinaryParameters.ThrowOnVirusFound)
				{
					int num5 = SPAntivirusSettings.HResultFromStatus((SPVirusCheckStatus)num3);
					if (num5 != 0)
					{
						throw new SPException(SPResource.GetString("FileScanErrorWithInfo", new object[] { text3 }), num5);
					}
				}
			}
			catch (Exception ex)
			{
				if (this._fileForExceptionInfo != null)
				{
					throw this._fileForExceptionInfo.MakeException(ex);
				}
				throw;
			}
		}

		// Token: 0x0600B02B RID: 45099 RVA: 0x0046E844 File Offset: 0x0046CA44
		public void WaitForPendingUpdatesToFinish()
		{
			CacheHostBlobStore cacheHostBlobStore = this._hostBlobStore as CacheHostBlobStore;
			if (cacheHostBlobStore != null)
			{
				ParallelHostBlobStore parallelHostBlobStore = cacheHostBlobStore.UnderlyingHostBlobStore as ParallelHostBlobStore;
				if (parallelHostBlobStore != null)
				{
					parallelHostBlobStore.WaitForApplyUpdateJobsToFinish();
					TwoPhaseJobQueueMetrics commitMetrics = parallelHostBlobStore.CommitMetrics;
					if (HttpContext.Current != null)
					{
						HttpContext.Current.Items["PUM"] = commitMetrics;
					}
					ULS.SendTraceTag(34939011U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "All pending updates finished. ParallelHostBlobStore commit metrics: {0}", new object[] { commitMetrics });
				}
			}
		}

		// Token: 0x04006510 RID: 25872
		private const string TimeOfLastOneNoteVersionCreation = "vti_TimeOfLastOneNoteVersionCreation";

		// Token: 0x04006511 RID: 25873
		private const string TimeOfLastCobaltVersionCreation = "vti_TimeOfLastCobaltVersionCreation";

		// Token: 0x04006512 RID: 25874
		private const string ZeroByteFileTagKey = "vti_ZeroByteFileIsOverwriteable";

		// Token: 0x04006513 RID: 25875
		private const string LastPutErrorValueKey = "vti_LastPutErrorValue";

		// Token: 0x04006514 RID: 25876
		private const string LastFailedPutUtcTicksKey = "vti_LastFailedPutUtcTicks";

		// Token: 0x04006515 RID: 25877
		private const string PutErrorCountKey = "vti_PutErrorCount";

		// Token: 0x04006516 RID: 25878
		private readonly ConciseFileInfo _conciseFileInfo;

		// Token: 0x04006517 RID: 25879
		private readonly SqlSession _sqlSession;

		// Token: 0x04006518 RID: 25880
		private readonly SPWeb _web;

		// Token: 0x04006519 RID: 25881
		private readonly SPFile _fileForExceptionInfo;

		// Token: 0x0400651A RID: 25882
		private HostBlobStore _hostBlobStore;

		// Token: 0x02001122 RID: 4386
		private class SPContentStorageAnalysis : StorageAnalysis
		{
			// Token: 0x0600B02D RID: 45101 RVA: 0x0046E8BA File Offset: 0x0046CABA
			public SPContentStorageAnalysis(ScopePath scopePath, HostBlobStoreDump dump, DumpAnalysis dumpAnalysis, bool isDbLengthyHealthy)
				: base(scopePath, dump, dumpAnalysis)
			{
				this.IsDbLengthyHealthy = isDbLengthyHealthy;
			}

			// Token: 0x1700351C RID: 13596
			// (get) Token: 0x0600B02E RID: 45102 RVA: 0x0046E8CD File Offset: 0x0046CACD
			// (set) Token: 0x0600B02F RID: 45103 RVA: 0x0046E8D5 File Offset: 0x0046CAD5
			public bool IsDbLengthyHealthy { get; private set; }

			// Token: 0x1700351D RID: 13597
			// (get) Token: 0x0600B030 RID: 45104 RVA: 0x0046E8DE File Offset: 0x0046CADE
			public override bool IsHealthy
			{
				get
				{
					return base.IsHealthy && this.IsDbLengthyHealthy;
				}
			}

			// Token: 0x0600B031 RID: 45105 RVA: 0x0046E8F0 File Offset: 0x0046CAF0
			protected override void OnAddToDiagnosticDump(DiagnosticDumpTable table)
			{
				table.AddRow(new object[] { "IsDbLengthyHealthy", this.IsDbLengthyHealthy });
			}
		}
	}
}
