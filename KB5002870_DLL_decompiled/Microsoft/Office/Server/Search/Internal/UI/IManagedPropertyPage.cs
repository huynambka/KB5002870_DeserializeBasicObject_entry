using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal interface IManagedPropertyPage
{
	SchemaManager SchemaMgr { get; }

	SearchObjectLevel? Level { get; }

	ManagedDataType Type { get; set; }

	ManagedPropertyInfo Property { get; set; }

	ManagedPropertyPageHelper.PageAction Action { get; set; }

	Page Page { get; }

	string ParentUrl { get; set; }

	Literal PageTitle { get; }

	Literal PageHeader { get; }

	SPPageStatusSetter PageStatus { get; }

	TextBox ParentUrlHiddenTextBox { get; }

	TextBox MappingsHiddenTextBox { get; }

	TextBox FullTextIndexHiddenTextBox { get; }

	TextBox WeightGroupHiddenTextBox { get; }

	TextBox NameTextBox { get; }

	InputFormTextBox DescriptionTextBox { get; }

	Label PropertyTypeLabel { get; }

	Label PageLevelErrorLabel { get; set; }

	Label OkButtonClickedErrorLabel { get; set; }

	InputFormRadioButton TextRadioButton { get; }

	InputFormRadioButton IntegerRadioButton { get; }

	InputFormRadioButton DecimalRadioButton { get; }

	InputFormRadioButton DateTimeRadioButton { get; }

	InputFormRadioButton YesNoRadioButton { get; }

	InputFormRadioButton DoubleRadioButton { get; }

	InputFormRadioButton BinaryRadioButton { get; }

	InputFormRadioButton IncludeAllRadioButton { get; }

	InputFormRadioButton IncludeSingleRadioButton { get; }

	ListBox MappedPropertiesListBox { get; }

	Button MoveUpButton { get; }

	Button MoveDownButton { get; }

	Button AddMappingButton { get; }

	Button RemoveMappingButton { get; }

	Button AdvancedSettingsButton { get; }

	InputFormCheckBox SearchableCheckBox { get; }

	InputFormCheckBox QueryableCheckBox { get; }

	InputFormCheckBox SafeForAnonymousCheckBox { get; }

	InputFormCheckBox ExpandSegmentsCheckBox { get; }

	InputFormCheckBox LanguageNeutralWordBreakerCheckBox { get; }

	InputFormCheckBox RetrievableCheckBox { get; }

	InputFormCheckBox TokenNormalizationCheckBox { get; }

	InputFormCheckBox CompleteMatchingCheckBox { get; }

	InputFormCheckBox MultivalueCheckBox { get; }

	Button OkButton { get; set; }

	Button CancelButton { get; set; }

	DropDownList RefinerTypeDropDownList { get; }

	DropDownList SortableTypeDropDownList { get; }

	InputFormTextBox AliasTextBox { get; }

	InputFormSection OOTBEntityExtractionSection { get; }

	InputFormSection CustomEntityExtractionSection { get; }

	InputFormSection ExpandSegmentsSection { get; }

	InputFormSection LanguageNeutralWordBreakerSection { get; }

	InputFormCheckBox CompanyExtractionCheckBox { get; }

	InputFormCheckBox WordExtractionCustom1CheckBox { get; }

	InputFormCheckBox WordExtractionCustom2CheckBox { get; }

	InputFormCheckBox WordExtractionCustom3CheckBox { get; }

	InputFormCheckBox WordExtractionCustom4CheckBox { get; }

	InputFormCheckBox WordExtractionCustom5CheckBox { get; }

	InputFormCheckBox WordPartExtractionCustom1CheckBox { get; }

	InputFormCheckBox WordPartExtractionCustom2CheckBox { get; }

	InputFormCheckBox WordPartExtractionCustom3CheckBox { get; }

	InputFormCheckBox WordPartExtractionCustom4CheckBox { get; }

	InputFormCheckBox WordPartExtractionCustom5CheckBox { get; }

	InputFormCheckBox WordExactExtractionCustomCheckBox { get; }

	InputFormCheckBox WordPartExactExtractionCustomCheckBox { get; }

	void SetActiveToolbar(SchemaUtilities.SchemaPageType type);
}
