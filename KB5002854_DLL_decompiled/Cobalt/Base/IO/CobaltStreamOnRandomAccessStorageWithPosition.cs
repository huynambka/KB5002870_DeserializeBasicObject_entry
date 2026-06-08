using System;

namespace Cobalt.Base.IO;

public abstract class CobaltStreamOnRandomAccessStorageWithPosition : CobaltStream
{
	public override long LogicalPosition => InternalPosition;

	protected abstract long InternalPosition { get; set; }

	protected abstract long InternalLength { get; }

	protected override void OnPin()
	{
	}

	protected override void OnUnpin()
	{
	}

	protected override void OnPinnedSeek(long position)
	{
		InternalPosition = position;
	}

	public override long SeekForward(long amount)
	{
		if (amount < 0)
		{
			throw new ArgumentOutOfRangeException("amount");
		}
		checked
		{
			long num = Math.Min(amount, Math.Max(0L, InternalLength - InternalPosition));
			InternalPosition += num;
			return num;
		}
	}
}
