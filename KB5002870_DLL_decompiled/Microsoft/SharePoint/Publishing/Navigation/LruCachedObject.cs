using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal abstract class LruCachedObject : IComparable<LruCachedObject>
{
	private static long nextToken = 1L;

	private long updateToken;

	private int estimatedSize;

	private bool isInCache;

	private bool isInStatistics;

	internal ulong sortingKey;

	public int EstimatedSize => estimatedSize;

	public bool IsInCache => isInCache;

	public bool IsInStatistics => isInStatistics;

	public virtual bool IsLoaded => true;

	public LruCachedObject()
	{
		NotifyUsed();
	}

	private static long GenerateNewToken()
	{
		return Interlocked.Increment(ref nextToken);
	}

	public void NotifyUsed()
	{
		updateToken = GenerateNewToken();
	}

	protected virtual int CalculateEstimatedSize()
	{
		int num = 0;
		checked
		{
			num += CachedObjectUtils.EstimateSize(updateToken);
			num += CachedObjectUtils.EstimateSize(sortingKey);
			num += CachedObjectUtils.EstimateSize(estimatedSize);
			num += CachedObjectUtils.EstimateSize(isInCache);
			return num + CachedObjectUtils.EstimateSize(isInStatistics);
		}
	}

	protected abstract void OnAddToStatistics();

	protected abstract void OnRemoveFromStatistics();

	protected abstract void OnRemoveFromCache(bool removeFromParentContainer);

	public void NotifyAddedToCache()
	{
		isInCache = true;
		if (IsLoaded)
		{
			CalculateEstimatedSize();
			AddToStatistics();
		}
	}

	protected void AddToStatistics()
	{
		estimatedSize = CalculateEstimatedSize();
		OnAddToStatistics();
		isInStatistics = true;
	}

	public void RemoveFromCache(bool removeFromParentContainer)
	{
		OnRemoveFromCache(removeFromParentContainer);
		if (isInStatistics)
		{
			OnRemoveFromStatistics();
			isInStatistics = false;
		}
		isInCache = false;
	}

	protected abstract LruCachedObject[] GetChildObjects();

	public ulong CollectLruObjects(List<LruCachedObject> lruObjects, int depth)
	{
		lruObjects.Add(this);
		checked
		{
			ulong num = (ulong)Interlocked.CompareExchange(ref updateToken, 0L, 0L);
			LruCachedObject[] childObjects = GetChildObjects();
			foreach (LruCachedObject lruCachedObject in childObjects)
			{
				ulong num2 = lruCachedObject.CollectLruObjects(lruObjects, depth + 1);
				if (num2 > num)
				{
					num = num2;
				}
			}
			sortingKey = (num << 4) | (uint)(15 - depth);
			return num;
		}
	}

	public int CompareTo(LruCachedObject other)
	{
		return sortingKey.CompareTo(other.sortingKey);
	}

	protected string GetDebugTextSuffix()
	{
		return ", Size=" + EstimatedSize + ", LRU=" + updateToken;
	}
}
