using System;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UpgradeStatusDataSourceView : DataTableDataSourceView
{
	protected const string SessionIdColumnName = "SessionId";

	protected const string StartTimeColumnName = "StartTime";

	protected const string EndTimeColumnName = "EndTime";

	protected const string ErrorsColumnName = "Errors";

	protected const string WarningsColumnName = "Warnings";

	protected const string LogPathColumnName = "LogPath";

	private static readonly string[] s_columnNames = new string[7] { "SessionId", "Status", "Server", "EndTime", "Errors", "Warnings", "LogPath" };

	protected override string[] ColumnNames => s_columnNames;

	protected override string DefaultSortExpression => "StartTime DESC";

	public UpgradeStatusDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override DataTable CreateDataTable()
	{
		DataTable dataTable = ((DataTableDataSourceView)this).CreateDataTable();
		dataTable.Columns.Add(new DataColumn("StartTime", typeof(DateTime)));
		return dataTable;
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		SPWeb contextWeb = SPControl.GetContextWeb(((AdministrationDataSourceView)this).Context);
		contextWeb.AllowUnsafeUpdates = true;
		SPLock.CleanupStaleSession();
		SPUpgradeSessionCollection val = new SPUpgradeSessionCollection(SPFarm.Local);
		foreach (SPUpgradeSession item in (SPPersistedObjectCollection<SPUpgradeSession>)(object)val)
		{
			DataRow dataRow = table.NewRow();
			table.Rows.Add(dataRow);
			dataRow["SessionId"] = ((SPPersistedObject)item).Id;
			dataRow["Status"] = UpgradeStatusPage.UpgradeSessionStatus(item);
			dataRow["Server"] = item.Server;
			dataRow["StartTime"] = item.StartTime.ToString();
			dataRow["EndTime"] = item.LastUpdateTime.ToString();
			dataRow["Errors"] = item.ErrorCount.ToString();
			dataRow["Warnings"] = item.WarningCount.ToString();
			dataRow["LogPath"] = item.LogFilePath;
		}
	}
}
