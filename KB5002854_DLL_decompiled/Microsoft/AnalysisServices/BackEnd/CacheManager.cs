using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class CacheManager : IDisposable
{
	private const int MAX_TABLE_CACHE_COUNT = 1;

	private volatile List<string> viewList;

	private volatile Dictionary<string, ViewCache> viewCacheLookUp;

	public CacheManager()
	{
		viewList = new List<string>();
		viewCacheLookUp = new Dictionary<string, ViewCache>();
	}

	internal void AddPage(string viewID, long firstRow, Array[] values)
	{
		ViewCache viewCache = GetViewCacheObject(viewID);
		if (viewCache == null)
		{
			viewCache = AddView(viewID);
		}
		viewCache.AddPage(firstRow, values);
	}

	internal void AddPendingPage(string viewID, long firstRow, int expectedPageSize)
	{
		ViewCache viewCache = GetViewCacheObject(viewID);
		if (viewCache == null)
		{
			viewCache = AddView(viewID);
		}
		viewCache.AddPendingPage(firstRow, expectedPageSize);
	}

	internal void CompletedLoading(string viewID, long firstRow, Array[] values, int originalPageSize)
	{
		GetViewCacheObject(viewID)?.CompletedLoading(firstRow, values, originalPageSize);
	}

	internal ViewCache AddView(string viewID)
	{
		if (viewCacheLookUp.ContainsKey(viewID))
		{
			return null;
		}
		HandleViewCacheLimit();
		viewList.Add(viewID);
		ViewCache viewCache = new ViewCache();
		viewCacheLookUp.Add(viewID, viewCache);
		return viewCache;
	}

	internal void Flush(string viewID)
	{
		if (!viewCacheLookUp.ContainsKey(viewID))
		{
			return;
		}
		int count = viewList.Count;
		lock (viewList)
		{
			for (int i = 0; i < count; i++)
			{
				if (string.Compare(viewList[i], viewID, StringComparison.OrdinalIgnoreCase) == 0)
				{
					viewList.RemoveAt(i);
					break;
				}
			}
		}
		lock (viewCacheLookUp)
		{
			viewCacheLookUp[viewID].Dispose();
			viewCacheLookUp.Remove(viewID);
		}
	}

	internal void Flush()
	{
		while (viewList.Count != 0)
		{
			Flush(viewList[0]);
		}
	}

	internal bool IsPageExists(string viewID, long rowNum)
	{
		return GetViewCacheObject(viewID)?.IsPageExists(rowNum) ?? false;
	}

	internal bool GetValue(string viewID, int colIndex, long rowIndex, out object value)
	{
		ViewCache viewCacheObject = GetViewCacheObject(viewID);
		if (viewCacheObject == null)
		{
			value = null;
			return false;
		}
		return viewCacheObject.GetValue(colIndex, rowIndex, out value);
	}

	internal bool SetValue(string viewID, int colIndex, long rowIndex, object cellValue, Type columnType)
	{
		return GetViewCacheObject(viewID)?.SetValue(colIndex, rowIndex, cellValue, columnType) ?? false;
	}

	private ViewCache GetViewCacheObject(string viewID)
	{
		if (viewCacheLookUp.ContainsKey(viewID))
		{
			return viewCacheLookUp[viewID];
		}
		return null;
	}

	private void HandleViewCacheLimit()
	{
		if (viewList.Count == 1)
		{
			FlushTopView();
		}
	}

	private void FlushTopView()
	{
		if (viewList.Count >= 1)
		{
			Flush(viewList[0]);
		}
	}

	public void Dispose()
	{
		try
		{
			Flush();
			if (viewCacheLookUp != null)
			{
				viewCacheLookUp.Clear();
			}
			if (viewList != null)
			{
				viewList.Clear();
			}
		}
		catch (Exception)
		{
		}
	}
}
