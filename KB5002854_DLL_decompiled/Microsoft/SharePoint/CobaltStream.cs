using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using Cobalt;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class CobaltStream : ILockBytes, IDisposable, IClose
{
	private const uint MinimalStreamSizeToEnableHashing = 65536u;

	private IDisposable m_scope;

	private string m_userAgent;

	private CobaltFilePartition m_cobaltFilePartition;

	private bool m_wantPullCommit = true;

	private SPHostBlobStore m_hostBlobStore;

	private ILockBytes m_ilb;

	private bool m_copyOnFirstWrite;

	private SeedingBlobs m_seedingBlobs;

	private DisposalEscrow m_disposalEscrow = new DisposalEscrow("CobaltStream");

	private Metrics m_metrics;

	private BranchCacheInstance m_branchCacheInstance;

	private bool m_modifiedSinceConstruction;

	private ExtendedGuid m_streamId = CobaltFilePartition.ContentStreamId;

	public Metrics Metrics => m_metrics;

	internal bool DisposingOrDisposed { get; private set; }

	internal SPMonitoredScope Scope => m_scope as SPMonitoredScope;

	public long Length
	{
		get
		{
			Stat(out var statStorage, STATFLAG.NONAME);
			return statStorage.cbSize;
		}
	}

	public ulong MaxBsnBeforeAnyModification { get; private set; }

	public ConciseFileStateInfo ConciseFileStateInfo
	{
		get
		{
			if (m_hostBlobStore == null)
			{
				return null;
			}
			return m_hostBlobStore.ConciseFileStateInfo;
		}
	}

	public bool SetExtendedCoherencyCheck => m_cobaltFilePartition.ExtendedCoherencyMode != ExtendedCoherencyMode.None;

	static CobaltStream()
	{
		Context.Global.SetHostServices(HostServices.Instance);
	}

	public CobaltStream(SPHostBlobStore hostBlobsStore, string userAgent)
		: this(hostBlobsStore, userAgent, CobaltFilePartition.ContentStreamId, wantPullCommit: true)
	{
	}

	public CobaltStream(SPHostBlobStore hostBlobsStore, string userAgent, ExtendedGuid streamId, bool wantPullCommit)
	{
		m_wantPullCommit = wantPullCommit;
		m_streamId = streamId;
		m_hostBlobStore = hostBlobsStore;
		MaxBsnBeforeAnyModification = m_hostBlobStore.CurrentStoreBsn;
		m_hostBlobStore.ConfigureDisposal(m_disposalEscrow);
		m_userAgent = userAgent;
		m_scope = SPMonitoredScopeFactory.Create(316811u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "CobaltStream(SPHostBlobStore)", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new SPExecutionTimeCounter(500u), new SPSqlQueryCounter());
	}

	public CobaltStream(SPHostBlobStore hostBlobStore, ILockBytes ilb, bool copyOnFirstWrite, bool disposeIlb, string userAgent)
		: this(hostBlobStore, userAgent)
	{
		if (m_wantPullCommit)
		{
			m_cobaltFilePartition = new SPCobaltFilePartitionPullCommitWrapper(deferredAccess: true, m_disposalEscrow);
		}
		else
		{
			m_cobaltFilePartition = new CobaltFilePartition(deferredAccess: true, m_disposalEscrow);
		}
		if (m_hostBlobStore.CurrentStreamLength != 0)
		{
			m_cobaltFilePartition.PrimeCachedFileLength(m_hostBlobStore.CurrentStreamLength);
		}
		m_cobaltFilePartition.SetStream(m_streamId, new BytesFromLockBytes(ilb), out m_metrics);
		m_ilb = ilb;
		m_copyOnFirstWrite = copyOnFirstWrite;
		if (disposeIlb)
		{
			m_disposalEscrow.Add(new DisposableLockBytes(ilb));
		}
	}

	public CobaltStream(SPCobaltFilePartitionPullCommitWrapper cobaltFilePartition, string userAgent)
	{
		if (!cobaltFilePartition.Configured)
		{
			throw new ArgumentException("CobaltStream can only be constructed from a CobaltFilePartition that's already configured.");
		}
		m_cobaltFilePartition = cobaltFilePartition;
		m_hostBlobStore = m_cobaltFilePartition.BaseHostBlobStore as SPHostBlobStore;
		MaxBsnBeforeAnyModification = m_cobaltFilePartition.BaseHostBlobStore.CurrentStoreBsn;
		SetPrivateLockBytes();
		m_userAgent = userAgent;
		m_scope = SPMonitoredScopeFactory.Create(316812u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "CobaltStream(CobaltFilePartitionPullCommit)", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new SPExecutionTimeCounter(500u), new SPSqlQueryCounter());
	}

	public unsafe int WriteAt(long offset, byte* pv, uint cb, out uint pcbWritten)
	{
		using (ComponentTracer.Create(ComponentId.SharePointStreamIO, Log.Level.Verbose, "WriteAt", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 1811))
		{
			using (SPMonitoredScopeFactory.CreateWithSpecificParent(2151308u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "CobaltStream.WriteAt({0}, {1})", new object[2] { offset, cb }), SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, Scope, new SPExecutionTimeCounter(150u), new SPSqlQueryCounter(3)))
			{
				try
				{
					pcbWritten = 0u;
					if (cb == 0)
					{
						return 0;
					}
					EnsureStreamConfigured(isWrite: true);
					m_modifiedSinceConstruction = true;
					return m_ilb.WriteAt(offset, pv, cb, out pcbWritten);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2151633u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", ex);
					throw new SPException(ex.Message, ex);
				}
			}
		}
	}

	public unsafe int ReadAt(long offset, byte* pv, uint cb, out uint pcbRead)
	{
		using (ComponentTracer.Create(ComponentId.SharePointStreamIO, Log.Level.Verbose, "ReadAt", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 1852))
		{
			using (SPMonitoredScopeFactory.CreateWithSpecificParent(381129u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "CobaltStream.ReadAt({0}, {1})", new object[2] { offset, cb }), SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, Scope, new SPExecutionTimeCounter(150u), new SPSqlQueryCounter(3)))
			{
				try
				{
					EnsureStreamConfigured(isWrite: false);
					return m_ilb.ReadAt(offset, pv, cb, out pcbRead);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2151634u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", ex);
					throw new SPException(ex.Message, ex);
				}
			}
		}
	}

	public void Flush()
	{
		try
		{
			using (ComponentTracer.Create(ComponentId.SharePointStreamIO, Log.Level.Verbose, "Flush", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 1884))
			{
				using (SPMonitoredScopeFactory.Create(0u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "CobaltStream.Flush"))
				{
					EnsureStreamConfigured(isWrite: false);
					m_ilb.Flush();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2151635u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", ex);
			throw new SPException(ex.Message, ex);
		}
	}

	public void SetSize(long cb)
	{
		try
		{
			EnsureStreamConfigured(isWrite: true);
			m_modifiedSinceConstruction = true;
			m_ilb.SetSize(cb);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2151636u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", ex);
			throw new SPException(ex.Message, ex);
		}
	}

	public int LockRegion(long offset, ulong cb, LOCKTYPE lockType)
	{
		try
		{
			EnsureStreamConfigured(isWrite: false);
			return m_ilb.LockRegion(offset, cb, lockType);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2151637u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", ex);
			throw new SPException(ex.Message, ex);
		}
	}

	public int UnlockRegion(long offset, ulong cb, LOCKTYPE lockType)
	{
		try
		{
			EnsureStreamConfigured(isWrite: false);
			return m_ilb.UnlockRegion(offset, cb, lockType);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2151638u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", ex);
			throw new SPException(ex.Message, ex);
		}
	}

	public void Stat(out STATSTG statStorage, STATFLAG flags)
	{
		try
		{
			EnsureStreamConfigured(isWrite: false);
			m_ilb.Stat(out statStorage, flags);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2151639u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", ex);
			throw new SPException(ex.Message, ex);
		}
	}

	public Stream GetStream()
	{
		EnsureStreamConfigured(isWrite: false);
		DisposalEscrow disposalEscrow = new DisposalEscrow("External call to CobaltStream.GetStream");
		disposalEscrow.Add(this);
		StreamDisposalWrapper streamDisposalWrapper = new StreamDisposalWrapper(new StreamFromBytes(new BytesFromLockBytes(this)), disposalEscrow);
		m_disposalEscrow.Add(streamDisposalWrapper);
		return streamDisposalWrapper;
	}

	public CobaltOutput PullCommitChanges(ulong currentStoreBsn)
	{
		EnsureStreamConfigured(isWrite: false);
		EnsureCobaltFileConfigured();
		if (!(m_cobaltFilePartition is SPCobaltFilePartitionPullCommitWrapper { LastObservedCellSchemaIsGenericFda: not null, LastObservedCellSchemaIsGenericFda: var lastObservedCellSchemaIsGenericFda } sPCobaltFilePartitionPullCommitWrapper))
		{
			throw IntegrationUtils.CreateAndLogCriticalErrorException(ErrorValue.UnspecifiedHostImplementationError, "no known cell schema at commit");
		}
		SPFileStreamSchema newCellSchema = ((!lastObservedCellSchemaIsGenericFda.Value) ? ((!(sPCobaltFilePartitionPullCommitWrapper.CellSchemaId == (ArrayGuid?)CellStorageUsageConstants.OneNoteTocCellSchemaId)) ? SPFileStreamSchema.CellSchemaIsNonGenericFda : SPFileStreamSchema.CellSchemaIsOneNoteToc) : SPFileStreamSchema.FileSchemaNoStream);
		if (currentStoreBsn != 0 && currentStoreBsn != sPCobaltFilePartitionPullCommitWrapper.Callback.GetStartBsn())
		{
			if (!sPCobaltFilePartitionPullCommitWrapper.CellSchemaIsGenericFda.HasValue || !sPCobaltFilePartitionPullCommitWrapper.CellSchemaIsGenericFda.Value)
			{
				throw new ErrorExceptionTag(18698588u, ErrorValue.StoreBusyRetryLater, "Store BSN changed since the beginning of the request.");
			}
			Log.WriteTag(7640221u, ComponentId.CoherencyFailure, Log.Level.Info, "Store BSN changed since the beginning of the request. Returning coherency failure.");
			throw new ErrorExceptionTag(18698589u, ErrorValue.CoherencyFailure, "Store BSN changed since the beginning of the request.");
		}
		sPCobaltFilePartitionPullCommitWrapper.CommitChanges(out var putBlobs, out var deleteBlobs, out var commitMultiSessionUpdateBlobs, out var deleteAllExistingState, out var transactionContext, out var idAllocator);
		if (SPFarm.CheckFlag((ServerDebugFlags)25076))
		{
			Log.Write(ComponentId.SharePoint, Log.Level.Info, "Changes commited, zombie cobalt file partition.");
			sPCobaltFilePartitionPullCommitWrapper.Zombie();
		}
		using (new LogScope(ComponentId.SharePointInstrumentation, Log.Level.Verbose, "Commit Metrics"))
		{
			sPCobaltFilePartitionPullCommitWrapper.GetMetrics().WriteToLog(ComponentId.SharePoint, Log.Level.Verbose);
		}
		m_metrics = sPCobaltFilePartitionPullCommitWrapper.GetMetrics();
		m_ilb = null;
		foreach (HostBlobStore.Blob item in putBlobs)
		{
			if (item.HostBlobId <= currentStoreBsn && !deleteBlobs.Contains(item.HostBlobId) && CurrentStoreSchema() != CobaltFilePartition.Schema.StreamBlob)
			{
				deleteBlobs.Add(item.HostBlobId);
			}
		}
		HostBlobStoreSchema newBlobStoreSchema = ((m_hostBlobStore.NewFile || m_hostBlobStore.SourceFileSchema == CobaltFilePartition.Schema.StreamBlobVirtual || m_hostBlobStore.SourceFileSchema == CobaltFilePartition.Schema.StreamBlob) ? HostBlobStoreSchema.RtmTagging : m_hostBlobStore.SourceHostBlobStoreSchema);
		ulong num = idAllocator?.FinishingStoreBsn ?? m_hostBlobStore.CurrentStoreBsn;
		if (!m_modifiedSinceConstruction)
		{
			if (MaxBsnBeforeAnyModification > num)
			{
				Log.Write(ComponentId.SharePoint, Log.Level.Error, "The commited bsn {0} is less than the initial bsn {1}", num, MaxBsnBeforeAnyModification);
			}
			MaxBsnBeforeAnyModification = num;
		}
		return new CobaltOutput(CobaltFilePartition.Schema.ShreddedCobalt, newCellSchema, newBlobStoreSchema, putBlobs, deleteBlobs, commitMultiSessionUpdateBlobs, deleteAllExistingState, num, transactionContext == TransactionContext.FinalMultiSession);
	}

	public bool PullCommitRequestedNewVersionCreation()
	{
		if (m_cobaltFilePartition is SPCobaltFilePartitionPullCommitWrapper sPCobaltFilePartitionPullCommitWrapper)
		{
			StoreUpdateOptions storeUpdateOptions = sPCobaltFilePartitionPullCommitWrapper.GetStoreUpdateOptions();
			if (storeUpdateOptions != null)
			{
				return storeUpdateOptions.VersioningBehavior == VersioningBehavior.VersionedChange;
			}
		}
		return false;
	}

	public void CommitChanges()
	{
		EnsureStreamConfigured(isWrite: false);
		EnsureCobaltFileConfigured();
		m_cobaltFilePartition.CommitChanges();
	}

	internal void CopyFromStream(Stream data)
	{
		EnsureStreamConfigured(isWrite: true);
		m_modifiedSinceConstruction = true;
		m_cobaltFilePartition.SetStream(m_streamId, new BytesFromStream(data));
	}

	public void StartExtendedCoherencyMode()
	{
		EnsureStreamConfigured(isWrite: false);
		EnsureCobaltFileConfigured();
		m_cobaltFilePartition.StartExtendedCoherencyMode(okIfNotSupported: true);
	}

	public void FinishExtendedCoherencyMode()
	{
		EnsureStreamConfigured(isWrite: false);
		m_cobaltFilePartition.FinishExtendedCoherencyMode(okIfNotSupported: true);
	}

	public void AddBlobToPreseedingList(byte partition, SPHostBlob blob)
	{
		if (m_seedingBlobs == null)
		{
			return;
		}
		HostBlobStore.Blob hostBlob = new HostBlobStore.Blob((ulong)blob.Id, (ulong)blob.BSN, blob.Data, BlobChangeFrequency.Unknown, m_hostBlobStore.ConvertSPFileStreamTypeToBlobTag(blob.Type), PartitionDefinition.Get(partition).IsAllocPartition ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
		try
		{
			m_seedingBlobs.AddBlob(hostBlob);
		}
		finally
		{
			m_disposalEscrow.Add(blob);
		}
	}

	public void ConfigureSeedingBlobs(PrefetchResult prefetchResult)
	{
		m_seedingBlobs = new SeedingBlobs();
		m_seedingBlobs.Configure(prefetchResult);
	}

	public void Close()
	{
		Dispose();
	}

	public void Dispose()
	{
		if (!DisposingOrDisposed)
		{
			DisposingOrDisposed = true;
			m_seedingBlobs = null;
			m_hostBlobStore = null;
			m_ilb = null;
			if (m_disposalEscrow != null)
			{
				m_disposalEscrow.Dispose();
			}
			m_disposalEscrow = null;
			if (m_scope != null)
			{
				m_scope.Dispose();
				m_scope = null;
			}
		}
	}

	private void SetPrivateLockBytes()
	{
		bool flag = false;
		if (m_cobaltFilePartition.CellSchemaId.HasValue)
		{
			flag = m_cobaltFilePartition.CellSchemaId.Value == CellStorageUsageConstants.OneNoteTocCellSchemaId;
		}
		else if (m_hostBlobStore != null)
		{
			flag = m_hostBlobStore.SourceCellSchema == SPFileStreamSchema.CellSchemaIsOneNoteToc;
		}
		Bytes bytes = (flag ? OneNoteTocFile.GetStream(m_cobaltFilePartition) : m_cobaltFilePartition.GetStream(m_streamId));
		m_ilb = new LockBytesFromBytes(bytes);
	}

	private void FixUpFileLength(SqlSession sqlSession, Guid siteId, Guid docId, byte level, long bsn, long updatedLength)
	{
		try
		{
			SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetDocumentLength(siteId, docId, level, bsn, updatedLength);
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 0)
			{
				ULS.SendTraceTag(5251163u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Successfully fixed up invalid doc length. SiteId={0}, DocId={1}, Level={2}", siteId, docId, level);
			}
			else
			{
				ULS.SendTraceTag(22677536u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Failed to fixed up invalid doc length. SiteId={0}, DocId={1}, Level={2}, sprocReturn={3}", siteId, docId, level, sPSqlCommand.ReturnValue);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22677537u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Failed to fix invalid doc length. SiteId={0}, DocId={1}, Level={2}, Exception={3}", siteId, docId, level, ex.ToString());
		}
	}

	private void ConfigureShredded(HostBlobStore hostBlobStore, IHostBlobStoreUpdateCallback callback, CobaltFilePartition.Schema schema, bool cellSchemaIsGenericFda, ulong currentStreamLength, bool isTocFile)
	{
		CobaltFilePartition cobaltFilePartition = (m_wantPullCommit ? new SPCobaltFilePartitionPullCommitWrapper(deferredAccess: false, m_disposalEscrow) : new CobaltFilePartition(deferredAccess: false, m_disposalEscrow));
		if (currentStreamLength != 0 && !isTocFile)
		{
			cobaltFilePartition.PrimeCachedFileLength(currentStreamLength, delegate(long updatedLength)
			{
				FixUpFileLength(m_hostBlobStore.SqlSession, m_hostBlobStore.SiteId, m_hostBlobStore.DocumentId, (byte)m_hostBlobStore.Level, (long)m_hostBlobStore.CurrentStoreBsn, updatedLength);
			});
		}
		CobaltFilePartition.FileDataExclusion fileDataExclusion = (SPUtility.IsSearchRequest(m_userAgent) ? CobaltFilePartition.FileDataExclusion.ExcludeObjectDataBlob : CobaltFilePartition.FileDataExclusion.NoExclusion);
		if (m_wantPullCommit)
		{
			SPCobaltFilePartitionPullCommitWrapper cobaltFilePartition2 = cobaltFilePartition as SPCobaltFilePartitionPullCommitWrapper;
			bool newFile = m_hostBlobStore.NewFile;
			Guid empty = Guid.Empty;
			bool? cellSchemaIsGenericFdaHint = cellSchemaIsGenericFda;
			CobaltFilePartition.FileDataExclusion fileDataExclusion2 = fileDataExclusion;
			IntegrationUtils.ConfigureCobaltFilePartition(cobaltFilePartition2, hostBlobStore, callback, null, schema, newFile, empty, cellSchemaIsGenericFdaHint, BranchCacheInstance.CreateHashGenerationDelegate(m_disposalEscrow, out m_branchCacheInstance), fileDataExclusion2, null, notPersistChangeToMainStore: false, cellSchemaIsGenericFda);
		}
		else
		{
			IntegrationUtils.ConfigureCobaltFilePartition(cobaltFilePartition, hostBlobStore, null, schema, m_hostBlobStore.NewFile, Guid.Empty, cellSchemaIsGenericFda, BranchCacheInstance.CreateHashGenerationDelegate(m_disposalEscrow, out m_branchCacheInstance), fileDataExclusion, useWaterlineGuidForSerialNumberKnowledge: false, cellSchemaIsGenericFda);
		}
		m_cobaltFilePartition = cobaltFilePartition;
		SetPrivateLockBytes();
		m_copyOnFirstWrite = false;
	}

	private void EnsureStreamConfigured(bool isWrite)
	{
		if (DisposingOrDisposed)
		{
			throw new InvalidOperationException("Attempt to reuse a disposed CobaltStream.");
		}
		if (m_seedingBlobs != null)
		{
			HostBlobStore hostBlobStore;
			if (m_seedingBlobs.Count > 0)
			{
				if (!m_seedingBlobs.ExcludeFilter.HasValue)
				{
					throw new InvalidDataException("Missing an exclude filter type.");
				}
				HostBlobStorePreSeeded hostBlobStorePreSeeded = new HostBlobStorePreSeeded(m_hostBlobStore);
				hostBlobStorePreSeeded.Seed(m_seedingBlobs.GetBlobs(), m_seedingBlobs.ExcludeFilter.Value, 0uL, m_seedingBlobs.GetMaxBsn());
				hostBlobStore = hostBlobStorePreSeeded;
			}
			else
			{
				hostBlobStore = m_hostBlobStore;
			}
			ConfigureShredded(hostBlobStore, m_hostBlobStore, m_hostBlobStore.SourceFileSchema, m_hostBlobStore.SourceCellSchemaIsGenericFda, m_hostBlobStore.CurrentStreamLength, m_hostBlobStore.SourceCellSchema == SPFileStreamSchema.CellSchemaIsOneNoteToc);
			m_seedingBlobs = null;
			ConfigureBranchCache();
		}
		if (isWrite)
		{
			EnsureCopyOnFirstWrite();
		}
		if (m_ilb == null)
		{
			ConfigureShredded(m_hostBlobStore, m_hostBlobStore, CurrentStoreSchema(), m_hostBlobStore.SourceCellSchemaIsGenericFda, m_hostBlobStore.CurrentStreamLength, m_hostBlobStore.SourceCellSchema == SPFileStreamSchema.CellSchemaIsOneNoteToc);
		}
	}

	private void EnsureCobaltFileConfigured()
	{
		if (m_hostBlobStore != null)
		{
			bool flag = false;
			if (!m_cobaltFilePartition.Configured)
			{
				CobaltFilePartition.Schema schema = (m_hostBlobStore.NewFile ? CobaltFilePartition.Schema.ShreddedCobalt : CurrentStoreSchema());
				IntegrationUtils.ConfigureCobaltFilePartition(m_cobaltFilePartition as SPCobaltFilePartitionPullCommitWrapper, m_hostBlobStore, m_hostBlobStore, null, schema, m_hostBlobStore.NewFile, Guid.Empty, null, BranchCacheInstance.CreateHashGenerationDelegate(m_disposalEscrow, out m_branchCacheInstance), CobaltFilePartition.FileDataExclusion.NoExclusion, null, notPersistChangeToMainStore: false, computeDataHashes: true);
				flag = true;
				ConfigureBranchCache();
			}
			if (m_cobaltFilePartition.ConvertToSchema(CobaltFilePartition.Schema.ShreddedCobalt))
			{
				flag = true;
			}
			if (flag)
			{
				SetPrivateLockBytes();
			}
		}
	}

	private void EnsureCopyOnFirstWrite()
	{
		if (m_copyOnFirstWrite)
		{
			ILockBytes lockBytes = IntegrationUtils.CreateEmptyLockBytes(Length, m_disposalEscrow);
			IntegrationUtils.CopyLockBytes(m_ilb, lockBytes);
			m_ilb = lockBytes;
			m_cobaltFilePartition.SetStream(m_streamId, new BytesFromLockBytes(m_ilb), out m_metrics);
			m_copyOnFirstWrite = false;
		}
	}

	private CobaltFilePartition.Schema CurrentStoreSchema()
	{
		return m_hostBlobStore.SourceFileSchema;
	}

	internal SPHostBlobStore GetSPHostBlobStore()
	{
		return m_hostBlobStore;
	}

	internal byte[] GetFileHash(out bool success, DataHashComputeOption dataHashComputeOption = DataHashComputeOption.ComputeNothing)
	{
		if (m_cobaltFilePartition == null)
		{
			throw new InvalidOperationException("Can't compute file hash before the CobaltFilePartition has been configured");
		}
		return m_cobaltFilePartition.GetFileHash(out success, dataHashComputeOption);
	}

	internal void ConfigureReadOnlyeContentPartitionHostBlobStore(SPFileInfo fileInfo, bool initedFromNativeCode)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (m_hostBlobStore != null)
		{
			throw new InvalidOperationException("Can only use an intermediate host blob store if one doesn't already exist.");
		}
		m_hostBlobStore = new SPReadOnlyHostBlobStore(m_cobaltFilePartition.BaseHostBlobStore, fileInfo, initedFromNativeCode);
	}

	private void ConfigureBranchCache()
	{
		if (m_branchCacheInstance != null && m_hostBlobStore.InitedFromNativeCode && Length < 65536)
		{
			m_branchCacheInstance.MinSizeInBytesToHash = long.MaxValue;
		}
	}
}
