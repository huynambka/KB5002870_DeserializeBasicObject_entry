using System;

namespace Cobalt.BlobStorage;

public class BatchReserveBsnAllocator
{
	private readonly BxStore.Update _update;

	private readonly int _reserveCount;

	private RangeSet _reservedBsns;

	private ulong _nextBsn;

	public BatchReserveBsnAllocator(BxStore.Update update, int reserveCount)
	{
		_update = update;
		_reserveCount = reserveCount;
		Reserve();
	}

	public ulong AllocateBsn()
	{
		checked
		{
			for (int i = 0; i < 2; i++)
			{
				while (_reservedBsns != null && _nextBsn <= _reservedBsns.Last)
				{
					if (_reservedBsns.Contains(_nextBsn))
					{
						ulong nextBsn = _nextBsn;
						_nextBsn++;
						return nextBsn;
					}
					_nextBsn++;
				}
				Reserve();
			}
			throw new CatastrophicBugException("Failed to add any BSNs");
		}
	}

	private void Reserve()
	{
		RangeSet.Builder builder = new RangeSet.Builder();
		for (int i = 0; i < Math.Max(1, _reserveCount); i = checked(i + 1))
		{
			builder.AddValue(_update.AllocateBsn());
		}
		_reservedBsns = builder.FinishBuild();
		_nextBsn = _reservedBsns.First;
	}
}
