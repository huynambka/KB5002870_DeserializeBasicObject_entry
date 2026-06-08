using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001F3F RID: 7999
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class PopularityUsageMap : IUsageMap, IValidatable
	{
		// Token: 0x06013CD3 RID: 81107 RVA: 0x007ADF70 File Offset: 0x007AC170
		public PopularityUsageMap(int itemsMaxCount)
		{
			Verify.ArgumentWithinRangeTag<int>(0U, ULSCat.msoulscat_WSS_UserCode, itemsMaxCount, "itemsMaxCount", 1, int.MaxValue);
			this.itemsMaxCount = ((itemsMaxCount < 1000) ? 1000 : itemsMaxCount);
		}

		// Token: 0x06013CD4 RID: 81108 RVA: 0x007ADFE4 File Offset: 0x007AC1E4
		public void Add(string item)
		{
			Verify.ArgumentNotNullTag(1717908588U, ULSCat.msoulscat_WSS_UserCode, item, "item");
			using (new ScopedValidator(this))
			{
				lock (this.lockObject)
				{
					this.items.Enqueue(item);
					if (!this.itemsByCount.ContainsKey(item))
					{
						this.itemsByCount.Add(item, 0);
					}
					SortedDictionary<string, int> sortedDictionary;
					(sortedDictionary = this.itemsByCount)[item] = sortedDictionary[item] + 1;
					if (this.items.Count > this.itemsMaxCount)
					{
						string text = this.items.Dequeue();
						SortedDictionary<string, int> sortedDictionary2;
						string text2;
						(sortedDictionary2 = this.itemsByCount)[text2 = text] = sortedDictionary2[text2] - 1;
						if (this.itemsByCount[text] == 0)
						{
							this.itemsByCount.Remove(text);
						}
					}
				}
			}
		}

		// Token: 0x06013CD5 RID: 81109 RVA: 0x007AE0F0 File Offset: 0x007AC2F0
		public int ChooseItem(string item, int itemsCount)
		{
			int num6;
			lock (this.lockObject)
			{
				double start = this.GetStart(item);
				double num = start + this.GetLength(item);
				int num2 = (int)(start * 999.0);
				int num3 = (int)(num * 999.0);
				int num4 = this.random.Next(num2, num3 + 1);
				int num5 = itemsCount * num4 / 1000;
				num6 = num5;
			}
			return num6;
		}

		// Token: 0x06013CD6 RID: 81110 RVA: 0x007AE180 File Offset: 0x007AC380
		internal double GetStart(string item)
		{
			Verify.ArgumentNotNullTag(1717908589U, ULSCat.msoulscat_WSS_UserCode, item, "item");
			Verify.IsTrueTag(1717908590U, ULSCat.msoulscat_WSS_UserCode, this.itemsByCount.ContainsKey(item), typeof(ArgumentException), "item not in UsageMap: {0}", new object[] { item });
			double num = 0.0;
			lock (this.lockObject)
			{
				foreach (KeyValuePair<string, int> keyValuePair in this.itemsByCount)
				{
					if (keyValuePair.Key == item)
					{
						break;
					}
					num += this.GetItemPercentage(keyValuePair.Key);
				}
			}
			return num;
		}

		// Token: 0x06013CD7 RID: 81111 RVA: 0x007AE270 File Offset: 0x007AC470
		internal double GetLength(string item)
		{
			Verify.ArgumentNotNullTag(1717908591U, ULSCat.msoulscat_WSS_UserCode, item, "item");
			Verify.IsTrueTag(1717908592U, ULSCat.msoulscat_WSS_UserCode, this.itemsByCount.ContainsKey(item), typeof(ArgumentException), "item not in UsageMap: {0}", new object[] { item });
			return this.GetItemPercentage(item);
		}

		// Token: 0x06013CD8 RID: 81112 RVA: 0x007AE2CF File Offset: 0x007AC4CF
		public void Validate()
		{
		}

		// Token: 0x06013CD9 RID: 81113 RVA: 0x007AE2D1 File Offset: 0x007AC4D1
		private double GetItemPercentage(string item)
		{
			return PopularityUsageMap.CalculatePercentageOfTotal(this.itemsByCount[item], this.items.Count);
		}

		// Token: 0x06013CDA RID: 81114 RVA: 0x007AE2F0 File Offset: 0x007AC4F0
		private static double CalculatePercentageOfTotal(int count, int total)
		{
			return (double)count / (double)total;
		}

		// Token: 0x06013CDB RID: 81115 RVA: 0x007AE304 File Offset: 0x007AC504
		[Conditional("DEBUG")]
		private void EnsureValid()
		{
			lock (this.lockObject)
			{
				int num = 0;
				foreach (KeyValuePair<string, int> keyValuePair in this.itemsByCount)
				{
					num += keyValuePair.Value;
					int num2 = 0;
					foreach (string text in this.items)
					{
						if (string.Compare(text, keyValuePair.Key, StringComparison.Ordinal) == 0)
						{
							num2++;
						}
					}
				}
			}
		}

		// Token: 0x0400CF4A RID: 53066
		private Queue<string> items = new Queue<string>();

		// Token: 0x0400CF4B RID: 53067
		private SortedDictionary<string, int> itemsByCount = new SortedDictionary<string, int>(StringComparer.CurrentCulture);

		// Token: 0x0400CF4C RID: 53068
		private int itemsMaxCount;

		// Token: 0x0400CF4D RID: 53069
		private object lockObject = new object();

		// Token: 0x0400CF4E RID: 53070
		private Random random = new Random();
	}
}
