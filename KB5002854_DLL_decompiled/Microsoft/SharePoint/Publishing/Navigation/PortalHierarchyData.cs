using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PortalHierarchyData : IHierarchyData, INavigateUIData
{
	private PortalSiteMapDataSource owner;

	private PortalHierarchyData parent;

	private PortalSiteMapNode inner;

	private PortalHierarchicalEnumerable children;

	private bool showNode = true;

	private bool showChildren = true;

	public PortalSiteMapNode PortalSiteMapNode => inner;

	public bool ShowNode
	{
		get
		{
			return showNode;
		}
		set
		{
			showNode = value;
		}
	}

	public bool ShowChildren
	{
		get
		{
			return showChildren;
		}
		set
		{
			showChildren = value;
		}
	}

	bool IHierarchyData.HasChildren
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if (!showChildren)
			{
				return false;
			}
			return ((IHierarchyData)inner).HasChildren;
		}
	}

	object IHierarchyData.Item
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ((IHierarchyData)inner).Item;
		}
	}

	string IHierarchyData.Path
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ((IHierarchyData)inner).Path;
		}
	}

	string IHierarchyData.Type
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return ((IHierarchyData)inner).Type;
		}
	}

	string INavigateUIData.Name
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return inner.Title;
		}
	}

	string INavigateUIData.Description
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return inner.Description;
		}
	}

	string INavigateUIData.NavigateUrl
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return inner.Url;
		}
	}

	string INavigateUIData.Value
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return inner.Title;
		}
	}

	public PortalHierarchyData(PortalSiteMapDataSource owner, PortalHierarchyData parent, PortalSiteMapNode inner)
	{
		this.owner = owner;
		this.parent = parent;
		this.inner = inner;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	IHierarchicalEnumerable IHierarchyData.GetChildren()
	{
		if (children == null)
		{
			children = new PortalHierarchicalEnumerable(owner, this, null);
		}
		return children;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	IHierarchyData IHierarchyData.GetParent()
	{
		return parent;
	}
}
