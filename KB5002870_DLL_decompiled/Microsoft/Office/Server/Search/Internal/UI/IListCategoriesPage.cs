using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

internal interface IListCategoriesPage
{
	SchemaManager SchemaMgr { get; }

	SPGridView ListCategoriesProperties { get; }

	SPGridViewPager Pager { get; }

	ToolBar LinksToolBar { get; }

	MenuItemTemplate EditCategoryMenuItem { get; set; }

	Label PageLevelErrorLabel { get; set; }
}
