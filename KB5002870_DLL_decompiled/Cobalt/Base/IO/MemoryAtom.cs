using System;
using System.Collections.Generic;

namespace Cobalt.Base.IO;

[Serializable]
internal sealed class MemoryAtom : Atom, IMemoryBytes
{
	[NonSerialized]
	private readonly Bytes _buffer;

	public override long Length
	{
		get
		{
			lock (_buffer)
			{
				return _buffer.Length;
			}
		}
	}

	public bool IsMemoryAccessAvailable
	{
		get
		{
			if (_buffer is IMemoryBytes memoryBytes)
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
			if (!(_buffer is IMemoryBytes memoryBytes))
			{
				return null;
			}
			return memoryBytes.MemoryArrayRanges;
		}
	}

	public MemoryAtom(Bytes buffer)
	{
		_buffer = buffer;
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		lock (_buffer)
		{
			if (rangeToRead.First > long.MaxValue || rangeToRead.Length > int.MaxValue)
			{
				throw new ArgumentOutOfRangeException();
			}
			return checked(_buffer.Read((long)rangeToRead.First, buffer, offset, (int)rangeToRead.Length));
		}
	}

	public override void EnsureConnected()
	{
	}
}
