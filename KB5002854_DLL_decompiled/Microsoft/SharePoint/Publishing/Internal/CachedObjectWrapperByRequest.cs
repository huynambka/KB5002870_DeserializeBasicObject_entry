using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CachedObjectWrapperByRequest : ICachedObjectWrapper, ICacheAble
{
	private ICachedObject majorVersion;

	private ICachedListItem minorVersion;

	public ICachedObject MajorVersion => majorVersion;

	public ICachedListItem MinorVersion => minorVersion;

	public CachedObjectWrapperByRequest(ICachedObject objectToWrap)
	{
		if (objectToWrap is ICachedListItem)
		{
			throw new InvalidOperationException();
		}
		majorVersion = objectToWrap;
	}

	public CachedObjectWrapperByRequest(ICachedListItem item, ICachedListItem altItem)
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
				minorVersion = item;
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
				minorVersion = altItem;
			}
		}
		if (majorVersion is ICachedListItem { HasMinorVersion: not false } cachedListItem && minorVersion == null)
		{
			ULS.SendTraceTag(6369547u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Creating object wrapper, expecting minor version, but no minor version given.  URL is {0}. ", cachedListItem.Url);
		}
		if (minorVersion != null && minorVersion.HasMajorVersion && majorVersion == null)
		{
			ULS.SendTraceTag(6369548u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Creating object wrapper, expecting major version, but no major version given.  URL is {0}. ", minorVersion.Url);
		}
	}
}
