using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CachedObjectSiteMapNode : PortalSiteMapNode
{
	private ICachedObject cachedObject;

	protected Guid uniqueId;

	public override string Title
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if (!base.PortalProvider.EncodeOutput)
			{
				return cachedObject.Title;
			}
			return SPHttpUtility.HtmlEncode(cachedObject.Title);
		}
	}

	public override string InternalTitle
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return cachedObject.Title;
		}
	}

	public override string Description
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return cachedObject.Description;
		}
	}

	internal ICachedObject CachedObject => cachedObject;

	public override string Audience => CachedObject.Audience;

	public override DateTime LastModifiedDate
	{
		get
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.StructuredNavigationPerformance) && lastModifiedDate == DateTime.MinValue)
			{
				lastModifiedDate = cachedObject.LastModifiedDate;
			}
			return base.LastModifiedDate;
		}
	}

	public override bool IsVisible
	{
		get
		{
			if (base.PortalProvider.NavigationType != PortalNavigationType.Global && (base.PortalProvider.NavigationType != PortalNavigationType.Combined || base.WebNode.InheritNavigation))
			{
				return CachedObject.IncludeInCurrentNavigation;
			}
			return CachedObject.IncludeInGlobalNavigation;
		}
	}

	internal virtual ProxySiteMapNode ProxyNode
	{
		get
		{
			ProxySiteMapNode value = null;
			if (base.WebNode.IdToProxyNodeMap != null)
			{
				base.WebNode.IdToProxyNodeMap.TryGetValue(CachedObject.UniqueId, out value);
			}
			return value;
		}
	}

	internal override string QuickId
	{
		get
		{
			ProxySiteMapNode proxyNode = ProxyNode;
			if (proxyNode != null)
			{
				return string.Concat(UniqueId, ",", proxyNode.NodeId);
			}
			return base.QuickId;
		}
	}

	public Guid UniqueId => uniqueId;

	internal CachedObjectSiteMapNode(PortalWebSiteMapNode webNode, ICachedObject cachedObject)
		: base(webNode, webNode.PortalProvider.RequireUniqueKeysForNodes ? cachedObject.ID : cachedObject.Url, cachedObject.Type, cachedObject.Url, cachedObject.Title, cachedObject.Description)
	{
		this.cachedObject = cachedObject;
		internalUrl = cachedObject.Url;
		createdDate = cachedObject.CreatedDate;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.StructuredNavigationPerformance))
		{
			lastModifiedDate = DateTime.MinValue;
		}
		else
		{
			lastModifiedDate = cachedObject.LastModifiedDate;
		}
		uniqueId = cachedObject.UniqueId;
	}

	internal CachedObjectSiteMapNode(PortalSiteMapProvider provider, ICachedArea cachedArea)
		: base(provider, null, cachedArea.ID, cachedArea.Type, cachedArea.Url, string.Empty, string.Empty)
	{
		cachedObject = cachedArea;
		internalUrl = cachedArea.Url;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.StructuredNavigationPerformance))
		{
			lastModifiedDate = DateTime.MinValue;
		}
		else
		{
			lastModifiedDate = cachedArea.LastModifiedDate;
		}
		createdDate = cachedArea.CreatedDate;
		uniqueId = cachedArea.UniqueId;
	}

	public override bool IsAccessibleToUser(SPWeb contextWeb)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("CachedObjectSiteMapNode: IsAccessibleToUser", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			return base.PortalProvider.UserHasRightsToCachedObject(CachedObject, contextWeb);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override PortalSiteMapNode GetNavigationParent()
	{
		PortalSiteMapNode portalSiteMapNode = null;
		ProxySiteMapNode proxyNode = ProxyNode;
		if (proxyNode != null)
		{
			return proxyNode.GetNavigationParent();
		}
		return base.WebNode;
	}

	protected internal override bool PopulateNavigationChildren(NodeTypes includeTypes)
	{
		navigationChildren = PortalSiteMapProvider.EmptyCollection;
		return true;
	}
}
