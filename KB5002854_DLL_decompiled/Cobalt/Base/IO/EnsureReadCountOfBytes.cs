using System;

namespace Cobalt.Base.IO;

public struct EnsureReadCountOfBytes : IDisposable
{
	private readonly CobaltBinaryReaderBase _reader;

	private readonly long _ending;

	private readonly bool _autoAdvance;

	public bool IsMoreToRead => _reader.LogicalPosition < _ending;

	public long CountOfRemainingBytes => checked(_ending - _reader.LogicalPosition);

	public EnsureReadCountOfBytes(CobaltBinaryReaderBase reader, PositiveInt countOfBytes, bool autoAdvance = false)
	{
		_reader = reader;
		_ending = checked(reader.LogicalPosition + (long)countOfBytes);
		_autoAdvance = autoAdvance;
	}

	public void Dispose()
	{
		if (_reader.LogicalPosition < _ending && _autoAdvance)
		{
			_reader.SeekForward(checked(_ending - _reader.LogicalPosition));
		}
		if (_reader.LogicalPosition != _ending)
		{
			throw new InvalidOperationException();
		}
	}
}
