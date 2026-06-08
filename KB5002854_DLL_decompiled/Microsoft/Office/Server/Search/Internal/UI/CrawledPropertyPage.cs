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

	private CrawledPropertyInfo property;

	private CrawledPropertyPageHelper helper;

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
			SearchObjectLevel? pageLevel = _PageLevel;
			string text = SPHttpUtility.HtmlEncode((pageLevel.GetValueOrDefault() == SearchObjectLevel.SPWeb && pageLevel.HasValue) ? StringResourceManager.GetString(LocStringId.Schema_CrawledProperty_View_PageTitle_Text) : StringResourceManager.GetString(LocStringId.Schema_CrawledProperty_Edit_PageTitle_Text));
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
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		helper = new CrawledPropertyPageHelper(this, (Control)(object)this, base.FormatPageUrl, _PageLevel);
		helper.OnLoad();
		helper.ApplyInputRestrictionPolicy();
	}
}
