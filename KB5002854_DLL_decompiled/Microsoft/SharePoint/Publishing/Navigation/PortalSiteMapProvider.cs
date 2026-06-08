using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PortalSiteMapProvider : SiteMapProvider, IEditableSiteMapProvider
{
	public enum IncludeOption
	{
		Always,
		PerWeb,
		Never
	}

	private const int DefaultDynamicChildLimitO12 = 50;

	private const string PermissionCacheKey = "PermissionCache";

	private PortalNavigationType navigationType = PortalNavigationType.Current;

	public static readonly SiteMapNodeCollection EmptyCollection = new SiteMapNodeCollection();

	private static PortalSiteMapProvider webSiteMapProvider;

	private IncludeOption includeSubSites = IncludeOption.PerWeb;

	private IncludeOption includePages = IncludeOption.PerWeb;

	private bool includeHeadings = true;

	private bool flattenHeadings;

	private bool includeAuthoredLinks = true;

	private int? dynamicChildLimit;

	private bool enableAudienceTargeting = true;

	private bool? requireUniqueKeys;

	private bool encodeOutput;

	private int version;

	protected SPSite currentSite;

	protected SPWeb currentWeb;

	private static Guid InheritNavigationKillSwitch = new Guid("DAA7A9B8-3021-4381-A0F6-E713BA5C9ADB");

	public static PortalSiteMapProvider CurrentNavSiteMapProvider => (PortalSiteMapProvider)SiteMap.Providers["CurrentNavSiteMapProvider"];

	public static PortalSiteMapProvider CurrentNavSiteMapProviderNoEncode => (PortalSiteMapProvider)SiteMap.Providers["CurrentNavSiteMapProviderNoEncode"];

	public static PortalSiteMapProvider CombinedNavSiteMapProvider => (PortalSiteMapProvider)SiteMap.Providers["CombinedNavSiteMapProvider"];

	public static PortalSiteMapProvider GlobalNavSiteMapProvider => (PortalSiteMapProvider)SiteMap.Providers["GlobalNavSiteMapProvider"];

	public static PortalSiteMapProvider WebSiteMapProvider
	{
		get
		{
			if (webSiteMapProvider == null)
			{
				webSiteMapProvider = new PortalSiteMapProvider();
				webSiteMapProvider.DynamicChildLimit = 0;
				webSiteMapProvider.IncludePages = IncludeOption.Never;
				webSiteMapProvider.IncludeAuthoredLinks = false;
				webSiteMapProvider.FlattenHeadings = true;
			}
			return webSiteMapProvider;
		}
	}

	public int Version
	{
		get
		{
			return version;
		}
		set
		{
			version = value;
		}
	}

	public PortalNavigationType NavigationType
	{
		get
		{
			return navigationType;
		}
		set
		{
			navigationType = value;
		}
	}

	public int DynamicChildLimit
	{
		get
		{
			int? num = dynamicChildLimit;
			if (!num.HasValue)
			{
				if (Version < 14)
				{
					return 50;
				}
				return 0;
			}
			return num.GetValueOrDefault();
		}
		set
		{
			dynamicChildLimit = value;
		}
	}

	public bool EnableAudienceTargeting
	{
		get
		{
			return enableAudienceTargeting;
		}
		set
		{
			enableAudienceTargeting = value;
		}
	}

	public bool RequireUniqueKeysForNodes
	{
		get
		{
			if (Version >= 14)
			{
				return requireUniqueKeys ?? true;
			}
			return requireUniqueKeys ?? false;
		}
		set
		{
			requireUniqueKeys = value;
		}
	}

	public bool EncodeOutput
	{
		get
		{
			return encodeOutput;
		}
		set
		{
			encodeOutput = value;
		}
	}

	public IncludeOption IncludeSubSites
	{
		get
		{
			return includeSubSites;
		}
		set
		{
			includeSubSites = value;
		}
	}

	public IncludeOption IncludePages
	{
		get
		{
			return includePages;
		}
		set
		{
			includePages = value;
		}
	}

	public bool IncludeHeadings
	{
		get
		{
			return includeHeadings;
		}
		set
		{
			includeHeadings = value;
		}
	}

	public bool FlattenHeadings
	{
		get
		{
			return flattenHeadings;
		}
		set
		{
			flattenHeadings = value;
		}
	}

	public bool IncludeAuthoredLinks
	{
		get
		{
			return includeAuthoredLinks;
		}
		set
		{
			includeAuthoredLinks = value;
		}
	}

	public PortalSiteMapNode TryGetRootNode
	{
		get
		{
			PortalSiteMapNode result = null;
			try
			{
				if (!SPKillSwitch.IsActivated(new Guid("800A326F-98D8-449F-8650-356C93EA2451"), "3/30/2017", "ByRequestTrySkip") && ObjectFactory is CachedObjectFactoryByRequest)
				{
					return result;
				}
				ICachedObjectFactory objectFactoryIfCached = GetObjectFactoryIfCached();
				if (objectFactoryIfCached != null)
				{
					ICachedArea tryGetRootArea = ObjectFactory.TryGetRootArea;
					if (tryGetRootArea != null)
					{
						result = tryGetRootArea.GetNavigationNode(this);
					}
				}
			}
			catch (Exception ex)
			{
				bool flag = HttpContext.Current != null;
				ULS.SendTraceTag(947288676u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PortalSiteMapProvider was unable to fetch root node, request URL: {0}, message: {1},\nstack trace: {2}", flag ? HttpContext.Current.Request.Path : "HttpContext not available", ex.Message, ex.StackTrace);
				result = CreateErrorPortalSiteMapNode(ex, flag ? HttpContext.Current.Request.Path : string.Empty);
			}
			return result;
		}
	}

	public override SiteMapNode CurrentNode
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			PortalSiteMapNode portalSiteMapNode = null;
			try
			{
				portalSiteMapNode = (PortalSiteMapNode)HttpContext.Current.Items[this];
				if (portalSiteMapNode == null)
				{
					ICachedObjectFactory objectFactory = ObjectFactory;
					ICachedArea cachedArea = objectFactory.CreateObject(PublishingWeb.GetPublishingWeb(SPContext.Current.Web));
					portalSiteMapNode = GetCurrentNode(objectFactory, cachedArea);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947288680u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PortalSiteMapProvider was unable to fetch current node, request URL: {0}, message: {1},\nstack trace: {2}", HttpContext.Current.Request.Path, ex.Message, ex.StackTrace);
				portalSiteMapNode = CreateErrorPortalSiteMapNode(ex, HttpContext.Current.Request.Path);
			}
			return portalSiteMapNode;
		}
	}

	public SiteMapNode TryGetCurrentNode
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			PortalSiteMapNode result = null;
			try
			{
				if (!SPKillSwitch.IsActivated(new Guid("800A326F-98D8-449F-8650-356C93EA2451"), "3/30/2017", "ByRequestTrySkip") && ObjectFactory is CachedObjectFactoryByRequest)
				{
					return result;
				}
				result = (PortalSiteMapNode)HttpContext.Current.Items[this];
				if (result == null)
				{
					ICachedObjectFactory cachedObjectFactory = TryGetObjectFactory();
					if (cachedObjectFactory != null)
					{
						ICachedArea cachedArea = cachedObjectFactory.TryGetObject<ICachedArea>(SPContext.Current.Web.ServerRelativeUrl);
						if (cachedArea != null)
						{
							result = GetCurrentNode(cachedObjectFactory, cachedArea);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1910288u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PortalSiteMapProvider was unable to fetch current node, request URL: {0}, message: {1},\nstack trace: {2}", HttpContext.Current.Request.Path, ex.Message, ex.StackTrace);
				result = CreateErrorPortalSiteMapNode(ex, HttpContext.Current.Request.Path);
			}
			return result;
		}
	}

	public SPSite CurrentSite
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!SPUtility.SafeForDataBinding(Assembly.GetCallingAssembly(), GetType().Assembly, "CurrentSite"))
			{
				return null;
			}
			SPContext current = SPContext.Current;
			if (current != null)
			{
				return current.Site;
			}
			return currentSite;
		}
		set
		{
			if (SPContext.Current == null)
			{
				currentSite = value;
			}
		}
	}

	public SPWeb CurrentWeb
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!SPUtility.SafeForDataBinding(Assembly.GetCallingAssembly(), GetType().Assembly, "CurrentWeb"))
			{
				return null;
			}
			SPContext current = SPContext.Current;
			if (current != null)
			{
				return current.Web;
			}
			return currentWeb;
		}
		set
		{
			if (SPContext.Current == null)
			{
				currentWeb = value;
			}
		}
	}

	private ICachedObjectFactory ObjectFactory => CacheManagerFactory.GetManager(CurrentSite).ObjectFactory;

	internal static bool EditableSiteMapProviderEditMode
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return false;
			}
			return current.Items["IEditableSiteMapProvider_IsRendering"] as bool? == true;
		}
	}

	bool IEditableSiteMapProvider.IsEditable => IsEditable;

	protected bool IsEditable
	{
		get
		{
			if (CurrentSite.CompatibilityLevel >= 15 && SPNavigationProvider.IsWebSupportedForInlineEdit(CurrentWeb) && ((SPSecurableObject)CurrentWeb).DoesUserHavePermissions((SPBasePermissions)1073741824) && CurrentNode is PortalSiteMapNode portalSiteMapNode && !portalSiteMapNode.WebNode.InheritNavigation)
			{
				return true;
			}
			return false;
		}
	}

	string IEditableSiteMapProvider.EditLinksAlternateAction => EditLinksAlternateAction;

	protected static string EditLinksAlternateAction => null;

	int IEditableSiteMapProvider.MaximumSupportedNodeDepth => MaximumSupportedNodeDepth;

	protected static int MaximumSupportedNodeDepth => 0;

	public PortalSiteMapProvider()
	{
		ULS.SendTraceTag(913323314u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Constructing PortalSiteMapProvider");
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void Initialize(string name, NameValueCollection config)
	{
		ULS.SendTraceTag(913323315u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Initializing PortalSiteMapProvider");
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (config["securityTrimmingEnabled"] == null)
		{
			config["securityTrimmingEnabled"] = "true";
		}
		base.Initialize(name, config);
		NavigationType = (PortalNavigationType)Enum.Parse(typeof(PortalNavigationType), config["NavigationType"], ignoreCase: true);
		if (config["Version"] != null)
		{
			Version = int.Parse(config["Version"]);
		}
		if (config["EnableAudienceTargeting"] != null)
		{
			EnableAudienceTargeting = bool.Parse(config["EnableAudienceTargeting"]);
		}
		if (config["RequireUniqueKeysForNodes"] != null)
		{
			RequireUniqueKeysForNodes = bool.Parse(config["RequireUniqueKeysForNodes"]);
		}
		if (config["EncodeOutput"] != null)
		{
			EncodeOutput = bool.Parse(config["EncodeOutput"]);
		}
		if (config["IncludeSubSites"] != null)
		{
			IncludeSubSites = (IncludeOption)Enum.Parse(typeof(IncludeOption), config["IncludeSubSites"], ignoreCase: true);
		}
		if (config["IncludePages"] != null)
		{
			IncludePages = (IncludeOption)Enum.Parse(typeof(IncludeOption), config["IncludePages"], ignoreCase: true);
		}
		if (config["IncludeHeadings"] != null)
		{
			IncludeHeadings = bool.Parse(config["IncludeHeadings"]);
		}
		if (config["FlattenHeadings"] != null)
		{
			FlattenHeadings = bool.Parse(config["FlattenHeadings"]);
		}
		if (config["IncludeAuthoredLinks"] != null)
		{
			IncludeAuthoredLinks = bool.Parse(config["IncludeAuthoredLinks"]);
		}
		if (config["DynamicChildLimit"] != null)
		{
			DynamicChildLimit = int.Parse(config["DynamicChildLimit"]);
		}
		ULS.SendTraceTag(913846387u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PortalSiteMapProvider initialized as {0}, {1}, {2}, {3}, {4}", navigationType.ToString(), IncludeSubSites.ToString(), IncludePages.ToString(), IncludeHeadings.ToString(), IncludeAuthoredLinks.ToString());
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override SiteMapNode GetRootNodeCore()
	{
		PortalSiteMapNode portalSiteMapNode = null;
		try
		{
			ICachedArea rootArea = ObjectFactory.RootArea;
			return rootArea.GetNavigationNode(this);
		}
		catch (Exception ex)
		{
			bool flag = HttpContext.Current != null;
			ULS.SendTraceTag(947288675u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PortalSiteMapProvider was unable to fetch root node, request URL: {0}, message: {1},\nstack trace: {2}", flag ? HttpContext.Current.Request.Path : "HttpContext not available", ex.Message, ex.StackTrace);
			return CreateErrorPortalSiteMapNode(ex, flag ? HttpContext.Current.Request.Path : string.Empty);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override SiteMapNode GetParentNode(SiteMapNode node)
	{
		PortalSiteMapNode portalSiteMapNode = (PortalSiteMapNode)node;
		CommonUtilities.ConfirmNotNull(portalSiteMapNode, "portalNode");
		PortalSiteMapNode portalSiteMapNode2 = null;
		try
		{
			return portalSiteMapNode.GetNavigationParent();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947288677u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PortalSiteMapProvider was unable to fetch parent for node at: {0}, message: {1},\nstack trace: {2}", portalSiteMapNode.InternalUrl, ex.Message, ex.StackTrace);
			return CreateErrorPortalSiteMapNode(ex, portalSiteMapNode.InternalUrl);
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
	{
		PortalSiteMapNode portalSiteMapNode = (PortalSiteMapNode)node;
		CommonUtilities.ConfirmNotNull(portalSiteMapNode, "portalNode");
		return GetChildNodes(portalSiteMapNode, NodeTypes.None);
	}

	public virtual SiteMapNodeCollection GetChildNodes(PortalSiteMapNode node, NodeTypes includedHiddenTypes)
	{
		CommonUtilities.ConfirmNotNull(node, "node");
		SiteMapNodeCollection siteMapNodeCollection = null;
		try
		{
			return node.GetNavigationChildren(includedHiddenTypes);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947288678u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PortalSiteMapProvider was unable to fetch children for node at URL: {0}, message: {1},\nstack trace: {2}", node.InternalUrl, ex.Message, ex.StackTrace);
			return CreateErrorSiteMapNodeCollection(ex, node.InternalUrl);
		}
	}

	public virtual SiteMapNodeCollection GetChildNodes(PortalSiteMapNode node, NodeTypes includedTypes, NodeTypes includedHiddenTypes)
	{
		CommonUtilities.ConfirmNotNull(node, "node");
		return GetChildNodes(node, includedTypes, includedHiddenTypes, OrderingMethod.Manual, AutomaticSortingMethod.Title, ascending: true, -1);
	}

	public SiteMapNodeCollection GetChildNodes(PortalSiteMapNode node, NodeTypes includedTypes, NodeTypes includedHiddenTypes, NodeOrder ordering, bool ascending)
	{
		CommonUtilities.ConfirmNotNull(node, "node");
		CommonUtilities.ConfirmNotNull(node.WebNode, "node.WebNode");
		OrderingMethod ordering2 = OrderingMethod.Automatic;
		AutomaticSortingMethod method = AutomaticSortingMethod.Title;
		switch (ordering)
		{
		case NodeOrder.Title:
			method = AutomaticSortingMethod.Title;
			break;
		case NodeOrder.LastModifiedDate:
			method = AutomaticSortingMethod.LastModifiedDate;
			break;
		case NodeOrder.CreatedDate:
			method = AutomaticSortingMethod.CreatedDate;
			break;
		case NodeOrder.Manual:
			ordering2 = OrderingMethod.Manual;
			break;
		}
		return GetChildNodes(node, includedTypes, includedHiddenTypes, ordering2, method, ascending, node.WebNode.CollationLCID);
	}

	public virtual SiteMapNodeCollection GetChildNodes(PortalSiteMapNode node, NodeTypes includedTypes, NodeTypes includedHiddenTypes, OrderingMethod ordering, AutomaticSortingMethod method, bool ascending, int lcid)
	{
		CommonUtilities.ConfirmNotNull(node, "node");
		SiteMapNodeCollection siteMapNodeCollection = null;
		try
		{
			return node.GetNavigationChildren(includedTypes, includedHiddenTypes, ordering, method, ascending, lcid);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947288679u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PortalSiteMapProvider was unable to fetch children for node at URL: {0}, message: {1},\nstack trace: {2}", node.InternalUrl, ex.Message, ex.StackTrace);
			return CreateErrorSiteMapNodeCollection(ex, node.InternalUrl);
		}
	}

	public virtual PortalSiteMapNode CreateCustomSiteMapNode(PortalWebSiteMapNode webNode, SPNavigationNode node, PortalSiteMapNode parentNode)
	{
		return SPNavigationSiteMapNode.CreateSPNavigationSiteMapNode(webNode, node, parentNode);
	}

	public virtual SiteMapNodeCollection CreateAdditionalSiteMapNodes(PortalWebSiteMapNode webNode)
	{
		return null;
	}

	public PortalSiteMapNode CreateErrorPortalSiteMapNode(Exception e, string url)
	{
		CommonUtilities.ConfirmNotNull(e, "e");
		PortalSiteMapNode result = null;
		if (SPContext.Current == null || SPContext.Current.Web.UserIsSiteAdmin)
		{
			url = ((!string.IsNullOrEmpty(url)) ? url : ((HttpContext.Current != null) ? HttpContext.Current.Request.Path : "HttpContext not available"));
			result = new PortalSiteMapNode(this, null, url, NodeTypes.Error, url, Resources.GetString("NavigationErrorNodeTitle"), Resources.GetFormattedString("NavigationErrorNodeDescription", url, e.Message, e.StackTrace));
		}
		return result;
	}

	public SiteMapNodeCollection CreateErrorSiteMapNodeCollection(Exception e, string url)
	{
		SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection();
		PortalSiteMapNode portalSiteMapNode = CreateErrorPortalSiteMapNode(e, url);
		if (portalSiteMapNode != null)
		{
			siteMapNodeCollection.Add(portalSiteMapNode);
		}
		return siteMapNodeCollection;
	}

	private PortalSiteMapNode GetCurrentNode(ICachedObjectFactory factory, ICachedArea cachedArea)
	{
		PortalSiteMapNode portalSiteMapNode = null;
		if (cachedArea != null)
		{
			if (cachedArea.IsArea && SPContext.Current.ListId == cachedArea.PagesListId && SPContext.Current.ListItem != null && (Version >= 14 || IncludePages == IncludeOption.Always || (IncludePages == IncludeOption.PerWeb && NavigationType == PortalNavigationType.Current && cachedArea.CurrentNavigationIncludePages) || (NavigationType != PortalNavigationType.Current && cachedArea.GlobalNavigationIncludePages)))
			{
				ICachedPage cachedPage = factory.TryGetObject<ICachedPage>(SPContext.Current.ListItemServerRelativeUrl, SPContext.Current.Web);
				if (cachedPage != null && !cachedPage.IsDefaultPage)
				{
					portalSiteMapNode = cachedPage.GetNavigationNode(this);
				}
				else if (cachedPage != null)
				{
					if (!cachedPage.IsDefaultPage)
					{
						portalSiteMapNode = new PortalSiteMapNode(this, cachedArea.GetNavigationNode(this).WebNode, SPContext.Current.ListItemServerRelativeUrl, NodeTypes.Page, SPContext.Current.ListItemServerRelativeUrl, cachedPage.Title, null);
					}
				}
				else if (string.Compare(SPContext.Current.ListItem.Url, cachedArea.DefaultPageUrl, StringComparison.OrdinalIgnoreCase) != 0)
				{
					portalSiteMapNode = (string.IsNullOrEmpty(SPContext.Current.ListItem.Title) ? new PortalSiteMapNode(this, cachedArea.GetNavigationNode(this).WebNode, SPContext.Current.ListItemServerRelativeUrl, NodeTypes.Page, SPContext.Current.ListItemServerRelativeUrl, (!string.IsNullOrEmpty(SPContext.Current.ListItem.Title)) ? SPContext.Current.ListItem.Title : SPContext.Current.ListItem.DisplayName, null) : new PortalSiteMapNode(this, cachedArea.GetNavigationNode(this).WebNode, SPContext.Current.ListItemServerRelativeUrl, NodeTypes.Page, SPContext.Current.ListItemServerRelativeUrl, SPContext.Current.ListItem.Title, null));
				}
			}
			if (portalSiteMapNode == null)
			{
				portalSiteMapNode = cachedArea.GetNavigationNode(this);
			}
			HttpContext.Current.Items[this] = portalSiteMapNode;
		}
		return portalSiteMapNode;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SiteMapNode FindSiteMapNode(string rawUrl, SPWeb currentContext)
	{
		CommonUtilities.ConfirmNotNull(rawUrl, "rawUrl");
		PortalSiteMapNode portalSiteMapNode = null;
		try
		{
			rawUrl = HttpEncodingUtility.UrlPathDecode(rawUrl);
			if (rawUrl.Length > 0 && rawUrl.StartsWith("\\SiteCollection\\", StringComparison.Ordinal) && CurrentSite != null)
			{
				string serverRelativeUrl = CurrentSite.ServerRelativeUrl;
				serverRelativeUrl = StringUtility.AppendIfNotLastChar(serverRelativeUrl, '/');
				rawUrl = rawUrl.Replace("\\SiteCollection\\", serverRelativeUrl);
			}
			ULS.SendTraceTag(947288681u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PortalSiteMapProvider was asked for specific node: {0}", rawUrl);
			string text = rawUrl;
			int num = text.IndexOf('#');
			if (num != -1)
			{
				text = text.Remove(num);
			}
			num = text.IndexOf('?');
			if (num != -1)
			{
				text = text.Remove(num);
			}
			ICachedArea cachedArea = ObjectFactory.CreateWebFromUrl(text);
			if (cachedArea != null)
			{
				PortalSiteMapNode webNode = cachedArea.GetNavigationNode(this).WebNode;
				if (string.Compare(rawUrl, webNode.Key, StringComparison.OrdinalIgnoreCase) != 0)
				{
					portalSiteMapNode = FindBeneathWebNodeByUrl(rawUrl, webNode);
				}
				if (portalSiteMapNode == null)
				{
					portalSiteMapNode = webNode;
				}
			}
			else
			{
				ICachedPage cachedPage = ObjectFactory.CreatePageFromUrl(text, currentContext);
				if (cachedPage != null)
				{
					portalSiteMapNode = cachedPage.GetNavigationNode(this);
					if (IncludePages == IncludeOption.Never || (IncludePages == IncludeOption.PerWeb && !portalSiteMapNode.WebNode.IncludePages))
					{
						portalSiteMapNode = portalSiteMapNode.WebNode;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947288682u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PortalSiteMapProvider was unable to fetch requested node at URL: {0}, message: {1},\nstack trace: {2}", rawUrl, ex.Message, ex.StackTrace);
			portalSiteMapNode = CreateErrorPortalSiteMapNode(ex, rawUrl);
		}
		return portalSiteMapNode;
	}

	private PortalSiteMapNode FindBeneathWebNodeByUrl(string rawUrl, PortalSiteMapNode node)
	{
		foreach (PortalSiteMapNode childNode in GetChildNodes(node))
		{
			if (string.Compare(rawUrl, childNode.Key, StringComparison.OrdinalIgnoreCase) == 0 || childNode.Type == NodeTypes.Error)
			{
				return childNode;
			}
			if (childNode.Type != NodeTypes.Area)
			{
				PortalSiteMapNode portalSiteMapNode2 = FindBeneathWebNodeByUrl(rawUrl, childNode);
				if (portalSiteMapNode2 != null)
				{
					return portalSiteMapNode2;
				}
			}
		}
		return null;
	}

	public override SiteMapNode FindSiteMapNode(string rawUrl)
	{
		return FindSiteMapNode(rawUrl, CurrentWeb);
	}

	public SiteMapNodeCollection GetCachedListItemsByQuery(PortalWebSiteMapNode webNode, string listName, SPQuery query, SPWeb contextWeb)
	{
		CommonUtilities.ConfirmNotNull(webNode, "webNode");
		ICachedArea cachedArea = webNode.CachedArea;
		SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection();
		if (cachedArea != null)
		{
			List<ICachedObjectWrapper> itemsFetched = new List<ICachedObjectWrapper>();
			List<ICachedListItem> childForListByQuery = cachedArea.GetChildForListByQuery(listName, query, contextWeb, onlyPopulateCache: false, ref itemsFetched);
			PortalSiteMapNode portalSiteMapNode = null;
			foreach (ICachedListItem item in childForListByQuery)
			{
				portalSiteMapNode = item.GetNavigationNode(this, webNode);
				if (portalSiteMapNode.IsAccessibleToUser(contextWeb))
				{
					siteMapNodeCollection.Add(portalSiteMapNode);
				}
			}
		}
		return siteMapNodeCollection;
	}

	public DataTable GetCachedSiteDataQuery(PortalWebSiteMapNode webNode, SPSiteDataQuery query, SPWeb contextWeb)
	{
		CommonUtilities.ConfirmNotNull(webNode, "webNode");
		CommonUtilities.ConfirmNotNull(query, "query");
		CommonUtilities.ConfirmNotNull(contextWeb, "contextWeb");
		return webNode.CachedArea?.GetCrossListQuery(query, contextWeb, onlyPopulateCache: false, useSpQueryOnList: false);
	}

	public PortalListSiteMapNode GetCachedList(PortalWebSiteMapNode webNode, string listName, SPWeb contextWeb)
	{
		CommonUtilities.ConfirmNotNull(webNode, "webNode");
		ICachedArea cachedArea = webNode.CachedArea;
		PortalListSiteMapNode portalListSiteMapNode = null;
		if (cachedArea != null)
		{
			ICachedList childList = cachedArea.GetChildList(listName);
			if (childList != null)
			{
				portalListSiteMapNode = (PortalListSiteMapNode)childList.GetNavigationNode(this, webNode, useCache: false);
				if (!portalListSiteMapNode.IsAccessibleToUser(contextWeb))
				{
					portalListSiteMapNode = null;
				}
			}
		}
		return portalListSiteMapNode;
	}

	protected Dictionary<Guid, bool> GetPermissionCache(SPWeb contextWeb)
	{
		return NavigationHelpers.GetPermissionCache(contextWeb);
	}

	internal bool UserHasRightsToCachedObject(ICachedObject cachedObject, SPWeb currentContext)
	{
		return NavigationHelpers.UserHasRightsToCachedObject(cachedObject, currentContext);
	}

	private ICachedObjectFactory TryGetObjectFactory()
	{
		ICachedObjectFactory result = null;
		ICacheManager cacheManager = CacheManagerFactory.TryGetManager(CurrentSite);
		if (cacheManager != null)
		{
			result = cacheManager.ObjectFactory;
		}
		return result;
	}

	private ICachedObjectFactory GetObjectFactoryIfCached()
	{
		if (CurrentSite == null)
		{
			return null;
		}
		return CacheManagerFactory.TryGetManager(CurrentSite)?.ObjectFactory;
	}

	private SPNavigationNode GetSPNavigationNode(string key)
	{
		SPNavigationNode result = null;
		try
		{
			if (key != null)
			{
				int num = key.IndexOf("?SPNavigationNodeId=", StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					key = key.Substring(checked(num + "?SPNavigationNodeId=".Length));
				}
				int num2 = Convert.ToInt32(key, CultureInfo.InvariantCulture);
				if (num2 >= 0)
				{
					result = CurrentWeb.Navigation.GetNodeById(num2);
				}
			}
		}
		catch
		{
		}
		return result;
	}

	EditableAspMenuState IEditableSiteMapProvider.GetMenuState(string startingNodeKey, int maximumDepth, StringCollection customProperties)
	{
		return GetMenuState(maximumDepth);
	}

	protected EditableAspMenuState GetMenuState(int maximumDepth)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		PortalSiteMapNode portalSiteMapNode = CurrentNode as PortalSiteMapNode;
		if (portalSiteMapNode == null || !portalSiteMapNode.IsAccessibleToUser(CurrentWeb))
		{
			return null;
		}
		if (!SPKillSwitch.IsActivated(InheritNavigationKillSwitch, "3/6/2017", "InheritNavigationKillSwitch") && portalSiteMapNode.WebNode.InheritNavigation)
		{
			ICachedArea cachedArea = portalSiteMapNode.WebNode.CachedArea;
			while (cachedArea.Parent != null && cachedArea.GetNavigationNode(this).WebNode.InheritNavigation)
			{
				cachedArea = cachedArea.Parent as ICachedArea;
			}
			portalSiteMapNode = cachedArea.GetNavigationNode(this);
		}
		string startingNodeKey = portalSiteMapNode.Key;
		if (NavigationType == PortalNavigationType.Current)
		{
			startingNodeKey = 1025.ToString(CultureInfo.InvariantCulture);
		}
		else if (NavigationType == PortalNavigationType.Global || (NavigationType == PortalNavigationType.Combined && !portalSiteMapNode.WebNode.InheritNavigation))
		{
			startingNodeKey = 1002.ToString(CultureInfo.InvariantCulture);
		}
		EditableAspMenuState val = new EditableAspMenuState();
		val.Version = XmlConvert.ToString(DateTime.UtcNow, XmlDateTimeSerializationMode.Utc);
		val.StartingNodeKey = startingNodeKey;
		val.StartingNodeTitle = portalSiteMapNode.Title;
		val.SPSitePrefix = CurrentWeb.Site.ServerRelativeUrl;
		val.SPWebPrefix = CurrentWeb.ServerRelativeUrl;
		val.SimpleUrl = portalSiteMapNode.Url;
		BuildEditableMenuNodeList(val.Nodes, portalSiteMapNode, maximumDepth);
		return val;
	}

	private void BuildEditableMenuNodeList(List<EditableAspMenuNode> list, PortalSiteMapNode parentNode, int maxDepth = int.MaxValue, int depth = 0)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (depth >= maxDepth)
		{
			return;
		}
		SiteMapNodeCollection navigationChildren = parentNode.GetNavigationChildren(NodeTypes.Default);
		foreach (PortalSiteMapNode item in navigationChildren)
		{
			EditableAspMenuNode val = new EditableAspMenuNode();
			val.Key = item.Key;
			val.Title = item.InternalTitle;
			val.SimpleUrl = item.InternalUrl;
			val.IsHidden = !item.IsVisible;
			val.NodeType = (EditableAspMenuNodeType)0;
			NodeTypes type = item.Type;
			if (type == NodeTypes.Area || type == NodeTypes.Page)
			{
				val.DisallowDelete = true;
				val.DisallowEdit = true;
				val.DisallowAddChildren = true;
				val.AllowHide = true;
			}
			if (type == NodeTypes.AuthoredLinkPlain)
			{
				val.DisallowAddChildren = true;
			}
			val.CustomProperties = new Dictionary<string, string>();
			val.CustomProperties.Add("NodeType", item.Type.ToString());
			val.CustomProperties.Add("Description", item.Description);
			val.CustomProperties.Add("Target", item.Target);
			val.CustomProperties.Add("Audience", item.Audience);
			val.CustomProperties.Add("QuickId", item.QuickId);
			NodeTypes nodeTypes = NodeTypes.Heading | NodeTypes.AuthoredLinkPlain;
			nodeTypes |= NodeTypes.Area;
			if ((item.Type & nodeTypes) > NodeTypes.None)
			{
				BuildEditableMenuNodeList(val.Nodes, item, maxDepth, checked(depth + 1));
			}
			list.Add(val);
		}
	}

	void IEditableSiteMapProvider.SaveUpdatedMenuState(EditableAspMenuState newState)
	{
		SaveUpdatedMenuState(newState);
	}

	protected void SaveUpdatedMenuState(EditableAspMenuState newState)
	{
		if (newState == null)
		{
			throw new ArgumentNullException("newState");
		}
		bool useGlobal = false;
		if (string.Equals(newState.StartingNodeKey, 1025.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
		{
			useGlobal = false;
		}
		else if (string.Equals(newState.StartingNodeKey, 1002.ToString(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase))
		{
			useGlobal = true;
		}
		ProcessUpdatedNavigationNodes(newState.Nodes, newState.StartingNodeKey, useGlobal, firstPass: true);
		ProcessUpdatedNavigationNodes(newState.Nodes, newState.StartingNodeKey, useGlobal, firstPass: false);
		CurrentWeb.Update();
		if (HttpContext.Current != null)
		{
			HttpContext.Current.Items["IEditableSiteMapProvider_RequiresDataRefresh"] = true;
		}
	}

	private void ProcessUpdatedNavigationNodes(List<EditableAspMenuNode> nodes, string parentNodeId, bool useGlobal, bool firstPass)
	{
		if (string.IsNullOrEmpty(parentNodeId))
		{
			return;
		}
		SPNavigationNodeCollection val = null;
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(CurrentWeb);
		Dictionary<int, SPNavigationNode> dictionary = new Dictionary<int, SPNavigationNode>();
		SPNavigationNode sPNavigationNode = GetSPNavigationNode(parentNodeId);
		foreach (EditableAspMenuNode node in nodes)
		{
			NodeTypes nodeTypes = NodeTypes.None;
			Guid guid = Guid.Empty;
			string text = null;
			string text2 = null;
			string value = null;
			string value2 = null;
			string value3 = null;
			string value4 = null;
			string name = SPHttpUtility.HtmlDecode(node.Title);
			string text3 = node.SimpleUrl;
			if (string.IsNullOrEmpty(text3.Trim()))
			{
				text3 = string.Empty;
				nodeTypes = NodeTypes.Heading;
			}
			else if (!node.IsDeleted)
			{
				SPNavigationProvider.ValidateUrl(text3);
				nodeTypes = NodeTypes.AuthoredLinkPlain;
			}
			if (node.CustomProperties != null)
			{
				string value5 = null;
				node.CustomProperties.TryGetValue("NodeType", out value5);
				node.CustomProperties.TryGetValue("Description", out value2);
				node.CustomProperties.TryGetValue("Target", out value3);
				node.CustomProperties.TryGetValue("Audience", out value4);
				node.CustomProperties.TryGetValue("QuickId", out value);
				nodeTypes = (NodeTypes)Enum.Parse(typeof(NodeTypes), value5);
			}
			if (!string.IsNullOrEmpty(value))
			{
				string[] array = value.Split(',');
				if (array.Length == 2)
				{
					guid = new Guid(array[0]);
					text2 = array[1];
				}
			}
			SPNavigationNode sPNavigationNode2 = GetSPNavigationNode(string.IsNullOrEmpty(text2) ? node.Key : text2);
			if (!firstPass)
			{
				if (node.IsDeleted && sPNavigationNode2 != null)
				{
					sPNavigationNode2.Delete();
					sPNavigationNode2 = null;
				}
			}
			else if (!node.IsDeleted)
			{
				if (sPNavigationNode == null)
				{
					continue;
				}
				if (sPNavigationNode2 != null)
				{
					dictionary.Add(sPNavigationNode2.Id, sPNavigationNode2);
				}
				val = sPNavigationNode.Children;
				sPNavigationNode2 = SPNavigationSiteMapNode.HandleJavaScriptNavigationNode(guid, string.IsNullOrEmpty(text2) ? (-1) : int.Parse(text2, CultureInfo.InvariantCulture), name, text3, value2, nodeTypes, value3, value4, val, dictionary);
				if (sPNavigationNode2 != null)
				{
					text = (node.Key = sPNavigationNode2.Id.ToString(CultureInfo.InvariantCulture));
				}
				if (node.AllowHide && (nodeTypes & (NodeTypes.Area | NodeTypes.Page)) > NodeTypes.None)
				{
					if (node.IsHidden)
					{
						publishingWeb.Navigation.ExcludeFromNavigation(useGlobal, guid);
					}
					else
					{
						publishingWeb.Navigation.IncludeInNavigation(useGlobal, guid);
					}
				}
			}
			ProcessUpdatedNavigationNodes(node.Nodes, (text != null) ? text : node.Key, useGlobal, firstPass);
		}
	}
}
