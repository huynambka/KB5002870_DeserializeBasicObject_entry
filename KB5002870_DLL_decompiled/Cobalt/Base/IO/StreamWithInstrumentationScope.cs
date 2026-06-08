using System;
using System.IO;

namespace Cobalt.Base.IO;

public class StreamWithInstrumentationScope : Stream
{
	private readonly InstrumentationScope _instrumentationScope;

	private readonly Stream _stream;

	public override bool CanRead => _stream.CanRead;

	public override bool CanSeek => _stream.CanSeek;

	public override bool CanWrite => _stream.CanWrite;

	public override long Length
	{
		get
		{
			using (CallContext.Ensure())
			{
				using (PushInstrumentationScope.PushIfNotPushed(_instrumentationScope))
				{
					return _stream.Length;
				}
			}
		}
	}

	public override long Position
	{
		get
		{
			return _stream.Position;
		}
		set
		{
			_stream.Position = value;
		}
	}

	public StreamWithInstrumentationScope(Stream stream, InstrumentationScope instrumentationScope)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		_stream = stream;
		_instrumentationScope = instrumentationScope;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_stream.Dispose();
		}
		base.Dispose(disposing);
	}

	public override void Flush()
	{
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.PushIfNotPushed(_instrumentationScope))
			{
				_stream.Flush();
			}
		}
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return _stream.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.PushIfNotPushed(_instrumentationScope))
			{
				_stream.SetLength(value);
			}
		}
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.PushIfNotPushed(_instrumentationScope))
			{
				return _stream.Read(buffer, offset, count);
			}
		}
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		using (CallContext.Ensure())
		{
			using (PushInstrumentationScope.PushIfNotPushed(_instrumentationScope))
			{
				_stream.Write(buffer, offset, count);
			}
		}
	}
}
