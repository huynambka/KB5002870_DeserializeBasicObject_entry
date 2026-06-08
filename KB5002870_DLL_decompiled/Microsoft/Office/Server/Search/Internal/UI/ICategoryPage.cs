using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal interface ICategoryPage
{
	SchemaManager SchemaMgr { get; }

	TextBox ParentUrlHiddenTextBox { get; }

	InputFormTextBox NameTextBox { get; }

	InputFormCheckBox MapToContentCheckBox { get; }

	InputFormCheckBox SearchableCheckBox { get; }

	InputFormCheckBox QueryableCheckBox { get; }

	InputFormCheckBox RetrievableCheckBox { get; }

	Button DeleteUnmappedButton { get; }

	Button OkButton { get; }

	Button CancelButton { get; }

	CategoryInfo Category { get; set; }

	string ParentUrl { get; set; }

	Label PageLevelInformation { get; set; }

	Label PageLevelErrorLabel { get; set; }
}
