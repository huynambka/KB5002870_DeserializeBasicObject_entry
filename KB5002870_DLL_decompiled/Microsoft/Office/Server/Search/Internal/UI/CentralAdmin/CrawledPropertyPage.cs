using System;
using System.Globalization;
using System.Security.Permissions;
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
public class CrawledPropertyPage : SchemaToolbarAdminPageBase, ICrawledPropertyPage
{
	protected SPPageStatusSetter pageStatus;

	protected TextBox parentUrlHiddenTextBox;

	protected TextBox mappingsHiddenTextBox;

	protected TextBox deletedMappingsHiddenTextBox;

	protected Literal nameAndInformation;

	protected ListBox mappedPropertiesListBox;

	protected Button addMappingButton;

	protected Button removeMappingButton;

	protected InputFormCheckBox mapToContentCheckBox;

	protected Button okButton;

	protected Button cancelButton;

	protected Label pageLevelErrorLabel;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	private CrawledPropertyInfo property;

	private readonly CrawledPropertyPageHelper helper;

	SPPageStatusSetter ICrawledPropertyPage.PageStatus => pageStatus;

	Literal ICrawledPropertyPage.PageTitle => pageTitle;

	Literal ICrawledPropertyPage.PageHeader => pageHeader;

	TextBox ICrawledPropertyPage.ParentUrlHiddenTextBox => parentUrlHiddenTextBox;

	TextBox ICrawledPropertyPage.MappingsHiddenTextBox => mappingsHiddenTextBox;

	TextBox ICrawledPropertyPage.DeletedMappingsHiddenTextBox => deletedMappingsHiddenTextBox;

	Literal ICrawledPropertyPage.NameAndInformation => nameAndInformation;

	ListBox ICrawledPropertyPage.MappedPropertiesListBox => mappedPropertiesListBox;

	Button ICrawledPropertyPage.AddMappingButton => addMappingButton;

	Button ICrawledPropertyPage.RemoveMappingButton => removeMappingButton;

	InputFormCheckBox ICrawledPropertyPage.MapToContentCheckBox => mapToContentCheckBox;

	Button ICrawledPropertyPage.OkButton => okButton;

	Button ICrawledPropertyPage.CancelButton => cancelButton;

	Label ICrawledPropertyPage.PageLevelErrorLabel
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

	CrawledPropertyInfo ICrawledPropertyPage.Property
	{
		get
		{
			return property;
		}
		set
		{
			property = value;
		}
	}

	SchemaManager ICrawledPropertyPage.SchemaMgr => SchemaManager;

	string ICrawledPropertyPage.Title
	{
		get
		{
			string text = string.Format(CultureInfo.InvariantCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.CrawledProperty_PageTitleBase_Text), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name });
			text += ((property != null) ? property.Name : string.Empty);
			return SPHttpUtility.HtmlEncode(text);
		}
	}

	void ICrawledPropertyPage.SetActiveToolbar(SchemaUtilities.SchemaPageType type)
	{
		SetActiveToolbar(type);
	}

	public CrawledPropertyPage()
	{
		property = null;
		helper = new CrawledPropertyPageHelper(this, (Control)(object)this, base.FormatPageUrl, SchemaAdminPageBase.RequestLevel);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SetActiveToolbar(SchemaUtilities.SchemaPageType.CrawledPropertyCategories);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		helper.OnLoad();
		helper.ApplyInputRestrictionPolicy();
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
}
