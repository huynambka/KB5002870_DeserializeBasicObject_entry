using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Cobalt.Base.IO;

public class CobaltStreamConcat : CobaltStream
{
	private class StreamInfo
	{
		private long _cachedConcatRelativeBegin = -1L;

		private long _maxStreamLogicalPosition;

		public StreamInfo Previous { get; private set; }

		public StreamInfo Next { get; private set; }

		public CobaltStream Stream { get; private set; }

		private long LogicalBegin { get; set; }

		private long LogicalEnd { get; set; }

		public long ConcatRelativeLogicalPosition => checked(ConcatRelativeBegin + (Stream.LogicalPosition - LogicalBegin));

		private long ObservedLength
		{
			get
			{
				checked
				{
					if (LogicalEnd < 0)
					{
						return _maxStreamLogicalPosition - LogicalBegin;
					}
					return LogicalEnd - LogicalBegin;
				}
			}
		}

		private bool KnowsLength => LogicalEnd >= 0;

		public long ConcatRelativeBegin
		{
			get
			{
				if (_cachedConcatRelativeBegin >= 0)
				{
					return _cachedConcatRelativeBegin;
				}
				if (Previous != null)
				{
					if (Previous.ConcatRelativeBegin < 0 || !Previous.KnowsLength)
					{
						return -1L;
					}
					_cachedConcatRelativeBegin = checked(Previous.ConcatRelativeBegin + Previous.ObservedLength);
				}
				else
				{
					_cachedConcatRelativeBegin = 0L;
				}
				return _cachedConcatRelativeBegin;
			}
		}

		public Range ConcatRelativeRange
		{
			get
			{
				if (ConcatRelativeBegin < 0)
				{
					return Range.Nil;
				}
				long num = checked((LogicalEnd < 0) ? (_maxStreamLogicalPosition - LogicalBegin) : (LogicalEnd - LogicalBegin));
				return Range.CreateFromFirstAndSize(ConcatRelativeBegin, num);
			}
		}

		public StreamInfo(CobaltStream stream, StreamInfo previous)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (!stream.CanRead)
			{
				throw new ArgumentException("Streams must be readable");
			}
			Stream = stream;
			SetPrevious(previous);
			LogicalBegin = stream.LogicalPosition;
			LogicalEnd = -1L;
		}

		public void Pin(long concatRelativePinPosition)
		{
			Stream.Pin();
		}

		public void Unpin(long concatRelativePinPosition)
		{
			Stream.Unpin();
		}

		public void PinnedSeek(long concatRelativePinPosition, long concatRelativeSeekPosition)
		{
			long? pinnedSeekPosition = GetPinnedSeekPosition(concatRelativePinPosition, concatRelativeSeekPosition);
			if (pinnedSeekPosition.HasValue)
			{
				Stream.PinnedSeek(pinnedSeekPosition.Value);
			}
		}

		private long? GetPinnedSeekPosition(long concatRelativePinPosition, long concatRelativeSeekPosition)
		{
			if (ConcatRelativeRange.IsNil)
			{
				return null;
			}
			checked
			{
				if (concatRelativeSeekPosition < (long)ConcatRelativeRange.Min)
				{
					if (concatRelativePinPosition <= (long)ConcatRelativeRange.Min)
					{
						return LogicalBegin;
					}
					if (Stream.LogicalPosition != LogicalBegin)
					{
						throw new ShipAssertFailedException();
					}
					return null;
				}
				if (concatRelativeSeekPosition >= (long)ConcatRelativeRange.Max)
				{
					if (concatRelativePinPosition <= (long)ConcatRelativeRange.Max)
					{
						return LogicalBegin + ObservedLength;
					}
					if (Stream.LogicalPosition != LogicalBegin + ObservedLength)
					{
						throw new ShipAssertFailedException();
					}
					return null;
				}
				return LogicalBegin + (concatRelativeSeekPosition - (long)ConcatRelativeRange.Min);
			}
		}

		public StreamInfo Fork(StreamInfo previous, long concatRelativePinPosition, long? concatRelativeSeekPosition)
		{
			return new StreamInfo(this, previous, concatRelativePinPosition, concatRelativeSeekPosition);
		}

		private StreamInfo(StreamInfo source, StreamInfo previous, long concatRelativePinPosition, long? concatRelativeSeekPosition)
		{
			long? position = null;
			if (concatRelativeSeekPosition.HasValue)
			{
				position = source.GetPinnedSeekPosition(concatRelativePinPosition, concatRelativeSeekPosition.Value);
			}
			SetPrevious(previous);
			_maxStreamLogicalPosition = source._maxStreamLogicalPosition;
			Stream = source.Stream.Fork(position);
			LogicalBegin = source.LogicalBegin;
			LogicalEnd = source.LogicalEnd;
		}

		public long? ToThisStreamRelative(long concactRelativePosition)
		{
			if (Range.Intersection(ConcatRelativeRange, Range.CreateFromSingleValue(concactRelativePosition)).IsNil)
			{
				return null;
			}
			return checked(concactRelativePosition - (long)ConcatRelativeRange.First);
		}

		public void SetLogicalEnd()
		{
			if (LogicalEnd >= 0 && LogicalEnd != Stream.LogicalPosition)
			{
				throw new ShipAssertFailedException();
			}
			LogicalEnd = Stream.LogicalPosition;
		}

		public void UpdateMaxLogicalPosition()
		{
			_maxStreamLogicalPosition = Math.Max(_maxStreamLogicalPosition, Stream.LogicalPosition);
		}

		private void SetPrevious(StreamInfo previous)
		{
			Previous = previous;
			if (previous != null)
			{
				if (Previous.Next != null)
				{
					throw new ShipAssertFailedException();
				}
				Previous.Next = this;
			}
		}
	}

	private readonly List<StreamInfo> _streams;

	private StreamInfo _streamToReadFrom;

	public override bool CanRead => true;

	public override bool CanWrite => false;

	public override bool IsFixedLength => true;

	public override long LogicalPosition => _streamToReadFrom.ConcatRelativeLogicalPosition;

	public CobaltStreamConcat(params CobaltStream[] streams)
		: this((IEnumerable<CobaltStream>)streams)
	{
	}

	public CobaltStreamConcat(IEnumerable<CobaltStream> streams)
	{
		_streams = new List<StreamInfo>();
		StreamInfo previous = null;
		foreach (CobaltStream stream in streams)
		{
			StreamInfo streamInfo = new StreamInfo(stream, previous);
			_streams.Add(streamInfo);
			previous = streamInfo;
		}
		if (_streams.Count == 0)
		{
			throw new ArgumentException("There must be at least one stream");
		}
		_streamToReadFrom = _streams.First();
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (count == 0)
		{
			return 0;
		}
		bool reachedEnd = false;
		while (!reachedEnd)
		{
			int num = _streamToReadFrom.Stream.Read(buffer, offset, count);
			_streamToReadFrom.UpdateMaxLogicalPosition();
			if (num > 0)
			{
				return num;
			}
			SwitchStreams(out reachedEnd);
		}
		return 0;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	protected override void OnPin()
	{
		foreach (StreamInfo stream in _streams)
		{
			stream.Pin(base.PinnedLogicalPosition);
		}
	}

	protected override void OnUnpin()
	{
		foreach (StreamInfo stream in _streams)
		{
			stream.Unpin(base.PinnedLogicalPosition);
		}
	}

	protected override CobaltStream OnFork(long? position = null)
	{
		return new CobaltStreamConcat(this, position, base.PinnedLogicalPosition);
	}

	private CobaltStreamConcat(CobaltStreamConcat source, long? position, long pinnedLogicalPosition)
	{
		_streams = new List<StreamInfo>();
		StreamInfo previous = null;
		foreach (StreamInfo stream in source._streams)
		{
			StreamInfo streamInfo = stream.Fork(previous, pinnedLogicalPosition, position);
			_streams.Add(streamInfo);
			previous = streamInfo;
		}
		_streamToReadFrom = GetStreamInfoForPosition(position ?? source.LogicalPosition);
	}

	protected override void OnPinnedSeek(long position)
	{
		foreach (StreamInfo stream in _streams)
		{
			stream.PinnedSeek(base.PinnedLogicalPosition, position);
		}
		_streamToReadFrom = GetStreamInfoForPosition(position);
	}

	public override long SeekForward(long amount)
	{
		if (amount == 0)
		{
			return 0L;
		}
		long num = amount;
		bool reachedEnd = false;
		checked
		{
			while (!reachedEnd && num > 0)
			{
				long num2 = _streamToReadFrom.Stream.SeekForward(num);
				_streamToReadFrom.UpdateMaxLogicalPosition();
				if (num2 < num)
				{
					SwitchStreams(out reachedEnd);
				}
				num -= num2;
			}
			return amount - num;
		}
	}

	public override Atom ReadAtom(long length, bool readExactLength = true)
	{
		if (length == 0)
		{
			return Atom.Empty;
		}
		long num = length;
		List<Atom> list = new List<Atom>();
		bool reachedEnd = false;
		while (!reachedEnd && num > 0)
		{
			Atom atom = _streamToReadFrom.Stream.ReadAtom(num, readExactLength: false);
			_streamToReadFrom.UpdateMaxLogicalPosition();
			if (atom.Length < num)
			{
				SwitchStreams(out reachedEnd);
			}
			list.Add(atom);
			num = checked(num - atom.Length);
		}
		Atom atom2 = Atom.CreateFromAtoms(list);
		if (readExactLength && atom2.Length != length)
		{
			throw new EndOfStreamException();
		}
		return atom2;
	}

	private void SwitchStreams(out bool reachedEnd)
	{
		_streamToReadFrom.SetLogicalEnd();
		if (_streamToReadFrom.Next != null)
		{
			reachedEnd = false;
			_streamToReadFrom = _streamToReadFrom.Next;
		}
		else
		{
			reachedEnd = true;
		}
	}

	private StreamInfo GetStreamInfoForPosition(long concatRelativePosition)
	{
		StreamInfo streamInfo = null;
		foreach (StreamInfo stream in _streams)
		{
			if (!stream.ConcatRelativeRange.IsNil)
			{
				if (stream.ConcatRelativeRange.Contains(concatRelativePosition) || (stream.ConcatRelativeRange.IsAdjacent(concatRelativePosition) && (stream.Next == null || stream.Next.ConcatRelativeRange.IsNil)))
				{
					streamInfo = stream;
					break;
				}
				continue;
			}
			break;
		}
		if (streamInfo == null && concatRelativePosition == 0)
		{
			streamInfo = _streams.First();
		}
		if (streamInfo != null)
		{
			return streamInfo;
		}
		throw new ArgumentOutOfRangeException();
	}
}
