using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FFD RID: 8189
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class QueuedSemaphore : IValidatable
	{
		// Token: 0x1700612F RID: 24879
		// (get) Token: 0x06014330 RID: 82736 RVA: 0x007D05A5 File Offset: 0x007CE7A5
		internal int AvailableCount
		{
			get
			{
				return this.availableCount;
			}
		}

		// Token: 0x17006130 RID: 24880
		// (get) Token: 0x06014331 RID: 82737 RVA: 0x007D05AD File Offset: 0x007CE7AD
		internal int ActiveCount
		{
			get
			{
				return this.activeCount;
			}
		}

		// Token: 0x17006131 RID: 24881
		// (get) Token: 0x06014332 RID: 82738 RVA: 0x007D05B5 File Offset: 0x007CE7B5
		internal int QueueCount
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x06014333 RID: 82739 RVA: 0x007D05C4 File Offset: 0x007CE7C4
		public QueuedSemaphore(int initialCount, int maximumCount)
		{
			Verify.ArgumentWithinRangeTag<int>(1717909297U, ULSCat.msoulscat_WSS_General, maximumCount, "maximumCount", 0, int.MaxValue);
			Verify.ArgumentWithinRangeTag<int>(1717909298U, ULSCat.msoulscat_WSS_General, initialCount, "initialCount", 0, maximumCount);
			lock (this.lockObject)
			{
				using (new ScopedValidator(this))
				{
					this.activeCount = initialCount;
					this.availableCount = maximumCount - initialCount;
					this.maximumCount = maximumCount;
					this.totalCount = initialCount;
				}
			}
		}

		// Token: 0x06014334 RID: 82740 RVA: 0x007D068C File Offset: 0x007CE88C
		public bool WaitOne()
		{
			return this.WaitOne(-1);
		}

		// Token: 0x06014335 RID: 82741 RVA: 0x007D0698 File Offset: 0x007CE898
		public bool WaitOne(int millisecondsTimeout)
		{
			AutoResetEvent autoResetEvent = new AutoResetEvent(false);
			lock (this.lockObject)
			{
				using (new ScopedValidator(this))
				{
					this.list.AddLast(autoResetEvent);
					this.totalCount++;
					this.ProcessList();
				}
			}
			bool flag2 = autoResetEvent.WaitOne(millisecondsTimeout, false);
			if (!flag2)
			{
				lock (this.lockObject)
				{
					using (new ScopedValidator(this))
					{
						if (!this.list.Contains(autoResetEvent))
						{
							flag2 = true;
						}
						else
						{
							this.completedCount++;
							this.list.Remove(autoResetEvent);
							this.ProcessList();
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06014336 RID: 82742 RVA: 0x007D07AC File Offset: 0x007CE9AC
		public int Release()
		{
			return this.Release(1);
		}

		// Token: 0x06014337 RID: 82743 RVA: 0x007D07B8 File Offset: 0x007CE9B8
		public int Release(int releaseCount)
		{
			int num2;
			lock (this.lockObject)
			{
				using (new ScopedValidator(this))
				{
					Verify.ArgumentWithinRangeTag<int>(0U, ULSCat.msoulscat_WSS_General, releaseCount, "releaseCount", 1, this.activeCount);
					int num = this.activeCount;
					this.activeCount -= releaseCount;
					this.availableCount += releaseCount;
					this.completedCount += releaseCount;
					this.ProcessList();
					num2 = num;
				}
			}
			return num2;
		}

		// Token: 0x06014338 RID: 82744 RVA: 0x007D0864 File Offset: 0x007CEA64
		public void AdjustSemaphoreCount(int amount)
		{
			lock (this.lockObject)
			{
				using (new ScopedValidator(this))
				{
					this.availableCount += amount;
					this.maximumCount += amount;
					this.ProcessList();
				}
			}
		}

		// Token: 0x06014339 RID: 82745 RVA: 0x007D08E0 File Offset: 0x007CEAE0
		private void ProcessList()
		{
			while (this.availableCount > 0 && this.list.Count > 0)
			{
				this.list.First.Value.Set();
				this.list.RemoveFirst();
				this.availableCount--;
				this.activeCount++;
			}
		}

		// Token: 0x0601433A RID: 82746 RVA: 0x007D0943 File Offset: 0x007CEB43
		public void Validate()
		{
		}

		// Token: 0x0601433B RID: 82747 RVA: 0x007D0945 File Offset: 0x007CEB45
		[Conditional("DEBUG")]
		private void EnsureValid()
		{
		}

		// Token: 0x0400D3BA RID: 54202
		private object lockObject = new object();

		// Token: 0x0400D3BB RID: 54203
		private LinkedList<AutoResetEvent> list = new LinkedList<AutoResetEvent>();

		// Token: 0x0400D3BC RID: 54204
		private int availableCount;

		// Token: 0x0400D3BD RID: 54205
		private int activeCount;

		// Token: 0x0400D3BE RID: 54206
		private int completedCount;

		// Token: 0x0400D3BF RID: 54207
		private int totalCount;

		// Token: 0x0400D3C0 RID: 54208
		private int maximumCount;
	}
}
