using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class SelectAlternateUrlCollectionDataSourceView : DataTableDataSourceView
{
	private static readonly string[] s_columnNames = new string[3] { "Id", "Name", "Url" };

	protected override string[] ColumnNames => s_columnNames;

	protected override string DefaultSortExpression => "Name ASC";

	public SelectAlternateUrlCollectionDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		SPFarm local = SPFarm.Local;
		foreach (SPAlternateUrlCollection item in (SPPersistedObjectCollection<SPAlternateUrlCollection>)(object)local.AlternateUrlCollections)
		{
			DataRow dataRow = table.NewRow();
			table.Rows.Add(dataRow);
			dataRow["Id"] = SPHttpUtility.NoEncode((object)((SPPersistedObject)item).Id);
			dataRow["Name"] = SPHttpUtility.HtmlEncode(((SPPersistedObject)item).DisplayName);
			SPAlternateUrl responseUrl = item.GetResponseUrl((SPUrlZone)0);
			if (responseUrl != null)
			{
				dataRow["Url"] = SPHttpUtility.NoEncode(responseUrl.IncomingUrl);
			}
		}
	}
}
