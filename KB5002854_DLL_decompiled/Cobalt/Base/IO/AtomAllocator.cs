using System;
using System.Threading;

namespace Cobalt.Base.IO;

public sealed class AtomAllocator : Allocator
{
	[Serializable]
	public class AllocatorAtom : DisposableAtom, IAllocation, IDisposable
	{
		[NonSerialized]
		private AtomAllocator _allocator;

		[NonSerialized]
		private Atom _underlyingAtom;

		[NonSerialized]
		private static long _nextUniqueId;

		public override long Length
		{
			get
			{
				if (_underlyingAtom == null)
				{
					throw new ErrorExceptionTag(23602851u, ErrorValue.StoreBusyRetryLater);
				}
				return _underlyingAtom.Length;
			}
		}

		public BackingStoreKind Kind
		{
			get
			{
				if (!(_underlyingAtom is FileAtom))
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
				if (!(_underlyingAtom is FileAtom fileAtom))
				{
					return false;
				}
				return fileAtom.DoesBackingFileExist;
			}
		}

		public AllocatorAtom(AtomAllocator allocator, Atom underlyingAtom)
		{
			if (allocator == null || underlyingAtom == null)
			{
				throw new ArgumentNullException();
			}
			UniqueInstanceId = Interlocked.Increment(ref _nextUniqueId);
			_allocator = allocator;
			_underlyingAtom = underlyingAtom;
			_allocator.OnNewAllocation(this);
		}

		public override int Read(Range rangeToRead, byte[] buffer, int offset)
		{
			if (_underlyingAtom == null)
			{
				throw new ErrorExceptionTag(23602850u, ErrorValue.StoreBusyRetryLater);
			}
			return _underlyingAtom.Read(rangeToRead, buffer, offset);
		}

		public override void Dispose()
		{
			if (_allocator != null)
			{
				_allocator.OnAllocationDisposed(this);
			}
			_allocator = null;
			if (_underlyingAtom is FileAtom fileAtom)
			{
				fileAtom.Dispose();
			}
			_underlyingAtom = null;
		}
	}

	private readonly CreateFileStream _createFileStreamDelegate;

	public AtomAllocator(long memoryBudgetInBytes, long alwaysInMemoryThreshold, long trackingThreshold, FilePath folderPath, bool tryDeleteFolderOnDispose, CreateFileStream createFileStreamDelegate = null)
		: base(memoryBudgetInBytes, alwaysInMemoryThreshold, trackingThreshold, folderPath, tryDeleteFolderOnDispose)
	{
		_createFileStreamDelegate = createFileStreamDelegate;
	}

	public AllocatorAtom Allocate(Bytes copyFrom, BackingStoreKind? forceBackingStoreKind = null)
	{
		switch (GetBackingStoreKindForNewAllocation(copyFrom.Length, forceBackingStoreKind))
		{
		case BackingStoreKind.Disk:
		{
			FileAtom underlyingAtom = FileAtom.CreateNew(GetFilePathForNewAllocation(), copyFrom, setDeleteOnDisposeOrGc: true, _createFileStreamDelegate);
			return new AllocatorAtom(this, underlyingAtom);
		}
		case BackingStoreKind.Memory:
			return new AllocatorAtom(this, new MemoryAtom(new MemoryBuffer(copyFrom)));
		default:
			throw new MissingCodeException();
		}
	}
}
