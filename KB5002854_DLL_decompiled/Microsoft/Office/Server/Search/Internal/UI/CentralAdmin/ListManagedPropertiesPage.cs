using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.CentralAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ListManagedPropertiesPage : SchemaToolbarAdminPageBase, IListManagedPropertiesPage, IPostBackEventHandler
{
	protected ToolBarButton newPropertyButton;

	protected SPGridView ListManagedProperties;

	protected SPGridViewPager Pager;

	protected Label propertyCount;

	protected Label pageLevelErrorLabel;

	protected Label pagePropertyRangeLabel;

	protected TextBox managedPropertyTextBox;

	protected MenuItemTemplate editMapPropertyMenuItem;

	protected MenuItemTemplate deleteMenuItem;

	protected MenuItemTemplate aboutImplicitPropertyMenuItem;

	protected ImageButton btnDefaults;

	protected ImageButton previousButton;

	protected ImageButton nextButton;

	protected TextBox firstPropertyNameHiddenTextBox;

	protected TextBox lastPropertyNameHiddenTextBox;

	protected TextBox previousFirstPropertyNameHiddenTextBox;

	protected TextBox previousLastPropertyNameHiddenTextBox;

	protected TextBox firstPropertyNumberHiddenTextBox;

	protected TextBox lastPropertyNumberHiddenTextBox;

	protected TextBox traverseDirectionForwardHiddenTextBox;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private readonly ListManagedPropertiesPageHelper helper;

	SchemaManager IListManagedPropertiesPage.SchemaMgr => SchemaManager;

	TextBox IListManagedPropertiesPage.ManagedPropertyTextBox => managedPropertyTextBox;

	ToolBarButton IListManagedPropertiesPage.NewPropertyButton
	{
		get
		{
			return newPropertyButton;
		}
		set
		{
			newPropertyButton = value;
		}
	}

	TextBox IListManagedPropertiesPage.FirstPropertyNameHiddenTextBox => firstPropertyNameHiddenTextBox;

	TextBox IListManagedPropertiesPage.LastPropertyNameHiddenTextBox => lastPropertyNameHiddenTextBox;

	TextBox IListManagedPropertiesPage.PreviousFirstPropertyNameHiddenTextBox => previousFirstPropertyNameHiddenTextBox;

	TextBox IListManagedPropertiesPage.PreviousLastPropertyNameHiddenTextBox => previousLastPropertyNameHiddenTextBox;

	TextBox IListManagedPropertiesPage.FirstPropertyNumberHiddenTextBox => firstPropertyNumberHiddenTextBox;

	TextBox IListManagedPropertiesPage.LastPropertyNumberHiddenTextBox => lastPropertyNumberHiddenTextBox;

	TextBox IListManagedPropertiesPage.TraverseDirectionForwardHiddenTextBox => traverseDirectionForwardHiddenTextBox;

	ImageButton IListManagedPropertiesPage.PreviousButton => previousButton;

	ImageButton IListManagedPropertiesPage.NextButton => nextButton;

	SPGridView IListManagedPropertiesPage.ListManagedProperties
	{
		get
		{
			return ListManagedProperties;
		}
		set
		{
			ListManagedProperties = value;
		}
	}

	ToolBar IListManagedPropertiesPage.LinksToolBar => LinksToolBar;

	MenuItemTemplate IListManagedPropertiesPage.EditMapPropertyMenuItem
	{
		get
		{
			return editMapPropertyMenuItem;
		}
		set
		{
			editMapPropertyMenuItem = value;
		}
	}

	MenuItemTemplate IListManagedPropertiesPage.DeleteMenuItem
	{
		get
		{
			return deleteMenuItem;
		}
		set
		{
			deleteMenuItem = value;
		}
	}

	MenuItemTemplate IListManagedPropertiesPage.AboutImplicitPropertyMenuItem
	{
		get
		{
			return aboutImplicitPropertyMenuItem;
		}
		set
		{
			aboutImplicitPropertyMenuItem = value;
		}
	}

	ImageButton IListManagedPropertiesPage.BtnDefaults => btnDefaults;

	Label IListManagedPropertiesPage.PropertyCount
	{
		get
		{
			return propertyCount;
		}
		set
		{
			propertyCount = value;
		}
	}

	Label IListManagedPropertiesPage.PagePropertyRangeLabel
	{
		get
		{
			return pagePropertyRangeLabel;
		}
		set
		{
			pagePropertyRangeLabel = value;
		}
	}

	SPGridViewPager IListManagedPropertiesPage.Pager => Pager;

	Label IListManagedPropertiesPage.PageLevelErrorLabel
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

	public ListManagedPropertiesPage()
	{
		helper = new ListManagedPropertiesPageHelper(this, base.FormatPageUrl, SchemaAdminPageBase.RequestLevel);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		previousButton.Click += helper.PreviousButtonClicked;
		nextButton.Click += helper.NextButtonClicked;
		btnDefaults.Click += helper.SearchButtonClicked;
		S2LeftNav_CentralAdmin.HRef = SearchAdminPageBase.CentralAdministrationUrl;
		S2LeftNav_Searchfarmdashboard.HRef = SearchAdminPageBase.CentralAdministrationUrl + "searchfarmdashboard.aspx";
		S2LeftNav_Dashboard.HRef = $"/searchadministration.aspx?appid={base.SearchApplicationId.ToString()}";
		Diagnostics.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Diagnostics", base.SearchApplicationId, base.IsReadOnlyMode);
		CrawlContent.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("CrawlContent", base.SearchApplicationId, base.IsReadOnlyMode);
		QueriesAndResults.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Queries", base.SearchApplicationId, base.IsReadOnlyMode);
		Diagnostics.DataBind();
		CrawlContent.DataBind();
		QueriesAndResults.DataBind();
		if (base.IsReadOnlyMode)
		{
			CrawlContent.HeaderTemplate = null;
			CrawlContent.FooterTemplate = null;
			QueriesAndResults.HeaderTemplate = null;
			QueriesAndResults.FooterTemplate = null;
		}
		S2LeftNav_Searchfarmdashboard_Item.Visible = !base.IsReadOnlyMode;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		helper.OnPreRender((Control)(object)this);
		SetActiveToolbar(SchemaUtilities.SchemaPageType.ManagedProperties);
		newPropertyButton.NavigateUrl = FormatPageUrl("managedproperty.aspx");
		string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Schema_PageTitle_Text), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageHeader.Text = text;
		pageTitle.Text = text;
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		helper.RaisePostBackEvent(eventArgument);
	}
}
