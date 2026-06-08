using System;

namespace Cobalt.Base.IO;

public class StreamPin : IDisposable
{
	private CobaltStream _stream;

	private CobaltBinaryReader _reader;

	private readonly bool _usedExistingPin;

	private readonly bool _seekStreamToPinOnDispose;

	public long LogicialPositionOfPin { get; private set; }

	public StreamPin(CobaltStream stream, bool seekStreamToPinOnDispose = false)
	{
		_stream = stream;
		_seekStreamToPinOnDispose = seekStreamToPinOnDispose;
		if (_stream != null)
		{
			if (_stream.PinnedLogicalPosition < 0)
			{
				_stream.Pin();
			}
			else
			{
				_usedExistingPin = true;
			}
			LogicialPositionOfPin = _stream.LogicalPosition;
		}
	}

	public StreamPin(CobaltBinaryReader reader, bool seekStreamToPinOnDispose = false)
	{
		_reader = reader;
		_seekStreamToPinOnDispose = seekStreamToPinOnDispose;
		if (_reader != null)
		{
			if (_reader.PinnedLogicalPosition < 0)
			{
				reader.Pin();
			}
			else
			{
				_usedExistingPin = true;
			}
			LogicialPositionOfPin = _reader.LogicalPosition;
		}
	}

	public void Dispose()
	{
		if (_stream != null)
		{
			if (_seekStreamToPinOnDispose)
			{
				_stream.PinnedSeek(LogicialPositionOfPin);
			}
			if (!_usedExistingPin)
			{
				_stream.Unpin();
			}
			_stream = null;
		}
		if (_reader != null)
		{
			if (_seekStreamToPinOnDispose)
			{
				_reader.PinnedSeek(LogicialPositionOfPin);
			}
			if (!_usedExistingPin)
			{
				_reader.Unpin();
			}
			_reader = null;
		}
	}

	public void SeekBackToPin()
	{
		if (_stream != null)
		{
			_stream.PinnedSeek(LogicialPositionOfPin);
			return;
		}
		if (_reader != null)
		{
			_reader.PinnedSeek(LogicialPositionOfPin);
			return;
		}
		throw new ObjectDisposedException("StreamPin");
	}
}
