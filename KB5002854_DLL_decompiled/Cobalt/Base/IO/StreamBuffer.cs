using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt.Base.IO;

public sealed class StreamBuffer
{
	public abstract class BufferSegment
	{
		public long Position { get; private set; }

		public abstract long Length { get; }

		public Range Range => checked(Range.CreateFromFirstAndSize((ulong)Position, (ulong)Length));

		public abstract long MemoryConsumption { get; }

		protected BufferSegment(long position)
		{
			Position = position;
		}

		public abstract void Read(Range range, byte[] buffer, int offset);

		public override string ToString()
		{
			return $"{GetType().Name}: {Range}";
		}
	}

	public class ArrayBufferSegment : BufferSegment
	{
		public enum ReadToBufferSegmentResult
		{
			ReadRequested,
			TruncatedAsEndOfStream,
			OutOfSpaceInSegment
		}

		private byte[] _array;

		private int _length;

		public override long Length => _length;

		public override long MemoryConsumption => _array.Length;

		public bool IsFull => _length >= _array.Length;

		public ArrayBufferSegment(long position, byte[] array)
			: base(position)
		{
			_array = array;
		}

		public ArrayBufferSegment(BufferSegment segment, Range rangeToCopy)
		{
			checked
			{
				base._002Ector((long)rangeToCopy.First);
				_array = new byte[(int)rangeToCopy.Length];
				segment.Read(rangeToCopy, _array, 0);
				_length = _array.Length;
			}
		}

		public override void Read(Range range, byte[] buffer, int offset)
		{
			Range range2 = Range.CreateRelativeTo(base.Range, range);
			checked
			{
				Buffer.BlockCopy(_array, (int)range2.First, buffer, offset, (int)range2.Length);
			}
		}

		public void WriteToAtomBuilder(AtomBuilder builder, Range range)
		{
			if (!base.Range.Contains(range))
			{
				throw new ArgumentOutOfRangeException();
			}
			checked
			{
				builder.WriteBytes(_array, (int)(range.First - base.Range.First), (int)range.Length);
			}
		}

		public ReadToBufferSegmentResult ReadToBufferSegment(Stream stream, long countOfBytes, out int bytesRead)
		{
			bytesRead = 0;
			checked
			{
				while (bytesRead < countOfBytes)
				{
					int num = (int)Math.Min(countOfBytes - bytesRead, _array.Length - _length);
					if (num == 0)
					{
						return ReadToBufferSegmentResult.OutOfSpaceInSegment;
					}
					int num2 = stream.Read(_array, _length, num);
					if (num2 == 0)
					{
						return ReadToBufferSegmentResult.TruncatedAsEndOfStream;
					}
					bytesRead += num2;
					_length += num2;
				}
				return ReadToBufferSegmentResult.ReadRequested;
			}
		}

		public byte[] TakeArrayAllocationBack()
		{
			if (_array == null)
			{
				throw new InvalidOperationException();
			}
			byte[] array = _array;
			_array = null;
			return array;
		}
	}

	public class AtomBufferSegment : BufferSegment
	{
		private readonly Atom _atom;

		public override long Length => _atom.Length;

		public override long MemoryConsumption => _atom.Length;

		public AtomBufferSegment(long position, Atom atom)
			: base(position)
		{
			_atom = atom;
		}

		public override void Read(Range range, byte[] buffer, int offset)
		{
			Range rangeToRead = Range.CreateRelativeTo(base.Range, range);
			int num = _atom.Read(rangeToRead, buffer, offset);
			if (num != checked((int)rangeToRead.Length))
			{
				throw new ShipAssertFailedException();
			}
		}
	}

	private const int PooledArraysToKeep = 3;

	private readonly Stream _sourceStream;

	private readonly List<BufferSegment> _segments;

	private readonly int _arrayBlockSize;

	private readonly Dictionary<object, Range> _bufferedRanges;

	private readonly Stack<byte[]> _arrayPool;

	public int BufferSegmentSize => _arrayBlockSize;

	public int TotalSegments => _segments.Count;

	public int TotalArraySegments => _segments.OfType<ArrayBufferSegment>().Count();

	public long TotalMemory => _segments.Aggregate(0L, (long acc, BufferSegment x) => checked(acc + x.MemoryConsumption));

	public long SourcePosition { get; private set; }

	public Range BufferedRange
	{
		get
		{
			if (_segments.Count == 0)
			{
				return Range.CreateFromFirstAndSize(SourcePosition, 0);
			}
			if (_segments.Count == 1)
			{
				return Range.CreateFromMinMax(_segments[0].Range.Min, _segments[0].Range.Max);
			}
			return Range.CreateFromMinMax(_segments[0].Range.Min, _segments[checked(_segments.Count - 1)].Range.Max);
		}
	}

	public StreamBuffer(Stream sourceStream, int? bufferSegmentSize = null, long initialPosition = 0L)
	{
		_sourceStream = sourceStream;
		_segments = new List<BufferSegment>();
		_arrayBlockSize = bufferSegmentSize ?? 80000;
		_bufferedRanges = new Dictionary<object, Range>();
		_arrayPool = new Stack<byte[]>();
		SourcePosition = initialPosition;
	}

	public Range? GetBufferedRange(object owner)
	{
		if (!_bufferedRanges.TryGetValue(owner, out var value))
		{
			return null;
		}
		return value;
	}

	public void CloneOwnership(object sourceOwner, object destOwner)
	{
		if (_bufferedRanges.TryGetValue(sourceOwner, out var value))
		{
			_bufferedRanges[destOwner] = value;
		}
	}

	public Range EnsureBuffered(object owner, Range range, bool allowNilRange = false)
	{
		Range? bufferedRange = GetBufferedRange(owner);
		if (range.Min == 0 && range.Length == 0 && !allowNilRange)
		{
			_bufferedRanges.Remove(owner);
			FreeUnusedSegments();
			return range;
		}
		checked
		{
			if (!bufferedRange.HasValue)
			{
				if ((long)range.Min != SourcePosition)
				{
					throw new ArgumentOutOfRangeException("range", "range must start in or be adjacent to BufferedRange");
				}
			}
			else if ((range.Min < bufferedRange.Value.Min || range.Min > bufferedRange.Value.Max) && range.Min != BufferedRange.Max)
			{
				throw new ArgumentOutOfRangeException("range", "range must start in or be adjacent to BufferedRange");
			}
			if (BufferedRange.Contains_NormalNil(range))
			{
				_bufferedRanges[owner] = range;
				FreeUnusedSegments();
				return range;
			}
			long num = (long)(range.Max - BufferedRange.Max);
			bool flag = false;
			long num2 = num;
			while (!flag && num2 > 0)
			{
				ArrayBufferSegment arrayBufferSegment = _segments.LastOrDefault() as ArrayBufferSegment;
				if (arrayBufferSegment == null || arrayBufferSegment.IsFull)
				{
					arrayBufferSegment = new ArrayBufferSegment(array: (_arrayPool.Count <= 0) ? new byte[_arrayBlockSize] : _arrayPool.Pop(), position: (long)BufferedRange.Max);
					_segments.Add(arrayBufferSegment);
				}
				int bytesRead;
				ArrayBufferSegment.ReadToBufferSegmentResult readToBufferSegmentResult = arrayBufferSegment.ReadToBufferSegment(_sourceStream, num2, out bytesRead);
				SourcePosition += bytesRead;
				num2 -= bytesRead;
				switch (readToBufferSegmentResult)
				{
				case ArrayBufferSegment.ReadToBufferSegmentResult.ReadRequested:
					if (num2 != 0)
					{
						throw new ShipAssertFailedException();
					}
					break;
				case ArrayBufferSegment.ReadToBufferSegmentResult.OutOfSpaceInSegment:
					if (!arrayBufferSegment.IsFull)
					{
						throw new ShipAssertFailedException();
					}
					break;
				case ArrayBufferSegment.ReadToBufferSegmentResult.TruncatedAsEndOfStream:
					flag = true;
					break;
				default:
					throw new MissingCodeException();
				}
			}
			Range range2 = Range.CreateFromMinMax(range.Min, SourcePosition);
			_bufferedRanges[owner] = range2;
			FreeUnusedSegments();
			return range2;
		}
	}

	public int Read(long position, byte[] buffer, int offset, int count)
	{
		checked
		{
			if ((ulong)position < BufferedRange.Min)
			{
				throw new InvalidOperationException("Reads must be >= the min position");
			}
			if (count == 0)
			{
				return 0;
			}
			int num = FindSegment(position);
			if (num < 0)
			{
				return 0;
			}
			BufferSegment bufferSegment = _segments[num];
			Range range = Range.Intersection(bufferSegment.Range, Range.CreateFromFirstAndSize(position, count));
			if (range.IsNil || range.Length == 0)
			{
				throw new ShipAssertFailedException();
			}
			bufferSegment.Read(range, buffer, offset);
			return (int)range.Length;
		}
	}

	public Atom ReadAtom(object owner, Range requestedBufferedRange, Range requestedAtomRange, bool readExactLength = true)
	{
		if (!requestedBufferedRange.Contains(requestedAtomRange))
		{
			throw new ArgumentOutOfRangeException("requestedAtomRange", "requestedAtomRange must be within requestedBufferedRange");
		}
		checked
		{
			Atom atom;
			if (requestedAtomRange.IsNil)
			{
				atom = Atom.Empty;
			}
			else if (requestedAtomRange.First == BufferedRange.Max)
			{
				AtomBuilder atomBuilder = new AtomBuilder(requestedAtomRange.Length);
				atomBuilder.AppendStream(_sourceStream, (long)requestedAtomRange.Length, readExactLength);
				atom = atomBuilder.FinishBuild();
				AtomBufferSegment item = new AtomBufferSegment((long)BufferedRange.Max, atom);
				SourcePosition += atom.Length;
				_segments.Add(item);
			}
			else
			{
				if (!BufferedRange.Contains(requestedAtomRange.First))
				{
					throw new InvalidOperationException("Reads must start within the buffered range");
				}
				int num = FindSegment((long)requestedAtomRange.First);
				if (num < 0)
				{
					throw new ShipAssertFailedException();
				}
				if (!_segments.Skip(num).All((BufferSegment x) => x is ArrayBufferSegment))
				{
					throw new NotSupportedException();
				}
				AtomBuilder atomBuilder2 = new AtomBuilder(requestedAtomRange.Length);
				Range range = Range.CreateFromFirstAndSize(requestedAtomRange.Min, 0);
				BufferSegment bufferSegment = null;
				BufferSegment bufferSegment2 = null;
				int num2 = 0;
				for (int num3 = num; num3 < _segments.Count && requestedAtomRange.Max > _segments[num3].Range.Min; num3++)
				{
					ArrayBufferSegment arrayBufferSegment = (ArrayBufferSegment)_segments[num3];
					if (num3 == num)
					{
						if (!arrayBufferSegment.Range.Contains(requestedAtomRange.First))
						{
							throw new ShipAssertFailedException("First segment must contain start of the requested atom range");
						}
						Range rangeToCopy = Range.CreateFromMinMax(arrayBufferSegment.Position, requestedAtomRange.First);
						if (!rangeToCopy.IsNil)
						{
							bufferSegment = new ArrayBufferSegment(arrayBufferSegment, rangeToCopy);
						}
					}
					else if (range.Max != arrayBufferSegment.Range.Min)
					{
						throw new ShipAssertFailedException("Segments are not contiguous or we've miscalculated atomBuiltRange");
					}
					Range range2 = Range.Intersection(requestedAtomRange, arrayBufferSegment.Range);
					if (range2.IsNil)
					{
						throw new ShipAssertFailedException();
					}
					arrayBufferSegment.WriteToAtomBuilder(atomBuilder2, range2);
					range = Range.Union(range, range2);
					if (requestedAtomRange.Max < arrayBufferSegment.Range.Max)
					{
						Range rangeToCopy2 = Range.CreateFromMinMax(range.Max, arrayBufferSegment.Range.Max);
						bufferSegment2 = new ArrayBufferSegment(arrayBufferSegment, rangeToCopy2);
					}
					num2++;
				}
				if (requestedAtomRange.Max > BufferedRange.Max)
				{
					Range range3 = Range.CreateFromMinMax(BufferedRange.Max, requestedAtomRange.Max);
					atomBuilder2.AppendStream(_sourceStream, (long)range3.Length, readExactLength);
					SourcePosition += (long)range3.Length;
				}
				_segments.RemoveRange(num, num2);
				atom = atomBuilder2.FinishBuild();
				AtomBufferSegment item2 = new AtomBufferSegment((long)range.First, atom);
				int index = num;
				if (bufferSegment != null)
				{
					_segments.Insert(index++, bufferSegment);
				}
				_segments.Insert(index++, item2);
				if (bufferSegment2 != null)
				{
					_segments.Insert(index, bufferSegment2);
				}
			}
			_bufferedRanges[owner] = requestedBufferedRange;
			FreeUnusedSegments();
			return atom;
		}
	}

	public Atom ReadAtom(object owner, Range requestedAtomRange, bool readExactLength = true)
	{
		return ReadAtom(owner, requestedAtomRange, requestedAtomRange, readExactLength);
	}

	private int FindSegment(long position)
	{
		return _segments.BinarySearch(position, Comparer);
	}

	private int Comparer(BufferSegment segment, long position)
	{
		if (position < segment.Position)
		{
			return 1;
		}
		if (position >= checked((long)segment.Range.Max))
		{
			return -1;
		}
		return 0;
	}

	private void FreeUnusedSegments()
	{
		if (_bufferedRanges.Count == 0)
		{
			return;
		}
		checked
		{
			long num = _bufferedRanges.Values.Select((Range x) => (long)x.Min).Min();
			List<BufferSegment> list = null;
			foreach (BufferSegment segment in _segments)
			{
				if (num >= (long)segment.Range.Max)
				{
					list = list ?? new List<BufferSegment>();
					list.Add(segment);
					continue;
				}
				break;
			}
			if (list == null)
			{
				return;
			}
			foreach (BufferSegment item2 in list)
			{
				if (item2 is ArrayBufferSegment arrayBufferSegment)
				{
					byte[] item = arrayBufferSegment.TakeArrayAllocationBack();
					if (_arrayPool.Count < 3)
					{
						_arrayPool.Push(item);
					}
				}
				_segments.Remove(item2);
			}
		}
	}
}
