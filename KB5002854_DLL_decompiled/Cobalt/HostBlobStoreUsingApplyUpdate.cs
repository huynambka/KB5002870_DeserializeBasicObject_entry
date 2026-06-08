using System.Collections.Generic;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;

namespace Cobalt;

public abstract class HostBlobStoreUsingApplyUpdate : HostBlobStore
{
	public class UpdateImpl : Update
	{
		private HostBlobStoreUpdateState.Builder _stateBuilder;

		public UpdateImpl(HostBlobStore hostBlobStore, StoreUpdateOptions options, IHostBlobStoreIdAllocator idAllocator)
			: base(hostBlobStore, options, idAllocator)
		{
			_stateBuilder = new HostBlobStoreUpdateState.Builder(base.TransactionContext, options);
		}

		protected override Blob OnPutBlob(ulong hostBlobId, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
		{
			return _stateBuilder.PutBlob(hostBlobId, base.IdAllocator.AllocateBsn(), data, changeFrequency, tag);
		}

		protected override void OnPutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
		{
			_stateBuilder.PutBlob(hostBlobId, bsn, data, changeFrequency, tag);
		}

		protected override void OnCommitMultiSessionUpdateBlob(ulong hostBlobId)
		{
			_stateBuilder.CommitMultiSessionUpdateBlob(hostBlobId);
		}

		protected override void OnCommitMultiSessionUpdateBlobs(IEnumerable<ulong> hostBlobIds)
		{
			_stateBuilder.CommitMultiSessionUpdateBlobs(hostBlobIds);
		}

		protected override void OnDeleteBlob(ulong hostBlobId)
		{
			_stateBuilder.DeleteBlob(hostBlobId);
		}

		protected override void OnDeleteBlobs(IEnumerable<ulong> hostBlobIds)
		{
			_stateBuilder.DeleteBlobs(hostBlobIds);
		}

		protected override void OnDeleteAllExistingState()
		{
			_stateBuilder.DeleteAllExistingState();
		}

		public override void Abort()
		{
			_stateBuilder = null;
		}

		protected override void OnCommit()
		{
			_stateBuilder.IdAllocator = base.IdAllocator;
			base.HostBlobStore.ApplyUpdate(_stateBuilder.ToImmutable());
			_stateBuilder = null;
		}
	}

	public sealed override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
	{
		return new UpdateImpl(this, options, idAllocator);
	}
}
