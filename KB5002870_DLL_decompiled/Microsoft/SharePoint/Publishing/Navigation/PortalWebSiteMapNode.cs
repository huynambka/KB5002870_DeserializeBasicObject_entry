using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PortalWebSiteMapNode : CachedObjectSiteMapNode
{
	private object initializationLock = new object();

	private int nodesOwned = 1;

	private bool inheritNavigation;

	private bool showSiblings;

	private bool includeSubSites;

	private bool includePages;

	private int dynamicChildLimit;

	private Dictionary<string, ICachedObject> urlToCachedObjectMap;

	private PortalWebSiteMapNode parentWebNode;

	private Dictionary<Guid, ProxySiteMapNode> idToProxyNodeMap;

	private List<SPNavigationNode[]> nodesToUpgrade;

	private List<SPNavigationNode> nodesToUpdate;

	private List<SPNavigationNode> nodesToDelete;

	private bool fetchedWebs;

	private bool fetchedPages;

	private static string[] pageViewFields = new string[13]
	{
		"CheckoutUser", "PublishingVariationGroupID", "Created", "Modified", "ScopeId", "Comments", "_UIVersionString", "_UIVersion", "Title", "Audience",
		"PublishingExpirationDate", "PublishingStartDate", "PublishingPageLayout"
	};

	public override bool IsVisible
	{
		get
		{
			if (base.PortalProvider.NavigationType != PortalNavigationType.Global && (base.PortalProvider.NavigationType != PortalNavigationType.Combined || ParentWebNode.InheritNavigation))
			{
				return base.CachedObject.IncludeInCurrentNavigation;
			}
			return base.CachedObject.IncludeInGlobalNavigation;
		}
	}

	internal override ProxySiteMapNode ProxyNode
	{
		get
		{
			ProxySiteMapNode value = null;
			PortalWebSiteMapNode portalWebSiteMapNode = ParentWebNode;
			if (portalWebSiteMapNode != null && portalWebSiteMapNode.IdToProxyNodeMap != null)
			{
				portalWebSiteMapNode.IdToProxyNodeMap.TryGetValue(base.CachedObject.UniqueId, out value);
			}
			return value;
		}
	}

	internal ICachedArea CachedArea => (ICachedArea)base.CachedObject;

	public PortalWebSiteMapNode ParentWebNode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!SPUtility.SafeForDataBinding(Assembly.GetCallingAssembly(), GetType().Assembly, "ParentWebNode"))
			{
				return null;
			}
			if (parentWebNode == null)
			{
				ICachedArea cachedArea = (ICachedArea)CachedArea.Parent;
				if (cachedArea != null)
				{
					parentWebNode = (PortalWebSiteMapNode)cachedArea.GetNavigationNode(base.PortalProvider);
				}
			}
			return parentWebNode;
		}
		internal set
		{
			parentWebNode = value;
		}
	}

	public bool IncludeSubSites => includeSubSites;

	public bool IncludePages => includePages;

	public bool InheritNavigation => inheritNavigation;

	public bool ShowSiblings => showSiblings;

	internal Dictionary<Guid, ProxySiteMapNode> IdToProxyNodeMap => idToProxyNodeMap;

	public AutomaticSortingMethod NavigationAutomaticSortingMethod => CachedArea.NavigationAutomaticSortingMethod;

	public OrderingMethod NavigationOrderingMethod => CachedArea.NavigationOrderingMethod;

	public bool NavigationSortAscending => CachedArea.NavigationSortAscending;

	public int CollationLCID
	{
		get
		{
			SPContext current = SPContext.Current;
			if (current != null)
			{
				return checked((int)current.RegionalSettings.CollationLCID);
			}
			return CachedArea.CollationLCID;
		}
	}

	public string ServerRelativeUrl => CachedArea.Url;

	internal bool FetchedWebs => fetchedWebs;

	internal bool FetchedPages => fetchedPages;

	internal PortalWebSiteMapNode(PortalSiteMapProvider provider, ICachedArea cachedArea)
		: base(provider, cachedArea)
	{
		webNode = this;
		if (!string.IsNullOrEmpty(cachedArea.DefaultPageUrl))
		{
			Url = CommonUtilities.ConcatUrls(Url, cachedArea.DefaultPageUrl);
			this["AlternateUrl"] = InternalUrl;
		}
		if (provider.NavigationType == PortalNavigationType.Current)
		{
			inheritNavigation = cachedArea.InheritCurrentNavigation;
			showSiblings = cachedArea.NavigationShowSiblings;
			includeSubSites = cachedArea.CurrentNavigationIncludeSubSites;
			includePages = cachedArea.CurrentNavigationIncludePages;
			dynamicChildLimit = cachedArea.CurrentNavigationDynamicChildLimit;
		}
		else
		{
			inheritNavigation = cachedArea.InheritGlobalNavigation;
			showSiblings = false;
			includeSubSites = cachedArea.GlobalNavigationIncludeSubSites;
			includePages = cachedArea.GlobalNavigationIncludePages;
			dynamicChildLimit = cachedArea.GlobalNavigationDynamicChildLimit;
		}
	}

	public override void SetParentNode(PortalSiteMapNode parent)
	{
		if (parent is PortalWebSiteMapNode portalWebSiteMapNode)
		{
			ParentWebNode = portalWebSiteMapNode;
		}
	}

	public override PortalSiteMapNode GetNavigationParent()
	{
		PortalSiteMapNode result = null;
		if (ParentWebNode != null)
		{
			ProxySiteMapNode proxyNode = ProxyNode;
			result = ((proxyNode == null) ? ParentWebNode : proxyNode.GetNavigationParent());
		}
		return result;
	}

	protected internal override bool PopulateNavigationChildren(NodeTypes includedTypes)
	{
		if (navigationChildren == null || ((includedTypes & NodeTypes.Page) == NodeTypes.Page && !fetchedPages && base.PortalProvider.IncludePages != PortalSiteMapProvider.IncludeOption.Never) || ((includedTypes & NodeTypes.Area) == NodeTypes.Area && !fetchedWebs && base.PortalProvider.IncludeSubSites != PortalSiteMapProvider.IncludeOption.Never))
		{
			lock (initializationLock)
			{
				if (navigationChildren == null || ((includedTypes & NodeTypes.Page) == NodeTypes.Page && !fetchedPages && base.PortalProvider.IncludePages != PortalSiteMapProvider.IncludeOption.Never) || ((includedTypes & NodeTypes.Area) == NodeTypes.Area && !fetchedWebs && base.PortalProvider.IncludeSubSites != PortalSiteMapProvider.IncludeOption.Never))
				{
					PopulateNavigationChildrenInner(includedTypes);
				}
			}
		}
		return true;
	}

	internal void PopulateNavigationChildrenInner(NodeTypes includedTypes)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		ULS.SendTraceTag(1667969378u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Populating navigation children for web: {0}", base.Key);
		SPMonitoredScope val = new SPMonitoredScope("PortalSiteMapNode: Populating navigation children for web: " + base.Key, 20u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		checked
		{
			try
			{
				SPWeb val2 = null;
				PublishingWeb publishingWeb = null;
				try
				{
					bool websFetched = false;
					bool pagesFetched = false;
					val2 = CachedArea.ObjectFactory.OpenWebFromSuperUserSite(CachedArea.WebId);
					publishingWeb = PublishingWeb.GetPublishingWeb(val2);
					bool flag = base.PortalProvider.NavigationType == PortalNavigationType.Global || (base.PortalProvider.NavigationType == PortalNavigationType.Combined && !InheritNavigation);
					SPNavigationNodeCollection val3 = (flag ? publishingWeb.Navigation.GlobalNavigationNodes : publishingWeb.Navigation.CurrentNavigationNodes);
					if (val3 == null && val2.WebTemplateId != -1)
					{
						ULS.SendTraceTag(947156591u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Unable to retrieve {0} SPNavigationNodeCollection from Web at: {1}. The SPNavigation store is likely corrupt.", flag ? "TopNavigationBar" : "QuickLaunch", Url);
					}
					idToProxyNodeMap = new Dictionary<Guid, ProxySiteMapNode>();
					nodesToUpgrade = new List<SPNavigationNode[]>();
					nodesToUpdate = new List<SPNavigationNode>();
					nodesToDelete = new List<SPNavigationNode>();
					urlToCachedObjectMap = new Dictionary<string, ICachedObject>();
					FetchDynamicItems(publishingWeb, includedTypes, out websFetched, out pagesFetched);
					List<PortalSiteMapNode> list = new List<PortalSiteMapNode>((val3 != null) ? ((SPBaseCollection)val3).Count : 0);
					if (val3 != null)
					{
						SPNavigationNode previousSibling = null;
						PortalSiteMapNode portalSiteMapNode = null;
						foreach (SPNavigationNode item in (SPBaseCollection)val3)
						{
							SPNavigationNode val4 = item;
							portalSiteMapNode = ProcessSPNavigationNode(val4, previousSibling, this);
							if (portalSiteMapNode != null)
							{
								portalSiteMapNode.PopulateNavigationChildren(includedTypes);
								list.Add(portalSiteMapNode);
							}
							previousSibling = val4;
						}
					}
					ProxySiteMapNode proxySiteMapNode = null;
					foreach (ICachedObject value in urlToCachedObjectMap.Values)
					{
						proxySiteMapNode = new ProxySiteMapNode(this, null, this, value);
						idToProxyNodeMap[value.UniqueId] = proxySiteMapNode;
						list.Add(proxySiteMapNode);
						nodesOwned++;
					}
					UpdateNavigationNodes(publishingWeb);
					urlToCachedObjectMap = null;
					nodesToUpgrade = null;
					nodesToDelete = null;
					SiteMapNodeCollection siteMapNodeCollection = base.PortalProvider.CreateAdditionalSiteMapNodes(this);
					if (siteMapNodeCollection != null)
					{
						foreach (SiteMapNode item2 in siteMapNodeCollection)
						{
							if (item2 is PortalSiteMapNode portalSiteMapNode2)
							{
								if (portalSiteMapNode2 is ProxySiteMapNode proxySiteMapNode2)
								{
									idToProxyNodeMap[proxySiteMapNode2.ObjId] = proxySiteMapNode2;
								}
								list.Add(portalSiteMapNode2);
								nodesOwned++;
							}
						}
					}
					if (NavigationOrderingMethod != OrderingMethod.Manual)
					{
						NavigationComparer navigationComparer = GetNavigationComparer();
						navigationComparer.SortNavigationNodes(list);
					}
					navigationChildren = new SiteMapNodeCollection(list.ToArray());
					fetchedWebs = websFetched;
					fetchedPages = pagesFetched;
					CachedArea.AdjustEstimatedSize(nodesOwned * 750, updateCacheTotal: true);
				}
				finally
				{
					CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val2);
					CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val2.Site);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private void FetchDynamicItems(PublishingWeb pubWeb, NodeTypes includedTypes, out bool websFetched, out bool pagesFetched)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		if (urlToCachedObjectMap == null)
		{
			websFetched = false;
			pagesFetched = false;
			return;
		}
		int num = base.PortalProvider.DynamicChildLimit;
		if (num == 0)
		{
			num = dynamicChildLimit;
		}
		if (base.PortalProvider.IncludeSubSites != PortalSiteMapProvider.IncludeOption.Never && ((includedTypes & NodeTypes.Area) == NodeTypes.Area || fetchedWebs))
		{
			websFetched = true;
			SPWebCollection subwebsForCurrentUser = pubWeb.Web.GetSubwebsForCurrentUser();
			foreach (SPWebInfo item in subwebsForCurrentUser.WebsInfo)
			{
				if (!item.IsAppWeb)
				{
					ICachedArea cachedArea = CachedArea.ObjectFactory.CreateWebFromUrl(item.ServerRelativeUrl, item.Id);
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.StructuredNavigationPerformance))
					{
						cachedArea.SetParent(CachedArea);
					}
					if (cachedArea != null)
					{
						urlToCachedObjectMap[cachedArea.ID] = cachedArea;
					}
					if (num > 0 && urlToCachedObjectMap.Count >= num)
					{
						break;
					}
				}
			}
		}
		else
		{
			websFetched = false;
		}
		if (base.PortalProvider.IncludePages != PortalSiteMapProvider.IncludeOption.Never && ((includedTypes & NodeTypes.Page) == NodeTypes.Page || fetchedPages))
		{
			pagesFetched = true;
			if (!PublishingWeb.ReturnIsPublishingWebProperty(pubWeb.Web) || (num != 0 && urlToCachedObjectMap.Count >= num))
			{
				return;
			}
			SPQuery val = new SPQuery();
			val.RowLimit = checked((uint)((num != 0) ? (num + 1) : 0));
			val.IncludePermissions = true;
			StringBuilder stringBuilder = new StringBuilder();
			SPFieldCollection fields = pubWeb.PagesList.Fields;
			string[] array = pageViewFields;
			foreach (string text in array)
			{
				if (fields.ContainsField(text))
				{
					stringBuilder.Append("<FieldRef Name=\"" + text + "\"/>");
				}
			}
			stringBuilder.Append("<FieldRef Name=\"Level\" />");
			val.ViewFields = stringBuilder.ToString();
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("<Where>");
			QueryBuilderHelper.AddExcludeFolderToQuery(stringBuilder2);
			stringBuilder2.Append("</Where>");
			if (NavigationOrderingMethod != OrderingMethod.Manual)
			{
				if (NavigationAutomaticSortingMethod == AutomaticSortingMethod.Title)
				{
					stringBuilder2.AppendFormat("<OrderBy><FieldRef Name=\"Title\" Ascending=\"{0}\" /></OrderBy>", NavigationSortAscending);
				}
				else if (NavigationAutomaticSortingMethod == AutomaticSortingMethod.CreatedDate)
				{
					stringBuilder2.AppendFormat("<OrderBy><FieldRef Name=\"Created\" Ascending=\"{0}\" /><FieldRef Name=\"Title\" /></OrderBy>", NavigationSortAscending);
				}
				else if (NavigationAutomaticSortingMethod == AutomaticSortingMethod.LastModifiedDate)
				{
					stringBuilder2.AppendFormat("<OrderBy><FieldRef Name=\"Modified\" Ascending=\"{0}\" /><FieldRef Name=\"Title\" /></OrderBy>", NavigationSortAscending);
				}
			}
			val.Query = stringBuilder2.ToString();
			List<ICachedObjectWrapper> itemsFetched = new List<ICachedObjectWrapper>();
			ICachedList childListByUrl = CachedArea.GetChildListByUrl(CachedArea.PagesListName);
			if (childListByUrl == null)
			{
				return;
			}
			List<ICachedListItem> childForListByQuery = CachedArea.GetChildForListByQuery(childListByUrl.TitleResource.GetValueForUICulture(null), val, pubWeb.Web, onlyPopulateCache: false, ref itemsFetched, skipIfThrottled: true);
			if (childForListByQuery == null)
			{
				return;
			}
			{
				foreach (ICachedListItem item2 in childForListByQuery)
				{
					if (item2 is ICachedPage && !(item2 as ICachedPage).IsDefaultPage)
					{
						urlToCachedObjectMap[item2.ID] = item2;
					}
					if (num > 0 && urlToCachedObjectMap.Count >= num)
					{
						break;
					}
				}
				return;
			}
		}
		pagesFetched = false;
	}

	private void UpdateNavigationNodes(PublishingWeb publishingWeb)
	{
		if (nodesToUpgrade.Count <= 0 && nodesToUpdate.Count <= 0 && nodesToDelete.Count <= 0)
		{
			return;
		}
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(publishingWeb.Web, delegate
		{
			foreach (SPNavigationNode item in nodesToUpdate)
			{
				item.Update();
			}
			foreach (SPNavigationNode[] item2 in nodesToUpgrade)
			{
				SPNavigationSiteMapNode.UpgradeDraftSPNavigationNode(item2[0], item2[1]);
			}
			foreach (SPNavigationNode item3 in nodesToDelete)
			{
				item3.Delete();
			}
			publishingWeb.Update();
		});
	}

	public PortalSiteMapNode ProcessSPNavigationNode(SPNavigationNode node, SPNavigationNode previousSibling, PortalSiteMapNode parentNode)
	{
		CommonUtilities.ConfirmNotNull(node, "node");
		CommonUtilities.ConfirmNotNull(node.Url, "node.Url");
		CommonUtilities.ConfirmNotNull(node.Properties, "node.Properties");
		CommonUtilities.ConfirmNotNull(node.Navigation, "node.Navigation");
		CommonUtilities.ConfirmNotNull(node.Navigation.Web, "node.Navigation.Web");
		if (urlToCachedObjectMap == null)
		{
			return null;
		}
		if (base.PortalProvider == null)
		{
			ULS.SendTraceTag(7709980u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PortalProvider is null, something went wrong");
			return null;
		}
		if ((base.PortalProvider.NavigationType != PortalNavigationType.Current || (base.PortalProvider.CurrentWeb != null && base.PortalProvider.CurrentWeb.UIVersion < 15)) && !node.IsExternal && !node.Properties.ContainsKey("NodeType") && (string.Compare(node.Url, CommonUtilities.ConcatUrls(CachedArea.Url, CachedArea.DefaultPageUrl), StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(node.Url, CachedArea.Url, StringComparison.OrdinalIgnoreCase) == 0))
		{
			return null;
		}
		string text = null;
		if (node.Properties.ContainsKey("DocumentReference"))
		{
			string text2 = node.Properties["DocumentReference"] as string;
			if (!string.IsNullOrEmpty(text2))
			{
				string[] array = text2.Split(',');
				if (array.Length == 2)
				{
					Guid webId = new Guid(array[0]);
					Guid guid = new Guid(array[1]);
					SPWeb val = null;
					SPFile val2 = null;
					bool catchAccessDeniedException = SPContext.Current.Site.CatchAccessDeniedException;
					try
					{
						SPContext.Current.Site.CatchAccessDeniedException = false;
						try
						{
							val = base.WebNode.CachedArea.ObjectFactory.OpenWebFromSuperUserSite(webId);
						}
						catch (FileNotFoundException)
						{
							try
							{
								val = base.WebNode.CachedArea.ObjectFactory.OpenWebFromSuperUserSite(node.Url);
								node.Properties["DocumentReference"] = SPNavigationSiteMapNode.CreateDocumentReferenceString(val.ID.ToString(), array[1]);
								nodesToUpdate.Add(node);
							}
							catch (FileNotFoundException)
							{
								val = null;
							}
						}
						if (val != null)
						{
							val2 = val.GetFile(guid);
						}
						try
						{
							if (val != null && val2 != null && val2.Exists)
							{
								text = val2.ServerRelativeUrl;
								if (string.Compare(node.Url, text, StringComparison.OrdinalIgnoreCase) != 0)
								{
									node.Url = text;
									nodesToUpdate.Add(node);
								}
								if (val2.Item != null && val2.Item.HasPublishedVersion)
								{
									nodesToUpgrade.Add((SPNavigationNode[])(object)new SPNavigationNode[2] { node, previousSibling });
								}
							}
							else if (!SPContext.Current.Site.ReadOnly)
							{
								ULS.SendTraceTag(845376305u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Broken link, item with WebId: {0} and DocId: {1} no longer available. This item used to reside at URL: {2}", webId.ToString(), guid.ToString(), node.Url);
								if (nodesToUpdate.Contains(node))
								{
									nodesToUpdate.Remove(node);
								}
								nodesToDelete.Add(node);
								node = null;
							}
							else
							{
								ULS.SendTraceTag(820182u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Access was denied to the object when trying to check for nav node existance.  Most likely due to Read Only database.");
								node = null;
							}
						}
						catch (UnauthorizedAccessException)
						{
							ULS.SendTraceTag(820183u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Access was denied to the object when trying to check for nav node existance.  Most likely due to Read Only database.");
							node = null;
						}
					}
					catch (NullReferenceException ex4)
					{
						ULS.SendTraceTag(7709981u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, ex4.Message);
					}
					finally
					{
						SPContext.Current.Site.CatchAccessDeniedException = catchAccessDeniedException;
						if (val != null)
						{
							CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(val.Site);
							CachedObjectFactoryUtils.DisposeOfWebIfNecessary(val);
						}
					}
				}
			}
		}
		PortalSiteMapNode portalSiteMapNode = null;
		if (node != null)
		{
			if (node.Properties.ContainsKey("NodeType"))
			{
				NodeTypes nodeTypes = NodeTypes.None;
				nodeTypes = (NodeTypes)Enum.Parse(typeof(NodeTypes), (string)node.Properties["NodeType"]);
				if ((nodeTypes & (NodeTypes.Area | NodeTypes.Page)) <= NodeTypes.None)
				{
					portalSiteMapNode = (((nodeTypes & NodeTypes.Custom) <= NodeTypes.None) ? SPNavigationSiteMapNode.CreateSPNavigationSiteMapNode(this, node, parentNode) : base.PortalProvider.CreateCustomSiteMapNode(this, node, parentNode));
				}
				else if ((nodeTypes == NodeTypes.Area && base.PortalProvider.IncludeSubSites != PortalSiteMapProvider.IncludeOption.Never) || (nodeTypes == NodeTypes.Page && base.PortalProvider.IncludePages != PortalSiteMapProvider.IncludeOption.Never))
				{
					if (text == null)
					{
						text = node.Url;
					}
					text = text.ToUpperInvariant();
					if (urlToCachedObjectMap.ContainsKey(text))
					{
						ICachedObject cachedObject = urlToCachedObjectMap[text];
						ProxySiteMapNode proxySiteMapNode = new ProxySiteMapNode(this, node, parentNode, cachedObject);
						IdToProxyNodeMap[cachedObject.UniqueId] = proxySiteMapNode;
						urlToCachedObjectMap.Remove(text);
						portalSiteMapNode = proxySiteMapNode;
					}
					else if (parentNode != webNode)
					{
						ProxySiteMapNode proxySiteMapNode2 = new ProxySiteMapNode(this, node, parentNode, text, nodeTypes);
						portalSiteMapNode = proxySiteMapNode2;
					}
				}
			}
			else
			{
				portalSiteMapNode = SPNavigationSiteMapNode.CreateSPNavigationSiteMapNode(this, node, parentNode);
			}
		}
		checked
		{
			if (portalSiteMapNode != null)
			{
				nodesOwned++;
			}
			return portalSiteMapNode;
		}
	}

	public NavigationComparer GetNavigationComparer()
	{
		return new NavigationComparer(NavigationOrderingMethod, NavigationAutomaticSortingMethod, NavigationSortAscending, CollationLCID);
	}

	public bool TryGetProperty(object key, out object value)
	{
		if (!CachedArea.Properties.ContainsKey(key))
		{
			value = null;
			return false;
		}
		value = CachedArea.Properties[key];
		return true;
	}

	public object GetProperty(object key)
	{
		object result = null;
		if (CachedArea.Properties.ContainsKey(key))
		{
			result = CachedArea.Properties[key];
		}
		return result;
	}
}
