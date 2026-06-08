using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseTableOfContentsDataSource : LevelHierarchyDataSource
{
	protected SiteMapProvider Provider { get; private set; }

	protected BaseTableOfContentsDataSourceView TocView => GetHierarchicalView(null) as BaseTableOfContentsDataSourceView;

	public string AnchorWeb
	{
		get
		{
			return TocView.AnchorWeb;
		}
		set
		{
			TocView.AnchorWeb = value;
		}
	}

	public bool IncludeContentFromStartingLocation
	{
		get
		{
			return TocView.IncludeContentFromStartingLocation;
		}
		set
		{
			TocView.IncludeContentFromStartingLocation = value;
		}
	}

	protected BaseTableOfContentsDataSource(SiteMapProvider provider)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		Provider = provider;
	}
}
