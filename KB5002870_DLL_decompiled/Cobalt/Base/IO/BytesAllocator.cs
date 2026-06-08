using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Cobalt.Base.IO;

public sealed class BytesAllocator : Allocator
{
	[Serializable]
	public class AllocatorBytes : Bytes, IAllocation, IDisposable
	{
		private const int _maxStackTraces = 100;

		private static int _stackTraces;

		[NonSerialized]
		private BytesAllocator _allocator;

		[NonSerialized]
		private Bytes _underlyingBytes;

		[NonSerialized]
		private static long _nextUniqueId;

		public override bool CanRead => true;

		public override bool CanWrite => true;

		public override long Length
		{
			get
			{
				if (_underlyingBytes == null)
				{
					throw new ObjectDisposedException("allocatorBytes");
				}
				return _underlyingBytes.Length;
			}
		}

		public bool IsMemoryAccessAvailable
		{
			get
			{
				if (_underlyingBytes is IMemoryBytes memoryBytes)
				{
					return memoryBytes.IsMemoryAccessAvailable;
				}
				return false;
			}
		}

		public IList<ArraySegment<byte>> MemoryArrayRanges
		{
			get
			{
				if (!(_underlyingBytes is IMemoryBytes memoryBytes))
				{
					throw new InvalidOperationException("Memory access is not available");
				}
				return memoryBytes.MemoryArrayRanges;
			}
		}

		public BackingStoreKind Kind
		{
			get
			{
				if (!(_underlyingBytes is FileBytes))
				{
					return BackingStoreKind.Memory;
				}
				return BackingStoreKind.Disk;
			}
		}

		public long SizeInBytes => Length;

		public bool IsDisposed => _allocator == null;

		public long UniqueInstanceId { get; private set; }

		public bool IfDiskBackedDoesFileExist
		{
			get
			{
				if (!(_underlyingBytes is FileBytes fileBytes))
				{
					return false;
				}
				return fileBytes.DoesBackingFileExist;
			}
		}

		public AllocatorBytes(BytesAllocator allocator, Bytes underlyingBytes)
		{
			if (allocator == null || underlyingBytes == null)
			{
				throw new ArgumentNullException();
			}
			UniqueInstanceId = Interlocked.Increment(ref _nextUniqueId);
			_allocator = allocator;
			_underlyingBytes = underlyingBytes;
			_allocator.OnNewAllocation(this);
		}

		public override void Flush()
		{
			if (_underlyingBytes == null)
			{
				throw new ObjectDisposedException("allocatorBytes");
			}
			_underlyingBytes.Flush();
		}

		public override void SetLength(long length)
		{
			if (_underlyingBytes == null)
			{
				throw new ObjectDisposedException("allocatorBytes");
			}
			BackingStoreKind backStoreKindForNewSize = _allocator.GetBackStoreKindForNewSize(this, length);
			try
			{
				_allocator.OnBeforeAllocationChanged(this);
				if (Kind != backStoreKindForNewSize && backStoreKindForNewSize == BackingStoreKind.Disk)
				{
					FileBytes underlyingBytes = FileBytes.CreateNew(_allocator.GetFilePathForNewAllocation(), _underlyingBytes, setDeleteOnDisposeOrGc: true, readOnly: false, _allocator._componentId, _allocator._createFileStreamDelegate);
					_underlyingBytes = underlyingBytes;
				}
				_underlyingBytes.SetLength(length);
			}
			finally
			{
				_allocator.OnAfterAllocationChanged(this);
			}
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			if (_underlyingBytes == null)
			{
				throw new ObjectDisposedException("allocatorBytes");
			}
			return _underlyingBytes.Read(rangeToRead, buffer, offset);
		}

		public override void Write(Range rangeToWrite, byte[] buffer, int offset)
		{
			if (_underlyingBytes == null)
			{
				throw new ObjectDisposedException("allocatorBytes");
			}
			checked
			{
				if ((long)rangeToWrite.Max > Length)
				{
					SetLength((long)rangeToWrite.Max);
				}
				_underlyingBytes.Write(rangeToWrite, buffer, offset);
			}
		}

		public void Dispose()
		{
			if (_allocator == null || _allocator._suppressAllocatedBytesDisposal)
			{
				if (_stackTraces > 100)
				{
					Log.WriteTag(23876490u, ComponentId.TemporaryBufferBytes, Log.Level.Info, "Dispose called on AllocatorBytes while suppressed. Max number of stack traces exceeded");
					return;
				}
				Log.WriteTag(23876491u, ComponentId.TemporaryBufferBytes, Log.Level.Info, "Dispose called on AllocatorBytes while suppressed. Stack: {0}", Environment.StackTrace);
				Interlocked.Increment(ref _stackTraces);
				return;
			}
			if (_allocator != null)
			{
				_allocator.OnAllocationDisposed(this);
			}
			_allocator = null;
			if (_underlyingBytes is FileBytes fileBytes)
			{
				fileBytes.Dispose();
			}
			_underlyingBytes = null;
		}
	}

	private readonly ComponentId _componentId;

	private readonly CreateFileStream _createFileStreamDelegate;

	private readonly bool _suppressAllocatedBytesDisposal;

	public BytesAllocator(long memoryBudgetInBytes, long alwaysInMemoryThreshold, long trackingThreshold, FilePath folderPath, bool tryDeleteFolderOnDispose, ComponentId componentId = ComponentId.Nil, CreateFileStream createFileStreamDelegate = null, bool suppressAllocatedBytesDisposal = false)
		: base(memoryBudgetInBytes, alwaysInMemoryThreshold, trackingThreshold, folderPath, tryDeleteFolderOnDispose)
	{
		_componentId = componentId;
		_createFileStreamDelegate = createFileStreamDelegate;
		_suppressAllocatedBytesDisposal = suppressAllocatedBytesDisposal;
	}

	public AllocatorBytes Allocate(Stream copyFrom, BackingStoreKind? forceBackingStoreKind = null)
	{
		switch (GetBackingStoreKindForNewAllocation(copyFrom.CanSeek ? copyFrom.Length : 0, forceBackingStoreKind))
		{
		case BackingStoreKind.Disk:
		{
			FileBytes underlyingBytes = FileBytes.CreateNew(GetFilePathForNewAllocation(), copyFrom, setDeleteOnDisposeOrGc: true, readOnly: false, _componentId, _createFileStreamDelegate);
			return new AllocatorBytes(this, underlyingBytes);
		}
		case BackingStoreKind.Memory:
			return new AllocatorBytes(this, new MemoryBuffer(copyFrom));
		default:
			throw new MissingCodeException();
		}
	}

	public AllocatorBytes Allocate(Bytes copyFrom, BackingStoreKind? forceBackingStoreKind = null)
	{
		return Allocate(new StreamFromBytes(copyFrom), forceBackingStoreKind);
	}

	public AllocatorBytes Allocate(long sizeHint = 0L)
	{
		switch (GetBackingStoreKindForNewAllocation(sizeHint))
		{
		case BackingStoreKind.Disk:
		{
			FileBytes underlyingBytes = FileBytes.CreateNew(GetFilePathForNewAllocation(), checked((ulong)sizeHint), setDeleteOnDisposeOrGc: true, _componentId, _createFileStreamDelegate);
			return new AllocatorBytes(this, underlyingBytes);
		}
		case BackingStoreKind.Memory:
			return new AllocatorBytes(this, new MemoryBuffer(sizeHint));
		default:
			throw new MissingCodeException();
		}
	}
}
