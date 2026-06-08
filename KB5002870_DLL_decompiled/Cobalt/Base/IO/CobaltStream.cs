using System;
using System.IO;

namespace Cobalt.Base.IO;

public abstract class CobaltStream : Stream
{
	public abstract bool IsFixedLength { get; }

	public abstract long LogicalPosition { get; }

	public long PinnedLogicalPosition { get; private set; }

	public sealed override bool CanSeek => false;

	public sealed override long Length
	{
		get
		{
			throw new NotSupportedException("CobaltStreams are not seekable");
		}
	}

	public sealed override long Position
	{
		get
		{
			return LogicalPosition;
		}
		set
		{
			throw new NotSupportedException("CobaltStreams are not seekable");
		}
	}

	public static CobaltStream Get(Bytes bytes, PositiveInt initialPosition = default(PositiveInt))
	{
		if (bytes is Atom atom)
		{
			return new CobaltStreamFromAtom(atom, initialPosition);
		}
		return new CobaltStreamFromBytes(bytes, initialPosition);
	}

	public static CobaltStream Get(Stream stream, bool streamIsImmutable = false)
	{
		if (stream is StreamFromBytes streamFromBytes)
		{
			return Get(streamFromBytes.Bytes, streamFromBytes.Position);
		}
		if (stream.CanSeek && streamIsImmutable)
		{
			return Get(Atom.CreateFromStream(stream));
		}
		return new BufferedSequentialStream(stream);
	}

	public static CobaltStream Concat(params CobaltStream[] streams)
	{
		return new CobaltStreamConcat(streams);
	}

	public void Pin()
	{
		if (PinnedLogicalPosition >= 0)
		{
			Unpin();
		}
		OnPin();
		PinnedLogicalPosition = LogicalPosition;
	}

	public void Unpin()
	{
		if (PinnedLogicalPosition >= 0)
		{
			OnUnpin();
			PinnedLogicalPosition = -1L;
		}
	}

	public CobaltStream Fork(long? position = null)
	{
		if (position.HasValue && (PinnedLogicalPosition < 0 || position < PinnedLogicalPosition || position > LogicalPosition))
		{
			throw new ArgumentOutOfRangeException();
		}
		return OnFork(position);
	}

	public void PinnedSeek(long position)
	{
		if (PinnedLogicalPosition < 0 || position < PinnedLogicalPosition || position > LogicalPosition)
		{
			throw new ArgumentOutOfRangeException();
		}
		OnPinnedSeek(position);
	}

	public virtual long SeekForward(long amount)
	{
		if (amount < 0)
		{
			throw new ArgumentOutOfRangeException("amount");
		}
		byte[] array = new byte[4096];
		long num = amount;
		checked
		{
			while (num > 0)
			{
				int num2 = Read(array, 0, (int)Math.Min(array.Length, num));
				if (num2 == 0)
				{
					break;
				}
				num -= num2;
			}
			return amount - num;
		}
	}

	public abstract Atom ReadAtom(long length, bool readExactLength = true);

	public int ReadBytes(byte[] buffer)
	{
		return ReadBytes(buffer, 0, buffer.Length);
	}

	public int ReadBytes(byte[] buffer, int offset, int count)
	{
		checked
		{
			int i;
			int num;
			for (i = 0; i < count; i += num)
			{
				if ((num = Read(buffer, offset + i, count - i)) == 0)
				{
					break;
				}
			}
			return i;
		}
	}

	public override string ToString()
	{
		return $"Logical Position: {LogicalPosition}";
	}

	public sealed override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException("CobaltStreams are not seekable");
	}

	public sealed override void SetLength(long value)
	{
		throw new NotSupportedException("CobaltStreams are not seekable");
	}

	protected abstract void OnPin();

	protected abstract void OnUnpin();

	protected abstract CobaltStream OnFork(long? position = null);

	protected abstract void OnPinnedSeek(long position);

	protected CobaltStream()
	{
		PinnedLogicalPosition = -1L;
	}
}
