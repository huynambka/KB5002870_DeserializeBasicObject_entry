using System;
using System.IO;

namespace Microsoft.Office.InfoPath.Server.Serialization;

internal sealed class BlockedReadOnlyMemoryStream : Stream
{
	private sealed class BlockRecord
	{
		internal BlockRecord _next;

		internal byte[] _data;
	}

	private const int MaxBlockSize = 32768;

	private BlockRecord _head;

	private int _baseIndex;

	private int _blockIndex;

	private int _remainingLength;

	public override bool CanRead => true;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length => _baseIndex + _remainingLength;

	public override long Position
	{
		get
		{
			return _baseIndex + _blockIndex;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	internal BlockedReadOnlyMemoryStream()
	{
	}

	internal BlockedReadOnlyMemoryStream(string base64String)
		: this(Convert.FromBase64String(base64String))
	{
	}

	internal BlockedReadOnlyMemoryStream(byte[] data)
	{
		BlockRecord blockRecord = null;
		_remainingLength = data.Length;
		for (int i = 0; i < data.Length; i += 32768)
		{
			int num = Math.Min(32768, data.Length - i);
			byte[] array = new byte[num];
			Buffer.BlockCopy(data, i, array, 0, num);
			BlockRecord blockRecord2 = new BlockRecord
			{
				_data = array
			};
			if (blockRecord != null)
			{
				blockRecord._next = blockRecord2;
			}
			blockRecord = blockRecord2;
			if (_head == null)
			{
				_head = blockRecord2;
			}
		}
	}

	internal BlockedReadOnlyMemoryStream(BinaryReader original)
		: this(original, -1)
	{
	}

	internal BlockedReadOnlyMemoryStream(BinaryReader original, int bytesToRead)
	{
		BlockRecord blockRecord = null;
		if (bytesToRead == 0)
		{
			return;
		}
		int num;
		int num2;
		do
		{
			num = 32768;
			if (bytesToRead >= 0)
			{
				num = Math.Min(bytesToRead, num);
			}
			byte[] array = new byte[num];
			num2 = original.Read(array, 0, num);
			if (num2 < num)
			{
				byte[] array2 = new byte[num2];
				Buffer.BlockCopy(array, 0, array2, 0, num2);
				array = array2;
			}
			_remainingLength += num2;
			bytesToRead -= num2;
			BlockRecord blockRecord2 = new BlockRecord
			{
				_data = array
			};
			if (blockRecord != null)
			{
				blockRecord._next = blockRecord2;
			}
			blockRecord = blockRecord2;
			if (_head == null)
			{
				_head = blockRecord2;
			}
		}
		while (num2 == num && bytesToRead != 0);
	}

	internal BlockedReadOnlyMemoryStream(BlockedReadOnlyMemoryStream original)
	{
		_head = original._head;
		_baseIndex = original._baseIndex;
		_blockIndex = original._blockIndex;
		_remainingLength = original._remainingLength;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		_head = null;
	}

	public override void Flush()
	{
		throw new InvalidOperationException();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new InvalidOperationException();
	}

	public override void SetLength(long value)
	{
		throw new InvalidOperationException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		int num = Math.Min(_remainingLength - _blockIndex, count);
		int result = num;
		while (num > 0 && _head != null)
		{
			int num2 = Math.Min(_head._data.Length - _blockIndex, num);
			Buffer.BlockCopy(_head._data, _blockIndex, buffer, offset, num2);
			offset += num2;
			_blockIndex += num2;
			num -= num2;
			if (_blockIndex == _head._data.Length)
			{
				_baseIndex += _blockIndex;
				_remainingLength -= _blockIndex;
				_blockIndex = 0;
				_head = _head._next;
			}
		}
		return result;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new InvalidOperationException();
	}
}
