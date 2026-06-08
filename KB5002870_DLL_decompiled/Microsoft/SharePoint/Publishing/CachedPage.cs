using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;

namespace Microsoft.SharePoint.Publishing;

internal class CachedPage : CachedListItem, ICachedPage, ICachedListItem, ICachedObject, IDisposable, ICacheAble
{
	protected int effectiveAnonymousPageCacheProfileId;

	protected int effectiveAuthenticatedPageCacheProfileId;

	private string pageLayoutUrl;

	private string previousSpawnSourcePageVersion;

	private int currentSourcePageVersion;

	private int reconciledSourcePageVersion;

	private bool isDefaultPage;

	private bool isDisconnected;

	private bool requiresRouting;

	private bool isLocked;

	private bool isRecord;

	private bool isDeleteBlocked;

	private bool isOnHold;

	public bool IsMarkedAsInVariationSourceHierarchy
	{
		get
		{
			ICachedArea cachedArea = base.ObjectFactory.CreateWebFromUrl(base.WebUrl);
			return cachedArea.IsMarkedAsInVariationSourceHierarchy;
		}
	}

	public string PageLayoutUrl => pageLayoutUrl;

	public int EffectiveAnonymousPageCacheProfileId => effectiveAnonymousPageCacheProfileId;

	public int EffectiveAuthenticatedPageCacheProfileId => effectiveAuthenticatedPageCacheProfileId;

	public override bool IncludeInGlobalNavigation
	{
		get
		{
			if (Parent is CachedArea cachedArea && cachedArea.globalNavigationExcludes.ContainsKey(uniqueId))
			{
				return !cachedArea.globalNavigationExcludes[uniqueId];
			}
			return true;
		}
	}

	public override bool IncludeInCurrentNavigation
	{
		get
		{
			CachedArea cachedArea = factory.CreateWebFromUrlNoUpperCase(base.ParentID);
			if (cachedArea != null && cachedArea.currentNavigationExcludes.ContainsKey(uniqueId))
			{
				return !cachedArea.currentNavigationExcludes[uniqueId];
			}
			return true;
		}
	}

	public bool IsDefaultPage => isDefaultPage;

	public bool IsRecord => isRecord;

	public bool IsOnHold => isOnHold;

	public bool IsLocked => isLocked;

	public bool IsDeleteBlocked => isDeleteBlocked;

	public bool RequiresRouting => requiresRouting;

	public bool IsDisconnected => isDisconnected;

	internal string PreviousSpawnSourcePageVersion => previousSpawnSourcePageVersion;

	public int CurrentSourcePageVersion => currentSourcePageVersion;

	public int ReconciledSourcePageVersion => reconciledSourcePageVersion;

	public static string GetPageId(PublishingPage page)
	{
		return CachedListItemUtils.GetItemId(page.ListItem);
	}

	internal static CachedPage CreateCachedPage(PublishingPage page, ICachedObjectFactory factory, ref List<FieldMetaData> fieldInfo, SPListItem altItem = null)
	{
		CachedUserResource cachedUserResource = new CachedUserResource(null, CultureInfo.InvariantCulture, (!string.IsNullOrEmpty(page.Title)) ? page.Title : System.IO.Path.GetFileNameWithoutExtension(page.Name));
		CachedUserResource cachedUserResource2 = new CachedUserResource(null, CultureInfo.InvariantCulture, page.Description);
		return new CachedPage(page, altItem, GetPageId(page), CachedAreaUtils.GetAreaId(page.ListItem.ListItems.List.Lists.Web), cachedUserResource, CachedListItemUtils.GetItemPath(page.ListItem), cachedUserResource2, factory, ref fieldInfo);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	private CachedPage(PublishingPage page, SPListItem altItem, string id, string parentId, CachedUserResource title, SPResourcePath path, CachedUserResource description, ICachedObjectFactory factory, ref List<FieldMetaData> fieldInfo)
		: base(page.ListItem, altItem, NodeTypes.Page, id, parentId, title, path, description, factory, ref fieldInfo)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected O, but got Unknown
		SPListItem listItem = page.ListItem;
		SPWeb web = page.ListItem.ListItems.List.Lists.Web;
		SPSite site = web.Site;
		CacheManager cacheManager = base.ObjectFactory.CacheManager as CacheManager;
		if (cacheManager.AclCache is AclCache aclCache && !aclCache.ContainsKey(scopeId))
		{
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				SPSite val = new SPSite(site.Url, cacheManager.AdminToken);
				cacheManager.AclCache[scopeId] = val.GetReusableAclForScope(scopeId);
				val.Close();
			}
		}
		bool catchAccessDeniedException = site.CatchAccessDeniedException;
		site.CatchAccessDeniedException = false;
		try
		{
			effectiveAnonymousPageCacheProfileId = page.GetEffectiveAnonymousPageCacheProfileId();
			effectiveAuthenticatedPageCacheProfileId = page.GetEffectiveAuthenticatedPageCacheProfileId();
		}
		catch (UnauthorizedAccessException)
		{
			SPSite superUserSite = factory.SuperUserSite;
			SPWeb web2 = null;
			try
			{
				web2 = CachedArea.GetIdentityWeb(web.ID, superUserSite, isSuperUser: true);
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web2);
				SPListItem itemByUniqueId = publishingWeb.PagesList.GetItemByUniqueId(listItem.UniqueId);
				PublishingPage publishingPage = PublishingPage.GetPublishingPage(itemByUniqueId);
				effectiveAnonymousPageCacheProfileId = publishingPage.GetEffectiveAnonymousPageCacheProfileId();
				effectiveAuthenticatedPageCacheProfileId = publishingPage.GetEffectiveAuthenticatedPageCacheProfileId();
			}
			finally
			{
				CachedObjectFactoryUtils.DisposeOfWebIfNecessary(web2);
				CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(superUserSite);
			}
		}
		finally
		{
			site.CatchAccessDeniedException = catchAccessDeniedException;
		}
		AdjustEstimatedSize(effectiveAnonymousPageCacheProfileId);
		AdjustEstimatedSize(effectiveAuthenticatedPageCacheProfileId);
		pageLayoutUrl = "";
		try
		{
			SPFieldUrlValue val2 = new SPFieldUrlValue((string)page.ListItem[FieldId.PageLayout]);
			if (!string.IsNullOrEmpty(((object)val2).ToString()))
			{
				if (PublishingPage.IsDisconnectedPublishingPageUrl(val2.Url))
				{
					pageLayoutUrl = val2.Url;
				}
				else
				{
					Uri uri = new Uri(val2.Url);
					pageLayoutUrl = uri.LocalPath;
				}
			}
		}
		catch (ArgumentException)
		{
		}
		AdjustEstimatedSize(pageLayoutUrl);
		ICachedArea cachedArea = factory.CreateObject(page.PublishingWeb);
		isDefaultPage = string.Compare(page.ListItem.Url, cachedArea.DefaultPageUrl, StringComparison.OrdinalIgnoreCase) == 0;
		AdjustEstimatedSize(isDefaultPage);
		requiresRouting = page.RequiresRouting;
		AdjustEstimatedSize(requiresRouting);
		isDisconnected = page.IsDisconnected;
		AdjustEstimatedSize(isDisconnected);
		previousSpawnSourcePageVersion = page.PreviousSpawnSourcePageVersion;
		AdjustEstimatedSize(previousSpawnSourcePageVersion);
		string text = page.CurrentSourcePageVersion;
		if (!string.IsNullOrWhiteSpace(text) && int.TryParse(text, out currentSourcePageVersion))
		{
			AdjustEstimatedSize(currentSourcePageVersion);
		}
		string text2 = page.ReconciledSourcePageVersion;
		if (!string.IsNullOrWhiteSpace(text2) && int.TryParse(text2, out reconciledSourcePageVersion))
		{
			AdjustEstimatedSize(reconciledSourcePageVersion);
		}
		CommonUtilities.GetHoldAndRecordInfo(page.ListItem, out isRecord, out isOnHold, out isLocked, out isDeleteBlocked);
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
