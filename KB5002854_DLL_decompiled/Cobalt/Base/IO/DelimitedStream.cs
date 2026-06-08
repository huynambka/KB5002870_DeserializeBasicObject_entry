using System;

namespace Cobalt.Base.IO;

public class DelimitedStream : ReadOnlyStreamBase
{
	private enum MatchState
	{
		True,
		False,
		InsufficientData
	}

	private readonly CobaltStream _baseStream;

	private readonly byte[] _delimiter;

	private byte[] _matchBuffer;

	private long _logicalPositon;

	private long _basePinnedPosition = -1L;

	private long? _delimiterPosition;

	public override bool IsFixedLength => _baseStream.IsFixedLength;

	public override long LogicalPosition
	{
		get
		{
			CheckInvariants();
			return _logicalPositon;
		}
	}

	public DelimitedStream(CobaltStream baseStream, byte[] delimiter)
	{
		if (baseStream == null)
		{
			throw new ArgumentNullException("baseStream");
		}
		if (delimiter == null)
		{
			throw new ArgumentNullException("delimiter");
		}
		_baseStream = baseStream;
		_delimiter = delimiter;
		_logicalPositon = baseStream.LogicalPosition;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		CheckInvariants();
		checked
		{
			if (_delimiterPosition.HasValue)
			{
				long val = Math.Max(0L, _delimiterPosition.Value - _baseStream.LogicalPosition);
				return _baseStream.Read(buffer, offset, (int)Math.Min(count, val));
			}
			using ((_baseStream.PinnedLogicalPosition < 0) ? new StreamPin(_baseStream) : null)
			{
				long logicalPosition = _baseStream.LogicalPosition;
				ReadAndMatch(_baseStream, buffer, offset, count, out var matchState, out var read);
				switch (matchState)
				{
				case MatchState.True:
					_delimiterPosition = logicalPosition + read;
					_baseStream.PinnedSeek(_delimiterPosition.Value + _delimiter.Length);
					break;
				default:
					throw new ShipAssertFailedException();
				case MatchState.False:
					break;
				}
				_logicalPositon += read;
				return read;
			}
		}
	}

	public override long SeekForward(long amount)
	{
		CheckInvariants();
		checked
		{
			if (_delimiterPosition.HasValue)
			{
				long num = _delimiterPosition.Value - _baseStream.LogicalPosition;
				if (num <= 0)
				{
					return 0L;
				}
				long num2 = _baseStream.SeekForward((int)Math.Min(amount, num));
				_logicalPositon += num2;
			}
			return base.SeekForward(amount);
		}
	}

	public override Atom ReadAtom(long length, bool readExactLength = true)
	{
		CheckInvariants();
		checked
		{
			using ((_baseStream.PinnedLogicalPosition < 0) ? new StreamPin(_baseStream) : null)
			{
				long logicalPosition = _baseStream.LogicalPosition;
				Atom atom = _baseStream.ReadAtom(length, readExactLength);
				CobaltStream cobaltStream = CobaltStream.Get(atom);
				cobaltStream.Pin();
				byte[] array = new byte[4096];
				long num = 0L;
				int read = 0;
				Atom atom2 = null;
				do
				{
					ReadAndMatch(cobaltStream, array, 0, array.Length, out var matchState, out read);
					num += read;
					switch (matchState)
					{
					case MatchState.True:
						_delimiterPosition = logicalPosition + read;
						_baseStream.PinnedSeek(_delimiterPosition.Value + _delimiter.Length);
						atom2 = atom.MakeAtom(Range.CreateFromMinMax(0, num));
						break;
					default:
						throw new ShipAssertFailedException();
					case MatchState.False:
						break;
					}
				}
				while (read > 0 && atom2 == null);
				atom2 = atom2 ?? atom;
				_logicalPositon += atom2.Length;
				return atom2;
			}
		}
	}

	protected override void OnPin()
	{
		CheckInvariants();
		_baseStream.Pin();
		_basePinnedPosition = _baseStream.PinnedLogicalPosition;
	}

	protected override void OnUnpin()
	{
		CheckInvariants();
		_baseStream.Unpin();
		_basePinnedPosition = -1L;
	}

	protected override CobaltStream OnFork(long? position = null)
	{
		CheckInvariants();
		return new DelimitedStream(_baseStream.Fork(position), _delimiter);
	}

	protected override void OnPinnedSeek(long position)
	{
		CheckInvariants();
		_baseStream.PinnedSeek(position);
		_logicalPositon = position;
	}

	private void ReadAndMatch(CobaltStream stream, byte[] buffer, int offset, int count, out MatchState matchState, out int read)
	{
		read = stream.Read(buffer, offset, count);
		int i = offset;
		checked
		{
			for (int num = offset + read; i < num; i++)
			{
				if (buffer[i] != _delimiter[0])
				{
					continue;
				}
				matchState = MatchDelimiter(buffer, i, num);
				switch (matchState)
				{
				case MatchState.True:
				case MatchState.InsufficientData:
					if (matchState == MatchState.InsufficientData)
					{
						int num2 = num - i;
						int num3 = _delimiter.Length - num2;
						if (_matchBuffer == null || _matchBuffer.Length < num3)
						{
							_matchBuffer = new byte[num3];
						}
						int num4 = stream.ReadBytes(_matchBuffer, 0, num3);
						if (!MatchRemainder(num2, _matchBuffer, num4))
						{
							stream.PinnedSeek(stream.LogicalPosition - num4);
							break;
						}
						matchState = MatchState.True;
					}
					read = i - offset;
					return;
				}
			}
			matchState = MatchState.False;
		}
	}

	private MatchState MatchDelimiter(byte[] buffer, int startOffset, int endOffset)
	{
		checked
		{
			if (_delimiter.Length > endOffset - startOffset)
			{
				for (int num = endOffset - startOffset - 1; num >= 1; num--)
				{
					if (buffer[startOffset + num] != _delimiter[num])
					{
						return MatchState.False;
					}
				}
				return MatchState.InsufficientData;
			}
			for (int num2 = _delimiter.Length - 1; num2 >= 1; num2--)
			{
				if (buffer[startOffset + num2] != _delimiter[num2])
				{
					return MatchState.False;
				}
			}
			return MatchState.True;
		}
	}

	private bool MatchRemainder(int delimiterOffset, byte[] buffer, int count)
	{
		checked
		{
			if (delimiterOffset + count != _delimiter.Length)
			{
				return false;
			}
			for (count--; count >= 0; count--)
			{
				if (_delimiter[delimiterOffset + count] != buffer[count])
				{
					return false;
				}
			}
			return true;
		}
	}

	private void CheckInvariants()
	{
		if (_delimiterPosition.HasValue)
		{
			if (_logicalPositon > _delimiterPosition.Value)
			{
				throw new ShipAssertFailedException("_baseStream position has moved beyond the delimiter in DelimitedStream");
			}
			if (_baseStream.LogicalPosition != _logicalPositon && _baseStream.LogicalPosition != checked(_logicalPositon + _delimiter.Length))
			{
				throw new ShipAssertFailedException("_baseStream was moved from under DelimitedStream");
			}
		}
		else if (_baseStream.LogicalPosition != _logicalPositon)
		{
			throw new ShipAssertFailedException("_baseStream was moved from under DelimitedStream");
		}
		if (_basePinnedPosition != _baseStream.PinnedLogicalPosition)
		{
			throw new ShipAssertFailedException("_baseStream pinned has moved from under DelimitedStream");
		}
	}
}
