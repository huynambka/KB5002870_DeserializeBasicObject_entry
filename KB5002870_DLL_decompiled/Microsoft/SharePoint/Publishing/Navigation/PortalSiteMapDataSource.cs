using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[ParseChildren(ChildrenAsProperties = true, DefaultProperty = "SwitchableProperties")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:PortalSiteMapDataSource runat=\"server\" />")]
public class PortalSiteMapDataSource : SiteMapDataSource
{
	private bool treatStartingNodeAsCurrent = true;

	private NodeTypes trimNonCurrentTypes;

	private NodeTypes trimNonAncestorTypes;

	private NodeTypes trimNonAncestorDescendantTypes;

	private bool enableInheritance = true;

	private PortalSiteMapNode trimmingNode;

	private SwitchableDataSourceBehavior switchableBehavior;

	[Category("Behavior")]
	public bool EnableInheritance
	{
		get
		{
			return enableInheritance;
		}
		set
		{
			enableInheritance = value;
		}
	}

	[Category("Behavior")]
	public bool TreatStartingNodeAsCurrent
	{
		get
		{
			return treatStartingNodeAsCurrent;
		}
		set
		{
			treatStartingNodeAsCurrent = value;
		}
	}

	[Category("Behavior")]
	public NodeTypes TrimNonCurrentTypes
	{
		get
		{
			return trimNonCurrentTypes;
		}
		set
		{
			trimNonCurrentTypes = value;
		}
	}

	[Category("Behavior")]
	public NodeTypes TrimNonAncestorTypes
	{
		get
		{
			return trimNonAncestorTypes;
		}
		set
		{
			trimNonAncestorTypes = value;
		}
	}

	[Category("Behavior")]
	public NodeTypes TrimNonAncestorDescendantTypes
	{
		get
		{
			return trimNonAncestorDescendantTypes;
		}
		set
		{
			trimNonAncestorDescendantTypes = value;
		}
	}

	public PortalSiteMapProvider PortalProvider
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			if (!SPUtility.SafeForDataBinding(Assembly.GetCallingAssembly(), GetType().Assembly, "PortalProvider"))
			{
				return null;
			}
			return SwitchableSiteMapProvider.GetUnderlyingProvider(base.Provider) as PortalSiteMapProvider;
		}
	}

	protected PortalSiteMapNode TrimmingNode
	{
		get
		{
			return trimmingNode;
		}
		set
		{
			trimmingNode = value;
		}
	}

	public Collection<SwitchableProperty> SwitchableProperties => switchableBehavior.SwitchableProperties;

	public string SwitchablePropertiesXml
	{
		get
		{
			return switchableBehavior.SwitchablePropertiesXml;
		}
		set
		{
			switchableBehavior.SwitchablePropertiesXml = value;
		}
	}

	public PortalSiteMapDataSource()
	{
		switchableBehavior = new SwitchableDataSourceBehavior(this);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		switchableBehavior.AssignProperties(base.Provider);
		base.OnInit(e);
		if (PortalProvider == null || !StartFromCurrentNode)
		{
			return;
		}
		PortalSiteMapNode portalSiteMapNode = (PortalSiteMapNode)base.Provider.CurrentNode;
		if (portalSiteMapNode == null)
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("PortalSiteMapDataSource: Determining Starting Node", 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
			(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
		});
		try
		{
			if (portalSiteMapNode.Type != NodeTypes.Area)
			{
				portalSiteMapNode = portalSiteMapNode.WebNode;
			}
			if (!treatStartingNodeAsCurrent)
			{
				trimmingNode = portalSiteMapNode;
			}
			if (EnableInheritance)
			{
				ICachedArea cachedArea = portalSiteMapNode.WebNode.CachedArea;
				while (cachedArea.Parent != null && cachedArea.GetNavigationNode(PortalProvider).WebNode.InheritNavigation)
				{
					cachedArea = cachedArea.Parent as ICachedArea;
				}
				portalSiteMapNode = cachedArea.GetNavigationNode(PortalProvider);
			}
			if (portalSiteMapNode != null)
			{
				if (treatStartingNodeAsCurrent)
				{
					trimmingNode = portalSiteMapNode;
				}
				if (portalSiteMapNode.WebNode.ShowSiblings && portalSiteMapNode.WebNode.CachedArea.Parent != null)
				{
					ICachedArea cachedArea2 = portalSiteMapNode.WebNode.CachedArea.Parent as ICachedArea;
					portalSiteMapNode = cachedArea2.GetNavigationNode(PortalProvider);
				}
				StartFromCurrentNode = false;
				StartingNodeUrl = portalSiteMapNode.Key;
			}
			else
			{
				trimmingNode = null;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override HierarchicalDataSourceView GetHierarchicalView(string viewPath)
	{
		if (PortalProvider == null)
		{
			return base.GetHierarchicalView(viewPath);
		}
		return new PortalHierarchicalDataSourceView(this, (SiteMapHierarchicalDataSourceView)base.GetHierarchicalView(viewPath));
	}

	protected internal virtual void TrimNode(PortalHierarchyData data)
	{
		PortalSiteMapNode portalSiteMapNode = data.PortalSiteMapNode;
		if (data == null || trimmingNode == null || portalSiteMapNode.Type == NodeTypes.Error || (TrimNonCurrentTypes == NodeTypes.None && TrimNonAncestorTypes == NodeTypes.None && TrimNonAncestorDescendantTypes == NodeTypes.None && PortalProvider.NavigationType != PortalNavigationType.Current))
		{
			return;
		}
		PortalSiteMapNode portalSiteMapNode2 = trimmingNode;
		bool flag = portalSiteMapNode.IsDescendantOf(portalSiteMapNode2);
		bool flag2 = (flag ? (!flag) : portalSiteMapNode2.IsDescendantOf(portalSiteMapNode));
		if ((portalSiteMapNode.Type & trimNonCurrentTypes) > NodeTypes.None)
		{
			if (portalSiteMapNode.WebNode.Key != portalSiteMapNode2.Key)
			{
				data.ShowNode = false;
				data.ShowChildren = false;
			}
		}
		else if ((portalSiteMapNode.Type & trimNonAncestorTypes) > NodeTypes.None)
		{
			if (!flag2 && portalSiteMapNode.WebNode.Key != portalSiteMapNode2.Key)
			{
				data.ShowNode = false;
				data.ShowChildren = false;
			}
		}
		else if ((portalSiteMapNode.Type & trimNonAncestorDescendantTypes) > NodeTypes.None && !flag2 && !flag)
		{
			data.ShowNode = false;
			data.ShowChildren = false;
		}
		if (data.ShowNode && portalSiteMapNode2.WebNode.ShowSiblings && !flag2 && !flag)
		{
			if (portalSiteMapNode.ParentNode.Key != portalSiteMapNode2.ParentNode.Key)
			{
				data.ShowNode = false;
				data.ShowChildren = false;
			}
			else if (portalSiteMapNode2.Key != portalSiteMapNode.Key)
			{
				data.ShowNode = true;
				data.ShowChildren = false;
			}
		}
	}
}
