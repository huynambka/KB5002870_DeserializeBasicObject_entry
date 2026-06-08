using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020010FF RID: 4351
	internal class FileStateReplacement : IDisposable
	{
		// Token: 0x0600AF49 RID: 44873 RVA: 0x00469010 File Offset: 0x00467210
		public FileStateReplacement(DirectAccessFile.FileState fileState)
		{
			this._disposal = new DisposalEscrow();
			this._fileState = fileState;
			this._writeOnlyHostBlobStore = new FileStateReplacement.WriteOnlyHostBlobStore(this._fileState);
			this._filePartition = CobaltFilePartition.Create(this._disposal, new HostBlobStoreEmptyOverride(this._writeOnlyHostBlobStore), true);
		}

		// Token: 0x170034ED RID: 13549
		// (get) Token: 0x0600AF4A RID: 44874 RVA: 0x00469063 File Offset: 0x00467263
		public CobaltEndpoint Endpoint
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("FileStateReplacement");
				}
				if (this._filePartition == null)
				{
					throw new InvalidOperationException("Already commited");
				}
				return this._filePartition.CobaltEndpoint;
			}
		}

		// Token: 0x0600AF4B RID: 44875 RVA: 0x00469098 File Offset: 0x00467298
		public void Commit(bool allowLengthChange)
		{
			if (this._committed)
			{
				throw new InvalidOperationException("Already commited");
			}
			if (this._filePartition != null)
			{
				bool flag;
				byte[] fileHash = this._filePartition.GetFileHash(out flag, DataHashComputeOption.RecomputeEverything, true);
				this._filePartition.CommitChanges();
				Bytes stream = this._filePartition.GetStream(GenericFda.ContentStreamId);
				this._fileUpdateProperties = new DirectAccessFile.FileUpdateProperties(stream.Length, flag ? fileHash : null);
				this._commitResults = this._writeOnlyHostBlobStore.CommitResults;
				this._writeOnlyHostBlobStore = null;
				this._filePartition = null;
			}
			if (this._fileUpdateProperties.FileSize != this._fileState.SizeFromDb && !allowLengthChange)
			{
				throw new InvalidOperationException("Length changed");
			}
			this.CommittedLength = (ulong)this._fileUpdateProperties.FileSize;
			this._fileState.DirectAccessFile.UpdateFileBlobs(null, this._fileState.DirectAccessFile.StreamSchema, this._fileState.Level, this._fileState.HistVersion, this._fileState.Partition, this._fileState.ContentVersion ?? 0, this._commitResults.IdAllocator.StartingStoreBsn, this._commitResults.IdAllocator.FinishingStoreBsn, this._fileUpdateProperties, this._commitResults.PutBlobs, this._commitResults.DeleteAllExistingState, this._commitResults.DeleteBlobs);
			this._committed = true;
		}

		// Token: 0x170034EE RID: 13550
		// (get) Token: 0x0600AF4C RID: 44876 RVA: 0x0046922D File Offset: 0x0046742D
		// (set) Token: 0x0600AF4D RID: 44877 RVA: 0x00469235 File Offset: 0x00467435
		public ulong CommittedLength { get; private set; }

		// Token: 0x0600AF4E RID: 44878 RVA: 0x0046923E File Offset: 0x0046743E
		public void Dispose()
		{
			this._disposed = true;
			this._disposal.Dispose();
		}

		// Token: 0x04006462 RID: 25698
		private readonly DirectAccessFile.FileState _fileState;

		// Token: 0x04006463 RID: 25699
		private readonly DisposalEscrow _disposal;

		// Token: 0x04006464 RID: 25700
		private bool _disposed;

		// Token: 0x04006465 RID: 25701
		private FileStateReplacement.WriteOnlyHostBlobStore _writeOnlyHostBlobStore;

		// Token: 0x04006466 RID: 25702
		private CobaltFilePartition _filePartition;

		// Token: 0x04006467 RID: 25703
		private HostBlobStorePullCommit.CommitResults _commitResults;

		// Token: 0x04006468 RID: 25704
		private DirectAccessFile.FileUpdateProperties _fileUpdateProperties;

		// Token: 0x04006469 RID: 25705
		private bool _committed;

		// Token: 0x02001100 RID: 4352
		private class WriteOnlyHostBlobStore : HostBlobStore
		{
			// Token: 0x0600AF4F RID: 44879 RVA: 0x00469252 File Offset: 0x00467452
			public WriteOnlyHostBlobStore(DirectAccessFile.FileState fileState)
			{
				this._fileState = fileState;
			}

			// Token: 0x170034EF RID: 13551
			// (get) Token: 0x0600AF50 RID: 44880 RVA: 0x00469261 File Offset: 0x00467461
			public override ArrayGuid UniqueId
			{
				get
				{
					return this._fileState.DirectAccessFile.DocId;
				}
			}

			// Token: 0x0600AF51 RID: 44881 RVA: 0x00469278 File Offset: 0x00467478
			public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
			{
				foreach (StoreQuery storeQuery in queries)
				{
					if (storeQuery is HostBlobStore.BlobQuery)
					{
						HostBlobStore.BlobQuery blobQuery = storeQuery as HostBlobStore.BlobQuery;
						blobQuery.QueriedBlob = null;
					}
					else if (storeQuery is HostBlobStore.ChangesQuery)
					{
						HostBlobStore.ChangesQuery changesQuery = storeQuery as HostBlobStore.ChangesQuery;
						changesQuery.QueriedBlobs = new List<HostBlobStore.Blob>(0);
						changesQuery.NewWaterlineBsn = 0UL;
						changesQuery.AreChangesIncomplete = false;
					}
					else
					{
						if (!(storeQuery is HostBlobStore.BackingFileExistsQuery))
						{
							throw new ArgumentException("Unknown query type to ExecuteQuery.");
						}
						HostBlobStore.BackingFileExistsQuery backingFileExistsQuery = storeQuery as HostBlobStore.BackingFileExistsQuery;
						backingFileExistsQuery.Exists = false;
					}
				}
			}

			// Token: 0x170034F0 RID: 13552
			// (get) Token: 0x0600AF52 RID: 44882 RVA: 0x00469328 File Offset: 0x00467528
			public override HostBlobStoreIds HostBlobStoreIds
			{
				get
				{
					return new HostBlobStoreIds(this._fileState.DirectAccessFile.NextBsn, this._fileState.DirectAccessFile.NextBsnAllocated);
				}
			}

			// Token: 0x0600AF53 RID: 44883 RVA: 0x0046934F File Offset: 0x0046754F
			public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
			{
				if (transactionContext != TransactionContext.Normal)
				{
					return this._fileState.DirectAccessFile.NextBsnAllocated;
				}
				return this._fileState.DirectAccessFile.NextBsn;
			}

			// Token: 0x0600AF54 RID: 44884 RVA: 0x00469375 File Offset: 0x00467575
			public override void RefreshCoherentView()
			{
			}

			// Token: 0x0600AF55 RID: 44885 RVA: 0x00469377 File Offset: 0x00467577
			public override HostBlobStoreMetrics GetMetrics()
			{
				return null;
			}

			// Token: 0x0600AF56 RID: 44886 RVA: 0x0046937A File Offset: 0x0046757A
			public override HostBlobStore.Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
			{
				return new FileStateReplacement.WriteOnlyHostBlobStore.UpdateImpl(this, options, idAllocator);
			}

			// Token: 0x0600AF57 RID: 44887 RVA: 0x00469384 File Offset: 0x00467584
			public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint = null)
			{
				return new DefaultHostBlobStoreIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint);
			}

			// Token: 0x0600AF58 RID: 44888 RVA: 0x0046938E File Offset: 0x0046758E
			public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
			{
				if (isNewFile)
				{
					return (ulong)((long)IntegrationUtils.GetNewFileTargetBlobSize());
				}
				return (ulong)((long)IntegrationUtils.GetTargetBlobSize());
			}

			// Token: 0x170034F1 RID: 13553
			// (get) Token: 0x0600AF59 RID: 44889 RVA: 0x004693A0 File Offset: 0x004675A0
			// (set) Token: 0x0600AF5A RID: 44890 RVA: 0x004693A8 File Offset: 0x004675A8
			public HostBlobStorePullCommit.CommitResults CommitResults { get; private set; }

			// Token: 0x0400646B RID: 25707
			private readonly DirectAccessFile.FileState _fileState;

			// Token: 0x02001101 RID: 4353
			private class UpdateImpl : HostBlobStore.Update
			{
				// Token: 0x0600AF5B RID: 44891 RVA: 0x004693B4 File Offset: 0x004675B4
				public UpdateImpl(FileStateReplacement.WriteOnlyHostBlobStore store, StoreUpdateOptions options, IHostBlobStoreIdAllocator idAllocator)
					: base(store, options, idAllocator)
				{
					if (store.CommitResults != null)
					{
						throw new InvalidOperationException("Store has already been committed");
					}
					this._store = store;
					this._startBsn = this._store.GetCurrentStoreBsn(base.TransactionContext);
					this._bsnLastAllocated = this._startBsn;
					this._pendingBlobs = new List<HostBlobStore.Blob>();
					this._pendingDeletes = new HashSet<ulong>();
					this._pendingCommits = new HashSet<ulong>();
				}

				// Token: 0x0600AF5C RID: 44892 RVA: 0x00469428 File Offset: 0x00467628
				public override ulong GetTargetBlobSize(BlobChangeFrequency freq)
				{
					return (ulong)((long)IntegrationUtils.GetTargetBlobSize());
				}

				// Token: 0x0600AF5D RID: 44893 RVA: 0x00469430 File Offset: 0x00467630
				protected override HostBlobStore.Blob OnPutBlob(ulong hostBlobId, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
				{
					HostBlobStore.Blob blob = new HostBlobStore.Blob(hostBlobId, base.IdAllocator.AllocateBsn(), data, changeFrequency, tag, (base.TransactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
					this._pendingBlobs.Add(blob);
					return blob;
				}

				// Token: 0x0600AF5E RID: 44894 RVA: 0x00469470 File Offset: 0x00467670
				protected override void OnPutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
				{
					HostBlobStore.Blob blob = new HostBlobStore.Blob(hostBlobId, bsn, data, changeFrequency, tag, (base.TransactionContext == TransactionContext.MultiSession) ? BlobCommitType.MultiSessionUpdateBlob : BlobCommitType.CommittedBlob);
					this._pendingBlobs.Add(blob);
				}

				// Token: 0x0600AF5F RID: 44895 RVA: 0x004694A3 File Offset: 0x004676A3
				protected override void OnCommitMultiSessionUpdateBlob(ulong hostBlobId)
				{
					this._pendingCommits.Add(hostBlobId);
				}

				// Token: 0x0600AF60 RID: 44896 RVA: 0x004694B2 File Offset: 0x004676B2
				protected override void OnDeleteBlob(ulong hostBlobId)
				{
					this._pendingDeletes.Add(hostBlobId);
				}

				// Token: 0x0600AF61 RID: 44897 RVA: 0x004694C1 File Offset: 0x004676C1
				protected override void OnDeleteAllExistingState()
				{
					this._deleteAllExistingState = true;
				}

				// Token: 0x0600AF62 RID: 44898 RVA: 0x004694CA File Offset: 0x004676CA
				public override void Abort()
				{
					throw new NotImplementedException();
				}

				// Token: 0x0600AF63 RID: 44899 RVA: 0x004694D4 File Offset: 0x004676D4
				protected override void OnCommit()
				{
					if (this._store.GetCurrentStoreBsn(base.TransactionContext) != this._startBsn)
					{
						throw new InvalidOperationException("Update cannot be commited when store has changed");
					}
					HostBlobStorePullCommit.CommitResults commitResults = new HostBlobStorePullCommit.CommitResults
					{
						PutBlobs = this._pendingBlobs,
						DeleteBlobs = this._pendingDeletes.ToList<ulong>(),
						CommitMultiSessionUpdateBlobs = this._pendingCommits.ToList<ulong>(),
						DeleteAllExistingState = this._deleteAllExistingState,
						IdAllocator = base.IdAllocator.CreateForkedAllocator(),
						StoreUpdateOptions = null
					};
					if (this._store.CommitResults != null)
					{
						throw new InvalidOperationException("Store has already been committed");
					}
					this._store.CommitResults = commitResults;
				}

				// Token: 0x0400646D RID: 25709
				private readonly FileStateReplacement.WriteOnlyHostBlobStore _store;

				// Token: 0x0400646E RID: 25710
				private readonly ulong _startBsn;

				// Token: 0x0400646F RID: 25711
				private readonly List<HostBlobStore.Blob> _pendingBlobs;

				// Token: 0x04006470 RID: 25712
				private readonly HashSet<ulong> _pendingDeletes;

				// Token: 0x04006471 RID: 25713
				private readonly HashSet<ulong> _pendingCommits;

				// Token: 0x04006472 RID: 25714
				private bool _deleteAllExistingState;

				// Token: 0x04006473 RID: 25715
				private ulong _bsnLastAllocated;
			}
		}
	}
}
