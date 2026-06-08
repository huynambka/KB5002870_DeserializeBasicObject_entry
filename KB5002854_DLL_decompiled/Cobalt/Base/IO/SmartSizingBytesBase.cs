using System;

namespace Cobalt.Base.IO;

public abstract class SmartSizingBytesBase : Bytes
{
	private bool _needToQueryLength = true;

	private ulong _length;

	private ulong _zeroBeyond;

	public sealed override long Length
	{
		get
		{
			EnsureLengthValid();
			return checked((long)_length);
		}
	}

	public sealed override void SetLength(long value)
	{
		EnsureLengthValid();
		checked
		{
			_length = (ulong)value;
			_zeroBeyond = (ulong)Math.Min((long)_zeroBeyond, value);
			_needToQueryLength = false;
		}
	}

	protected void SetLengthInternal(ulong value)
	{
		_length = value;
		_zeroBeyond = value;
		_needToQueryLength = false;
	}

	protected void InvalidateLength()
	{
		_needToQueryLength = true;
	}

	private void EnsureLengthValid()
	{
		if (_needToQueryLength)
		{
			SetLengthInternal(OnGetNewLength());
		}
	}

	protected abstract ulong OnGetNewLength();

	protected abstract ulong OnBackingStoreLength();

	protected abstract int OnReadFromBackingStore(Range rangeToRead, byte[] buffer, int offset);

	protected abstract void OnGrowBackingStore(ulong size);

	protected abstract void OnWriteToBackingStore(Range rangeToWrite, byte[] buffer, int offset);

	public sealed override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		EnsureLengthValid();
		checked
		{
			rangeToRead = Range.Intersection(rangeToRead, Range.CreateFromFirstAndSize(0, (ulong)Length));
			if (rangeToRead.IsNil)
			{
				return 0;
			}
			Range rangeToRead2 = Range.Intersection(Range.Intersection(Range.CreateFromMinMax(0, OnBackingStoreLength()), rangeToRead), Range.CreateFromFirstAndSize(0, _zeroBeyond));
			if (!rangeToRead2.IsNil)
			{
				return OnReadFromBackingStore(rangeToRead2, buffer, offset);
			}
			for (int i = offset; i < offset + (int)rangeToRead.Length; i++)
			{
				buffer[i] = 0;
			}
			return (int)rangeToRead.Length;
		}
	}

	public sealed override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		EnsureLengthValid();
		RangeSet.Builder builder = new RangeSet.Builder();
		ulong num = _zeroBeyond;
		if (rangeToWrite.Max > OnBackingStoreLength())
		{
			if (_zeroBeyond < OnBackingStoreLength())
			{
				builder.AddRange(Range.CreateFromMinMax(_zeroBeyond, OnBackingStoreLength()));
			}
			OnGrowBackingStore(rangeToWrite.Max);
			num = OnBackingStoreLength();
		}
		if (rangeToWrite.Max > num)
		{
			builder.AddRange(Range.CreateFromMinMax(num, rangeToWrite.Max));
			num = rangeToWrite.Max;
		}
		builder.RemoveRange(rangeToWrite);
		foreach (Range range in builder.FinishBuild().Ranges)
		{
			OnWriteToBackingStore(range, null, 0);
		}
		OnWriteToBackingStore(rangeToWrite, buffer, offset);
		_zeroBeyond = num;
		SetLength(Math.Max(checked((long)rangeToWrite.Max), Length));
	}
}
