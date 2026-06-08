using System;
using System.Diagnostics;

namespace Microsoft.Office.Audit.Common;

[DebuggerNonUserCode]
internal struct DisposeGuard : IDisposable
{
	private const int FixedSlotCapacity = 4;

	private const int InitialOverflowSlotCapacity = 4;

	private ushort slotCount;

	private IDisposable fixedSlot0;

	private IDisposable fixedSlot1;

	private IDisposable fixedSlot2;

	private IDisposable fixedSlot3;

	private IDisposable[] overflowSlots;

	private ushort SlotCount
	{
		get
		{
			return slotCount;
		}
		set
		{
			if (value >= 4 && value > slotCount)
			{
				if (overflowSlots == null)
				{
					overflowSlots = new IDisposable[Math.Max(value - 4, 4)];
				}
				if (value > 4 + overflowSlots.Length)
				{
					Array.Resize(ref overflowSlots, Math.Max(value, overflowSlots.Length * 2));
				}
			}
			slotCount = value;
		}
	}

	public T Add<T>(T disposable) where T : class, IDisposable
	{
		CheckDisposed();
		if (disposable == null)
		{
			return disposable;
		}
		bool flag = false;
		try
		{
			AddGuardedObject(disposable);
			flag = true;
			return disposable;
		}
		finally
		{
			if (!flag)
			{
				DisposeIfPresent(disposable);
			}
		}
	}

	public void Success()
	{
		CheckDisposed();
		SlotCount = 0;
	}

	public void Dispose()
	{
		while (SlotCount > 0)
		{
			RemoveLastGuardedObject();
		}
		slotCount = ushort.MaxValue;
	}

	internal static void DisposeIfPresent(IDisposable disposable)
	{
		disposable?.Dispose();
	}

	private static IDisposable Swap(ref IDisposable fixedSlot, IDisposable newValue)
	{
		IDisposable result = fixedSlot;
		fixedSlot = newValue;
		return result;
	}

	private void CheckDisposed()
	{
		if (slotCount == ushort.MaxValue)
		{
			throw new ObjectDisposedException(GetType().ToString() + " has already been disposed.");
		}
	}

	private void AddGuardedObject(IDisposable disposable)
	{
		SlotCount++;
		SwapSlot(SlotCount - 1, disposable);
	}

	private void RemoveLastGuardedObject()
	{
		DisposeIfPresent(SwapSlot(SlotCount - 1, null));
		SlotCount--;
	}

	private IDisposable SwapSlot(int index, IDisposable newValue)
	{
		return index switch
		{
			0 => Swap(ref fixedSlot0, newValue), 
			1 => Swap(ref fixedSlot1, newValue), 
			2 => Swap(ref fixedSlot2, newValue), 
			3 => Swap(ref fixedSlot3, newValue), 
			_ => Swap(ref overflowSlots[index - 4], newValue), 
		};
	}
}
