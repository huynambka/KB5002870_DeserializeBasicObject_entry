using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Cobalt.Base.IO;

public abstract class Allocator : IDisposable
{
	protected interface IAllocation : IDisposable
	{
		BackingStoreKind Kind { get; }

		long SizeInBytes { get; }

		bool IsDisposed { get; }

		long UniqueInstanceId { get; }
	}

	private readonly object _lock = new object();

	private Dictionary<long, WeakReference<IAllocation>> _weakReferences = new Dictionary<long, WeakReference<IAllocation>>();

	private readonly string _folderPath;

	private readonly bool _tryDeleteFolderOnDispose;

	private int[] _gcCounts = new int[3];

	private bool _disposed;

	public long MemoryBudgetInBytes { get; set; }

	public long AlwaysInMemoryThreshold { get; set; }

	public long TrackingThreshold { get; set; }

	public long CurrentBytesInMemory { get; private set; }

	public long CurrentBytesOnDisk { get; private set; }

	public int CurrentBytesInstanceCount { get; private set; }

	public int CurrentBytesOnDiskInstanceCount { get; private set; }

	protected Allocator(long memoryBudgetInBytes, long alwaysInMemoryThreshold, long trackingThreshold, FilePath folderPath, bool tryDeleteFolderOnDispose)
	{
		MemoryBudgetInBytes = Math.Max(0L, memoryBudgetInBytes);
		AlwaysInMemoryThreshold = Math.Max(0L, alwaysInMemoryThreshold);
		TrackingThreshold = Math.Max(0L, trackingThreshold);
		_folderPath = folderPath;
		_tryDeleteFolderOnDispose = tryDeleteFolderOnDispose;
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		lock (_lock)
		{
			WeakReference<IAllocation>[] array = _weakReferences.Values.ToArray();
			foreach (WeakReference<IAllocation> weakReference in array)
			{
				if (weakReference.TryGetTarget(out var target) && !target.IsDisposed)
				{
					target.Dispose();
				}
			}
			_weakReferences = null;
			if (_tryDeleteFolderOnDispose)
			{
				try
				{
					Directory.Delete(_folderPath, recursive: true);
				}
				catch (Exception)
				{
				}
			}
			CurrentBytesInMemory = 0L;
			CurrentBytesOnDisk = 0L;
			_disposed = true;
		}
	}

	protected BackingStoreKind GetBackingStoreKindForNewAllocation(long allocationSizeInBytes, BackingStoreKind? forceBackingStoreKind = null)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("allocator");
		}
		if (forceBackingStoreKind.HasValue)
		{
			return forceBackingStoreKind.Value;
		}
		if (allocationSizeInBytes <= AlwaysInMemoryThreshold || allocationSizeInBytes <= TrackingThreshold)
		{
			return BackingStoreKind.Memory;
		}
		lock (_lock)
		{
			UpdateCounts();
			if (checked(CurrentBytesInMemory + allocationSizeInBytes) > MemoryBudgetInBytes)
			{
				return BackingStoreKind.Disk;
			}
			return BackingStoreKind.Memory;
		}
	}

	protected BackingStoreKind GetBackStoreKindForNewSize(IAllocation allocation, long newSizeInBytes)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("allocator");
		}
		if (allocation.Kind == BackingStoreKind.Disk)
		{
			return BackingStoreKind.Disk;
		}
		if (newSizeInBytes > AlwaysInMemoryThreshold && checked(CurrentBytesInMemory - allocation.SizeInBytes + newSizeInBytes) > MemoryBudgetInBytes)
		{
			return BackingStoreKind.Disk;
		}
		return BackingStoreKind.Memory;
	}

	protected void OnNewAllocation(IAllocation allocation)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("allocator");
		}
		if (allocation.SizeInBytes > TrackingThreshold)
		{
			lock (_lock)
			{
				_weakReferences.Add(allocation.UniqueInstanceId, new WeakReference<IAllocation>(allocation));
				AddAllocationToCounts(allocation);
			}
		}
	}

	protected void OnBeforeAllocationChanged(IAllocation allocation)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("allocator");
		}
		if (allocation.SizeInBytes > TrackingThreshold)
		{
			lock (_lock)
			{
				SubtractAllocationFromCounts(allocation);
			}
		}
	}

	protected void OnAfterAllocationChanged(IAllocation allocation)
	{
		if (allocation.SizeInBytes <= TrackingThreshold)
		{
			return;
		}
		lock (_lock)
		{
			if (!_weakReferences.ContainsKey(allocation.UniqueInstanceId))
			{
				_weakReferences.Add(allocation.UniqueInstanceId, new WeakReference<IAllocation>(allocation));
			}
			AddAllocationToCounts(allocation);
		}
	}

	protected void OnAllocationDisposed(IAllocation allocation)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("allocator");
		}
		if (allocation.SizeInBytes > TrackingThreshold)
		{
			lock (_lock)
			{
				SubtractAllocationFromCounts(allocation);
				_weakReferences.Remove(allocation.UniqueInstanceId);
			}
		}
	}

	protected string GetFilePathForNewAllocation()
	{
		return Path.Combine(_folderPath, $"{ArrayGuid.NewGuid()}.dat");
	}

	private void AddAllocationToCounts(IAllocation allocation)
	{
		checked
		{
			switch (allocation.Kind)
			{
			case BackingStoreKind.Disk:
				CurrentBytesOnDisk += allocation.SizeInBytes;
				CurrentBytesOnDiskInstanceCount++;
				break;
			case BackingStoreKind.Memory:
				CurrentBytesInMemory += allocation.SizeInBytes;
				break;
			default:
				throw new MissingCodeException();
			}
			CurrentBytesInstanceCount++;
		}
	}

	private void SubtractAllocationFromCounts(IAllocation allocation)
	{
		checked
		{
			switch (allocation.Kind)
			{
			case BackingStoreKind.Disk:
				CurrentBytesOnDisk -= allocation.SizeInBytes;
				CurrentBytesOnDiskInstanceCount--;
				break;
			case BackingStoreKind.Memory:
				CurrentBytesInMemory -= allocation.SizeInBytes;
				break;
			default:
				throw new MissingCodeException();
			}
			CurrentBytesInstanceCount--;
		}
	}

	private void UpdateCounts()
	{
		bool flag = false;
		int[] array = new int[3];
		checked
		{
			for (int i = 0; i < 3; i++)
			{
				array[i] = GC.CollectionCount(i);
				flag |= array[i] != _gcCounts[i];
			}
			if (!flag)
			{
				return;
			}
			_gcCounts = array;
			long num = 0L;
			long num2 = 0L;
			List<long> list = new List<long>();
			foreach (KeyValuePair<long, WeakReference<IAllocation>> weakReference in _weakReferences)
			{
				long key = weakReference.Key;
				WeakReference<IAllocation> value = weakReference.Value;
				if (value.TryGetTarget(out var target) && !target.IsDisposed)
				{
					if (target.SizeInBytes > TrackingThreshold)
					{
						if (target.Kind == BackingStoreKind.Disk)
						{
							num2 += target.SizeInBytes;
						}
						else
						{
							num += target.SizeInBytes;
						}
					}
				}
				else
				{
					list.Add(key);
				}
			}
			foreach (long item in list)
			{
				_weakReferences.Remove(item);
			}
			CurrentBytesInMemory = num;
			CurrentBytesOnDisk = num2;
		}
	}
}
