using System;
using System.IO;
using Cobalt.PerformanceTracing;

namespace Cobalt.Base.IO;

public class PositionCachingStream : Stream
{
	private Stream _stream;

	private long _position;

	private long _length;

	private readonly bool _takeOwnership;

	private readonly bool _cacheLength;

	private readonly ComponentId _componentId;

	private bool _disposed;

	public override bool CanRead => _stream.CanRead;

	public override bool CanSeek => _stream.CanSeek;

	public override bool CanWrite => _stream.CanWrite;

	public override long Length
	{
		get
		{
			if (_disposed)
			{
				throw new ObjectDisposedException("PositionCachingStream");
			}
			if (!_cacheLength)
			{
				return _stream.Length;
			}
			return _length;
		}
	}

	public override long Position
	{
		get
		{
			return _position;
		}
		set
		{
			if (_position == value)
			{
				return;
			}
			using ((_componentId != ComponentId.Nil) ? ComponentTracer.Create(_componentId, "Position", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Stream.cs", 334) : null)
			{
				_stream.Position = value;
				_position = value;
			}
		}
	}

	public PositionCachingStream(Stream stream, bool takeOwnership, bool cacheLength, ComponentId componentId = ComponentId.Nil)
	{
		_stream = stream;
		_stream.Position = 0L;
		_takeOwnership = takeOwnership;
		_cacheLength = cacheLength;
		_componentId = componentId;
		if (_cacheLength)
		{
			_length = stream.Length;
		}
	}

	public override void Flush()
	{
		using ((_componentId != ComponentId.Nil) ? ComponentTracer.Create(_componentId, "Flush", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Stream.cs", 248) : null)
		{
			_stream.Flush();
		}
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		using ((_componentId != ComponentId.Nil) ? ComponentTracer.Create(_componentId, "Seek", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Stream.cs", 256) : null)
		{
			_position = _stream.Seek(offset, origin);
			return _position;
		}
	}

	public override void SetLength(long value)
	{
		using ((_componentId != ComponentId.Nil) ? ComponentTracer.Create(_componentId, "SetLength", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Stream.cs", 265) : null)
		{
			_stream.SetLength(value);
			if (_cacheLength)
			{
				_length = value;
			}
		}
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		checked
		{
			using ((_componentId != ComponentId.Nil) ? ComponentTracer.Create(_componentId, "Read", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Stream.cs", 278) : null)
			{
				int num = _stream.Read(buffer, offset, count);
				_position += num;
				return num;
			}
		}
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		checked
		{
			using ((_componentId != ComponentId.Nil) ? ComponentTracer.Create(_componentId, "Write", "d:\\dbs\\el\\zlt\\dev\\cobalt\\Base\\IO\\Stream.cs", 288) : null)
			{
				_stream.Write(buffer, offset, count);
				_position += count;
				if (_cacheLength)
				{
					_length = Math.Max(_length, _position);
				}
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (_takeOwnership && _stream != null)
		{
			_stream.Dispose();
			_stream = null;
		}
		_disposed = true;
		base.Dispose(disposing);
	}
}
