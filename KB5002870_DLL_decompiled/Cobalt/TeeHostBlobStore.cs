using System;
using System.Collections.Generic;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.Serialization;
using Cobalt.SerializationElements.LocalHostBlobStore;

namespace Cobalt;

public class TeeHostBlobStore : HostBlobStore
{
	public class BackupStoreUpdates : ICobaltSerializable
	{
		public readonly List<Blob> PendingBlobs;

		public readonly ISet<ulong> PendingDeletes;

		public readonly bool PendingDeleteAllExistingState;

		public BackupStoreUpdates(List<Blob> pendingBlobs, ISet<ulong> pendingDeletes, bool pendingDeleteAllExistingState)
		{
			PendingBlobs = pendingBlobs;
			PendingDeletes = pendingDeletes;
			PendingDeleteAllExistingState = pendingDeleteAllExistingState;
		}

		public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new BackupStoreUpdatesElement
			{
				PendingBlobs = PendingBlobs,
				PendingDeletes = PendingDeletes,
				PendingDeleteAllExistingState = PendingDeleteAllExistingState
			}, idOfRootElement);
		}

		public static BackupStoreUpdates Deserialize(SerializationReader reader)
		{
			BackupStoreUpdatesElement backupStoreUpdatesElement = BackupStoreUpdatesElement.Deserialize(reader);
			return new BackupStoreUpdates(backupStoreUpdatesElement.PendingBlobs, backupStoreUpdatesElement.PendingDeletes, backupStoreUpdatesElement.PendingDeleteAllExistingState);
		}
	}

	public delegate void ApplyUpdatesToBackupStore(BackupStoreUpdates updates);

	public class UpdateImpl : Update
	{
		private readonly Update _primaryUpdate;

		private readonly ApplyUpdatesToBackupStore _updateDelegate;

		private readonly List<Blob> _pendingBlobs;

		private readonly HashSet<ulong> _pendingDeletes;

		private bool _pendingDeleteAllExistingState;

		public UpdateImpl(TeeHostBlobStore hostBlobStore, Update primaryUpdate, StoreUpdateOptions options, ApplyUpdatesToBackupStore updateDelegate)
			: base(hostBlobStore, options, primaryUpdate.IdAllocator)
		{
			_primaryUpdate = primaryUpdate;
			_updateDelegate = updateDelegate;
			_pendingBlobs = new List<Blob>();
			_pendingDeletes = new HashSet<ulong>();
		}

		public override ulong GetTargetBlobSize(BlobChangeFrequency freq)
		{
			return _primaryUpdate.GetTargetBlobSize(freq);
		}

		public override void Abort()
		{
			_primaryUpdate.Abort();
			_pendingBlobs.Clear();
			_pendingDeletes.Clear();
			_pendingDeleteAllExistingState = false;
		}

		protected override void OnCommit()
		{
			BackupStoreUpdates updates = new BackupStoreUpdates(_pendingBlobs, _pendingDeletes, _pendingDeleteAllExistingState);
			_primaryUpdate.Commit();
			_updateDelegate(updates);
		}

		protected override Blob OnPutBlob(ulong hostBlobId, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag)
		{
			Blob blob = _primaryUpdate.PutBlob(hostBlobId, data, changeFrequency, tag);
			_pendingBlobs.Add(blob);
			return blob;
		}

		protected override void OnPutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
		{
			_primaryUpdate.PutBlob(hostBlobId, bsn, data, changeFrequency, tag);
			Blob item = new Blob(hostBlobId, bsn, data, changeFrequency, tag);
			_pendingBlobs.Add(item);
		}

		protected override void OnCommitMultiSessionUpdateBlob(ulong hostBlobId)
		{
			throw new NotSupportedException("TeeHostBlobStore does not support storing not commited blobs.");
		}

		protected override void OnDeleteBlob(ulong hostBlobId)
		{
			_primaryUpdate.DeleteBlob(hostBlobId);
			_pendingDeletes.Add(hostBlobId);
		}

		protected override void OnDeleteAllExistingState()
		{
			_primaryUpdate.DeleteAllExistingState();
			_pendingDeleteAllExistingState = true;
		}
	}

	private readonly HostBlobStore _primary;

	private readonly ApplyUpdatesToBackupStore _updateDelegate;

	public override ArrayGuid UniqueId => _primary.UniqueId;

	public override HostBlobStoreReader Reader
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SupportedQueriesFlags SupportedQueries => _primary.SupportedQueries;

	public override HostBlobStoreIds HostBlobStoreIds => _primary.HostBlobStoreIds;

	public TeeHostBlobStore(HostBlobStore primary, ApplyUpdatesToBackupStore updateDelegate)
	{
		_primary = primary;
		_updateDelegate = updateDelegate;
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		_primary.ExecuteQuery(queries);
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
	{
		if (options != null && options.TransactionContext != TransactionContext.Normal)
		{
			throw new NotSupportedException("TeeHostBlobStore does not support updates to persist across runtime sessions.");
		}
		return new UpdateImpl(this, _primary.CreateUpdate(options, idAllocator), options, _updateDelegate);
	}

	public override IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
	{
		return _primary.CreateIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint);
	}

	public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
	{
		return _primary.GetTargetBlobSize(freq, isNewFile);
	}

	public override ulong GetCurrentStoreBsn(TransactionContext transactionContext)
	{
		return _primary.GetCurrentStoreBsn(transactionContext);
	}

	public override void RefreshCoherentView()
	{
		_primary.RefreshCoherentView();
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		return _primary.GetMetrics();
	}
}
