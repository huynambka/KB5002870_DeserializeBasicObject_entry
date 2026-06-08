using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TableOfContentsDataSource : BaseTableOfContentsDataSource
{
	private TableOfContentsDataSourceView view;

	private new TableOfContentsDataSourceView TocView => GetHierarchicalView(null) as TableOfContentsDataSourceView;

	public bool IncludeHiddenPages
	{
		get
		{
			return TocView.IncludeHiddenPages;
		}
		set
		{
			TocView.IncludeHiddenPages = value;
		}
	}

	public bool IncludeHiddenWebs
	{
		get
		{
			return TocView.IncludeHiddenWebs;
		}
		set
		{
			TocView.IncludeHiddenWebs = value;
		}
	}

	public bool ShowPages
	{
		get
		{
			return TocView.ShowPages;
		}
		set
		{
			TocView.ShowPages = value;
		}
	}

	public TableOfContentsWebPart.NavigationSortOption SortWebsBy
	{
		get
		{
			return TocView.SortWebsBy;
		}
		set
		{
			TocView.SortWebsBy = value;
		}
	}

	public TableOfContentsWebPart.SortDirection SortWebsByDirection
	{
		get
		{
			return TocView.SortWebsByDirection;
		}
		set
		{
			TocView.SortWebsByDirection = value;
		}
	}

	public TableOfContentsWebPart.NavigationSortOption SortPagesBy
	{
		get
		{
			return TocView.SortPagesBy;
		}
		set
		{
			TocView.SortPagesBy = value;
		}
	}

	public TableOfContentsWebPart.SortDirection SortPagesByDirection
	{
		get
		{
			return TocView.SortPagesByDirection;
		}
		set
		{
			TocView.SortPagesByDirection = value;
		}
	}

	public TableOfContentsDataSource(PortalSiteMapProvider provider)
		: base(provider)
	{
	}

	public TableOfContentsDataSource()
		: base(PortalSiteMapProvider.CurrentNavSiteMapProvider)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override HierarchicalDataSourceView GetHierarchicalView(string viewPath)
	{
		return view ?? (view = new TableOfContentsDataSourceView((PortalSiteMapProvider)base.Provider));
	}
}
