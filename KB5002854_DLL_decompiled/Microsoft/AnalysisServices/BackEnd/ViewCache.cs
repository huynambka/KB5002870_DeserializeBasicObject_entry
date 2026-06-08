using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class ViewCache
{
	private const int MAX_PAGE_CACHE_COUNT = 10;

	private volatile List<PageCache> pageCacheList;

	private volatile Dictionary<long, PageCache> pageLookUp;

	private volatile Dictionary<long, bool> pendingPageLookUp;

	public ViewCache()
	{
		pageCacheList = new List<PageCache>();
		pageLookUp = new Dictionary<long, PageCache>();
		pendingPageLookUp = new Dictionary<long, bool>();
	}

	internal void AddPage(long firstRow, Array[] values)
	{
		HandlePageCacheLimit();
		lock (pageCacheList)
		{
			PageCache pageCache = new PageCache(firstRow, values);
			pageCacheList.Add(pageCache);
			PreparePageLookup(firstRow, pageCache);
		}
	}

	internal void AddPendingPage(long firstRow, int expectedPageSize)
	{
		for (int i = 1; i <= expectedPageSize; i++)
		{
			lock (pendingPageLookUp)
			{
				if (!pendingPageLookUp.ContainsKey(firstRow))
				{
					pendingPageLookUp.Add(firstRow++, value: true);
				}
			}
		}
	}

	internal void CompletedLoading(long firstRow, Array[] values, int originalPageSize)
	{
		AddPage(firstRow, values);
		DeletePendingPage(firstRow, originalPageSize);
	}

	internal void Flush()
	{
		lock (pageCacheList)
		{
			foreach (PageCache pageCache in pageCacheList)
			{
				pageCache.Dispose();
			}
			pageCacheList.Clear();
		}
		lock (pageLookUp)
		{
			pageLookUp.Clear();
		}
		lock (pendingPageLookUp)
		{
			pendingPageLookUp.Clear();
		}
	}

	internal bool IsPageExists(long rowNum)
	{
		return pageLookUp.ContainsKey(rowNum);
	}

	internal bool GetValue(int colIndex, long rowIndex, out object value)
	{
		value = null;
		if (IsPagePending(rowIndex))
		{
			value = "loading...";
			return true;
		}
		PageCache pageCache = GetPageCache(rowIndex);
		if (pageCache == null)
		{
			return false;
		}
		value = pageCache.GetValue(colIndex, rowIndex);
		return true;
	}

	internal bool SetValue(int colIndex, long rowIndex, object cellValue, Type columnType)
	{
		return GetPageCache(rowIndex)?.SetValue(colIndex, rowIndex, cellValue, columnType) ?? false;
	}

	internal int GetPageCount()
	{
		return pageLookUp.Count;
	}

	internal int GetPendingPageCount()
	{
		return pendingPageLookUp.Count;
	}

	internal int GetRowCount()
	{
		int num = 0;
		foreach (PageCache pageCache in pageCacheList)
		{
			num += pageCache.GetLength();
		}
		return num;
	}

	private void HandlePageCacheLimit()
	{
		if (pageCacheList.Count == 10)
		{
			FlushTopPage();
		}
	}

	private void FlushTopPage()
	{
		if (pageCacheList.Count <= 0)
		{
			return;
		}
		PageCache pageCache = pageCacheList[0];
		int length = pageCache.GetLength();
		long firstRow = pageCache.FirstRow;
		lock (pageLookUp)
		{
			for (int i = 0; i < length; i++)
			{
				pageLookUp.Remove(firstRow + i);
			}
		}
		pageCache.Dispose();
		lock (pageCacheList)
		{
			pageCacheList.RemoveAt(0);
		}
	}

	private PageCache GetPageCache(long rowNum)
	{
		if (pageLookUp.ContainsKey(rowNum))
		{
			return pageLookUp[rowNum];
		}
		return null;
	}

	private void PreparePageLookup(long firstRow, PageCache pageCache)
	{
		int length = pageCache.GetLength();
		long num = firstRow;
		lock (pageLookUp)
		{
			for (int i = 0; i < length; i++)
			{
				if (pageLookUp.ContainsKey(num))
				{
					pageLookUp[num] = pageCache;
				}
				else
				{
					pageLookUp.Add(num, pageCache);
				}
				num++;
			}
		}
	}

	private void DeletePendingPage(long firstRow, int originalPageSize)
	{
		lock (pendingPageLookUp)
		{
			for (int i = 1; i <= originalPageSize; i++)
			{
				pendingPageLookUp.Remove(firstRow++);
			}
		}
	}

	private bool IsPagePending(long rowNum)
	{
		return pendingPageLookUp.ContainsKey(rowNum);
	}

	public void Dispose()
	{
		if (pageCacheList != null)
		{
			foreach (PageCache pageCache in pageCacheList)
			{
				pageCache.Dispose();
			}
			pageCacheList.Clear();
		}
		if (pageLookUp != null)
		{
			pageLookUp.Clear();
		}
		if (pendingPageLookUp != null)
		{
			pendingPageLookUp.Clear();
		}
	}
}
