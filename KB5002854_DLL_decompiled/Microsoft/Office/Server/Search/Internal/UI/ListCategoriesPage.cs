using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ListCategoriesPage : SchemaToolbarAdminPageBase, IListCategoriesPage, IPostBackEventHandler
{
	protected SPGridView ListCategoriesProperties;

	protected SPGridViewPager Pager;

	protected MenuItemTemplate editCategoryMenuItem;

	protected Label pageLevelErrorLabel;

	private ListCategoriesPageHelper helper;

	SchemaManager IListCategoriesPage.SchemaMgr => SchemaManager;

	SPGridView IListCategoriesPage.ListCategoriesProperties => ListCategoriesProperties;

	MenuItemTemplate IListCategoriesPage.EditCategoryMenuItem
	{
		get
		{
			return editCategoryMenuItem;
		}
		set
		{
			editCategoryMenuItem = value;
		}
	}

	SPGridViewPager IListCategoriesPage.Pager => Pager;

	ToolBar IListCategoriesPage.LinksToolBar => LinksToolBar;

	Label IListCategoriesPage.PageLevelErrorLabel
	{
		get
		{
			return pageLevelErrorLabel;
		}
		set
		{
			pageLevelErrorLabel = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		helper = new ListCategoriesPageHelper(this, base.FormatPageUrl, _PageLevel);
		helper.OnLoad();
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		helper.OnPreRender((Control)(object)this);
		SetActiveToolbar(SchemaUtilities.SchemaPageType.CrawledPropertyCategories);
		string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Schema_Categories_Label));
		pageHeader.Text = text;
		pageTitle.Text = text;
		ApplyReadOnlyModePolicy();
	}

	private void ApplyReadOnlyModePolicy()
	{
		editCategoryMenuItem.ImageUrl = LayoutsPageBase.MakeImageUrl("blank.gif");
		editCategoryMenuItem.Text = StringResourceManager.GetString(LocStringId.CategoryList_Menu_ViewCategory_Text);
		editCategoryMenuItem.Title = StringResourceManager.GetString(LocStringId.CategoryList_Menu_ViewCategory_Text);
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		helper.RaisePostBackEvent(eventArgument);
	}
}
