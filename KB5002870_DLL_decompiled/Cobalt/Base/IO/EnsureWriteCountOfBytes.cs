using System;

namespace Cobalt.Base.IO;

public struct EnsureWriteCountOfBytes : IDisposable
{
	private readonly CobaltBinaryWriter _writer;

	private readonly long _ending;

	private readonly bool _autoAdvance;

	private readonly byte _fillByte;

	public bool IsMoreToWrite => _writer.Position < _ending;

	public EnsureWriteCountOfBytes(CobaltBinaryWriter writer, PositiveInt countOfBytes, bool autoAdvance = false, byte fillByte = 0)
	{
		_writer = writer;
		_ending = checked(writer.Position + (long)countOfBytes);
		_autoAdvance = autoAdvance;
		_fillByte = fillByte;
	}

	public void Dispose()
	{
		if (_writer.Position < _ending && _autoAdvance)
		{
			_writer.WriteAtom(Atom.CreateRepeatedByteAtom(checked((ulong)(_ending - _writer.Position)), _fillByte));
		}
		if (_writer.Position != _ending)
		{
			throw new InvalidOperationException();
		}
	}
}
