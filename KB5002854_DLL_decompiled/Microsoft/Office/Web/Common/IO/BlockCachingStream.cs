using System;
using System.IO;

namespace Microsoft.Office.Web.Common.IO;

public class BlockCachingStream : Stream
{
	private class CacheEntry
	{
		public long? _position;

		public byte[] _data;

		public DateTime _lastAccessed;
	}

	private readonly uint _blockSize;

	private readonly string _id = Guid.NewGuid().ToString();

	private CacheEntry[] _cacheEntries;

	private Stream _internalStream;

	private bool _fDisposed;

	private long? _size;

	public override bool CanRead => true;

	public override bool CanSeek => true;

	public override bool CanWrite => false;

	public override long Length
	{
		get
		{
			VerifyNotDisposed();
			if (!_size.HasValue)
			{
				_size = _internalStream.Length;
				Log.TraceTag(18419728u, (LogCategory)445, Log.Level.Spam, "BlockCachingStream - caching length. id: {0} size: {1}", _id, _size);
			}
			return _size.Value;
		}
	}

	public override long Position
	{
		get
		{
			VerifyNotDisposed();
			return _internalStream.Position;
		}
		set
		{
			VerifyNotDisposed();
			_internalStream.Position = value;
		}
	}

	public BlockCachingStream(Stream internalStream, uint blockSize, uint numOfBlocks)
	{
		if (internalStream == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (blockSize == 2 || (blockSize & (blockSize - 1)) != 0)
			{
				throw new ArgumentException("blockSize must be a power of two");
			}
			if (blockSize > int.MaxValue)
			{
				throw new ArgumentException("blockSize must be smaller than int.MaxValue");
			}
			Log.TraceTag(18419727u, (LogCategory)445, Log.Level.Spam, "BlockCachingStream - ctor. id: {0} blockSize: {1} blocks: {2}", _id, blockSize, numOfBlocks);
			_internalStream = internalStream;
			_cacheEntries = new CacheEntry[numOfBlocks];
			_blockSize = blockSize;
			for (int i = 0; i < numOfBlocks; i++)
			{
				_cacheEntries[i] = new CacheEntry();
			}
		}
	}

	public override void Flush()
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		VerifyNotDisposed();
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		checked
		{
			if (offset + count > buffer.Length)
			{
				throw new ArgumentException();
			}
			if (Position >= Length || count == 0)
			{
				return 0;
			}
			long position = Position;
			Log.TraceTag(18419729u, (LogCategory)445, Log.Level.Spam, "BlockCachingStream - read request. id: {0} position: {1} count: {2}", _id, position, count);
			uint num = ~(_blockSize - 1);
			long num2 = Position & num;
			byte[] array = GetCacheBlockForPosition(num2);
			if (array == null)
			{
				CacheEntry nextBlock = GetNextBlock();
				Log.TraceTag(18419730u, (LogCategory)445, Log.Level.Spam, "BlockCachingStream - reading from internal stream. id: {0} position: {1} count: {2}", _id, num2, _blockSize);
				_internalStream.Position = num2;
				int num3 = _internalStream.Read(nextBlock._data, 0, (int)_blockSize);
				Log.TraceTag(18419731u, (LogCategory)445, Log.Level.Spam, "BlockCachingStream - read from internal stream. id: {0} amountRead: {1}", _id, num3);
				nextBlock._position = num2;
				array = nextBlock._data;
			}
			long num4 = position - num2;
			int num5 = (int)Math.Min(count, array.LongLength - num4);
			Log.TraceTag(18419732u, (LogCategory)445, Log.Level.Spam, "BlockCachingStream - copying from cache to buffer. id: {0} position: {1} count: {2}", _id, num4, num5);
			Array.Copy(array, num4, buffer, offset, num5);
			Position = position + num5;
			return num5;
		}
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		VerifyNotDisposed();
		return _internalStream.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	private byte[] GetCacheBlockForPosition(long position)
	{
		CacheEntry[] cacheEntries = _cacheEntries;
		foreach (CacheEntry cacheEntry in cacheEntries)
		{
			if (cacheEntry._position == position)
			{
				if (cacheEntry._data == null)
				{
					throw new InvalidProgramException("We shouldn't be able to get into this state");
				}
				Log.TraceTag(18419733u, (LogCategory)445, Log.Level.Spam, "BlockCachingStream - cache hit. id: {0} position: {1}", _id, position);
				cacheEntry._lastAccessed = DateTime.Now;
				return cacheEntry._data;
			}
		}
		return null;
	}

	private CacheEntry GetNextBlock()
	{
		CacheEntry cacheEntry = null;
		CacheEntry[] cacheEntries = _cacheEntries;
		foreach (CacheEntry cacheEntry2 in cacheEntries)
		{
			if (!cacheEntry2._position.HasValue)
			{
				cacheEntry = cacheEntry2;
				break;
			}
			if (cacheEntry == null || cacheEntry._lastAccessed > cacheEntry2._lastAccessed)
			{
				cacheEntry = cacheEntry2;
			}
		}
		if (cacheEntry == null)
		{
			throw new InvalidProgramException("We should have be able to get a block");
		}
		Log.TraceTag(18419734u, (LogCategory)445, Log.Level.Spam, "BlockCachingStream - cache miss. id: {0} Old entry: [data: {1} position: {2} lastAccessed: {3}]", _id, cacheEntry._data != null, cacheEntry._position, cacheEntry._lastAccessed.ToUniversalTime());
		if (cacheEntry._data == null)
		{
			cacheEntry._data = new byte[_blockSize];
		}
		return cacheEntry;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (!_fDisposed)
		{
			_fDisposed = true;
			_internalStream.Dispose();
			_internalStream = null;
			_cacheEntries = null;
		}
	}

	private void VerifyNotDisposed()
	{
		if (_fDisposed)
		{
			throw new ObjectDisposedException("BlockCachingStream");
		}
	}
}
