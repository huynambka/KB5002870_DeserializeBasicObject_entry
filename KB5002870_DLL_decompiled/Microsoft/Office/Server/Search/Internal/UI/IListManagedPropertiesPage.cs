using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal interface IListManagedPropertiesPage
{
	SchemaManager SchemaMgr { get; }

	ToolBarButton NewPropertyButton { get; set; }

	SPGridView ListManagedProperties { get; set; }

	ToolBar LinksToolBar { get; }

	SPGridViewPager Pager { get; }

	TextBox ManagedPropertyTextBox { get; }

	MenuItemTemplate EditMapPropertyMenuItem { get; set; }

	MenuItemTemplate DeleteMenuItem { get; set; }

	MenuItemTemplate AboutImplicitPropertyMenuItem { get; set; }

	Label PropertyCount { get; set; }

	Label PageLevelErrorLabel { get; set; }

	Label PagePropertyRangeLabel { get; set; }

	ImageButton BtnDefaults { get; }

	ImageButton PreviousButton { get; }

	ImageButton NextButton { get; }

	TextBox FirstPropertyNameHiddenTextBox { get; }

	TextBox LastPropertyNameHiddenTextBox { get; }

	TextBox PreviousFirstPropertyNameHiddenTextBox { get; }

	TextBox PreviousLastPropertyNameHiddenTextBox { get; }

	TextBox FirstPropertyNumberHiddenTextBox { get; }

	TextBox LastPropertyNumberHiddenTextBox { get; }

	TextBox TraverseDirectionForwardHiddenTextBox { get; }
}
