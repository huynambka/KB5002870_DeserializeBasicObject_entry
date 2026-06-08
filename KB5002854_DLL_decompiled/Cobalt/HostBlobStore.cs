using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cobalt.AllMetrics;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.Serialization;
using Cobalt.SerializationElements.LocalHostBlobStore;

namespace Cobalt;

public abstract class HostBlobStore : StoreBase<HostBlobStore, HostBlobStoreReader>
{
	[Serializable]
	public class Blob : IEquatable<Blob>, ICobaltSerializable
	{
		protected Atom DataInternal;

		public ulong HostBlobId { get; private set; }

		public ulong Bsn { get; private set; }

		public virtual Atom Data => DataInternal;

		public BlobChangeFrequency ChangeFrequency { get; private set; }

		public BlobTag Tag { get; private set; }

		public BlobCommitType CommitType { get; set; }

		public Blob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency, BlobTag tag, BlobCommitType commitType = BlobCommitType.CommittedBlob)
		{
			if (hostBlobId == 0 || data == null || tag == BlobTag.Nil)
			{
				throw new ArgumentException("Invalid StoredBlob arguments");
			}
			HostBlobId = hostBlobId;
			Bsn = bsn;
			DataInternal = data;
			ChangeFrequency = changeFrequency;
			Tag = tag;
			CommitType = commitType;
		}

		public bool Equals(Blob other, bool exhaustive)
		{
			if (HostBlobId != other.HostBlobId || Bsn != other.Bsn)
			{
				return false;
			}
			if (!exhaustive)
			{
				return true;
			}
			if (!Bytes.AreEqualBytes(Data, other.Data))
			{
				return false;
			}
			if (ChangeFrequency != other.ChangeFrequency)
			{
				return false;
			}
			if (Tag != other.Tag)
			{
				return false;
			}
			if (CommitType != other.CommitType)
			{
				return false;
			}
			return true;
		}

		public bool Equals(Blob other)
		{
			return Equals(other, exhaustive: false);
		}

		public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new SerializedHostBlobElementCustomTagFormatNormalTag
			{
				HostBlobId = HostBlobId,
				Bsn = Bsn,
				Data = Data,
				ChangeFrequency = ChangeFrequency,
				Tag = Tag,
				CommitType = CommitType
			}, idOfRootElement);
		}

		public static Blob Deserialize(SerializationReader reader)
		{
			SerializedHostBlobElementCustomTagFormatNormalTag serializedHostBlobElementCustomTagFormatNormalTag = SerializedHostBlobElementCustomTagFormatNormalTag.Deserialize(reader);
			return new Blob(serializedHostBlobElementCustomTagFormatNormalTag.HostBlobId, serializedHostBlobElementCustomTagFormatNormalTag.Bsn, serializedHostBlobElementCustomTagFormatNormalTag.Data, serializedHostBlobElementCustomTagFormatNormalTag.ChangeFrequency, serializedHostBlobElementCustomTagFormatNormalTag.Tag, serializedHostBlobElementCustomTagFormatNormalTag.CommitType);
		}
	}

	[Flags]
	public enum SupportedQueriesFlags
	{
		BlobQuery = 1,
		ChangesQuery = 2,
		BackingFileExistsQuery = 4,
		ExpectedAccessQuery = 8,
		ApproxStoreSize = 0x10
	}

	public class BlobQuery : StoreQuery
	{
		public ulong HostBlobId { get; set; }

		public bool IncludeMultiSessionUpdateHostBlobs { get; set; }

		public Blob QueriedBlob { get; set; }
	}

	public class ChangesQuery : StoreQuery
	{
		public ulong WaterlineBsn { get; set; }

		public BlobTagExcludeFilter ExcludeFilter { get; set; }

		public bool IncludeMultiSessionUpdateHostBlobs { get; set; }

		public ulong? BlobBytesQuota { get; set; }

		public bool StrictQuota { get; set; }

		public ICollection<Blob> QueriedBlobs { get; set; }

		public ulong NewWaterlineBsn { get; set; }

		public bool AreChangesIncomplete { get; set; }

		public bool AreInputsEqual(ChangesQuery changesQuery)
		{
			if (WaterlineBsn != changesQuery.WaterlineBsn)
			{
				return false;
			}
			if (ExcludeFilter != changesQuery.ExcludeFilter)
			{
				return false;
			}
			if (IncludeMultiSessionUpdateHostBlobs != changesQuery.IncludeMultiSessionUpdateHostBlobs)
			{
				return false;
			}
			if (BlobBytesQuota != changesQuery.BlobBytesQuota)
			{
				return false;
			}
			return true;
		}

		public void CopyOutputTo(ChangesQuery changesQuery)
		{
			changesQuery.QueriedBlobs = QueriedBlobs;
			changesQuery.NewWaterlineBsn = NewWaterlineBsn;
			changesQuery.AreChangesIncomplete = AreChangesIncomplete;
		}
	}

	public class BackingFileExistsQuery : StoreQuery
	{
		public bool Exists { get; set; }
	}

	public class ExpectedAccessQuery : StoreQuery
	{
		public ExpectedStoreAccess ExpectedAccess { get; set; }
	}

	public class ApproxStoreSizeQuery : StoreQuery
	{
		public long ApproxSize { get; set; }
	}

	public abstract class Update
	{
		public delegate void BeforeCommitEventHandler(object sender, EventArgs e);

		public delegate void AfterCommitEventHandler(object sender, EventArgs e);

		public HostBlobStore HostBlobStore { get; private set; }

		public IHostBlobStoreIdAllocator IdAllocator { get; private set; }

		public virtual bool IsExceedingHostBlobTargetSizeFatal => false;

		public TransactionContext TransactionContext { get; private set; }

		public event BeforeCommitEventHandler BeforeCommitEvent;

		public event AfterCommitEventHandler AfterCommitEvent;

		protected Update(HostBlobStore hostBlobStore, StoreUpdateOptions options, IHostBlobStoreIdAllocator idAllocator)
		{
			HostBlobStore = hostBlobStore;
			TransactionContext = options?.TransactionContext ?? TransactionContext.Normal;
			idAllocator = idAllocator ?? hostBlobStore.CreateIdAllocator(TransactionContext);
			if (!idAllocator.CoherencyIdState.IsCoherent(TransactionContext, hostBlobStore.HostBlobStoreIds))
			{
				throw new ArgumentException("idAllocator is not coherent with current store state");
			}
			IdAllocator = idAllocator;
		}

		public virtual ulong GetTargetBlobSize(BlobChangeFrequency freq)
		{
			return HostBlobStore.GetTargetBlobSize(freq, isNewFile: false);
		}

		public virtual ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
		{
			return HostBlobStore.GetTargetBlobSize(freq, isNewFile);
		}

		public Blob PutBlob(ulong hostBlobId, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
		{
			return OnPutBlob(hostBlobId, data, changeFrequency, tag);
		}

		public void PutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General)
		{
			OnPutBlob(hostBlobId, bsn, data, changeFrequency, tag);
		}

		public void CommitMultiSessionUpdateBlob(ulong hostBlobId)
		{
			if (TransactionContext != TransactionContext.FinalMultiSession)
			{
				throw new InvalidOperationException("Only valid for TransactionContext.FinalMultiSession");
			}
			OnCommitMultiSessionUpdateBlob(hostBlobId);
		}

		public void CommitMultiSessionUpdateBlobs(IEnumerable<ulong> hostBlobIds)
		{
			if (TransactionContext != TransactionContext.FinalMultiSession)
			{
				throw new InvalidOperationException("Only valid for TransactionContext.FinalMultiSession");
			}
			OnCommitMultiSessionUpdateBlobs(hostBlobIds);
		}

		public void DeleteBlob(ulong hostBlobId)
		{
			OnDeleteBlob(hostBlobId);
		}

		public void DeleteBlobs(IEnumerable<ulong> hostBlobIds)
		{
			OnDeleteBlobs(hostBlobIds);
		}

		public void DeleteAllExistingState()
		{
			OnDeleteAllExistingState();
		}

		public void Commit(out ulong bsnStart, out ulong bsnFinish)
		{
			if (this.BeforeCommitEvent != null)
			{
				this.BeforeCommitEvent(this, null);
			}
			OnCommit();
			if (this.AfterCommitEvent != null)
			{
				this.AfterCommitEvent(this, null);
			}
			bsnStart = IdAllocator.StartingStoreBsn;
			bsnFinish = IdAllocator.FinishingStoreBsn;
			HostBlobStore.IncreaseRuntimeChangeCount();
		}

		public void Commit()
		{
			Commit(out var _, out var _);
		}

		public abstract void Abort();

		protected abstract Blob OnPutBlob(ulong hostBlobId, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General);

		protected abstract void OnPutBlob(ulong hostBlobId, ulong bsn, Atom data, BlobChangeFrequency changeFrequency = BlobChangeFrequency.Unknown, BlobTag tag = BlobTag.General);

		protected abstract void OnCommitMultiSessionUpdateBlob(ulong hostBlobId);

		protected virtual void OnCommitMultiSessionUpdateBlobs(IEnumerable<ulong> hostBlobIds)
		{
			foreach (ulong hostBlobId in hostBlobIds)
			{
				OnCommitMultiSessionUpdateBlob(hostBlobId);
			}
		}

		protected abstract void OnDeleteBlob(ulong hostBlobId);

		protected virtual void OnDeleteBlobs(IEnumerable<ulong> hostBlobIds)
		{
			foreach (ulong hostBlobId in hostBlobIds)
			{
				OnDeleteBlob(hostBlobId);
			}
		}

		protected abstract void OnDeleteAllExistingState();

		protected abstract void OnCommit();
	}

	public const ulong HostBlobIdNil = 0uL;

	public virtual SupportedQueriesFlags SupportedQueries => SupportedQueriesFlags.BlobQuery | SupportedQueriesFlags.ChangesQuery;

	public abstract HostBlobStoreIds HostBlobStoreIds { get; }

	public ulong CurrentStoreBsn => GetCurrentStoreBsn(TransactionContext.Normal);

	public virtual ulong MaxStoreSize => ulong.MaxValue;

	public override HostBlobStoreReader Reader
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public abstract void ExecuteQuery(IEnumerable<StoreQuery> queries);

	public void ExecuteQuery(params StoreQuery[] queries)
	{
		ExecuteQuery((IEnumerable<StoreQuery>)queries);
	}

	public virtual ulong GetCurrentStoreBsn(TransactionContext transactionContext)
	{
		return HostBlobStoreIds.GetCurrentStoreBsn(transactionContext);
	}

	public abstract HostBlobStoreMetrics GetMetrics();

	public abstract Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null);

	public virtual void ApplyUpdate(HostBlobStoreUpdateState updateState)
	{
		updateState.ApplyToStore(this);
	}

	public virtual Task<IAsyncApplyUpdate> StartApplyUpdateAsync(HostBlobStoreUpdateState updateState)
	{
		throw new NotSupportedException();
	}

	public virtual IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext = TransactionContext.Normal, HostBlobStoreIds allocatorStartingPoint = null)
	{
		return CreateIdAllocator(transactionContext, HostBlobStoreIds, allocatorStartingPoint);
	}

	public virtual IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
	{
		return new DefaultHostBlobStoreIdAllocator(transactionContext, coherencyIdState, allocatorStartingPoint);
	}

	public abstract ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile);

	public sealed override HostBlobStoreReader GetSnapshot()
	{
		throw new NotSupportedException();
	}

	public Blob GetBlob(ulong id, TransactionContext transactionContext = TransactionContext.Normal)
	{
		BlobQuery blobQuery = new BlobQuery();
		blobQuery.HostBlobId = id;
		blobQuery.IncludeMultiSessionUpdateHostBlobs = transactionContext != TransactionContext.Normal;
		BlobQuery blobQuery2 = blobQuery;
		ExecuteQuery(blobQuery2);
		return blobQuery2.QueriedBlob;
	}

	public void PutBlob(ulong blobId, Atom data, BlobTag tag = BlobTag.General, TransactionContext transactionContext = TransactionContext.Normal)
	{
		Update update = CreateUpdate(new StoreUpdateOptions(transactionContext));
		update.PutBlob(blobId, data, BlobChangeFrequency.Unknown, tag);
		update.Commit();
	}

	public void DeleteBlob(ulong blobId, TransactionContext transactionContext = TransactionContext.Normal)
	{
		Update update = CreateUpdate(new StoreUpdateOptions(transactionContext));
		update.DeleteBlob(blobId);
		update.Commit();
	}

	public void DeleteAllExistingState(TransactionContext transactionContext = TransactionContext.Normal)
	{
		Update update = CreateUpdate(new StoreUpdateOptions(transactionContext));
		update.DeleteAllExistingState();
		update.Commit();
	}

	public void CommitMultiSessionBlobs(params ulong[] blobIds)
	{
		Update update = CreateUpdate(new StoreUpdateOptions(TransactionContext.FinalMultiSession));
		foreach (ulong hostBlobId in blobIds)
		{
			update.CommitMultiSessionUpdateBlob(hostBlobId);
		}
		update.Commit();
	}
}
