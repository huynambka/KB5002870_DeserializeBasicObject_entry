using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cobalt.Base.IO;

namespace Cobalt;

public sealed class MemoryBuffer : Bytes, IMemoryBytes
{
	private const int BlockSize = 80000;

	private int _length;

	private List<ByteArray> _blocks = new List<ByteArray>();

	public override bool CanRead => true;

	public override bool CanWrite => true;

	public override long Length => _length;

	public bool IsMemoryAccessAvailable => true;

	public IList<ArraySegment<byte>> MemoryArrayRanges => _blocks.Select((ByteArray x) => new ArraySegment<byte>(x.Array, 0, x.Length)).ToArray();

	public MemoryBuffer(long initialCapacity)
	{
	}

	public MemoryBuffer(Bytes copyFrom)
		: this(0L)
	{
		copyFrom?.CopyTo(this);
	}

	public MemoryBuffer(Stream copyFrom)
		: this(0L)
	{
		copyFrom?.CopyTo(this);
	}

	public override void Flush()
	{
	}

	public override void SetLength(long length)
	{
		int num = checked((int)length);
		int num2 = num % 80000;
		int num3 = num / 80000;
		checked
		{
			if (num2 > 0)
			{
				num3++;
			}
			else
			{
				num2 = 80000;
			}
			if (num == 0)
			{
				_blocks = new List<ByteArray>();
				_length = 0;
				return;
			}
			if (_blocks.Count > num3)
			{
				_blocks.RemoveRange(num3, _blocks.Count - num3);
			}
			else if (_blocks.Count < num3)
			{
				if (_blocks.Count > 0)
				{
					_blocks[_blocks.Count - 1].Length = 80000;
				}
				while (_blocks.Count < num3 - 1)
				{
					ByteArray byteArray = new ByteArray();
					byteArray.Length = 80000;
					ByteArray item = byteArray;
					_blocks.Add(item);
				}
				_blocks.Add(new ByteArray());
			}
			_blocks[_blocks.Count - 1].Length = num2;
			_length = num;
		}
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		int num;
		int val;
		checked
		{
			num = (int)rangeToRead.First;
			val = (int)rangeToRead.Length;
		}
		int num2 = num / 80000;
		if (num2 >= _blocks.Count)
		{
			return 0;
		}
		int num3 = num % 80000;
		if (num3 >= _blocks[num2].Length)
		{
			return 0;
		}
		int num4 = Math.Min(val, checked(_blocks[num2].Length - num3));
		Buffer.BlockCopy(_blocks[num2].Array, num3, buffer, offset, num4);
		return num4;
	}

	public override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		checked
		{
			int num = (int)rangeToWrite.First;
			int num2 = (int)rangeToWrite.Length;
			if (num + num2 > _length)
			{
				SetLength(num + num2);
			}
			while (num2 > 0)
			{
				int num3;
				int num4;
				unchecked
				{
					num3 = num / 80000;
					if (num3 >= _blocks.Count)
					{
						throw new CatastrophicBugException("Block array was presized for write");
					}
					num4 = num % 80000;
					if (num4 >= _blocks[num3].Length)
					{
						throw new CatastrophicBugException("Block array was presized for write");
					}
				}
				int num5 = Math.Min(num2, _blocks[num3].Length - num4);
				Buffer.BlockCopy(buffer, offset, _blocks[num3].Array, num4, num5);
				num += num5;
				offset += num5;
				num2 -= num5;
			}
		}
	}

	public uint CalculateCrc32()
	{
		return _blocks.Aggregate(0u, delegate(uint current, ByteArray block)
		{
			byte[] array = block.Array;
			int? count = block.Length;
			return Crc32.ComputeChecksum(array, current, 0, count);
		});
	}
}
