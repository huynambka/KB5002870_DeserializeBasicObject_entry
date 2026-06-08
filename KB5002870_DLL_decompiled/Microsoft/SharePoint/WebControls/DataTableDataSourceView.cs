using System.Collections;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class DataTableDataSourceView : AdministrationDataSourceView
{
	protected const string DateTimeColumnName = "DateTime";

	protected const string IdColumnName = "Id";

	protected const string ItemColumnName = "ItemName";

	protected const string ManageLinkColumnName = "ManageLink";

	protected const string NameColumnName = "Name";

	protected const string ProvisionLinkColumnName = "UnprovisionLink";

	protected const string RoleColumnName = "Role";

	protected const string SelectItemScriptColumnName = "SelectItemScript";

	protected const string SelectScriptColumnName = "SelectScript";

	protected const string ServerColumnName = "Server";

	protected const string StatusColumnName = "Status";

	protected const string TypeColumnName = "Type";

	protected const string UnprovisionLinkColumnName = "UnprovisionLink";

	protected const string UrlColumnName = "Url";

	protected const string WebApplicationColumnName = "WebApplication";

	public override bool CanSort => true;

	protected virtual string DefaultSortExpression => null;

	protected abstract string[] ColumnNames { get; }

	protected DataTableDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override IEnumerable Select(DataSourceSelectArguments selectArguments)
	{
		DataTable dataTable = CreateDataTable();
		FillDataTable(dataTable, selectArguments);
		DataView defaultView = dataTable.DefaultView;
		string text = selectArguments.SortExpression.Trim();
		if (string.IsNullOrEmpty(text))
		{
			text = DefaultSortExpression;
		}
		if (!string.IsNullOrEmpty(text))
		{
			defaultView.Sort = text;
		}
		return defaultView;
	}

	protected abstract void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments);

	protected virtual DataTable CreateDataTable()
	{
		DataTable dataTable = new DataTable();
		for (int i = 0; i < ColumnNames.Length; i++)
		{
			dataTable.Columns.Add(new DataColumn(ColumnNames[i], typeof(string)));
		}
		return dataTable;
	}
}
