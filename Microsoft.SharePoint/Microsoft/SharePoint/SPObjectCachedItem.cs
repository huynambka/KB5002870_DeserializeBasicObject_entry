using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200154B RID: 5451
	internal class SPObjectCachedItem<T> where T : class
	{
		// Token: 0x0600DF5A RID: 57178 RVA: 0x00582690 File Offset: 0x00580890
		public SPObjectCachedItem(T newItem, string itemName, bool expires, int sizeOfItemInBytes)
		{
			if (newItem == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963262059U, ULSCat.msoulscat_WSS_ObjectCache, "newItem", typeof(ArgumentNullException));
			}
			if (string.IsNullOrEmpty(itemName))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963262060U, ULSCat.msoulscat_WSS_ObjectCache, "itemName", typeof(ArgumentNullException));
			}
			this.item = newItem;
			this.name = itemName;
			this.sizeInBytes = sizeOfItemInBytes;
			this.timesQueried = 0L;
			this.lastQueriedUtcTickCount = 0L;
			this.doesExpire = expires;
			this.itemSynchronizer = new SPReaderWriterLock(itemName);
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx))
			{
				this.itemSynchronizer.UlsCategory = ULSCat.msoulscat_WSS_ObjectCache;
				return;
			}
			this.itemSynchronizer.SendUlsLog = false;
		}

		// Token: 0x17004479 RID: 17529
		// (get) Token: 0x0600DF5B RID: 57179 RVA: 0x00582756 File Offset: 0x00580956
		public int SizeOfItemInBytes
		{
			get
			{
				return this.sizeInBytes;
			}
		}

		// Token: 0x1700447A RID: 17530
		// (get) Token: 0x0600DF5C RID: 57180 RVA: 0x0058275E File Offset: 0x0058095E
		public bool AllowItemToExpire
		{
			get
			{
				return this.doesExpire;
			}
		}

		// Token: 0x1700447B RID: 17531
		// (get) Token: 0x0600DF5D RID: 57181 RVA: 0x00582768 File Offset: 0x00580968
		public bool IsExpired
		{
			get
			{
				bool flag;
				using (this.itemSynchronizer.AcquireReaderLock())
				{
					flag = default(T) == this.item;
				}
				return flag;
			}
		}

		// Token: 0x1700447C RID: 17532
		// (get) Token: 0x0600DF5E RID: 57182 RVA: 0x005827BC File Offset: 0x005809BC
		public T Item
		{
			get
			{
				T t;
				using (this.itemSynchronizer.AcquireReaderLock())
				{
					t = this.item;
				}
				return t;
			}
		}

		// Token: 0x0600DF5F RID: 57183 RVA: 0x005827FC File Offset: 0x005809FC
		public T Expire()
		{
			T t = default(T);
			using (this.itemSynchronizer.AcquireWriterLock())
			{
				if (this.doesExpire)
				{
					t = this.item;
					this.item = default(T);
				}
			}
			return t;
		}

		// Token: 0x0600DF60 RID: 57184 RVA: 0x00582858 File Offset: 0x00580A58
		public void Resurrect(T value)
		{
			if (value == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963262061U, ULSCat.msoulscat_WSS_ObjectCache, "value", typeof(ArgumentNullException));
			}
			using (this.itemSynchronizer.AcquireWriterLock())
			{
				this.item = value;
				this.lastQueriedUtcTickCount = DateTimeOffset.UtcNow.UtcTicks;
				this.timesQueried += 1L;
			}
		}

		// Token: 0x0600DF61 RID: 57185 RVA: 0x005828DC File Offset: 0x00580ADC
		public void GetQueriedStatistics(out long frequency, out long ticks)
		{
			using (this.itemSynchronizer.AcquireReaderLock())
			{
				frequency = this.timesQueried;
				ticks = this.lastQueriedUtcTickCount;
			}
		}

		// Token: 0x0600DF62 RID: 57186 RVA: 0x00582924 File Offset: 0x00580B24
		public bool UpdateQueriedStatistics()
		{
			bool flag = false;
			using (this.itemSynchronizer.AcquireWriterLock())
			{
				if (default(T) != this.item)
				{
					this.lastQueriedUtcTickCount = DateTimeOffset.UtcNow.UtcTicks;
					this.timesQueried += 1L;
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600DF63 RID: 57187 RVA: 0x0058299C File Offset: 0x00580B9C
		public void AssignQueriedStatistics(SPObjectCachedItem<T> itemFrom)
		{
			long num = 0L;
			long num2 = 0L;
			if (itemFrom == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963262062U, ULSCat.msoulscat_WSS_ObjectCache, "itemFrom", typeof(ArgumentNullException));
			}
			using (this.itemSynchronizer.AcquireWriterLock())
			{
				if (default(T) != this.item)
				{
					itemFrom.GetQueriedStatistics(out num, out num2);
					this.lastQueriedUtcTickCount = num2;
					this.timesQueried = num;
				}
			}
		}

		// Token: 0x04008C64 RID: 35940
		private string name;

		// Token: 0x04008C65 RID: 35941
		private int sizeInBytes;

		// Token: 0x04008C66 RID: 35942
		private long timesQueried;

		// Token: 0x04008C67 RID: 35943
		private long lastQueriedUtcTickCount;

		// Token: 0x04008C68 RID: 35944
		private SPReaderWriterLock itemSynchronizer;

		// Token: 0x04008C69 RID: 35945
		private bool doesExpire;

		// Token: 0x04008C6A RID: 35946
		private T item;
	}
}
