using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PortalSiteMapNode : SiteMapNode
{
	internal const int TopNavigationNodeId = 1002;

	internal const int QuickLaunchNodeId = 1025;

	internal const string NodeTypeKey = "NodeType";

	internal const string TargetKey = "Target";

	internal const string AudienceKey = "Audience";

	internal const string CreatedDateKey = "CreatedDate";

	internal const string LastModifiedDateKey = "LastModifiedDate";

	internal const string QuickIdKey = "QuickId";

	internal const string UpdatingNodeKey = "UpdatingNode";

	internal const string STS3TemplateName = "STS#3";

	protected NodeTypes type;

	protected string internalUrl;

	protected string internalTitle;

	protected DateTime createdDate;

	protected DateTime lastModifiedDate;

	protected string audience;

	private object descendantCacheLock = new object();

	private Dictionary<string, bool> descendantCache = new Dictionary<string, bool>();

	private static Guid newsLinkKillSwitch = new Guid("BB71F236-9CF6-48A6-A474-E17894A92045");

	protected PortalWebSiteMapNode webNode;

	protected SiteMapNodeCollection navigationChildren;

	public PortalSiteMapProvider PortalProvider
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!SPUtility.SafeForDataBinding(Assembly.GetCallingAssembly(), GetType().Assembly, "PortalProvider"))
			{
				return null;
			}
			return base.Provider as PortalSiteMapProvider;
		}
	}

	public PortalWebSiteMapNode WebNode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!SPUtility.SafeForDataBinding(Assembly.GetCallingAssembly(), GetType().Assembly, "WebNode"))
			{
				return null;
			}
			return webNode;
		}
	}

	public virtual Guid WebId => webNode.UniqueId;

	internal virtual string QuickId => null;

	public NodeTypes Type => type;

	public string Target => this["Target"];

	public virtual string Audience => audience;

	public virtual DateTime CreatedDate => createdDate;

	public virtual DateTime LastModifiedDate => lastModifiedDate;

	public virtual bool IsVisible => true;

	public virtual string InternalTitle => internalTitle;

	public virtual string InternalUrl => internalUrl;

	public override bool HasChildNodes
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if ((Type & (NodeTypes.Area | NodeTypes.Heading | NodeTypes.Custom)) > NodeTypes.None)
			{
				return true;
			}
			return false;
		}
	}

	public PortalSiteMapNode(PortalWebSiteMapNode webNode, string key, NodeTypes type, string url, string title, string description)
		: this(webNode?.PortalProvider, webNode, key, type, url, title, description)
	{
	}

	internal PortalSiteMapNode(PortalSiteMapProvider provider, PortalWebSiteMapNode webNode, string key, NodeTypes type, string url, string title, string description)
		: base(provider, key, url, provider.EncodeOutput ? SPHttpUtility.HtmlEncode(title) : title, description)
	{
		this.webNode = webNode;
		internalUrl = url;
		internalTitle = title;
		this.type = type;
	}

	internal PortalSiteMapNode(PortalSiteMapProvider provider, string id, string title, string type, string created, string modified)
		: base(provider, id, string.Empty, title)
	{
		this.type = (NodeTypes)Enum.Parse(typeof(NodeTypes), type);
		createdDate = DateTime.Parse(created, CultureInfo.InvariantCulture);
		lastModifiedDate = DateTime.Parse(modified, CultureInfo.InvariantCulture);
	}

	public virtual bool IsAccessibleToUser(SPWeb contextWeb)
	{
		return true;
	}

	public virtual PortalSiteMapNode GetNavigationParent()
	{
		return WebNode;
	}

	public virtual void SetParentNode(PortalSiteMapNode parent)
	{
	}

	public virtual SiteMapNodeCollection GetNavigationChildren(NodeTypes includedHiddenTypes)
	{
		NodeTypes nodeTypes = NodeTypes.None;
		PortalSiteMapProvider portalProvider = PortalProvider;
		if (portalProvider != null && WebNode != null)
		{
			if (portalProvider.IncludeSubSites == PortalSiteMapProvider.IncludeOption.Always || (portalProvider.IncludeSubSites == PortalSiteMapProvider.IncludeOption.PerWeb && WebNode.IncludeSubSites))
			{
				nodeTypes |= NodeTypes.Area;
			}
			if (portalProvider.IncludePages == PortalSiteMapProvider.IncludeOption.Always || (portalProvider.IncludePages == PortalSiteMapProvider.IncludeOption.PerWeb && WebNode.IncludePages))
			{
				nodeTypes |= NodeTypes.Page;
			}
			if (portalProvider.IncludeHeadings)
			{
				nodeTypes |= NodeTypes.Heading;
			}
			if (portalProvider.IncludeAuthoredLinks)
			{
				nodeTypes |= NodeTypes.AuthoredLink;
			}
		}
		return GetNavigationChildren(nodeTypes, includedHiddenTypes, OrderingMethod.Manual, AutomaticSortingMethod.Title, ascending: true, -1);
	}

	public virtual SiteMapNodeCollection GetNavigationChildren(NodeTypes includedTypes, NodeTypes includedHiddenTypes, OrderingMethod ordering, AutomaticSortingMethod method, bool ascending, int lcid)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PortalSiteMapNode: GetNavigationChildren", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			return GetNavigationChildren(includedTypes, includedHiddenTypes, trimmingEnabled: true, ordering, method, ascending, lcid);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal SiteMapNodeCollection GetNavigationChildren(NodeTypes includedTypes, NodeTypes includedHiddenTypes, bool trimmingEnabled, OrderingMethod ordering, AutomaticSortingMethod method, bool ascending, int lcid)
	{
		SiteNavigationSettings siteNavigationSettings = SiteNavigationSettings.GetSiteNavigationSettings(PortalProvider.CurrentSite);
		if (!siteNavigationSettings.NavigationEnabled)
		{
			return PortalSiteMapProvider.EmptyCollection;
		}
		if (!PopulateNavigationChildren(includedTypes))
		{
			return PortalSiteMapProvider.EmptyCollection;
		}
		AudienceLoader audienceLoader = null;
		if (PortalProvider.EnableAudienceTargeting && siteNavigationSettings.AudienceTargetingEnabled && trimmingEnabled)
		{
			audienceLoader = AudienceLoader.GetAudienceLoader();
		}
		bool flattenHeadings = PortalProvider.FlattenHeadings;
		List<PortalSiteMapNode> list = new List<PortalSiteMapNode>(navigationChildren.Count / 2);
		PortalSiteMapNode portalSiteMapNode = (PortalSiteMapNode)base.Provider.CurrentNode;
		PortalWebSiteMapNode portalWebSiteMapNode = portalSiteMapNode.WebNode;
		bool flag = ((portalWebSiteMapNode.ShowSiblings && base.Key == portalWebSiteMapNode.ParentNode.Key) ? true : false);
		foreach (PortalSiteMapNode navigationChild in navigationChildren)
		{
			PortalSiteMapNode portalSiteMapNode3 = null;
			portalSiteMapNode3 = ((!(navigationChild is ProxySiteMapNode proxySiteMapNode)) ? navigationChild : proxySiteMapNode.ReferencedNode);
			if (portalSiteMapNode3 == null)
			{
				continue;
			}
			bool flag2 = (includedTypes & portalSiteMapNode3.Type) > NodeTypes.None && ((includedHiddenTypes & portalSiteMapNode3.Type) > NodeTypes.None || PortalSiteMapProvider.EditableSiteMapProviderEditMode || portalSiteMapNode3.IsVisible) && (!PortalProvider.SecurityTrimmingEnabled || !siteNavigationSettings.SecurityTrimmingEnabled || !trimmingEnabled || portalSiteMapNode3.IsAccessibleToUser(PortalProvider.CurrentWeb)) && (audienceLoader == null || AudienceManager.IsCurrentUserInAudienceOf(audienceLoader, portalSiteMapNode3.Audience, showUntargetedAudience: true));
			if (!SPKillSwitch.IsActivated(newsLinkKillSwitch, "07/05/2017", "News link"))
			{
				flag2 = ((flag2 && IsNewsNode(portalSiteMapNode3.InternalUrl)) ? ShouldNewsNodeBeAdded() : flag2);
			}
			bool flag3 = portalSiteMapNode3.Key == portalWebSiteMapNode.Key;
			if (!flag2 && (!flag || !flag3))
			{
				continue;
			}
			flag = flag && !flag3;
			if (flattenHeadings && portalSiteMapNode3.Type == NodeTypes.Heading)
			{
				SiteMapNodeCollection siteMapNodeCollection = portalSiteMapNode3.GetNavigationChildren(includedTypes, includedHiddenTypes, ordering, method, ascending, lcid);
				foreach (PortalSiteMapNode item in siteMapNodeCollection)
				{
					list.Add(item);
				}
			}
			else
			{
				list.Add(portalSiteMapNode3);
			}
		}
		if (flag)
		{
			list.Add(portalWebSiteMapNode);
		}
		if (ordering != OrderingMethod.Manual)
		{
			NavigationComparer navigationComparer = new NavigationComparer(ordering, method, ascending, lcid);
			navigationComparer.SortNavigationNodes(list);
		}
		return new SiteMapNodeCollection(list.ToArray());
	}

	protected internal virtual bool PopulateNavigationChildren(NodeTypes includedTypes)
	{
		return false;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override bool IsDescendantOf(SiteMapNode node)
	{
		bool value = false;
		try
		{
			if (node is PortalSiteMapNode portalSiteMapNode && !descendantCache.TryGetValue(portalSiteMapNode.Key, out value))
			{
				lock (descendantCacheLock)
				{
					if (!descendantCache.TryGetValue(portalSiteMapNode.Key, out value))
					{
						PortalSiteMapNode portalSiteMapNode2 = (PortalSiteMapNode)ParentNode;
						value = portalSiteMapNode2 != null && (portalSiteMapNode.Key == portalSiteMapNode2.Key || portalSiteMapNode2.IsDescendantOf(node));
						descendantCache.Add(portalSiteMapNode.Key, value);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947156588u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Something went wrong trying to fetch/record descendant relationship between: {0} and: {1}. Error: {2}", Url, node.Url, ex.Message);
			throw;
		}
		return value;
	}

	private static bool IsNewsNode(string url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return false;
		}
		return url.EndsWith("_layouts/15/News.aspx", StringComparison.OrdinalIgnoreCase);
	}

	private static bool ShouldNewsNodeBeAdded()
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ClientSideTeamNews))
		{
			if (SPContext.Current.Web.WebTemplateId == 68)
			{
				return true;
			}
			string text = SPContext.Current.Web.WebTemplate + "#" + SPContext.Current.Web.Configuration.ToString(CultureInfo.InvariantCulture);
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexTeamNewsLeftNav))
			{
				if (SPContext.Current.Web.WebTemplateId != 64)
				{
					return text == "STS#3";
				}
				return true;
			}
			return false;
		}
		return false;
	}
}
