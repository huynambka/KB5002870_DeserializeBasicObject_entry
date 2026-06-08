using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:TableOfContentsWebPart")]
public class TableOfContentsWebPart : LevelHierarchyWebPart, IWebPartVariationUpdate
{
	public enum SortDirection
	{
		Asc,
		Desc
	}

	public enum NavigationSortOption
	{
		NavigationOrder,
		Title,
		CreatedDate,
		LastModifiedDate
	}

	private string anchorLocation = "";

	private bool showPages = true;

	private bool includeHiddenPages;

	private bool includeHiddenWebs;

	private bool includeContentFromStartingLocation;

	private NavigationSortOption sortWebsBy;

	private SortDirection sortWebsByDirection;

	private NavigationSortOption sortPagesBy;

	private SortDirection sortPagesByDirection;

	[Category("CategoryContent")]
	[DefaultValue("")]
	[ManagedLink(Fixup = true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string AnchorLocation
	{
		get
		{
			return anchorLocation;
		}
		set
		{
			anchorLocation = value;
		}
	}

	[Category("CategoryContent")]
	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool StartFromCurrentNode { get; set; }

	[Category("CategoryContent")]
	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShowPages
	{
		get
		{
			return showPages;
		}
		set
		{
			showPages = value;
		}
	}

	[Category("CategoryContent")]
	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool IncludeHiddenPages
	{
		get
		{
			return includeHiddenPages;
		}
		set
		{
			includeHiddenPages = value;
		}
	}

	[Category("CategoryContent")]
	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool IncludeHiddenWebs
	{
		get
		{
			return includeHiddenWebs;
		}
		set
		{
			includeHiddenWebs = value;
		}
	}

	[Category("CategoryContent")]
	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool IncludeContentFromStartingLocation
	{
		get
		{
			return includeContentFromStartingLocation;
		}
		set
		{
			includeContentFromStartingLocation = value;
		}
	}

	[Category("CategoryOrganization")]
	[DefaultValue(NavigationSortOption.NavigationOrder)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public NavigationSortOption SortWebsBy
	{
		get
		{
			return sortWebsBy;
		}
		set
		{
			sortWebsBy = value;
		}
	}

	[Category("CategoryOrganization")]
	[DefaultValue(SortDirection.Asc)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public SortDirection SortWebsByDirection
	{
		get
		{
			return sortWebsByDirection;
		}
		set
		{
			sortWebsByDirection = value;
		}
	}

	[Category("CategoryOrganization")]
	[DefaultValue(NavigationSortOption.NavigationOrder)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public NavigationSortOption SortPagesBy
	{
		get
		{
			return sortPagesBy;
		}
		set
		{
			sortPagesBy = value;
		}
	}

	[Category("CategoryOrganization")]
	[DefaultValue(SortDirection.Asc)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public SortDirection SortPagesByDirection
	{
		get
		{
			return sortPagesByDirection;
		}
		set
		{
			sortPagesByDirection = value;
		}
	}

	internal static SiteMapProvider GetNavProvider()
	{
		return SwitchableSiteMapProvider.GetUnderlyingProvider(SiteMap.Providers["CurrentNavigationSwitchableProvider"]);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		SiteMapProvider navProvider = GetNavProvider();
		ToolPart val = (ToolPart)(object)((!(navProvider is TaxonomySiteMapProvider) || SPContext.Current.Site.CompatibilityLevel == 14) ? ((BaseTableOfContentsToolPart)new TableOfContentsToolPart()) : ((BaseTableOfContentsToolPart)new TableOfContentsTaxonomyToolPart()));
		return (ToolPart[])(object)new ToolPart[2]
		{
			val,
			(ToolPart)new WebPartToolPart()
		};
	}

	protected override LevelHierarchyDataSource CreateDataSource()
	{
		SiteMapProvider navProvider = GetNavProvider();
		if (navProvider is TaxonomySiteMapProvider provider)
		{
			return new TableOfContentsTaxonomyDataSource(provider);
		}
		return new TableOfContentsDataSource(navProvider as PortalSiteMapProvider);
	}

	protected override void ConfigureDataSource(LevelHierarchyDataSource levelHierarchyDataSource)
	{
		base.ConfigureDataSource(levelHierarchyDataSource);
		if (levelHierarchyDataSource is BaseTableOfContentsDataSource baseTableOfContentsDataSource)
		{
			baseTableOfContentsDataSource.AnchorWeb = AnchorLocation;
			baseTableOfContentsDataSource.IncludeContentFromStartingLocation = IncludeContentFromStartingLocation;
			if (levelHierarchyDataSource is TableOfContentsDataSource tableOfContentsDataSource)
			{
				tableOfContentsDataSource.ShowPages = ShowPages;
				tableOfContentsDataSource.SortWebsBy = SortWebsBy;
				tableOfContentsDataSource.SortWebsByDirection = SortWebsByDirection;
				tableOfContentsDataSource.SortPagesBy = SortPagesBy;
				tableOfContentsDataSource.SortPagesByDirection = SortPagesByDirection;
				tableOfContentsDataSource.IncludeHiddenPages = IncludeHiddenPages;
				tableOfContentsDataSource.IncludeHiddenWebs = IncludeHiddenWebs;
			}
			else if (levelHierarchyDataSource is TableOfContentsTaxonomyDataSource tableOfContentsTaxonomyDataSource)
			{
				tableOfContentsTaxonomyDataSource.StartFromCurrentNode = StartFromCurrentNode;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (!ensureAnchorLocation())
		{
			Literal literal = new Literal();
			string text = SPHttpUtility.HtmlEncode(AnchorLocation);
			string format = SPHttpUtility.HtmlEncode(Resources.GetString("TableOfContentsWebPartWebNotFoundError"));
			literal.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, format, new object[1] { text }));
			((Control)(object)this).AddParsedSubObject((object)literal);
		}
		else
		{
			((DataFormWebPart)this).CreateChildControls();
		}
	}

	private static TableOfContentsWebPartErrorType CheckForKnownErrors(string anchorUrl)
	{
		SiteMapNode siteMapNode = null;
		try
		{
			siteMapNode = GetNavProvider().FindSiteMapNode(anchorUrl);
		}
		catch (NullReferenceException)
		{
			return TableOfContentsWebPartErrorType.FileNotFound;
		}
		catch (ArgumentException)
		{
			return TableOfContentsWebPartErrorType.FileNotFound;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(947288174u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "TOC webpart: unexpected exception thrown while trying to establish SiteMapNode.  anchorUrl: {0}, Exception Message: {1}, Stack Trace: {2}", anchorUrl, ex3.Message, ex3.StackTrace);
		}
		if (siteMapNode == null)
		{
			return TableOfContentsWebPartErrorType.FileNotFound;
		}
		return TableOfContentsWebPartErrorType.None;
	}

	private bool ensureAnchorLocation()
	{
		bool result = false;
		bool flag = false;
		try
		{
			if (string.IsNullOrEmpty(AnchorLocation) && SPContext.Current.Web != null)
			{
				AnchorLocation = SPContext.Current.Web.ServerRelativeUrl;
				flag = true;
			}
			if (CheckForKnownErrors(AnchorLocation) == TableOfContentsWebPartErrorType.None)
			{
				result = true;
			}
			else if (!string.IsNullOrEmpty(AnchorLocation) && AnchorLocation.StartsWith("/", StringComparison.Ordinal) && SPContext.Current.Site != null)
			{
				string text = AnchorLocation;
				string serverRelativeUrl = SPContext.Current.Site.ServerRelativeUrl;
				text = text.Insert(0, serverRelativeUrl);
				if (CheckForKnownErrors(text) == TableOfContentsWebPartErrorType.None)
				{
					AnchorLocation = text;
					flag = true;
					result = true;
				}
			}
			if (flag)
			{
				((WebPart)this).SaveProperties = true;
			}
		}
		catch (InvalidOperationException)
		{
		}
		catch (WebPartPageUserException)
		{
		}
		return result;
	}

	void IWebPartVariationUpdate.Update(PublishingWeb ownerWeb)
	{
		string sourceUrl = AnchorLocation;
		AnchorLocation = ownerWeb.GetVariationUrlFromSourceUrl(sourceUrl);
	}
}
