using System;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ManagedPropertyPage : SchemaToolbarAdminPageBase, IManagedPropertyPage
{
	protected SPPageStatusSetter pageStatus;

	protected TextBox parentUrlHiddenTextBox;

	protected TextBox mappingsHiddenTextBox;

	protected TextBox fullTextIndexHiddenTextBox;

	protected TextBox weightGroupHiddenTextBox;

	protected TextBox nameTextBox;

	protected InputFormTextBox descriptionTextBox;

	protected Label propertyTypeLabel;

	protected Label pageLevelErrorLabel;

	protected Label okButtonClickedErrorLabel;

	protected InputFormRadioButton textRadioButton;

	protected InputFormRadioButton integerRadioButton;

	protected InputFormRadioButton decimalRadioButton;

	protected InputFormRadioButton dateTimeRadioButton;

	protected InputFormRadioButton yesNoRadioButton;

	protected InputFormRadioButton doubleRadioButton;

	protected InputFormRadioButton binaryRadioButton;

	protected InputFormRadioButton includeAllRadioButton;

	protected InputFormRadioButton includeSingleRadioButton;

	protected ListBox mappedPropertiesListBox;

	protected Button moveUpButton;

	protected Button moveDownButton;

	protected Button addMappingButton;

	protected Button removeMappingButton;

	protected Button advancedSettingsButton;

	protected InputFormCheckBox searchableCheckBox;

	protected InputFormCheckBox queryableCheckBox;

	protected InputFormCheckBox safeForAnonymousCheckBox;

	protected InputFormCheckBox expandSegmentsCheckBox;

	protected InputFormCheckBox languageNeutralWordBreakerCheckBox;

	protected InputFormCheckBox retrievableCheckBox;

	protected InputFormCheckBox tokenNormalizationCheckBox;

	protected InputFormCheckBox completeMatchingCheckBox;

	protected InputFormCheckBox multivalueCheckBox;

	protected Button okButton;

	protected Button cancelButton;

	protected DropDownList refinerTypeDropDownList;

	protected DropDownList sortableTypeDropDownList;

	protected InputFormTextBox aliasTextBox;

	protected InputFormSection expandSegmentsSection;

	protected InputFormSection languageNeutralWordBreakerSection;

	protected InputFormSection OOTBEntityExtractionSection;

	protected InputFormSection customEntityExtractionSection;

	protected InputFormCheckBox companyExtractionCheckBox;

	protected InputFormCheckBox wordPartExactExtractionCustomCheckBox;

	protected InputFormCheckBox wordPartExtractionCustom1CheckBox;

	protected InputFormCheckBox wordPartExtractionCustom2CheckBox;

	protected InputFormCheckBox wordPartExtractionCustom3CheckBox;

	protected InputFormCheckBox wordPartExtractionCustom4CheckBox;

	protected InputFormCheckBox wordPartExtractionCustom5CheckBox;

	protected InputFormCheckBox wordExactExtractionCustomCheckBox;

	protected InputFormCheckBox wordExtractionCustom1CheckBox;

	protected InputFormCheckBox wordExtractionCustom2CheckBox;

	protected InputFormCheckBox wordExtractionCustom3CheckBox;

	protected InputFormCheckBox wordExtractionCustom4CheckBox;

	protected InputFormCheckBox wordExtractionCustom5CheckBox;

	private ManagedPropertyPageHelper.PageAction action;

	private ManagedPropertyInfo property;

	private ManagedDataType type;

	private string parentUrl;

	private ManagedPropertyPageHelper helper;

	Literal IManagedPropertyPage.PageTitle => pageTitle;

	Literal IManagedPropertyPage.PageHeader => pageHeader;

	SPPageStatusSetter IManagedPropertyPage.PageStatus => pageStatus;

	TextBox IManagedPropertyPage.ParentUrlHiddenTextBox => parentUrlHiddenTextBox;

	TextBox IManagedPropertyPage.MappingsHiddenTextBox => mappingsHiddenTextBox;

	TextBox IManagedPropertyPage.FullTextIndexHiddenTextBox => fullTextIndexHiddenTextBox;

	TextBox IManagedPropertyPage.WeightGroupHiddenTextBox => weightGroupHiddenTextBox;

	TextBox IManagedPropertyPage.NameTextBox => nameTextBox;

	InputFormTextBox IManagedPropertyPage.DescriptionTextBox => descriptionTextBox;

	Label IManagedPropertyPage.PropertyTypeLabel => propertyTypeLabel;

	Label IManagedPropertyPage.PageLevelErrorLabel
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

	Label IManagedPropertyPage.OkButtonClickedErrorLabel
	{
		get
		{
			return okButtonClickedErrorLabel;
		}
		set
		{
			okButtonClickedErrorLabel = value;
		}
	}

	InputFormRadioButton IManagedPropertyPage.TextRadioButton => textRadioButton;

	InputFormRadioButton IManagedPropertyPage.IntegerRadioButton => integerRadioButton;

	InputFormRadioButton IManagedPropertyPage.DecimalRadioButton => decimalRadioButton;

	InputFormRadioButton IManagedPropertyPage.DateTimeRadioButton => dateTimeRadioButton;

	InputFormRadioButton IManagedPropertyPage.YesNoRadioButton => yesNoRadioButton;

	InputFormRadioButton IManagedPropertyPage.DoubleRadioButton => doubleRadioButton;

	InputFormRadioButton IManagedPropertyPage.BinaryRadioButton => binaryRadioButton;

	InputFormRadioButton IManagedPropertyPage.IncludeAllRadioButton => includeAllRadioButton;

	InputFormRadioButton IManagedPropertyPage.IncludeSingleRadioButton => includeSingleRadioButton;

	ListBox IManagedPropertyPage.MappedPropertiesListBox => mappedPropertiesListBox;

	Button IManagedPropertyPage.MoveUpButton => moveUpButton;

	Button IManagedPropertyPage.MoveDownButton => moveDownButton;

	Button IManagedPropertyPage.AddMappingButton => addMappingButton;

	Button IManagedPropertyPage.RemoveMappingButton => removeMappingButton;

	Button IManagedPropertyPage.AdvancedSettingsButton => advancedSettingsButton;

	InputFormCheckBox IManagedPropertyPage.SearchableCheckBox => searchableCheckBox;

	InputFormCheckBox IManagedPropertyPage.QueryableCheckBox => queryableCheckBox;

	InputFormCheckBox IManagedPropertyPage.SafeForAnonymousCheckBox => safeForAnonymousCheckBox;

	InputFormCheckBox IManagedPropertyPage.ExpandSegmentsCheckBox => expandSegmentsCheckBox;

	InputFormCheckBox IManagedPropertyPage.LanguageNeutralWordBreakerCheckBox => languageNeutralWordBreakerCheckBox;

	InputFormCheckBox IManagedPropertyPage.RetrievableCheckBox => retrievableCheckBox;

	InputFormCheckBox IManagedPropertyPage.TokenNormalizationCheckBox => tokenNormalizationCheckBox;

	InputFormCheckBox IManagedPropertyPage.CompleteMatchingCheckBox => completeMatchingCheckBox;

	InputFormCheckBox IManagedPropertyPage.MultivalueCheckBox => multivalueCheckBox;

	Button IManagedPropertyPage.OkButton
	{
		get
		{
			return okButton;
		}
		set
		{
			okButton = value;
		}
	}

	Button IManagedPropertyPage.CancelButton
	{
		get
		{
			return cancelButton;
		}
		set
		{
			cancelButton = value;
		}
	}

	DropDownList IManagedPropertyPage.RefinerTypeDropDownList => refinerTypeDropDownList;

	DropDownList IManagedPropertyPage.SortableTypeDropDownList => sortableTypeDropDownList;

	InputFormTextBox IManagedPropertyPage.AliasTextBox => aliasTextBox;

	ManagedPropertyPageHelper.PageAction IManagedPropertyPage.Action
	{
		get
		{
			return action;
		}
		set
		{
			action = value;
		}
	}

	ManagedPropertyInfo IManagedPropertyPage.Property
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

	ManagedDataType IManagedPropertyPage.Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	string IManagedPropertyPage.ParentUrl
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

	InputFormSection IManagedPropertyPage.OOTBEntityExtractionSection => OOTBEntityExtractionSection;

	InputFormSection IManagedPropertyPage.CustomEntityExtractionSection => customEntityExtractionSection;

	InputFormSection IManagedPropertyPage.ExpandSegmentsSection => expandSegmentsSection;

	InputFormSection IManagedPropertyPage.LanguageNeutralWordBreakerSection => languageNeutralWordBreakerSection;

	InputFormCheckBox IManagedPropertyPage.CompanyExtractionCheckBox => companyExtractionCheckBox;

	InputFormCheckBox IManagedPropertyPage.WordPartExactExtractionCustomCheckBox => wordPartExactExtractionCustomCheckBox;

	InputFormCheckBox IManagedPropertyPage.WordPartExtractionCustom1CheckBox => wordPartExtractionCustom1CheckBox;

	InputFormCheckBox IManagedPropertyPage.WordPartExtractionCustom2CheckBox => wordPartExtractionCustom2CheckBox;

	InputFormCheckBox IManagedPropertyPage.WordPartExtractionCustom3CheckBox => wordPartExtractionCustom3CheckBox;

	InputFormCheckBox IManagedPropertyPage.WordPartExtractionCustom4CheckBox => wordPartExtractionCustom4CheckBox;

	InputFormCheckBox IManagedPropertyPage.WordPartExtractionCustom5CheckBox => wordPartExtractionCustom5CheckBox;

	InputFormCheckBox IManagedPropertyPage.WordExactExtractionCustomCheckBox => wordExactExtractionCustomCheckBox;

	InputFormCheckBox IManagedPropertyPage.WordExtractionCustom1CheckBox => wordExtractionCustom1CheckBox;

	InputFormCheckBox IManagedPropertyPage.WordExtractionCustom2CheckBox => wordExtractionCustom2CheckBox;

	InputFormCheckBox IManagedPropertyPage.WordExtractionCustom3CheckBox => wordExtractionCustom3CheckBox;

	InputFormCheckBox IManagedPropertyPage.WordExtractionCustom4CheckBox => wordExtractionCustom4CheckBox;

	InputFormCheckBox IManagedPropertyPage.WordExtractionCustom5CheckBox => wordExtractionCustom5CheckBox;

	SchemaManager IManagedPropertyPage.SchemaMgr => SchemaManager;

	SearchObjectLevel? IManagedPropertyPage.Level => _PageLevel;

	void IManagedPropertyPage.SetActiveToolbar(SchemaUtilities.SchemaPageType pageType)
	{
		SetActiveToolbar(pageType);
	}

	public ManagedPropertyPage()
	{
		action = ManagedPropertyPageHelper.PageAction.Create;
		property = null;
		type = ManagedDataType.Text;
		helper = new ManagedPropertyPageHelper(this, base.FormatPageUrl, UseSimpleSchemaUI);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (helper.OnLoad(e))
		{
			string text;
			if (action == ManagedPropertyPageHelper.PageAction.Edit || action == ManagedPropertyPageHelper.PageAction.Promote)
			{
				SearchObjectLevel? pageLevel = _PageLevel;
				text = SPHttpUtility.HtmlEncode((pageLevel.GetValueOrDefault() == SearchObjectLevel.SPWeb && pageLevel.HasValue) ? StringResourceManager.GetString(LocStringId.Schema_ManagedProperty_View_PageTitle_Text) : StringResourceManager.GetString(LocStringId.Schema_ManagedProperty_Edit_PageTitle_Text));
				text += property.Name;
			}
			else
			{
				text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Schema_ManagedProperty_Add_PageTitle_Text));
			}
			text = SPHttpUtility.HtmlEncode(text);
			pageTitle.Text = text;
			pageHeader.Text = text;
		}
	}
}
