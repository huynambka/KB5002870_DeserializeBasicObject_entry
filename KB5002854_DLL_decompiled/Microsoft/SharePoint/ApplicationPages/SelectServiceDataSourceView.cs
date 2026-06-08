using System.Data;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SelectServiceDataSourceView : DataTableDataSourceView
{
	private static readonly string[] s_columnNames = new string[3] { "Id", "Type", "Name" };

	protected override string[] ColumnNames => s_columnNames;

	protected override string DefaultSortExpression => "Type ASC";

	public SelectServiceDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		SPFarm local = SPFarm.Local;
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)local.Services)
		{
			DataRow dataRow = table.NewRow();
			table.Rows.Add(dataRow);
			dataRow["Id"] = SPHttpUtility.NoEncode((object)((SPPersistedObject)item).Id);
			dataRow["Type"] = SPHttpUtility.HtmlEncode(((SPPersistedObject)item).TypeName);
			dataRow["Name"] = SPHttpUtility.NoEncode(((SPPersistedObject)item).DisplayName);
		}
	}
}
