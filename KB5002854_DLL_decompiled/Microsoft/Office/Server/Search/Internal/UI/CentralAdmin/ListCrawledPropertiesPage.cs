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
public class ListCrawledPropertiesPage : SchemaToolbarAdminPageBase, IListCrawledPropertiesPage, IPostBackEventHandler
{
	protected TextBox crawledPropertyTextBox;

	protected DropDownList categoryDropDownList;

	protected CheckBox displayFullName;

	protected ImageButton btnDefaults;

	protected SPGridView listCrawledProperties;

	protected Label propertyCount;

	protected Label pageLevelErrorLabel;

	protected SPGridViewPager Pager;

	protected MenuItemTemplate editMapPropertyMenuItem;

	protected MenuItemTemplate promotePropertyMenuItem;

	protected Panel searchPanel;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private readonly ListCrawledPropertiesPageHelper helper;

	SchemaManager IListCrawledPropertiesPage.SchemaMgr => SchemaManager;

	TextBox IListCrawledPropertiesPage.CrawledPropertyTextBox => crawledPropertyTextBox;

	DropDownList IListCrawledPropertiesPage.CategoryDropDownList => categoryDropDownList;

	CheckBox IListCrawledPropertiesPage.DisplayFullName => displayFullName;

	SPGridView IListCrawledPropertiesPage.ListCrawledProperties => listCrawledProperties;

	ToolBar IListCrawledPropertiesPage.LinksToolBar => LinksToolBar;

	MenuItemTemplate IListCrawledPropertiesPage.EditMapPropertyMenuItem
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

	MenuItemTemplate IListCrawledPropertiesPage.PromotePropertyMenuItem
	{
		get
		{
			return promotePropertyMenuItem;
		}
		set
		{
			promotePropertyMenuItem = value;
		}
	}

	SPGridViewPager IListCrawledPropertiesPage.Pager => Pager;

	Label IListCrawledPropertiesPage.PropertyCount => propertyCount;

	Label IListCrawledPropertiesPage.PageLevelErrorLabel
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

	string IListCrawledPropertiesPage.CategoryName
	{
		get
		{
			return ((Control)(object)this).ViewState["CategoryName"] as string;
		}
		set
		{
			((Control)(object)this).ViewState["CategoryName"] = value;
		}
	}

	string IListCrawledPropertiesPage.SearchText
	{
		get
		{
			return ((Control)(object)this).ViewState["SearchText"] as string;
		}
		set
		{
			((Control)(object)this).ViewState["SearchText"] = value;
		}
	}

	ImageButton IListCrawledPropertiesPage.BtnDefaults => btnDefaults;

	string IListCrawledPropertiesPage.SecondPropertyName
	{
		get
		{
			return ((Control)(object)this).ViewState["SecondPropertyName"] as string;
		}
		set
		{
			((Control)(object)this).ViewState["SecondPropertyName"] = value;
		}
	}

	Guid IListCrawledPropertiesPage.SecondPropset
	{
		get
		{
			if (((Control)(object)this).ViewState["SecondPropset"] != null)
			{
				return (Guid)((Control)(object)this).ViewState["SecondPropset"];
			}
			return Guid.Empty;
		}
		set
		{
			((Control)(object)this).ViewState["SecondPropset"] = value;
		}
	}

	string IListCrawledPropertiesPage.LastPropertyName
	{
		get
		{
			return ((Control)(object)this).ViewState["LastPropertyName"] as string;
		}
		set
		{
			((Control)(object)this).ViewState["LastPropertyName"] = value;
		}
	}

	Guid IListCrawledPropertiesPage.LastPropset
	{
		get
		{
			if (((Control)(object)this).ViewState["LastPropset"] != null)
			{
				return (Guid)((Control)(object)this).ViewState["LastPropset"];
			}
			return Guid.Empty;
		}
		set
		{
			((Control)(object)this).ViewState["LastPropset"] = value;
		}
	}

	public ListCrawledPropertiesPage()
	{
		helper = new ListCrawledPropertiesPageHelper(this, base.FormatPageUrl, SchemaAdminPageBase.RequestLevel);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		helper.Onload(((Page)(object)this).IsPostBack);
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
		SetActiveToolbar(SchemaUtilities.SchemaPageType.CrawledProperties);
		searchPanel.DefaultButton = btnDefaults.ID;
		string text = null;
		text = (string.IsNullOrEmpty(((IListCrawledPropertiesPage)this).CategoryName) ? SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ListCrawledProperties_PageTitle_Text), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name })) : SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ListCrawledPropertiesCategory_PageTitle_Text), new object[2]
		{
			((SPPersistedObject)base.CurrentSearchApplication).Name,
			((IListCrawledPropertiesPage)this).CategoryName
		})));
		pageHeader.Text = text;
		pageTitle.Text = text;
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		helper.RaisePostBackEvent(eventArgument);
	}
}
