using System;
using System.Threading;
using Cobalt.BlobStorage;

namespace Cobalt;

public class DefaultHostBlobStoreIdAllocator : IHostBlobStoreIdAllocator, IHostBlobStoreIdAllocatorResult
{
	private const long MinId = 99L;

	private long _lastIdAllocated;

	public TransactionContext TransactionContext { get; private set; }

	public ulong StartingStoreBsn => CoherencyIdState.GetCurrentStoreBsn(TransactionContext);

	public ulong FinishingStoreBsn => UpdatedIdState.GetCurrentStoreBsn(TransactionContext);

	public HostBlobStoreIds CoherencyIdState { get; private set; }

	public HostBlobStoreIds UpdatedIdState => checked(TransactionContext switch
	{
		TransactionContext.Normal => new HostBlobStoreIds((ulong)_lastIdAllocated, (ulong)_lastIdAllocated), 
		TransactionContext.MultiSession => new HostBlobStoreIds(CoherencyIdState.StoreBsn, (ulong)_lastIdAllocated), 
		TransactionContext.FinalMultiSession => new HostBlobStoreIds((ulong)_lastIdAllocated, (ulong)_lastIdAllocated), 
		_ => throw new MissingCodeException(), 
	});

	public DefaultHostBlobStoreIdAllocator(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds allocatorStartingPoint)
	{
		checked
		{
			if (allocatorStartingPoint != null)
			{
				if (transactionContext switch
				{
					TransactionContext.Normal => (allocatorStartingPoint.StoreBsn >= coherencyIdState.StoreBsn) ? 1 : 0, 
					TransactionContext.MultiSession => (allocatorStartingPoint.StoreBsn == coherencyIdState.StoreBsn && allocatorStartingPoint.MultiSessionStoreBsn >= coherencyIdState.MultiSessionStoreBsn) ? 1 : 0, 
					TransactionContext.FinalMultiSession => (allocatorStartingPoint.StoreBsn >= coherencyIdState.StoreBsn && allocatorStartingPoint.MultiSessionStoreBsn >= coherencyIdState.MultiSessionStoreBsn) ? 1 : 0, 
					_ => throw new MissingCodeException(), 
				} == 0)
				{
					throw new InvalidOperationException();
				}
				_lastIdAllocated = (long)allocatorStartingPoint.GetCurrentStoreBsn(transactionContext);
			}
			else
			{
				_lastIdAllocated = (long)coherencyIdState.GetCurrentStoreBsn(transactionContext);
			}
			TransactionContext = transactionContext;
			CoherencyIdState = coherencyIdState;
			_lastIdAllocated = Math.Max(_lastIdAllocated, 99L);
		}
	}

	public DefaultHostBlobStoreIdAllocator(IHostBlobStoreIdAllocator other)
		: this(other.TransactionContext, other.CoherencyIdState, other.UpdatedIdState)
	{
	}

	public ulong AllocateBsn()
	{
		return checked((ulong)Interlocked.Increment(ref _lastIdAllocated));
	}

	public void EnsureUpToBsn(ulong bsn)
	{
		_lastIdAllocated = Math.Max(_lastIdAllocated, checked((long)bsn));
	}

	public ulong AllocateHostBlobId()
	{
		return AllocateBsn();
	}

	public void EnsureUpToHostBlobId(ulong hostBlobId)
	{
		EnsureUpToBsn(hostBlobId);
	}

	public IHostBlobStoreIdAllocatorResult GetIdAllocatorUpdate()
	{
		return new DefaultHostBlobStoreAllocatorResult(TransactionContext, CoherencyIdState, UpdatedIdState);
	}

	public IHostBlobStoreIdAllocator CreateForkedAllocator()
	{
		return new DefaultHostBlobStoreIdAllocator(this);
	}
}
