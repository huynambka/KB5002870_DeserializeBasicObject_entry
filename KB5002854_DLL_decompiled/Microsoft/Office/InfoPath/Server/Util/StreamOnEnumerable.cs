using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class StreamOnEnumerable : Stream
{
	private IEnumerable<byte> _source;

	private IEnumerator<byte> _current;

	private bool _hasData;

	private bool _disposed;

	public override bool CanRead => true;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override long Position
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public StreamOnEnumerable(IEnumerable<byte> source)
	{
		_source = source;
		_current = _source.GetEnumerator();
		_hasData = true;
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException(GetType().Name);
		}
		if (offset < 0 || count < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		if (offset + count > buffer.Length)
		{
			throw new ArgumentException();
		}
		int num = 0;
		while (_hasData && num < count)
		{
			_hasData = _current.MoveNext();
			if (_hasData)
			{
				buffer[offset + num] = _current.Current;
				num++;
			}
		}
		return num;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			_source = null;
			_current = null;
			_disposed = true;
		}
	}
}
