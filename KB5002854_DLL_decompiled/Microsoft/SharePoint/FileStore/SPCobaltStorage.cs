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

namespace Microsoft.SharePoint.FileStore;

internal sealed class SPCobaltStorage : CobaltStorageWithCustomCommit
{
	private class SPContentStorageAnalysis : StorageAnalysis
	{
		public bool IsDbLengthyHealthy { get; private set; }

		public override bool IsHealthy
		{
			get
			{
				if (base.IsHealthy)
				{
					return IsDbLengthyHealthy;
				}
				return false;
			}
		}

		public SPContentStorageAnalysis(ScopePath scopePath, HostBlobStoreDump dump, DumpAnalysis dumpAnalysis, bool isDbLengthyHealthy)
			: base(scopePath, dump, dumpAnalysis)
		{
			IsDbLengthyHealthy = isDbLengthyHealthy;
		}

		protected override void OnAddToDiagnosticDump(DiagnosticDumpTable table)
		{
			table.AddRow("IsDbLengthyHealthy", IsDbLengthyHealthy);
		}
	}

	private const string TimeOfLastOneNoteVersionCreation = "vti_TimeOfLastOneNoteVersionCreation";

	private const string TimeOfLastCobaltVersionCreation = "vti_TimeOfLastCobaltVersionCreation";

	private const string ZeroByteFileTagKey = "vti_ZeroByteFileIsOverwriteable";

	private const string LastPutErrorValueKey = "vti_LastPutErrorValue";

	private const string LastFailedPutUtcTicksKey = "vti_LastFailedPutUtcTicks";

	private const string PutErrorCountKey = "vti_PutErrorCount";

	private readonly ConciseFileInfo _conciseFileInfo;

	private readonly SqlSession _sqlSession;

	private readonly SPWeb _web;

	private readonly SPFile _fileForExceptionInfo;

	private HostBlobStore _hostBlobStore;

	public override ArrayGuid UniqueId => _conciseFileInfo.DocId;

	public SPCobaltStorage(ConciseFileInfo conciseFileInfo, SqlSession sqlSession, SPWeb web, SPFile spFileForExceptionInfo)
	{
		_conciseFileInfo = conciseFileInfo;
		_sqlSession = sqlSession;
		_web = web;
		_fileForExceptionInfo = spFileForExceptionInfo;
	}

	protected override IList<StorageAnalysis> OnGetStorageAnalysis(ScopePath path, Progress progress)
	{
		IList<StorageAnalysis> storageAnalysis = GetStorageAnalysis(path, progress);
		if (storageAnalysis.Count != 1)
		{
			throw new InvalidOperationException();
		}
		StorageAnalysis storageAnalysis2 = storageAnalysis[0];
		bool isDbLengthyHealthy = StreamStorage.GetStreamInfo(StreamPath.Content).Length == (ulong)_fileForExceptionInfo.Length;
		return new SPContentStorageAnalysis[1]
		{
			new SPContentStorageAnalysis(storageAnalysis2.ScopePath, storageAnalysis2.Dump, storageAnalysis2.DumpAnalysis, isDbLengthyHealthy)
		};
	}

	protected override HostBlobStore GetHostBlobStore(ScopePath path)
	{
		ConciseFileStateInfo conciseFileStateInfo = _conciseFileInfo.GetConciseFileStateInfo(PartitionDefinition.Get(path.PartitionId.GuidId));
		if (SPBITSSession.IsParallelFileUploadEnabled)
		{
			if (_hostBlobStore == null)
			{
				_hostBlobStore = new CacheHostBlobStore(new ParallelHostBlobStore(new SPHostBlobStoreNew(conciseFileStateInfo)), BlobTagExcludeFilter.ExcludeLeafOrOdbData);
			}
			return _hostBlobStore;
		}
		return new SPHostBlobStoreNew(conciseFileStateInfo);
	}

	protected override bool ShouldBuffer(ScopePath path)
	{
		return path == ScopePath.Content;
	}

	protected override void DoCommit(WriteBufferedCobaltStorageOnHostBlobStore bufferedCobaltStorage)
	{
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		SPFileSaveBinaryParameters sPFileSaveBinaryParameters = null;
		if (!(bufferedCobaltStorage.HostBlobStore is SPHostBlobStoreNew { ConciseFileStateInfo: var conciseFileStateInfo } sPHostBlobStoreNew))
		{
			throw new ShipAssertFailedException("Unexpected base store");
		}
		SPFileSaveBinaryParameters sPFileSaveBinaryParameters2 = sPFileSaveBinaryParameters;
		if (sPFileSaveBinaryParameters2 == null)
		{
			SPFileSaveBinaryParameters sPFileSaveBinaryParameters3 = new SPFileSaveBinaryParameters();
			sPFileSaveBinaryParameters3.AutoCheckoutOnInvalidData = false;
			sPFileSaveBinaryParameters2 = sPFileSaveBinaryParameters3;
		}
		sPFileSaveBinaryParameters = sPFileSaveBinaryParameters2;
		Hashtable hashtable = SPUtility.HashtableFromArray(sPFileSaveBinaryParameters.Properties);
		if (sPFileSaveBinaryParameters.FileFormatMetaInfo != null)
		{
			throw new ArgumentException("FileFormatMetaInfo is not supported", "parameters");
		}
		if (sPFileSaveBinaryParameters.FileStreamManager != null)
		{
			throw new ArgumentException("FileStreamManager is not supported", "parameters");
		}
		if (sPFileSaveBinaryParameters.FileSizeToSave != -1)
		{
			throw new ArgumentException("FileSizeToSave is not supported", "parameters");
		}
		if (sPFileSaveBinaryParameters.NewDocId != Guid.Empty)
		{
			throw new ArgumentException("NewDocId is not supported", "parameters");
		}
		if (sPFileSaveBinaryParameters.CellStoragePartitionsToDelete != null)
		{
			int count = sPFileSaveBinaryParameters.CellStoragePartitionsToDelete.Count;
			if (count > 0)
			{
				throw new ArgumentException("CellStoragePartitionsToDelete with more than 0 items is not supported", "parameters");
			}
			sPFileSaveBinaryParameters.FragmentPartitionsToDelete = new SPFileFragmentPartition[1];
			sPFileSaveBinaryParameters.FragmentPartitionsToDelete[0] = new SPFileFragmentPartition(new byte[1] { 255 });
		}
		string text = null;
		if (sPFileSaveBinaryParameters.PartitionsToDelete != null)
		{
			text = string.Empty;
			foreach (string item in sPFileSaveBinaryParameters.PartitionsToDelete)
			{
				if (text.Length != 0)
				{
					text += ",";
				}
				text += PartitionDefinition.Get(item).SqlId.ToString(CultureInfo.InvariantCulture);
			}
		}
		StoreUpdateOptions storeUpdateOptions = bufferedCobaltStorage.GetBufferedUpdateOptions() ?? StoreUpdateOptions.Default;
		if (storeUpdateOptions.LockRequest != null)
		{
			sPFileSaveBinaryParameters.NewLockId = storeUpdateOptions.LockRequest.LockId.ToString();
			switch (storeUpdateOptions.LockRequest.Type)
			{
			case LockType.ExclusiveLock:
				sPFileSaveBinaryParameters.NewLockType = SPFile.SPLockType.Exclusive;
				break;
			case LockType.SchemaLock:
				sPFileSaveBinaryParameters.NewLockType = SPFile.SPLockType.Shared;
				break;
			default:
				throw new NotSupportedException("Unknown lock type");
			}
			if (storeUpdateOptions.LockRequest.Timeout.HasValue)
			{
				sPFileSaveBinaryParameters.NewLockTimeout = storeUpdateOptions.LockRequest.Timeout.Value;
			}
		}
		if (storeUpdateOptions.RequiredExistingEtag != null)
		{
			sPFileSaveBinaryParameters.ETagMatch = storeUpdateOptions.RequiredExistingEtag;
		}
		if (storeUpdateOptions.LockId.HasValue && string.IsNullOrEmpty(sPFileSaveBinaryParameters.LockIdMatch))
		{
			sPFileSaveBinaryParameters.LockIdMatch = storeUpdateOptions.LockId.Value.ToString();
		}
		if (storeUpdateOptions.LastModifiedTime.HasValue)
		{
			sPFileSaveBinaryParameters.TimeLastModified = storeUpdateOptions.LastModifiedTime.Value;
			sPFileSaveBinaryParameters.UseTimeLastModified = true;
		}
		sPFileSaveBinaryParameters.CreateVersion |= storeUpdateOptions.VersioningBehavior == VersioningBehavior.VersionedChange;
		if (!sPFileSaveBinaryParameters.CreateVersion)
		{
			if (bufferedCobaltStorage.IsOneNote)
			{
				if (!conciseFileStateInfo.Exists)
				{
					sPFileSaveBinaryParameters.CreateVersion = true;
				}
				else
				{
					sPFileSaveBinaryParameters.CreateVersion = false;
				}
			}
			else if (conciseFileStateInfo.Exists)
			{
				sPFileSaveBinaryParameters.CreateVersion = _fileForExceptionInfo.Properties["vti_TimeOfLastCobaltVersionCreation"] == null || DateTime.UtcNow.Subtract((DateTime)_fileForExceptionInfo.Properties["vti_TimeOfLastCobaltVersionCreation"]).TotalMinutes > 10.0;
			}
		}
		if (sPFileSaveBinaryParameters.CreateVersion && bufferedCobaltStorage.IsOneNote)
		{
			hashtable["vti_TimeOfLastOneNoteVersionCreation"] = DateTime.UtcNow;
		}
		else if (sPFileSaveBinaryParameters.CreateVersion)
		{
			hashtable["vti_TimeOfLastCobaltVersionCreation"] = DateTime.UtcNow;
		}
		sPFileSaveBinaryParameters.BypassVirusScan |= bufferedCobaltStorage.IsOneNote;
		sPFileSaveBinaryParameters.PartitionsToDelete = new HashSet<string>(PartitionDefinition.PartitionsToDeleteOnContentUpdate.Select((PartitionDefinition x) => x.Id.ToString("D")));
		sPFileSaveBinaryParameters.CellStoragePartitionsToDelete = new List<string>();
		sPFileSaveBinaryParameters.FailIfRequiredCheckout = bufferedCobaltStorage.IsOneNote;
		sPFileSaveBinaryParameters.ThrowOnVirusFound = true;
		sPFileSaveBinaryParameters.NewDocId = _conciseFileInfo.DocId;
		if (!bufferedCobaltStorage.IsOneNote)
		{
			sPFileSaveBinaryParameters.CheckRequiredFields = false;
		}
		if (_fileForExceptionInfo.Exists && (sPFileSaveBinaryParameters.IsBackgroundSave || sPFileSaveBinaryParameters.BypassVirusScan))
		{
			sPFileSaveBinaryParameters.NewVirusVendorId = _fileForExceptionInfo.VirusVendorId;
			sPFileSaveBinaryParameters.NewVirusStatus = _fileForExceptionInfo.VirusStatus;
			sPFileSaveBinaryParameters.NewVirusInfo = _fileForExceptionInfo.VirusInfo;
			if (bufferedCobaltStorage.IsOneNote)
			{
				sPFileSaveBinaryParameters.NewVirusInfoEx = _fileForExceptionInfo.VirusInfoEx;
			}
		}
		AvStatus avStatus = null;
		if (avStatus != null && avStatus.HaveUpdate)
		{
			sPFileSaveBinaryParameters.NewVirusInfoEx = avStatus.PruneAndSerialize();
			sPFileSaveBinaryParameters.NewVirusVendorId = avStatus.CurrentSignature;
			sPFileSaveBinaryParameters.NewVirusStatus = avStatus.OverallStatus;
			sPFileSaveBinaryParameters.NewVirusInfo = avStatus.OverallMessage;
			if (avStatus.HaveNonODBUpdate)
			{
				hashtable[AvStatus.TimeOfLastOneNoteNonODBAVScanOnUpload] = DateTime.UtcNow;
			}
		}
		if (_fileForExceptionInfo.Exists && _fileForExceptionInfo.Properties.ContainsKey("vti_LastPutErrorValue"))
		{
			hashtable["vti_LastPutErrorValue"] = null;
			hashtable["vti_PutErrorCount"] = null;
			hashtable["vti_LastFailedPutUtcTicks"] = null;
		}
		hashtable["vti_ZeroByteFileIsOverwriteable"] = "false";
		if (hashtable.Count > 0)
		{
			object o = null;
			SPUtility.UpdateArrayFromHashtable(ref o, hashtable);
			sPFileSaveBinaryParameters.Properties = o;
		}
		if (!string.IsNullOrEmpty(sPFileSaveBinaryParameters.ETagMatch) && (!SPFile.CompareETags(_fileForExceptionInfo.ETag, sPFileSaveBinaryParameters.ETagMatch, out var equal) || !equal))
		{
			throw new ErrorException(ErrorValue.CoherencyFailure);
		}
		try
		{
			long num = 1L;
			if (sPFileSaveBinaryParameters.IsMigrate)
			{
				num |= 8;
				if (sPFileSaveBinaryParameters.IsPublish)
				{
					num |= 0x10;
				}
			}
			else
			{
				if (sPFileSaveBinaryParameters.CheckRequiredFields)
				{
					num |= 0x200000;
				}
				if (sPFileSaveBinaryParameters.AutoCheckoutOnInvalidData)
				{
					num |= 0x10000000;
				}
			}
			if (sPFileSaveBinaryParameters.CreateVersion)
			{
				num |= 0x1000;
			}
			if (sPFileSaveBinaryParameters.SyncUpdate)
			{
				num |= 0x20000000;
			}
			if (!sPFileSaveBinaryParameters.RequireWebFilePermissions)
			{
				num |= 0x80000000u;
			}
			if (sPFileSaveBinaryParameters.FailIfRequiredCheckout)
			{
				num |= 4;
			}
			if (sPFileSaveBinaryParameters.UseTimeLastModified)
			{
				num |= 0x20;
			}
			if (sPFileSaveBinaryParameters.UseTimeCreated)
			{
				num |= 0x40;
			}
			if (sPFileSaveBinaryParameters.IsBackgroundSave)
			{
				num |= 0x100000000L;
			}
			if (sPFileSaveBinaryParameters.BypassMaximumFileSizeCheck)
			{
				num |= 0x200000000L;
			}
			if (sPFileSaveBinaryParameters.BypassSiteQuotaCheck)
			{
				num |= 0x400000000L;
			}
			if (sPFileSaveBinaryParameters.BypassVirusScan)
			{
				num |= 0x800000000L;
			}
			if (sPFileSaveBinaryParameters.PersistBITSStreamInfo)
			{
				num |= 0x2000000000L;
			}
			SPFileSaveParams sfsp = new SPFileSaveParams
			{
				PutFileOpt = num,
				bstrCreatedBy = null,
				bstrModifiedBy = ((sPFileSaveBinaryParameters.ModifiedBy == null) ? null : sPFileSaveBinaryParameters.ModifiedBy.LoginName),
				iCreatedByID = 0,
				iModifiedByID = ((sPFileSaveBinaryParameters.ModifiedBy != null) ? sPFileSaveBinaryParameters.ModifiedBy.ID : 0),
				varTimeCreated = ((sPFileSaveBinaryParameters.TimeCreated == DateTime.MinValue) ? null : ((object)(ulong)sPFileSaveBinaryParameters.TimeCreated.Ticks)),
				varTimeLastModified = ((sPFileSaveBinaryParameters.TimeLastModified == DateTime.MinValue) ? null : ((object)(ulong)sPFileSaveBinaryParameters.TimeLastModified.Ticks)),
				varProperties = sPFileSaveBinaryParameters.Properties,
				bstrCheckinComment = (sPFileSaveBinaryParameters.CheckInComment ?? string.Empty),
				bstrLockIdMatch = sPFileSaveBinaryParameters.LockIdMatch,
				bstrEtagToMatch = sPFileSaveBinaryParameters.ETagMatch,
				lockType = (int)sPFileSaveBinaryParameters.NewLockType,
				lockId = sPFileSaveBinaryParameters.NewLockId,
				minutes = (int)sPFileSaveBinaryParameters.NewLockTimeout.TotalMinutes,
				fRefreshLock = (sPFileSaveBinaryParameters.RefreshLock ? 1 : 0),
				bValidateReqFields = (sPFileSaveBinaryParameters.ValidateRequiredFields ? 1 : 0),
				gNewDocId = (sPHostBlobStoreNew.ConciseFileStateInfo.IsNewFile ? sPHostBlobStoreNew.ConciseFileStateInfo.ConciseFileInfo.DocId : Guid.Empty),
				PartitionsToDelete = text,
				PartitionIdToCheck = ((sPFileSaveBinaryParameters.FragmentPartitionToCheck == null) ? byte.MaxValue : sPFileSaveBinaryParameters.FragmentPartitionToCheck.privateToByte()),
				FileFragmentPartitionsToDelete = ((sPFileSaveBinaryParameters.FragmentPartitionsToDelete == null) ? null : SPFileFragmentPartition.ArrayToString(sPFileSaveBinaryParameters.FragmentPartitionsToDelete)),
				FileFragmentIdToCheck = ((sPFileSaveBinaryParameters.FragmentIdToCheck == null) ? (-1) : sPFileSaveBinaryParameters.FragmentIdToCheck.privateToInt64()),
				virusStatus = (byte)sPFileSaveBinaryParameters.NewVirusStatus,
				VirusVendorId = sPFileSaveBinaryParameters.NewVirusVendorId,
				VirusInfo = sPFileSaveBinaryParameters.NewVirusInfo,
				VirusInfoEx = sPFileSaveBinaryParameters.NewVirusInfoEx,
				BITSSessionId = sPFileSaveBinaryParameters.BITSSessionId,
				OriginatorId = sPFileSaveBinaryParameters.OriginatorId
			};
			int pcNonLimitedPrincipals = -1;
			SPFileStreamReaderWriter sPFileStreamReaderWriter = new SPFileStreamReaderWriter(sPHostBlobStoreNew.ConciseFileStateInfo, _sqlSession, bufferedCobaltStorage);
			_web.Request.PutFile(_web.Url, SPResourcePath.ToStorePath(sPHostBlobStoreNew.ConciseFileStateInfo.WebRelativePath), null, sPFileStreamReaderWriter.GetOutputLength(), sPFileStreamReaderWriter, null, sfsp, out var pFileProps, out var pdwVirusCheckStatus, out var pVirusCheckMessage, out var pEtagReturn, out var _, out var pbIgnoredReqProps, out pcNonLimitedPrincipals);
			sPFileSaveBinaryParameters.OutVirusCheckStatus = (SPVirusCheckStatus)pdwVirusCheckStatus;
			sPFileSaveBinaryParameters.OutVirusCheckMessage = pVirusCheckMessage;
			sPFileSaveBinaryParameters.OutETagNew = pEtagReturn;
			sPFileSaveBinaryParameters.OutIgnoredRequiredProperties = pbIgnoredReqProps != 0;
			sPFileSaveBinaryParameters.OutNextBSN = pFileProps.nextBSN;
			sPFileSaveBinaryParameters.OutBITSStreamInfo = (string.IsNullOrEmpty(pFileProps.strBITSInfo) ? null : SPFileBITSStreamInfo.FromString(pFileProps.strBITSInfo));
			if (sPFileSaveBinaryParameters.ThrowOnVirusFound)
			{
				int num2 = SPAntivirusSettings.HResultFromStatus((SPVirusCheckStatus)pdwVirusCheckStatus);
				if (num2 != 0)
				{
					throw new SPException(SPResource.GetString("FileScanErrorWithInfo", new object[1] { pVirusCheckMessage }), num2);
				}
			}
		}
		catch (Exception ex)
		{
			if (_fileForExceptionInfo != null)
			{
				throw _fileForExceptionInfo.MakeException(ex);
			}
			throw;
		}
	}

	public void WaitForPendingUpdatesToFinish()
	{
		if (_hostBlobStore is CacheHostBlobStore { UnderlyingHostBlobStore: ParallelHostBlobStore underlyingHostBlobStore })
		{
			underlyingHostBlobStore.WaitForApplyUpdateJobsToFinish();
			TwoPhaseJobQueueMetrics commitMetrics = underlyingHostBlobStore.CommitMetrics;
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["PUM"] = commitMetrics;
			}
			ULS.SendTraceTag(34939011u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "All pending updates finished. ParallelHostBlobStore commit metrics: {0}", commitMetrics);
		}
	}
}
