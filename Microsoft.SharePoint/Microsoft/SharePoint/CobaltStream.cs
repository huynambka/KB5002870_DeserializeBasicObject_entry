using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001462 RID: 5218
	internal class CobaltStream : Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes, IDisposable, Microsoft.SharePoint.CoordinatedStreamBuffer.IClose
	{
		// Token: 0x0600D25C RID: 53852 RVA: 0x00537F59 File Offset: 0x00536159
		static CobaltStream()
		{
			Context.Global.SetHostServices(HostServices.Instance, false);
		}

		// Token: 0x0600D25D RID: 53853 RVA: 0x00537F6B File Offset: 0x0053616B
		public CobaltStream(SPHostBlobStore hostBlobsStore, string userAgent)
			: this(hostBlobsStore, userAgent, CobaltFilePartition.ContentStreamId, true)
		{
		}

		// Token: 0x0600D25E RID: 53854 RVA: 0x00537F7C File Offset: 0x0053617C
		public CobaltStream(SPHostBlobStore hostBlobsStore, string userAgent, ExtendedGuid streamId, bool wantPullCommit)
		{
			this.m_wantPullCommit = true;
			this.m_disposalEscrow = new DisposalEscrow("CobaltStream");
			this.m_streamId = CobaltFilePartition.ContentStreamId;
			base..ctor();
			this.m_wantPullCommit = wantPullCommit;
			this.m_streamId = streamId;
			this.m_hostBlobStore = hostBlobsStore;
			this.MaxBsnBeforeAnyModification = this.m_hostBlobStore.CurrentStoreBsn;
			this.m_hostBlobStore.ConfigureDisposal(this.m_disposalEscrow);
			this.m_userAgent = userAgent;
			this.m_scope = SPMonitoredScopeFactory.Create(316811U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "CobaltStream(SPHostBlobStore)", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(500U),
				new SPSqlQueryCounter()
			});
		}

		// Token: 0x0600D25F RID: 53855 RVA: 0x0053802C File Offset: 0x0053622C
		public CobaltStream(SPHostBlobStore hostBlobStore, Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes ilb, bool copyOnFirstWrite, bool disposeIlb, string userAgent)
			: this(hostBlobStore, userAgent)
		{
			if (this.m_wantPullCommit)
			{
				this.m_cobaltFilePartition = new SPCobaltFilePartitionPullCommitWrapper(true, this.m_disposalEscrow);
			}
			else
			{
				this.m_cobaltFilePartition = new CobaltFilePartition(true, this.m_disposalEscrow);
			}
			if (this.m_hostBlobStore.CurrentStreamLength > 0UL)
			{
				this.m_cobaltFilePartition.PrimeCachedFileLength(this.m_hostBlobStore.CurrentStreamLength, null);
			}
			this.m_cobaltFilePartition.SetStream(this.m_streamId, new BytesFromLockBytes(ilb), out this.m_metrics);
			this.m_ilb = ilb;
			this.m_copyOnFirstWrite = copyOnFirstWrite;
			if (disposeIlb)
			{
				this.m_disposalEscrow.Add(new DisposableLockBytes(ilb));
			}
		}

		// Token: 0x0600D260 RID: 53856 RVA: 0x005380D8 File Offset: 0x005362D8
		public CobaltStream(SPCobaltFilePartitionPullCommitWrapper cobaltFilePartition, string userAgent)
		{
			this.m_wantPullCommit = true;
			this.m_disposalEscrow = new DisposalEscrow("CobaltStream");
			this.m_streamId = CobaltFilePartition.ContentStreamId;
			base..ctor();
			if (!cobaltFilePartition.Configured)
			{
				throw new ArgumentException("CobaltStream can only be constructed from a CobaltFilePartition that's already configured.");
			}
			this.m_cobaltFilePartition = cobaltFilePartition;
			this.m_hostBlobStore = this.m_cobaltFilePartition.BaseHostBlobStore as SPHostBlobStore;
			this.MaxBsnBeforeAnyModification = this.m_cobaltFilePartition.BaseHostBlobStore.CurrentStoreBsn;
			this.SetPrivateLockBytes();
			this.m_userAgent = userAgent;
			this.m_scope = SPMonitoredScopeFactory.Create(316812U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "CobaltStream(CobaltFilePartitionPullCommit)", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(500U),
				new SPSqlQueryCounter()
			});
		}

		// Token: 0x1700401E RID: 16414
		// (get) Token: 0x0600D261 RID: 53857 RVA: 0x0053819A File Offset: 0x0053639A
		public Metrics Metrics
		{
			get
			{
				return this.m_metrics;
			}
		}

		// Token: 0x1700401F RID: 16415
		// (get) Token: 0x0600D262 RID: 53858 RVA: 0x005381A2 File Offset: 0x005363A2
		// (set) Token: 0x0600D263 RID: 53859 RVA: 0x005381AA File Offset: 0x005363AA
		internal bool DisposingOrDisposed { get; private set; }

		// Token: 0x17004020 RID: 16416
		// (get) Token: 0x0600D264 RID: 53860 RVA: 0x005381B3 File Offset: 0x005363B3
		internal SPMonitoredScope Scope
		{
			get
			{
				return this.m_scope as SPMonitoredScope;
			}
		}

		// Token: 0x17004021 RID: 16417
		// (get) Token: 0x0600D265 RID: 53861 RVA: 0x005381C0 File Offset: 0x005363C0
		public long Length
		{
			get
			{
				STATSTG statstg;
				this.Stat(out statstg, STATFLAG.NONAME);
				return statstg.cbSize;
			}
		}

		// Token: 0x17004022 RID: 16418
		// (get) Token: 0x0600D266 RID: 53862 RVA: 0x005381DD File Offset: 0x005363DD
		// (set) Token: 0x0600D267 RID: 53863 RVA: 0x005381E5 File Offset: 0x005363E5
		public ulong MaxBsnBeforeAnyModification { get; private set; }

		// Token: 0x17004023 RID: 16419
		// (get) Token: 0x0600D268 RID: 53864 RVA: 0x005381EE File Offset: 0x005363EE
		public ConciseFileStateInfo ConciseFileStateInfo
		{
			get
			{
				if (this.m_hostBlobStore == null)
				{
					return null;
				}
				return this.m_hostBlobStore.ConciseFileStateInfo;
			}
		}

		// Token: 0x0600D269 RID: 53865 RVA: 0x00538208 File Offset: 0x00536408
		public unsafe int WriteAt(long offset, byte* pv, uint cb, out uint pcbWritten)
		{
			int num;
			using (ComponentTracer.Create(ComponentId.SharePointStreamIO, Log.Level.Verbose, "WriteAt", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 1811))
			{
				using (SPMonitoredScopeFactory.CreateWithSpecificParent(2151308U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "CobaltStream.WriteAt({0}, {1})", new object[] { offset, cb }), SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, this.Scope, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(150U),
					new SPSqlQueryCounter(3)
				}))
				{
					try
					{
						pcbWritten = 0U;
						if (cb == 0U)
						{
							num = 0;
						}
						else
						{
							this.EnsureStreamConfigured(true);
							this.m_modifiedSinceConstruction = true;
							num = this.m_ilb.WriteAt(offset, pv, cb, out pcbWritten);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2151633U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", new object[] { ex });
						throw new SPException(ex.Message, ex);
					}
				}
			}
			return num;
		}

		// Token: 0x0600D26A RID: 53866 RVA: 0x00538334 File Offset: 0x00536534
		public unsafe int ReadAt(long offset, byte* pv, uint cb, out uint pcbRead)
		{
			int num;
			using (ComponentTracer.Create(ComponentId.SharePointStreamIO, Log.Level.Verbose, "ReadAt", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 1852))
			{
				using (SPMonitoredScopeFactory.CreateWithSpecificParent(381129U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "CobaltStream.ReadAt({0}, {1})", new object[] { offset, cb }), SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, this.Scope, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(150U),
					new SPSqlQueryCounter(3)
				}))
				{
					try
					{
						this.EnsureStreamConfigured(false);
						num = this.m_ilb.ReadAt(offset, pv, cb, out pcbRead);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2151634U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", new object[] { ex });
						throw new SPException(ex.Message, ex);
					}
				}
			}
			return num;
		}

		// Token: 0x0600D26B RID: 53867 RVA: 0x00538450 File Offset: 0x00536650
		public void Flush()
		{
			try
			{
				using (ComponentTracer.Create(ComponentId.SharePointStreamIO, Log.Level.Verbose, "Flush", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spfilestreammanager.cs", 1884))
				{
					using (SPMonitoredScopeFactory.Create(0U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "CobaltStream.Flush"))
					{
						this.EnsureStreamConfigured(false);
						this.m_ilb.Flush();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2151635U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", new object[] { ex });
				throw new SPException(ex.Message, ex);
			}
		}

		// Token: 0x0600D26C RID: 53868 RVA: 0x00538510 File Offset: 0x00536710
		public void SetSize(long cb)
		{
			try
			{
				this.EnsureStreamConfigured(true);
				this.m_modifiedSinceConstruction = true;
				this.m_ilb.SetSize(cb);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2151636U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", new object[] { ex });
				throw new SPException(ex.Message, ex);
			}
		}

		// Token: 0x0600D26D RID: 53869 RVA: 0x0053857C File Offset: 0x0053677C
		public int LockRegion(long offset, ulong cb, LOCKTYPE lockType)
		{
			int num;
			try
			{
				this.EnsureStreamConfigured(false);
				num = this.m_ilb.LockRegion(offset, cb, lockType);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2151637U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", new object[] { ex });
				throw new SPException(ex.Message, ex);
			}
			return num;
		}

		// Token: 0x0600D26E RID: 53870 RVA: 0x005385E4 File Offset: 0x005367E4
		public int UnlockRegion(long offset, ulong cb, LOCKTYPE lockType)
		{
			int num;
			try
			{
				this.EnsureStreamConfigured(false);
				num = this.m_ilb.UnlockRegion(offset, cb, lockType);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2151638U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", new object[] { ex });
				throw new SPException(ex.Message, ex);
			}
			return num;
		}

		// Token: 0x0600D26F RID: 53871 RVA: 0x0053864C File Offset: 0x0053684C
		public void Stat(out STATSTG statStorage, STATFLAG flags)
		{
			try
			{
				this.EnsureStreamConfigured(false);
				this.m_ilb.Stat(out statStorage, flags);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2151639U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "Failed in CobaltStream.LockBytes: {0}", new object[] { ex });
				throw new SPException(ex.Message, ex);
			}
		}

		// Token: 0x0600D270 RID: 53872 RVA: 0x005386B0 File Offset: 0x005368B0
		public Stream GetStream()
		{
			this.EnsureStreamConfigured(false);
			DisposalEscrow disposalEscrow = new DisposalEscrow("External call to CobaltStream.GetStream");
			disposalEscrow.Add(this);
			StreamDisposalWrapper streamDisposalWrapper = new StreamDisposalWrapper(new StreamFromBytes(new BytesFromLockBytes(this), default(PositiveInt), false), disposalEscrow);
			this.m_disposalEscrow.Add(streamDisposalWrapper);
			return streamDisposalWrapper;
		}

		// Token: 0x0600D271 RID: 53873 RVA: 0x00538700 File Offset: 0x00536900
		public CobaltOutput PullCommitChanges(ulong currentStoreBsn)
		{
			this.EnsureStreamConfigured(false);
			this.EnsureCobaltFileConfigured();
			SPCobaltFilePartitionPullCommitWrapper spcobaltFilePartitionPullCommitWrapper = this.m_cobaltFilePartition as SPCobaltFilePartitionPullCommitWrapper;
			if (spcobaltFilePartitionPullCommitWrapper == null || spcobaltFilePartitionPullCommitWrapper.LastObservedCellSchemaIsGenericFda == null)
			{
				throw IntegrationUtils.CreateAndLogCriticalErrorException(ErrorValue.UnspecifiedHostImplementationError, "no known cell schema at commit");
			}
			SPFileStreamSchema spfileStreamSchema;
			if (spcobaltFilePartitionPullCommitWrapper.LastObservedCellSchemaIsGenericFda.Value)
			{
				spfileStreamSchema = SPFileStreamSchema.FileSchemaNoStream;
			}
			else if (spcobaltFilePartitionPullCommitWrapper.CellSchemaId == CellStorageUsageConstants.OneNoteTocCellSchemaId)
			{
				spfileStreamSchema = SPFileStreamSchema.CellSchemaIsOneNoteToc;
			}
			else
			{
				spfileStreamSchema = SPFileStreamSchema.CellSchemaIsNonGenericFda;
			}
			if (currentStoreBsn <= 0UL || currentStoreBsn == spcobaltFilePartitionPullCommitWrapper.Callback.GetStartBsn(TransactionContext.Normal))
			{
				List<HostBlobStore.Blob> list;
				List<ulong> list2;
				List<ulong> list3;
				bool flag;
				TransactionContext transactionContext;
				IHostBlobStoreIdAllocator hostBlobStoreIdAllocator;
				spcobaltFilePartitionPullCommitWrapper.CommitChanges(out list, out list2, out list3, out flag, out transactionContext, out hostBlobStoreIdAllocator);
				if (SPFarm.CheckFlag(ServerDebugFlags.ZombieCobaltFilePartitionAfterCommit))
				{
					Log.Write(ComponentId.SharePoint, Log.Level.Info, "Changes commited, zombie cobalt file partition.");
					spcobaltFilePartitionPullCommitWrapper.Zombie();
				}
				using (new LogScope(ComponentId.SharePointInstrumentation, Log.Level.Verbose, "Commit Metrics"))
				{
					spcobaltFilePartitionPullCommitWrapper.GetMetrics().WriteToLog(ComponentId.SharePoint, Log.Level.Verbose);
				}
				this.m_metrics = spcobaltFilePartitionPullCommitWrapper.GetMetrics();
				this.m_ilb = null;
				foreach (HostBlobStore.Blob blob in list)
				{
					if (blob.HostBlobId <= currentStoreBsn && !list2.Contains(blob.HostBlobId) && this.CurrentStoreSchema() != CobaltFilePartition.Schema.StreamBlob)
					{
						list2.Add(blob.HostBlobId);
					}
				}
				HostBlobStoreSchema hostBlobStoreSchema;
				if (this.m_hostBlobStore.NewFile || this.m_hostBlobStore.SourceFileSchema == CobaltFilePartition.Schema.StreamBlobVirtual || this.m_hostBlobStore.SourceFileSchema == CobaltFilePartition.Schema.StreamBlob)
				{
					hostBlobStoreSchema = HostBlobStoreSchema.RtmTagging;
				}
				else
				{
					hostBlobStoreSchema = this.m_hostBlobStore.SourceHostBlobStoreSchema;
				}
				ulong num = ((hostBlobStoreIdAllocator != null) ? hostBlobStoreIdAllocator.FinishingStoreBsn : this.m_hostBlobStore.CurrentStoreBsn);
				if (!this.m_modifiedSinceConstruction)
				{
					if (this.MaxBsnBeforeAnyModification > num)
					{
						Log.Write(ComponentId.SharePoint, Log.Level.Error, "The commited bsn {0} is less than the initial bsn {1}", new ulong[] { num, this.MaxBsnBeforeAnyModification });
					}
					this.MaxBsnBeforeAnyModification = num;
				}
				return new CobaltOutput(CobaltFilePartition.Schema.ShreddedCobalt, spfileStreamSchema, hostBlobStoreSchema, list, list2, list3, flag, num, transactionContext == TransactionContext.FinalMultiSession);
			}
			if (spcobaltFilePartitionPullCommitWrapper.CellSchemaIsGenericFda == null || !spcobaltFilePartitionPullCommitWrapper.CellSchemaIsGenericFda.Value)
			{
				throw new ErrorExceptionTag(18698588U, ErrorValue.StoreBusyRetryLater, "Store BSN changed since the beginning of the request.");
			}
			Log.WriteTag(7640221U, ComponentId.CoherencyFailure, Log.Level.Info, "Store BSN changed since the beginning of the request. Returning coherency failure.");
			throw new ErrorExceptionTag(18698589U, ErrorValue.CoherencyFailure, "Store BSN changed since the beginning of the request.");
		}

		// Token: 0x0600D272 RID: 53874 RVA: 0x005389A0 File Offset: 0x00536BA0
		public bool PullCommitRequestedNewVersionCreation()
		{
			SPCobaltFilePartitionPullCommitWrapper spcobaltFilePartitionPullCommitWrapper = this.m_cobaltFilePartition as SPCobaltFilePartitionPullCommitWrapper;
			if (spcobaltFilePartitionPullCommitWrapper != null)
			{
				StoreUpdateOptions storeUpdateOptions = spcobaltFilePartitionPullCommitWrapper.GetStoreUpdateOptions();
				if (storeUpdateOptions != null)
				{
					return storeUpdateOptions.VersioningBehavior == VersioningBehavior.VersionedChange;
				}
			}
			return false;
		}

		// Token: 0x0600D273 RID: 53875 RVA: 0x005389D1 File Offset: 0x00536BD1
		public void CommitChanges()
		{
			this.EnsureStreamConfigured(false);
			this.EnsureCobaltFileConfigured();
			this.m_cobaltFilePartition.CommitChanges();
		}

		// Token: 0x0600D274 RID: 53876 RVA: 0x005389EB File Offset: 0x00536BEB
		internal void CopyFromStream(Stream data)
		{
			this.EnsureStreamConfigured(true);
			this.m_modifiedSinceConstruction = true;
			this.m_cobaltFilePartition.SetStream(this.m_streamId, new BytesFromStream(data));
		}

		// Token: 0x17004024 RID: 16420
		// (get) Token: 0x0600D275 RID: 53877 RVA: 0x00538A12 File Offset: 0x00536C12
		public bool SetExtendedCoherencyCheck
		{
			get
			{
				return this.m_cobaltFilePartition.ExtendedCoherencyMode != ExtendedCoherencyMode.None;
			}
		}

		// Token: 0x0600D276 RID: 53878 RVA: 0x00538A25 File Offset: 0x00536C25
		public void StartExtendedCoherencyMode()
		{
			this.EnsureStreamConfigured(false);
			this.EnsureCobaltFileConfigured();
			this.m_cobaltFilePartition.StartExtendedCoherencyMode(true);
		}

		// Token: 0x0600D277 RID: 53879 RVA: 0x00538A40 File Offset: 0x00536C40
		public void FinishExtendedCoherencyMode()
		{
			this.EnsureStreamConfigured(false);
			this.m_cobaltFilePartition.FinishExtendedCoherencyMode(true);
		}

		// Token: 0x0600D278 RID: 53880 RVA: 0x00538A58 File Offset: 0x00536C58
		public void AddBlobToPreseedingList(byte partition, SPHostBlob blob)
		{
			if (this.m_seedingBlobs == null)
			{
				return;
			}
			HostBlobStore.Blob blob2 = new HostBlobStore.Blob((ulong)blob.Id, (ulong)blob.BSN, blob.Data, BlobChangeFrequency.Unknown, this.m_hostBlobStore.ConvertSPFileStreamTypeToBlobTag(blob.Type), PartitionDefinition.Get(partition).IsAllocPartition ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
			try
			{
				this.m_seedingBlobs.AddBlob(blob2);
			}
			finally
			{
				this.m_disposalEscrow.Add(blob);
			}
		}

		// Token: 0x0600D279 RID: 53881 RVA: 0x00538AD8 File Offset: 0x00536CD8
		public void ConfigureSeedingBlobs(PrefetchResult prefetchResult)
		{
			this.m_seedingBlobs = new SeedingBlobs();
			this.m_seedingBlobs.Configure(prefetchResult);
		}

		// Token: 0x0600D27A RID: 53882 RVA: 0x00538AF1 File Offset: 0x00536CF1
		public void Close()
		{
			this.Dispose();
		}

		// Token: 0x0600D27B RID: 53883 RVA: 0x00538AFC File Offset: 0x00536CFC
		public void Dispose()
		{
			if (this.DisposingOrDisposed)
			{
				return;
			}
			this.DisposingOrDisposed = true;
			this.m_seedingBlobs = null;
			this.m_hostBlobStore = null;
			this.m_ilb = null;
			if (this.m_disposalEscrow != null)
			{
				this.m_disposalEscrow.Dispose();
			}
			this.m_disposalEscrow = null;
			if (this.m_scope != null)
			{
				this.m_scope.Dispose();
				this.m_scope = null;
			}
		}

		// Token: 0x0600D27C RID: 53884 RVA: 0x00538B64 File Offset: 0x00536D64
		private void SetPrivateLockBytes()
		{
			bool flag = false;
			if (this.m_cobaltFilePartition.CellSchemaId != null)
			{
				flag = this.m_cobaltFilePartition.CellSchemaId.Value == CellStorageUsageConstants.OneNoteTocCellSchemaId;
			}
			else if (this.m_hostBlobStore != null)
			{
				flag = this.m_hostBlobStore.SourceCellSchema == SPFileStreamSchema.CellSchemaIsOneNoteToc;
			}
			Bytes bytes = (flag ? OneNoteTocFile.GetStream(this.m_cobaltFilePartition) : this.m_cobaltFilePartition.GetStream(this.m_streamId));
			this.m_ilb = new LockBytesFromBytes(bytes);
		}

		// Token: 0x0600D27D RID: 53885 RVA: 0x00538BF0 File Offset: 0x00536DF0
		private void FixUpFileLength(SqlSession sqlSession, Guid siteId, Guid docId, byte level, long bsn, long updatedLength)
		{
			try
			{
				SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetDocumentLength(new Guid?(siteId), new Guid?(docId), new byte?(level), new long?(bsn), new long?(updatedLength));
				sqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue == 0)
				{
					ULS.SendTraceTag(5251163U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Successfully fixed up invalid doc length. SiteId={0}, DocId={1}, Level={2}", new object[] { siteId, docId, level });
				}
				else
				{
					ULS.SendTraceTag(22677536U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Failed to fixed up invalid doc length. SiteId={0}, DocId={1}, Level={2}, sprocReturn={3}", new object[] { siteId, docId, level, spsqlCommand.ReturnValue });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22677537U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Medium, "Failed to fix invalid doc length. SiteId={0}, DocId={1}, Level={2}, Exception={3}", new object[]
				{
					siteId,
					docId,
					level,
					ex.ToString()
				});
			}
		}

		// Token: 0x0600D27E RID: 53886 RVA: 0x00538D5C File Offset: 0x00536F5C
		private void ConfigureShredded(HostBlobStore hostBlobStore, IHostBlobStoreUpdateCallback callback, CobaltFilePartition.Schema schema, bool cellSchemaIsGenericFda, ulong currentStreamLength, bool isTocFile)
		{
			CobaltFilePartition cobaltFilePartition = (this.m_wantPullCommit ? new SPCobaltFilePartitionPullCommitWrapper(false, this.m_disposalEscrow) : new CobaltFilePartition(false, this.m_disposalEscrow));
			if (currentStreamLength > 0UL && !isTocFile)
			{
				cobaltFilePartition.PrimeCachedFileLength(currentStreamLength, delegate(long updatedLength)
				{
					this.FixUpFileLength(this.m_hostBlobStore.SqlSession, this.m_hostBlobStore.SiteId, this.m_hostBlobStore.DocumentId, (byte)this.m_hostBlobStore.Level, (long)this.m_hostBlobStore.CurrentStoreBsn, updatedLength);
				});
			}
			CobaltFilePartition.FileDataExclusion fileDataExclusion = (SPUtility.IsSearchRequest(this.m_userAgent) ? CobaltFilePartition.FileDataExclusion.ExcludeObjectDataBlob : CobaltFilePartition.FileDataExclusion.NoExclusion);
			if (this.m_wantPullCommit)
			{
				SPCobaltFilePartitionPullCommitWrapper spcobaltFilePartitionPullCommitWrapper = cobaltFilePartition as SPCobaltFilePartitionPullCommitWrapper;
				BlobStore blobStore = null;
				bool newFile = this.m_hostBlobStore.NewFile;
				Guid empty = Guid.Empty;
				bool? flag = new bool?(cellSchemaIsGenericFda);
				CobaltFilePartition.FileDataExclusion fileDataExclusion2 = fileDataExclusion;
				IntegrationUtils.ConfigureCobaltFilePartition(spcobaltFilePartitionPullCommitWrapper, hostBlobStore, callback, blobStore, schema, newFile, empty, flag, BranchCacheInstance.CreateHashGenerationDelegate(this.m_disposalEscrow, out this.m_branchCacheInstance), fileDataExclusion2, null, false, cellSchemaIsGenericFda, null, null);
			}
			else
			{
				IntegrationUtils.ConfigureCobaltFilePartition(cobaltFilePartition, hostBlobStore, null, schema, this.m_hostBlobStore.NewFile, Guid.Empty, new bool?(cellSchemaIsGenericFda), BranchCacheInstance.CreateHashGenerationDelegate(this.m_disposalEscrow, out this.m_branchCacheInstance), fileDataExclusion, false, cellSchemaIsGenericFda, null, null);
			}
			this.m_cobaltFilePartition = cobaltFilePartition;
			this.SetPrivateLockBytes();
			this.m_copyOnFirstWrite = false;
		}

		// Token: 0x0600D27F RID: 53887 RVA: 0x00538E58 File Offset: 0x00537058
		private void EnsureStreamConfigured(bool isWrite)
		{
			if (this.DisposingOrDisposed)
			{
				throw new InvalidOperationException("Attempt to reuse a disposed CobaltStream.");
			}
			if (this.m_seedingBlobs != null)
			{
				HostBlobStore hostBlobStore;
				if (this.m_seedingBlobs.Count > 0)
				{
					if (this.m_seedingBlobs.ExcludeFilter == null)
					{
						throw new InvalidDataException("Missing an exclude filter type.");
					}
					HostBlobStorePreSeeded hostBlobStorePreSeeded = new HostBlobStorePreSeeded(this.m_hostBlobStore);
					hostBlobStorePreSeeded.Seed(this.m_seedingBlobs.GetBlobs(), this.m_seedingBlobs.ExcludeFilter.Value, 0UL, this.m_seedingBlobs.GetMaxBsn());
					hostBlobStore = hostBlobStorePreSeeded;
				}
				else
				{
					hostBlobStore = this.m_hostBlobStore;
				}
				this.ConfigureShredded(hostBlobStore, this.m_hostBlobStore, this.m_hostBlobStore.SourceFileSchema, this.m_hostBlobStore.SourceCellSchemaIsGenericFda, this.m_hostBlobStore.CurrentStreamLength, this.m_hostBlobStore.SourceCellSchema == SPFileStreamSchema.CellSchemaIsOneNoteToc);
				this.m_seedingBlobs = null;
				this.ConfigureBranchCache();
			}
			if (isWrite)
			{
				this.EnsureCopyOnFirstWrite();
			}
			if (this.m_ilb == null)
			{
				this.ConfigureShredded(this.m_hostBlobStore, this.m_hostBlobStore, this.CurrentStoreSchema(), this.m_hostBlobStore.SourceCellSchemaIsGenericFda, this.m_hostBlobStore.CurrentStreamLength, this.m_hostBlobStore.SourceCellSchema == SPFileStreamSchema.CellSchemaIsOneNoteToc);
			}
		}

		// Token: 0x0600D280 RID: 53888 RVA: 0x00538F94 File Offset: 0x00537194
		private void EnsureCobaltFileConfigured()
		{
			if (this.m_hostBlobStore == null)
			{
				return;
			}
			bool flag = false;
			if (!this.m_cobaltFilePartition.Configured)
			{
				CobaltFilePartition.Schema schema = (this.m_hostBlobStore.NewFile ? CobaltFilePartition.Schema.ShreddedCobalt : this.CurrentStoreSchema());
				IntegrationUtils.ConfigureCobaltFilePartition(this.m_cobaltFilePartition as SPCobaltFilePartitionPullCommitWrapper, this.m_hostBlobStore, this.m_hostBlobStore, null, schema, this.m_hostBlobStore.NewFile, Guid.Empty, null, BranchCacheInstance.CreateHashGenerationDelegate(this.m_disposalEscrow, out this.m_branchCacheInstance), CobaltFilePartition.FileDataExclusion.NoExclusion, null, false, true, null, null);
				flag = true;
				this.ConfigureBranchCache();
			}
			if (this.m_cobaltFilePartition.ConvertToSchema(CobaltFilePartition.Schema.ShreddedCobalt))
			{
				flag = true;
			}
			if (flag)
			{
				this.SetPrivateLockBytes();
			}
		}

		// Token: 0x0600D281 RID: 53889 RVA: 0x00539040 File Offset: 0x00537240
		private void EnsureCopyOnFirstWrite()
		{
			if (!this.m_copyOnFirstWrite)
			{
				return;
			}
			Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes lockBytes = IntegrationUtils.CreateEmptyLockBytes(this.Length, this.m_disposalEscrow);
			IntegrationUtils.CopyLockBytes(this.m_ilb, lockBytes);
			this.m_ilb = lockBytes;
			this.m_cobaltFilePartition.SetStream(this.m_streamId, new BytesFromLockBytes(this.m_ilb), out this.m_metrics);
			this.m_copyOnFirstWrite = false;
		}

		// Token: 0x0600D282 RID: 53890 RVA: 0x005390A4 File Offset: 0x005372A4
		private CobaltFilePartition.Schema CurrentStoreSchema()
		{
			return this.m_hostBlobStore.SourceFileSchema;
		}

		// Token: 0x0600D283 RID: 53891 RVA: 0x005390B1 File Offset: 0x005372B1
		internal SPHostBlobStore GetSPHostBlobStore()
		{
			return this.m_hostBlobStore;
		}

		// Token: 0x0600D284 RID: 53892 RVA: 0x005390B9 File Offset: 0x005372B9
		internal byte[] GetFileHash(out bool success, DataHashComputeOption dataHashComputeOption = DataHashComputeOption.ComputeNothing)
		{
			if (this.m_cobaltFilePartition == null)
			{
				throw new InvalidOperationException("Can't compute file hash before the CobaltFilePartition has been configured");
			}
			return this.m_cobaltFilePartition.GetFileHash(out success, dataHashComputeOption, true);
		}

		// Token: 0x0600D285 RID: 53893 RVA: 0x005390DC File Offset: 0x005372DC
		internal void ConfigureReadOnlyeContentPartitionHostBlobStore(SPFileInfo fileInfo, bool initedFromNativeCode)
		{
			if (this.m_hostBlobStore != null)
			{
				throw new InvalidOperationException("Can only use an intermediate host blob store if one doesn't already exist.");
			}
			this.m_hostBlobStore = new SPReadOnlyHostBlobStore(this.m_cobaltFilePartition.BaseHostBlobStore, fileInfo, initedFromNativeCode);
		}

		// Token: 0x0600D286 RID: 53894 RVA: 0x00539109 File Offset: 0x00537309
		private void ConfigureBranchCache()
		{
			if (this.m_branchCacheInstance != null && this.m_hostBlobStore.InitedFromNativeCode && this.Length < 65536L)
			{
				this.m_branchCacheInstance.MinSizeInBytesToHash = long.MaxValue;
			}
		}

		// Token: 0x040085BA RID: 34234
		private const uint MinimalStreamSizeToEnableHashing = 65536U;

		// Token: 0x040085BB RID: 34235
		private IDisposable m_scope;

		// Token: 0x040085BC RID: 34236
		private string m_userAgent;

		// Token: 0x040085BD RID: 34237
		private CobaltFilePartition m_cobaltFilePartition;

		// Token: 0x040085BE RID: 34238
		private bool m_wantPullCommit;

		// Token: 0x040085BF RID: 34239
		private SPHostBlobStore m_hostBlobStore;

		// Token: 0x040085C0 RID: 34240
		private Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes m_ilb;

		// Token: 0x040085C1 RID: 34241
		private bool m_copyOnFirstWrite;

		// Token: 0x040085C2 RID: 34242
		private SeedingBlobs m_seedingBlobs;

		// Token: 0x040085C3 RID: 34243
		private DisposalEscrow m_disposalEscrow;

		// Token: 0x040085C4 RID: 34244
		private Metrics m_metrics;

		// Token: 0x040085C5 RID: 34245
		private BranchCacheInstance m_branchCacheInstance;

		// Token: 0x040085C6 RID: 34246
		private bool m_modifiedSinceConstruction;

		// Token: 0x040085C7 RID: 34247
		private ExtendedGuid m_streamId;
	}
}
