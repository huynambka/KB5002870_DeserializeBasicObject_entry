using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Cobalt.Base.IO;

[ExternalClassApi("Cobalt.Base.IO.Bytes")]
public abstract class Bytes
{
	public abstract bool CanRead { get; }

	public abstract bool CanWrite { get; }

	public abstract long Length { get; }

	public Range DataRange => Range.CreateFromFirstAndSize(0, Length);

	public abstract void Flush();

	public abstract void SetLength(long value);

	public int Read(long sourcePosition, byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (offset + count > buffer.Length)
			{
				throw new ArgumentException("The sum of offset and count is larger than the buffer length.");
			}
			if (offset < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "offset or count is negative.");
			}
			if (count != 0)
			{
				return Read(Range.CreateFromFirstAndSize((ulong)sourcePosition, (ulong)count), buffer, offset);
			}
			return 0;
		}
	}

	public abstract int Read(Range rangeToRead, byte[] buffer, int offset);

	public int ReadIfPossible(long sourcePosition, byte[] buffer, int offset, int count)
	{
		int num = 0;
		checked
		{
			int num2;
			do
			{
				num2 = Read(sourcePosition, buffer, offset, count);
				sourcePosition += num2;
				offset += num2;
				count -= num2;
				num += num2;
			}
			while (num2 > 0 && count > 0);
			return num;
		}
	}

	public int ReadIfPossible(Range rangeToRead, byte[] buffer, int offset)
	{
		checked
		{
			long sourcePosition = (long)rangeToRead.Min;
			int count = (int)rangeToRead.Length;
			return ReadIfPossible(sourcePosition, buffer, offset, count);
		}
	}

	public void Write(long destPosition, byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		checked
		{
			if (offset + count > buffer.Length)
			{
				throw new ArgumentException("The sum of offset and count is larger than the buffer length.");
			}
			if (offset < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "offset or count is negative.");
			}
			if (count != 0)
			{
				Write(Range.CreateFromFirstAndSize((ulong)destPosition, (ulong)count), buffer, offset);
			}
		}
	}

	public abstract void Write(Range rangeToWrite, byte[] buffer, int offset);

	[ExternalMethodApi("CopyTo", new Type[] { typeof(Bytes) })]
	public virtual long CopyTo(Bytes bytesDest)
	{
		return new StreamFromBytes(this).OurCopyTo(new StreamFromBytes(bytesDest));
	}

	public virtual long CopyTo(Stream streamDest)
	{
		return new StreamFromBytes(this).OurCopyTo(streamDest);
	}

	public void WriteToFile(string path)
	{
		using FileStream streamDest = File.Create(path);
		CopyTo(streamDest);
	}

	public string ToBase64()
	{
		IList<ArraySegment<byte>> list = ((this is IMemoryBytes { IsMemoryAccessAvailable: not false } memoryBytes) ? memoryBytes.MemoryArrayRanges : null);
		if (list == null || list.Count != 1)
		{
			CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(this);
			return Convert.ToBase64String(cobaltBinaryReader.ReadBytes(checked((int)Length)));
		}
		ArraySegment<byte> arraySegment = list.Single();
		return Convert.ToBase64String(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
	}

	public static bool AreEqualBytes(Bytes bytes1, Bytes bytes2)
	{
		if (bytes1 == null && bytes2 == null)
		{
			return true;
		}
		if (bytes1 == null || bytes2 == null)
		{
			return false;
		}
		if (object.ReferenceEquals(bytes1, bytes2))
		{
			return true;
		}
		if (bytes1.Length != bytes2.Length)
		{
			return false;
		}
		return StreamUtils.AreEqualStreams(new StreamFromBytes(bytes1), new StreamFromBytes(bytes2));
	}

	public virtual void EnsureConnected()
	{
	}

	public static Bytes TemporaryBytes()
	{
		return PushContext.Current.BytesAllocator.Allocate(0L);
	}

	public static Bytes TemporaryBytes(long sizeHint)
	{
		return PushContext.Current.BytesAllocator.Allocate(sizeHint);
	}

	public static Bytes TemporaryBytes(Bytes initialState)
	{
		return PushContext.Current.BytesAllocator.Allocate(initialState);
	}

	public static Bytes TemporaryBytes(Stream initialState)
	{
		return PushContext.Current.BytesAllocator.Allocate(initialState);
	}
}
