using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal interface ICrawledPropertyPage
{
	SPPageStatusSetter PageStatus { get; }

	SchemaManager SchemaMgr { get; }

	CrawledPropertyInfo Property { get; set; }

	Page Page { get; }

	Label PageLevelErrorLabel { get; set; }

	Literal PageTitle { get; }

	Literal PageHeader { get; }

	TextBox ParentUrlHiddenTextBox { get; }

	TextBox MappingsHiddenTextBox { get; }

	TextBox DeletedMappingsHiddenTextBox { get; }

	Literal NameAndInformation { get; }

	ListBox MappedPropertiesListBox { get; }

	Button AddMappingButton { get; }

	Button RemoveMappingButton { get; }

	InputFormCheckBox MapToContentCheckBox { get; }

	Button OkButton { get; }

	Button CancelButton { get; }

	string Title { get; }

	void SetActiveToolbar(SchemaUtilities.SchemaPageType type);
}
