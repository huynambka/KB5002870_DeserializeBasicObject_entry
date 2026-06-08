using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal interface ISelectManagedPropertyPage
{
	SchemaManager SchemaMgr { get; }

	InputFormControl HelpLabel { get; }

	ListBox PropertiesListBox { get; }

	InputFormCustomValidator SelectedPropertyValidator { get; }

	Button OkButton { get; }

	Button CancelButton { get; }

	string CrawledPropertyName { get; }

	string FindString { get; }

	TextBox FindStringHiddenTextBox { get; }

	TextBox ManagedPropertyNameTextBox { get; }

	Button FindButton { get; }
}
