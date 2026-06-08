using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI.CentralAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CategoryPage : SchemaToolbarAdminPageBase, ICategoryPage
{
	protected TextBox parentUrlHiddenTextBox;

	protected InputFormTextBox nameTextBox;

	protected InputFormCheckBox mapToContentCheckBox;

	protected InputFormCheckBox searchableCheckBox;

	protected InputFormCheckBox queryableCheckBox;

	protected InputFormCheckBox retrievableCheckBox;

	protected Button deleteUnmappedButton;

	protected Label pageLevelInformation;

	protected Label pageLevelErrorLabel;

	protected Button okButton;

	protected Button cancelButton;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private CategoryInfo category;

	private string parentUrl;

	private CategoryPageHelper helper;

	SchemaManager ICategoryPage.SchemaMgr => SchemaManager;

	TextBox ICategoryPage.ParentUrlHiddenTextBox => parentUrlHiddenTextBox;

	InputFormTextBox ICategoryPage.NameTextBox => nameTextBox;

	InputFormCheckBox ICategoryPage.MapToContentCheckBox => mapToContentCheckBox;

	InputFormCheckBox ICategoryPage.SearchableCheckBox => searchableCheckBox;

	InputFormCheckBox ICategoryPage.QueryableCheckBox => queryableCheckBox;

	InputFormCheckBox ICategoryPage.RetrievableCheckBox => retrievableCheckBox;

	Button ICategoryPage.DeleteUnmappedButton => deleteUnmappedButton;

	Button ICategoryPage.OkButton => okButton;

	Button ICategoryPage.CancelButton => cancelButton;

	CategoryInfo ICategoryPage.Category
	{
		get
		{
			return category;
		}
		set
		{
			category = value;
		}
	}

	string ICategoryPage.ParentUrl
	{
		get
		{
			return parentUrl;
		}
		set
		{
			parentUrl = value;
		}
	}

	Label ICategoryPage.PageLevelInformation
	{
		get
		{
			return pageLevelInformation;
		}
		set
		{
			pageLevelInformation = value;
		}
	}

	Label ICategoryPage.PageLevelErrorLabel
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

	public CategoryPage()
	{
		category = null;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		helper = new CategoryPageHelper(this, (Control)(object)this, base.FormatPageUrlWithSSAId);
		helper.Onload();
		string text = string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Category_PageTitleBase_Text), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name });
		text += ((category == null) ? HttpContext.Current.Request.QueryString["category"] : category.Name);
		pageTitle.Text = SPHttpUtility.HtmlEncode(text);
		pageHeader.Text = SPHttpUtility.HtmlEncode(text);
		((Control)(object)this).Page.Form.DefaultButton = okButton.UniqueID;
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
		SetActiveToolbar(SchemaUtilities.SchemaPageType.CrawledPropertyCategories);
		helper.OnPreRender();
	}
}
