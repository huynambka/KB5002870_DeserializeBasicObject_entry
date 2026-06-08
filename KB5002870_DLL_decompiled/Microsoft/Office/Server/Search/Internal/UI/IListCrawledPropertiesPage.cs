using System;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal interface IListCrawledPropertiesPage
{
	SchemaManager SchemaMgr { get; }

	TextBox CrawledPropertyTextBox { get; }

	DropDownList CategoryDropDownList { get; }

	CheckBox DisplayFullName { get; }

	ToolBar LinksToolBar { get; }

	SPGridViewPager Pager { get; }

	SPGridView ListCrawledProperties { get; }

	Label PropertyCount { get; }

	Label PageLevelErrorLabel { get; set; }

	string CategoryName { get; set; }

	string SearchText { get; set; }

	ImageButton BtnDefaults { get; }

	MenuItemTemplate EditMapPropertyMenuItem { get; set; }

	MenuItemTemplate PromotePropertyMenuItem { get; set; }

	string SecondPropertyName { get; set; }

	Guid SecondPropset { get; set; }

	string LastPropertyName { get; set; }

	Guid LastPropset { get; set; }
}
