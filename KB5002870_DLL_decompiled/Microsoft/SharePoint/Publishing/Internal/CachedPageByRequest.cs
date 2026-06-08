using System;
using Microsoft.SharePoint.Publishing.Navigation;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class CachedPageByRequest : CachedListItemByRequest, ICachedPage, ICachedListItem, ICachedObject, IDisposable, ICacheAble
{
	private int? effectiveAnonymousPageCacheProfileId = null;

	private int? effectiveAuthenticatedPageCacheProfileId = null;

	private int? currentSourcePageVersion = null;

	private int? reconciledSourcePageVersion = null;

	private bool? includeInCurrentNavigation = null;

	private bool? includeInGlobalNavigation = null;

	private bool? isMarkedAsInVariationSourceHierarchy = null;

	private bool recordsInstantiated;

	private bool isOnHold;

	private bool isRecord;

	private bool isLocked;

	private bool isDeleteBlocked;

	private bool? isDisconnected = null;

	private string pageLayoutUrl;

	private bool? isDefaultPage = null;

	internal PublishingPage Page { get; private set; }

	public int CurrentSourcePageVersion
	{
		get
		{
			if (!currentSourcePageVersion.HasValue)
			{
				int result = 0;
				string text = Page.CurrentSourcePageVersion;
				if (!string.IsNullOrWhiteSpace(text))
				{
					int.TryParse(text, out result);
				}
				currentSourcePageVersion = result;
			}
			return currentSourcePageVersion.Value;
		}
	}

	public int ReconciledSourcePageVersion
	{
		get
		{
			if (!reconciledSourcePageVersion.HasValue)
			{
				int result = 0;
				string text = Page.ReconciledSourcePageVersion;
				if (!string.IsNullOrWhiteSpace(text))
				{
					int.TryParse(text, out result);
				}
				reconciledSourcePageVersion = result;
			}
			return reconciledSourcePageVersion.Value;
		}
	}

	public bool IsMarkedAsInVariationSourceHierarchy
	{
		get
		{
			if (!isMarkedAsInVariationSourceHierarchy.HasValue)
			{
				ICachedArea cachedArea = base.ObjectFactory.CreateWebFromWebId(base.ParentList.WebId);
				isMarkedAsInVariationSourceHierarchy = cachedArea.IsMarkedAsInVariationSourceHierarchy;
			}
			return isMarkedAsInVariationSourceHierarchy.Value;
		}
	}

	public bool IsLocked
	{
		get
		{
			if (!recordsInstantiated)
			{
				InstantiateRecords();
			}
			return isLocked;
		}
	}

	public bool IsOnHold
	{
		get
		{
			if (!recordsInstantiated)
			{
				InstantiateRecords();
			}
			return isOnHold;
		}
	}

	public bool IsDeleteBlocked
	{
		get
		{
			if (!recordsInstantiated)
			{
				InstantiateRecords();
			}
			return isDeleteBlocked;
		}
	}

	public bool IsDisconnected
	{
		get
		{
			if (!isDisconnected.HasValue)
			{
				isDisconnected = Page.IsDisconnected;
			}
			return isDisconnected.Value;
		}
	}

	public string PageLayoutUrl
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			if (pageLayoutUrl == null)
			{
				try
				{
					SPFieldUrlValue val = new SPFieldUrlValue((string)base.ListItem[FieldId.PageLayout]);
					if (!string.IsNullOrEmpty(((object)val).ToString()))
					{
						if (PublishingPage.IsDisconnectedPublishingPageUrl(val.Url))
						{
							pageLayoutUrl = val.Url;
						}
						else
						{
							Uri uri = new Uri(val.Url);
							pageLayoutUrl = uri.LocalPath;
						}
					}
				}
				catch (ArgumentException)
				{
					pageLayoutUrl = string.Empty;
				}
			}
			return pageLayoutUrl;
		}
	}

	public override ICachedObject Parent => base.ObjectFactory.CreateWebFromWebId(base.WebId);

	public bool IsRecord
	{
		get
		{
			if (!recordsInstantiated)
			{
				InstantiateRecords();
			}
			return isRecord;
		}
	}

	public bool IsDefaultPage
	{
		get
		{
			if (!isDefaultPage.HasValue)
			{
				ICachedArea cachedArea = base.ObjectFactory.CreateObject(Page.PublishingWeb);
				isDefaultPage = string.Compare(base.ListItem.Url, cachedArea.DefaultPageUrl, StringComparison.OrdinalIgnoreCase) == 0;
			}
			return isDefaultPage.Value;
		}
	}

	public int EffectiveAnonymousPageCacheProfileId
	{
		get
		{
			if (!effectiveAnonymousPageCacheProfileId.HasValue)
			{
				effectiveAnonymousPageCacheProfileId = Page.GetEffectiveAnonymousPageCacheProfileId();
			}
			return effectiveAnonymousPageCacheProfileId.Value;
		}
	}

	public int EffectiveAuthenticatedPageCacheProfileId
	{
		get
		{
			if (!effectiveAuthenticatedPageCacheProfileId.HasValue)
			{
				effectiveAuthenticatedPageCacheProfileId = Page.GetEffectiveAuthenticatedPageCacheProfileId();
			}
			return effectiveAuthenticatedPageCacheProfileId.Value;
		}
	}

	public override bool IncludeInGlobalNavigation
	{
		get
		{
			if (!includeInGlobalNavigation.HasValue)
			{
				bool value = true;
				if (Parent is CachedAreaByRequest cachedAreaByRequest && cachedAreaByRequest.GlobalNavigationExcludes.ContainsKey(UniqueId))
				{
					value = !cachedAreaByRequest.GlobalNavigationExcludes[UniqueId];
				}
				includeInGlobalNavigation = value;
			}
			return includeInGlobalNavigation.Value;
		}
	}

	public override bool IncludeInCurrentNavigation
	{
		get
		{
			if (!includeInCurrentNavigation.HasValue)
			{
				bool value = true;
				if (Parent is CachedAreaByRequest cachedAreaByRequest && cachedAreaByRequest.CurrentNavigationExcludes.ContainsKey(UniqueId))
				{
					return !cachedAreaByRequest.CurrentNavigationExcludes[UniqueId];
				}
				includeInCurrentNavigation = value;
			}
			return includeInCurrentNavigation.Value;
		}
	}

	public override NodeTypes Type => NodeTypes.Page;

	public CachedPageByRequest(ICachedObjectFactory factory, PublishingPage page)
		: base(factory, page.ListItem)
	{
		Page = page;
	}

	private void InstantiateRecords()
	{
		CommonUtilities.GetHoldAndRecordInfo(base.ListItem, out isRecord, out isOnHold, out isLocked, out isDeleteBlocked);
		recordsInstantiated = true;
	}

	public override PortalSiteMapNode CreateSiteMapNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode)
	{
		if (webNode == null)
		{
			webNode = (PortalWebSiteMapNode)Parent.GetNavigationNode(provider);
		}
		return new PortalListItemSiteMapNode(webNode, this);
	}
}
