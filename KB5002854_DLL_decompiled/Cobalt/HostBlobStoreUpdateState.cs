using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;

namespace Cobalt;

public class HostBlobStoreUpdateState
{
	public class Builder
	{
		private readonly TransactionContext _transactionContext;

		private readonly StoreUpdateOptions _storeUpdateOptions;

		private bool _deleteAllExistingState;

		private readonly Builder<ulong, HostBlobStore.Blob> _puts;

		private readonly Builder<ulong> _commitMultiSessions;

		private readonly Builder<ulong> _deletes;

		public IHostBlobStoreIdAllocator IdAllocator { get; set; }

		public Builder(TransactionContext transactionContext, StoreUpdateOptions storeUpdateOptions)
		{
			_transactionContext = transactionContext;
			_storeUpdateOptions = storeUpdateOptions;
			_puts = ImmutableDictionary.CreateBuilder<ulong, HostBlobStore.Blob>();
			_commitMultiSessions = ImmutableHashSet.CreateBuilder<ulong>();
			_deletes = ImmutableHashSet.CreateBuilder<ulong>();
		}

		public HostBlobStore.Blob PutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
		{
			HostBlobStore.Blob blob = new HostBlobStore.Blob(hostBlobId, bsn, data, changeFrequency, tag);
			_puts.Add(blob.HostBlobId, blob);
			return blob;
		}

		public void CommitMultiSessionUpdateBlob(ulong hostBlobId)
		{
			_commitMultiSessions.Add(hostBlobId);
		}

		public void CommitMultiSessionUpdateBlobs(IEnumerable<ulong> hostBlobIds)
		{
			_commitMultiSessions.UnionWith(hostBlobIds);
		}

		public void DeleteBlob(ulong hostBlobId)
		{
			_deletes.Add(hostBlobId);
		}

		public void DeleteBlobs(IEnumerable<ulong> hostBlobIds)
		{
			_deletes.UnionWith(hostBlobIds);
		}

		public void DeleteAllExistingState()
		{
			_deleteAllExistingState = true;
		}

		public HostBlobStoreUpdateState ToImmutable()
		{
			return new HostBlobStoreUpdateState(_transactionContext, _storeUpdateOptions, IdAllocator, _deleteAllExistingState, _puts.ToImmutable(), _commitMultiSessions.ToImmutable(), _deletes.ToImmutable());
		}
	}

	public TransactionContext TransactionContext { get; private set; }

	public StoreUpdateOptions StoreUpdateOptions { get; private set; }

	public IHostBlobStoreIdAllocator IdAllocator { get; private set; }

	public bool DeleteAllExistingState { get; private set; }

	public ImmutableDictionary<ulong, HostBlobStore.Blob> UpdatedBlobs { get; private set; }

	public ImmutableHashSet<ulong> CommitMultiSessions { get; private set; }

	public ImmutableHashSet<ulong> Deletes { get; private set; }

	private HostBlobStoreUpdateState(TransactionContext transactionContext, StoreUpdateOptions storeUpdateOptions, IHostBlobStoreIdAllocator idAllocator, bool deleteAllExistingState, ImmutableDictionary<ulong, HostBlobStore.Blob> updatedBlobs, ImmutableHashSet<ulong> commitMultiSessions, ImmutableHashSet<ulong> deletes)
	{
		TransactionContext = transactionContext;
		StoreUpdateOptions = storeUpdateOptions;
		IdAllocator = idAllocator;
		DeleteAllExistingState = deleteAllExistingState;
		UpdatedBlobs = updatedBlobs;
		CommitMultiSessions = commitMultiSessions;
		Deletes = deletes;
	}

	public void ApplyToStore(HostBlobStore hostBlobStore)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		HostBlobStore.Update update = hostBlobStore.CreateUpdate(new StoreUpdateOptions(TransactionContext), IdAllocator);
		if (DeleteAllExistingState)
		{
			update.DeleteAllExistingState();
		}
		foreach (HostBlobStore.Blob value in UpdatedBlobs.Values)
		{
			update.PutBlob(value.HostBlobId, value.Bsn, value.Data, value.ChangeFrequency, value.Tag);
		}
		Enumerator<ulong> enumerator2 = CommitMultiSessions.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				ulong current2 = enumerator2.Current;
				update.CommitMultiSessionUpdateBlob(current2);
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
		}
		Enumerator<ulong> enumerator3 = Deletes.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				ulong current3 = enumerator3.Current;
				update.DeleteBlob(current3);
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to .constrained prefix*/).Dispose();
		}
		update.Commit();
	}
}
