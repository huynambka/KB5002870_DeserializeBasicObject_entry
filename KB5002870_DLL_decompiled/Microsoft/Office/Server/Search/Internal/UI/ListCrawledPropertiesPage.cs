using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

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

	private ListCrawledPropertiesPageHelper helper;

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

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		helper = new ListCrawledPropertiesPageHelper(this, base.FormatPageUrl, _PageLevel);
		helper.Onload(((Page)(object)this).IsPostBack);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		helper.OnPreRender((Control)(object)this);
		SetActiveToolbar(SchemaUtilities.SchemaPageType.CrawledProperties);
		string text = null;
		text = (string.IsNullOrEmpty(((IListCrawledPropertiesPage)this).CategoryName) ? SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Schema_CrawledProperties_Label)) : SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ListCrawledPropertiesCategoryNoSearchApp_PageTitle_Text), new object[1] { ((IListCrawledPropertiesPage)this).CategoryName })));
		pageHeader.Text = text;
		pageTitle.Text = text;
		SearchObjectLevel? pageLevel = _PageLevel;
		if (pageLevel.GetValueOrDefault() == SearchObjectLevel.SPWeb && pageLevel.HasValue)
		{
			editMapPropertyMenuItem.ImageUrl = LayoutsPageBase.MakeImageUrl("blank.gif");
			editMapPropertyMenuItem.Text = StringResourceManager.GetString(LocStringId.CrawledPropertyList_Menu_ViewProperty_Text);
			editMapPropertyMenuItem.Title = StringResourceManager.GetString(LocStringId.CrawledPropertyList_Menu_ViewProperty_Text);
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		helper.RaisePostBackEvent(eventArgument);
	}
}
