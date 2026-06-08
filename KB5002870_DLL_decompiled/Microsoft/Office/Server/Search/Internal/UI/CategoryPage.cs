using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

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
		helper = new CategoryPageHelper(this, (Control)(object)this, base.FormatPageUrl);
		helper.Onload();
		string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Schema_ViewCategory_Label));
		text += ((category == null) ? HttpContext.Current.Request.QueryString["category"] : category.Name);
		pageTitle.Text = SPHttpUtility.HtmlEncode(text);
		pageHeader.Text = SPHttpUtility.HtmlEncode(text);
		((Control)(object)this).Page.Form.DefaultButton = okButton.UniqueID;
	}

	protected override void OnPreRender(EventArgs e)
	{
		SetActiveToolbar(SchemaUtilities.SchemaPageType.CrawledPropertyCategories);
		helper.OnPreRender();
		ApplyReadOnlyModePolicy();
	}

	private void ApplyReadOnlyModePolicy()
	{
		((WebControl)(object)nameTextBox).Enabled = false;
		((WebControl)(object)mapToContentCheckBox).Enabled = false;
		((WebControl)(object)searchableCheckBox).Enabled = false;
		((WebControl)(object)queryableCheckBox).Enabled = false;
		((WebControl)(object)retrievableCheckBox).Enabled = false;
		deleteUnmappedButton.Enabled = false;
		okButton.Enabled = false;
	}
}
