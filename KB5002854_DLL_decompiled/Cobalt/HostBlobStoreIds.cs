using System;
using Cobalt.BlobStorage;

namespace Cobalt;

public class HostBlobStoreIds : IEquatable<HostBlobStoreIds>
{
	public static readonly HostBlobStoreIds Empty = new HostBlobStoreIds(0uL);

	public ulong StoreBsn { get; private set; }

	public ulong MultiSessionStoreBsn { get; private set; }

	public HostBlobStoreIds(ulong storeBsn, ulong multiSessionStoreBsn)
	{
		if (storeBsn > multiSessionStoreBsn)
		{
			throw new ArgumentException("Multi-session StoreBsn cannot be less than normal context");
		}
		StoreBsn = storeBsn;
		MultiSessionStoreBsn = multiSessionStoreBsn;
	}

	public HostBlobStoreIds(ulong storeBsn = 0uL)
		: this(storeBsn, storeBsn)
	{
	}

	public ulong GetCurrentStoreBsn(TransactionContext transactionContext)
	{
		if (transactionContext == TransactionContext.Normal)
		{
			return StoreBsn;
		}
		return MultiSessionStoreBsn;
	}

	public IHostBlobStoreIdAllocator CreateIdAllocator(TransactionContext transactionContext, HostBlobStoreIds allocatorStartingPoint = null)
	{
		return new DefaultHostBlobStoreIdAllocator(transactionContext, this, allocatorStartingPoint);
	}

	public bool IsCoherent(TransactionContext transactionContext, HostBlobStoreIds other)
	{
		switch (transactionContext)
		{
		case TransactionContext.Normal:
			return StoreBsn == other.StoreBsn;
		case TransactionContext.MultiSession:
			if (StoreBsn == other.StoreBsn)
			{
				return MultiSessionStoreBsn == other.MultiSessionStoreBsn;
			}
			return false;
		case TransactionContext.FinalMultiSession:
			return StoreBsn == other.StoreBsn;
		default:
			throw new MissingCodeException();
		}
	}

	public HostBlobStoreIds Commit(IHostBlobStoreIdAllocator idAllocator, TransactionContext transactionContext)
	{
		if (!IsCoherent(transactionContext, idAllocator.CoherencyIdState))
		{
			throw new ErrorExceptionTag(23659739u, ErrorValue.StoreBusyRetryLater);
		}
		return idAllocator.UpdatedIdState;
	}

	protected bool Equals(HostBlobStoreIds other)
	{
		if (StoreBsn == other.StoreBsn)
		{
			return MultiSessionStoreBsn == other.MultiSessionStoreBsn;
		}
		return false;
	}

	public static bool operator ==(HostBlobStoreIds compare1, HostBlobStoreIds compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return true;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return false;
		}
		return compare1.Equals(compare2);
	}

	public static bool operator !=(HostBlobStoreIds compare1, HostBlobStoreIds compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return true;
		}
		return !compare1.Equals(compare2);
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != GetType())
		{
			return false;
		}
		return Equals((HostBlobStoreIds)obj);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(Hashing.Hash(StoreBsn), Hashing.Hash(MultiSessionStoreBsn.GetHashCode()));
	}

	public override string ToString()
	{
		return $"BSN:{StoreBsn}, MultiSessionBSN:{MultiSessionStoreBsn}";
	}

	bool IEquatable<HostBlobStoreIds>.Equals(HostBlobStoreIds other)
	{
		throw new NotImplementedException();
	}
}
