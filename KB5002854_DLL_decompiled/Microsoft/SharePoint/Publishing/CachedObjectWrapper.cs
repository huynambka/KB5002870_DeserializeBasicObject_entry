using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class CachedObjectWrapper : IComparable, ICachedObjectWrapper, ICacheAble
{
	private ICachedObject majorVersion;

	private CachedListItem minorVersion;

	public bool CheckedOutVersionIsCached
	{
		get
		{
			bool result = false;
			if (minorVersion != null && minorVersion.IsCheckedOutVersion)
			{
				result = true;
			}
			if (majorVersion is ICachedListItem { IsCheckedOutVersion: not false })
			{
				result = true;
			}
			return result;
		}
	}

	public string ID => AnyVersion.ID;

	public Guid WebId => AnyVersion.WebId;

	public ICachedObject MajorVersion => majorVersion;

	public ICachedListItem MinorVersion => minorVersion;

	public long EstimatedSize
	{
		get
		{
			if (majorVersion is CachedObject { CountingMemoryUsage: not false })
			{
				return majorVersion.EstimatedSize;
			}
			return minorVersion.EstimatedSize;
		}
	}

	public ICachedObject AnyVersion
	{
		get
		{
			if (majorVersion != null)
			{
				return majorVersion;
			}
			if (minorVersion != null)
			{
				return minorVersion;
			}
			throw new InvalidOperationException(Resources.GetFormattedString("ErrorInvalidCacheEntry"));
		}
	}

	public bool HasOneVersion
	{
		get
		{
			if (minorVersion == null || majorVersion == null)
			{
				return true;
			}
			return false;
		}
	}

	public bool ContainsItem
	{
		get
		{
			if (minorVersion == null)
			{
				return majorVersion != null;
			}
			return true;
		}
	}

	public CachedObjectWrapper(ICachedObject objectToWrap)
	{
		if (objectToWrap is ICachedListItem)
		{
			throw new InvalidOperationException();
		}
		majorVersion = objectToWrap;
	}

	public CachedObjectWrapper(ICachedListItem item, ICachedListItem altItem)
	{
		if (item == null && altItem == null)
		{
			throw new InvalidOperationException();
		}
		if (item != null)
		{
			if (item.IsMajorVersion)
			{
				majorVersion = item;
			}
			else
			{
				minorVersion = item as CachedListItem;
			}
		}
		if (altItem != null)
		{
			if (altItem.IsMajorVersion)
			{
				majorVersion = altItem;
			}
			else
			{
				minorVersion = altItem as CachedListItem;
			}
		}
		if (majorVersion is ICachedListItem { HasMinorVersion: not false } cachedListItem && minorVersion == null)
		{
			ULS.SendTraceTag(6369622u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Creating object wrapper, expecting minor version, but no minor version given.  URL is {0}. ", cachedListItem.Url);
		}
		if (minorVersion != null && minorVersion.HasMajorVersion && majorVersion == null)
		{
			ULS.SendTraceTag(6369623u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Creating object wrapper, expecting major version, but no major version given.  URL is {0}. ", minorVersion.Url);
		}
		if (majorVersion is CachedObject cachedObject && minorVersion != null)
		{
			cachedObject.CountingMemoryUsage = false;
		}
	}

	internal void AdjustEstimatedSize(long change, bool updateCacheTotal)
	{
		if (change == 0 && updateCacheTotal)
		{
			if (majorVersion != null)
			{
				majorVersion.AdjustEstimatedSize(0L, updateCacheTotal: true);
			}
			if (minorVersion != null)
			{
				minorVersion.AdjustEstimatedSize(0L, updateCacheTotal: true);
			}
		}
	}

	public int CompareTo(object obj)
	{
		CachedObjectWrapper cachedObjectWrapper = obj as CachedObjectWrapper;
		CommonUtilities.ConfirmNotNull(cachedObjectWrapper == null, "obj");
		bool flag = false;
		if ((majorVersion != null && minorVersion != null) || (cachedObjectWrapper.MajorVersion != null && cachedObjectWrapper.MinorVersion != null))
		{
			flag = true;
		}
		int num = 0;
		if (!flag)
		{
			num = AnyVersion.Title.CompareTo(cachedObjectWrapper.AnyVersion.Title);
		}
		if (num == 0)
		{
			num = AnyVersion.Url.CompareTo(cachedObjectWrapper.AnyVersion.Url);
		}
		return num;
	}

	public ICachedObject GetCorrectVersionForUser(SPWeb currentContextWeb)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (minorVersion == null)
		{
			if (majorVersion == null)
			{
				throw new InvalidOperationException(Resources.GetFormattedString("ErrorInvalidCacheEntry"));
			}
			return majorVersion;
		}
		if (majorVersion == null)
		{
			if (minorVersion == null)
			{
				throw new InvalidOperationException(Resources.GetFormattedString("ErrorInvalidCacheEntry"));
			}
			return minorVersion;
		}
		if (currentContextWeb != null && minorVersion.UserHasRights(currentContextWeb, minorVersion.DraftViewRightsRequired))
		{
			return minorVersion;
		}
		return majorVersion;
	}
}
