using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.CentralAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SchemaToolbarAdminPageBase : SchemaAdminPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected ToolBar LinksToolBar;

	protected ToolBarButton ListCategoriesLink;

	protected ToolBarButton ListManagedPropertiesLink;

	protected ToolBarButton ListCrawledPropertiesLink;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (ListCategoriesLink != null)
		{
			ListCategoriesLink.NavigateUrl = FormatPageUrlWithSSAId(ListCategoriesLink.NavigateUrl);
		}
		if (ListManagedPropertiesLink != null)
		{
			ListManagedPropertiesLink.NavigateUrl = FormatPageUrlWithSSAId(ListManagedPropertiesLink.NavigateUrl);
		}
		if (ListCrawledPropertiesLink != null)
		{
			ListCrawledPropertiesLink.NavigateUrl = FormatPageUrlWithSSAId(ListCrawledPropertiesLink.NavigateUrl);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		_ = CultureInfo.CurrentCulture.TextInfo.IsRightToLeft;
	}

	internal void SetActiveToolbar(SchemaUtilities.SchemaPageType pageType)
	{
		ListManagedPropertiesLink.ToggleOn = false;
		ListCrawledPropertiesLink.ToggleOn = false;
		ListCategoriesLink.ToggleOn = false;
		ListManagedPropertiesLink.Padding = "2px";
		ListCrawledPropertiesLink.Padding = "2px";
		ListCategoriesLink.Padding = "2px";
		switch (pageType)
		{
		case SchemaUtilities.SchemaPageType.ManagedProperties:
			ListManagedPropertiesLink.ToggleOn = true;
			break;
		case SchemaUtilities.SchemaPageType.CrawledProperties:
			ListCrawledPropertiesLink.ToggleOn = true;
			break;
		case SchemaUtilities.SchemaPageType.CrawledPropertyCategories:
			ListCategoriesLink.ToggleOn = true;
			break;
		}
	}
}
