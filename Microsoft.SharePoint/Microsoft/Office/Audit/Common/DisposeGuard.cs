using System;
using System.Diagnostics;

namespace Microsoft.Office.Audit.Common
{
	// Token: 0x02000287 RID: 647
	[DebuggerNonUserCode]
	internal struct DisposeGuard : IDisposable
	{
		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06002051 RID: 8273 RVA: 0x001D678F File Offset: 0x001D498F
		// (set) Token: 0x06002052 RID: 8274 RVA: 0x001D6798 File Offset: 0x001D4998
		private ushort SlotCount
		{
			get
			{
				return this.slotCount;
			}
			set
			{
				if (value >= 4 && value > this.slotCount)
				{
					if (this.overflowSlots == null)
					{
						this.overflowSlots = new IDisposable[Math.Max((int)(value - 4), 4)];
					}
					if ((int)value > 4 + this.overflowSlots.Length)
					{
						Array.Resize<IDisposable>(ref this.overflowSlots, Math.Max((int)value, this.overflowSlots.Length * 2));
					}
				}
				this.slotCount = value;
			}
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x001D6800 File Offset: 0x001D4A00
		public T Add<T>(T disposable) where T : class, IDisposable
		{
			this.CheckDisposed();
			if (disposable == null)
			{
				return disposable;
			}
			bool flag = false;
			try
			{
				this.AddGuardedObject(disposable);
				flag = true;
			}
			finally
			{
				if (!flag)
				{
					DisposeGuard.DisposeIfPresent(disposable);
				}
			}
			return disposable;
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x001D6854 File Offset: 0x001D4A54
		public void Success()
		{
			this.CheckDisposed();
			this.SlotCount = 0;
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x001D6863 File Offset: 0x001D4A63
		public void Dispose()
		{
			while (this.SlotCount > 0)
			{
				this.RemoveLastGuardedObject();
			}
			this.slotCount = ushort.MaxValue;
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x001D6881 File Offset: 0x001D4A81
		internal static void DisposeIfPresent(IDisposable disposable)
		{
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x001D688C File Offset: 0x001D4A8C
		private static IDisposable Swap(ref IDisposable fixedSlot, IDisposable newValue)
		{
			IDisposable disposable = fixedSlot;
			fixedSlot = newValue;
			return disposable;
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x001D68A0 File Offset: 0x001D4AA0
		private void CheckDisposed()
		{
			if (this.slotCount == 65535)
			{
				throw new ObjectDisposedException(base.GetType().ToString() + " has already been disposed.");
			}
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x001D68D4 File Offset: 0x001D4AD4
		private void AddGuardedObject(IDisposable disposable)
		{
			this.SlotCount += 1;
			this.SwapSlot((int)(this.SlotCount - 1), disposable);
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x001D68F5 File Offset: 0x001D4AF5
		private void RemoveLastGuardedObject()
		{
			DisposeGuard.DisposeIfPresent(this.SwapSlot((int)(this.SlotCount - 1), null));
			this.SlotCount -= 1;
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x001D691C File Offset: 0x001D4B1C
		private IDisposable SwapSlot(int index, IDisposable newValue)
		{
			switch (index)
			{
			case 0:
				return DisposeGuard.Swap(ref this.fixedSlot0, newValue);
			case 1:
				return DisposeGuard.Swap(ref this.fixedSlot1, newValue);
			case 2:
				return DisposeGuard.Swap(ref this.fixedSlot2, newValue);
			case 3:
				return DisposeGuard.Swap(ref this.fixedSlot3, newValue);
			default:
				return DisposeGuard.Swap(ref this.overflowSlots[index - 4], newValue);
			}
		}

		// Token: 0x040015F2 RID: 5618
		private const int FixedSlotCapacity = 4;

		// Token: 0x040015F3 RID: 5619
		private const int InitialOverflowSlotCapacity = 4;

		// Token: 0x040015F4 RID: 5620
		private ushort slotCount;

		// Token: 0x040015F5 RID: 5621
		private IDisposable fixedSlot0;

		// Token: 0x040015F6 RID: 5622
		private IDisposable fixedSlot1;

		// Token: 0x040015F7 RID: 5623
		private IDisposable fixedSlot2;

		// Token: 0x040015F8 RID: 5624
		private IDisposable fixedSlot3;

		// Token: 0x040015F9 RID: 5625
		private IDisposable[] overflowSlots;
	}
}
