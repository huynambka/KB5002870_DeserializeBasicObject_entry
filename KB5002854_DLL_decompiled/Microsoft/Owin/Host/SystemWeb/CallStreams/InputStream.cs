using System;
using System.IO;
using System.Web;

namespace Microsoft.Owin.Host.SystemWeb.CallStreams;

internal class InputStream : DelegatingStream
{
	private readonly HttpRequestBase _request;

	private Stream _stream;

	private bool _preferBuffered = true;

	private bool _bufferOnSeek;

	protected override Stream Stream
	{
		get
		{
			ResolveStream();
			return _stream;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override bool CanSeek
	{
		get
		{
			switch (_request.ReadEntityBodyMode)
			{
			case ReadEntityBodyMode.None:
			case ReadEntityBodyMode.Buffered:
				return _preferBuffered;
			case ReadEntityBodyMode.Classic:
				return true;
			case ReadEntityBodyMode.Bufferless:
				return false;
			default:
				throw new NotImplementedException(_request.ReadEntityBodyMode.ToString());
			}
		}
	}

	public override long Position
	{
		get
		{
			if (_stream == null)
			{
				return 0L;
			}
			return base.Position;
		}
		set
		{
			Seek(value, SeekOrigin.Begin);
		}
	}

	internal InputStream(HttpRequestBase request)
	{
		_request = request;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		ResolveStream();
		if (_bufferOnSeek)
		{
			if (origin == SeekOrigin.Begin && offset == _stream.Position)
			{
				return _stream.Position;
			}
			long position = _stream.Position;
			byte[] array = new byte[1024];
			while (_stream.Read(array, 0, array.Length) > 0)
			{
			}
			_stream = _request.InputStream;
			_stream.Position = position;
			_bufferOnSeek = false;
		}
		return base.Seek(offset, origin);
	}

	private void ResolveStream()
	{
		if (_stream != null)
		{
			return;
		}
		switch (_request.ReadEntityBodyMode)
		{
		case ReadEntityBodyMode.None:
			_stream = (_preferBuffered ? _request.GetBufferedInputStream() : _request.GetBufferlessInputStream());
			_bufferOnSeek = _preferBuffered;
			break;
		case ReadEntityBodyMode.Buffered:
			_stream = _request.GetBufferedInputStream();
			try
			{
				_stream = _request.InputStream;
				break;
			}
			catch (InvalidOperationException)
			{
				_bufferOnSeek = _preferBuffered;
				break;
			}
		case ReadEntityBodyMode.Classic:
			_stream = _request.InputStream;
			break;
		case ReadEntityBodyMode.Bufferless:
			_stream = _request.GetBufferlessInputStream();
			break;
		default:
			throw new NotImplementedException(_request.ReadEntityBodyMode.ToString());
		}
	}

	internal void DisableBuffering()
	{
		switch (_request.ReadEntityBodyMode)
		{
		case ReadEntityBodyMode.None:
		case ReadEntityBodyMode.Classic:
		case ReadEntityBodyMode.Buffered:
			_preferBuffered = false;
			_bufferOnSeek = false;
			break;
		default:
			throw new NotImplementedException(_request.ReadEntityBodyMode.ToString());
		case ReadEntityBodyMode.Bufferless:
			break;
		}
	}
}
