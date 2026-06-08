using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CachedPageLayoutByRequest : CachedListItemByRequest, ICachedPageLayout, ICachedListItem, ICachedObject, IDisposable, ICacheAble
{
	private int? anonymousProfileId = null;

	private int? authenticatedProfileId = null;

	internal PageLayout PageLayout { get; private set; }

	public int AnonymousProfileId
	{
		get
		{
			if (!anonymousProfileId.HasValue)
			{
				anonymousProfileId = PageLayout.AnonymousCacheProfileId;
			}
			return anonymousProfileId.Value;
		}
	}

	public int AuthenticatedProfileId
	{
		get
		{
			if (!authenticatedProfileId.HasValue)
			{
				authenticatedProfileId = PageLayout.AuthenticatedCacheProfileId;
			}
			return authenticatedProfileId.Value;
		}
	}

	public override NodeTypes Type => NodeTypes.PageLayout;

	public CachedPageLayoutByRequest(ICachedObjectFactory factory, PageLayout pageLayout)
		: base(factory, pageLayout.ListItem)
	{
		PageLayout = pageLayout;
	}
}
