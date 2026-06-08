using System.Data;

namespace Microsoft.SharePoint.WebControls;

internal interface IGantt
{
	DataTable DataSource { get; set; }

	SPList DataSourceList { get; }

	SPListItemCollection DataSourceItemCollection { set; }

	bool RequiresData { get; }
}
