using System;
using System.Collections.Concurrent;
using System.IO;

namespace Microsoft.SharePoint.Utilities;

internal sealed class BlockingProducerConsumerStream : Stream
{
	private byte[] _block;

	private int _pos;

	private long _length;

	private readonly BlockingCollection<byte[]> _blockBuffers;

	public override bool CanTimeout => false;

	public override bool CanRead => true;

	public override bool CanSeek => false;

	public override bool CanWrite => true;

	public override long Length => _length;

	public long TotalBytesWritten { get; private set; }

	public int WriteCount { get; private set; }

	public override long Position
	{
		get
		{
			return _pos;
		}
		set
		{
			_pos = (int)value;
		}
	}

	public BlockingProducerConsumerStream(int capacity, long length)
	{
		_blockBuffers = new BlockingCollection<byte[]>(capacity);
		_length = length;
	}

	public override void Flush()
	{
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = 0;
		do
		{
			if (_block != null)
			{
				int num2 = Math.Min(count - num, _block.Length - _pos);
				Buffer.BlockCopy(_block, _pos, buffer, offset + num, num2);
				_pos += num2;
				num += num2;
				if (_block.Length <= _pos)
				{
					_block = null;
					_pos = 0;
				}
				if (num == count)
				{
					return num;
				}
			}
		}
		while (_blockBuffers.TryTake(out _block, -1));
		return num;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		byte[] array = new byte[count];
		Buffer.BlockCopy(buffer, offset, array, 0, count);
		_blockBuffers.Add(array);
		TotalBytesWritten += count;
		WriteCount++;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			_blockBuffers.Dispose();
		}
	}
}
