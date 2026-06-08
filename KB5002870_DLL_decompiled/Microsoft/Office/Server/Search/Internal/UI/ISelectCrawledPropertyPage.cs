using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal interface ISelectCrawledPropertyPage
{
	SchemaManager SchemaMgr { get; }

	CategoryInfo Category { get; }

	ListBox PropertiesListBox { get; }

	TextBox FirstPropertyHiddenTextBox { get; }

	TextBox LastPropertyHiddenTextBox { get; }

	string FindString { get; }

	ManagedDataType Type { get; }

	ImageButton PreviousButton { get; }

	ImageButton NextButton { get; }

	Button CancelButton { get; }

	Button FindButton { get; }

	DropDownList CategoriesDropDownList { get; }

	TextBox FindStringHiddenTextBox { get; }

	TextBox CrawledPropertyNameTextBox { get; }

	InputFormCustomValidator SelectedPropertyValidator { get; }

	string ManagedPropertyName { get; }
}
