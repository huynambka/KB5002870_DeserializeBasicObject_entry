using Cobalt.Base.IO;

namespace Cobalt;

public sealed class BytesWithContext : Bytes
{
	private readonly Bytes _bytes;

	private readonly Context _context;

	public override bool CanRead
	{
		get
		{
			using (new PushContext(_context, disposeContext: false))
			{
				return _bytes.CanRead;
			}
		}
	}

	public override bool CanWrite
	{
		get
		{
			using (new PushContext(_context, disposeContext: false))
			{
				return _bytes.CanWrite;
			}
		}
	}

	public override long Length
	{
		get
		{
			using (new PushContext(_context, disposeContext: false))
			{
				return _bytes.Length;
			}
		}
	}

	public BytesWithContext(Bytes bytes, Context context)
	{
		_bytes = bytes;
		_context = context;
	}

	public override void Flush()
	{
		using (new PushContext(_context, disposeContext: false))
		{
			_bytes.Flush();
		}
	}

	public override void SetLength(long value)
	{
		using (new PushContext(_context, disposeContext: false))
		{
			_bytes.SetLength(value);
		}
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		using (new PushContext(_context, disposeContext: false))
		{
			return _bytes.Read(rangeToRead, buffer, offset);
		}
	}

	public override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		using (new PushContext(_context, disposeContext: false))
		{
			_bytes.Write(rangeToWrite, buffer, offset);
		}
	}

	public override void EnsureConnected()
	{
		using (new PushContext(_context, disposeContext: false))
		{
			_bytes.EnsureConnected();
		}
	}
}
