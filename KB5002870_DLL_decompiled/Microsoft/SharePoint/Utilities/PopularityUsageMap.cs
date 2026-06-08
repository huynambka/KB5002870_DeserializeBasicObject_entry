using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class PopularityUsageMap : IUsageMap, IValidatable
{
	private Queue<string> items = new Queue<string>();

	private SortedDictionary<string, int> itemsByCount = new SortedDictionary<string, int>(StringComparer.CurrentCulture);

	private int itemsMaxCount;

	private object lockObject = new object();

	private Random random = new Random();

	public PopularityUsageMap(int itemsMaxCount)
	{
		Verify.ArgumentWithinRangeTag(0u, ULSCat.msoulscat_WSS_UserCode, itemsMaxCount, "itemsMaxCount", 1, int.MaxValue);
		this.itemsMaxCount = ((itemsMaxCount < 1000) ? 1000 : itemsMaxCount);
	}

	public void Add(string item)
	{
		Verify.ArgumentNotNullTag(1717908588u, ULSCat.msoulscat_WSS_UserCode, item, "item");
		using (new ScopedValidator(this))
		{
			lock (lockObject)
			{
				items.Enqueue(item);
				if (!itemsByCount.ContainsKey(item))
				{
					itemsByCount.Add(item, 0);
				}
				itemsByCount[item]++;
				if (items.Count > itemsMaxCount)
				{
					string key = items.Dequeue();
					itemsByCount[key]--;
					if (itemsByCount[key] == 0)
					{
						itemsByCount.Remove(key);
					}
				}
			}
		}
	}

	public int ChooseItem(string item, int itemsCount)
	{
		lock (lockObject)
		{
			double start = GetStart(item);
			double num = start + GetLength(item);
			int minValue = (int)(start * 999.0);
			int num2 = (int)(num * 999.0);
			int num3 = random.Next(minValue, num2 + 1);
			return itemsCount * num3 / 1000;
		}
	}

	internal double GetStart(string item)
	{
		Verify.ArgumentNotNullTag(1717908589u, ULSCat.msoulscat_WSS_UserCode, item, "item");
		Verify.IsTrueTag(1717908590u, ULSCat.msoulscat_WSS_UserCode, itemsByCount.ContainsKey(item), typeof(ArgumentException), "item not in UsageMap: {0}", item);
		double num = 0.0;
		lock (lockObject)
		{
			foreach (KeyValuePair<string, int> item2 in itemsByCount)
			{
				if (!(item2.Key == item))
				{
					num += GetItemPercentage(item2.Key);
					continue;
				}
				break;
			}
		}
		return num;
	}

	internal double GetLength(string item)
	{
		Verify.ArgumentNotNullTag(1717908591u, ULSCat.msoulscat_WSS_UserCode, item, "item");
		Verify.IsTrueTag(1717908592u, ULSCat.msoulscat_WSS_UserCode, itemsByCount.ContainsKey(item), typeof(ArgumentException), "item not in UsageMap: {0}", item);
		return GetItemPercentage(item);
	}

	public void Validate()
	{
	}

	private double GetItemPercentage(string item)
	{
		return CalculatePercentageOfTotal(itemsByCount[item], items.Count);
	}

	private static double CalculatePercentageOfTotal(int count, int total)
	{
		return (double)count / (double)total;
	}

	[Conditional("DEBUG")]
	private void EnsureValid()
	{
		lock (lockObject)
		{
			int num = 0;
			foreach (KeyValuePair<string, int> item in itemsByCount)
			{
				num += item.Value;
				int num2 = 0;
				foreach (string item2 in items)
				{
					if (string.Compare(item2, item.Key, StringComparison.Ordinal) == 0)
					{
						num2++;
					}
				}
			}
		}
	}
}
