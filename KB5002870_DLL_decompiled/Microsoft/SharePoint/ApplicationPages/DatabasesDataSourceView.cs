using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DatabasesDataSourceView : DataTableDataSourceView
{
	protected override string[] ColumnNames => new string[5] { "SqlInstance", "Database", "Type", "Status", "DatabaseName" };

	protected override string DefaultSortExpression => "Database ASC";

	public DatabasesDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	private string TypeName(string name)
	{
		int num = name.LastIndexOf('.');
		if (num > 0 && name.Length > num + 1)
		{
			return name.Substring(num + 1);
		}
		return name;
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(((AdministrationDataSourceView)this).Context);
		contextWeb.AllowUnsafeUpdates = true;
		SPLock.CleanupStaleSession();
		SPPersistedTypeCollection<SPDatabase> val = new SPPersistedTypeCollection<SPDatabase>(local);
		_ = SPManager.Instance;
		foreach (SPDatabase item in val)
		{
			string text;
			try
			{
				text = SPDatabaseSchemaVersionList.Status(item, ((SPPersistedUpgradableObject)item).NeedsUpgrade, ((SPPersistedUpgradableObject)item).NeedsUpgradeIncludeChildren, ((SPPersistedUpgradableObject)item).IsBackwardsCompatible);
			}
			catch (SqlException)
			{
				text = SPResource.GetString("DatabaseNotResponding", new object[0]);
			}
			DataRow dataRow = table.NewRow();
			if (item is SPContentDatabase)
			{
				dataRow["database"] = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, "<a id=\"db_{0}\" href=\"oldcntdb.aspx?DatabaseId={{{1}}}&Source=DatabaseStatus.aspx\">{0}</a>", new object[2]
				{
					SPHttpUtility.HtmlEncode(((SPPersistedObject)item).Name),
					((SPPersistedObject)item).Id
				}));
			}
			else
			{
				dataRow["Database"] = SPHttpUtility.HtmlEncode(((SPPersistedObject)item).Name);
			}
			dataRow["DatabaseName"] = ((SPPersistedObject)item).Name;
			dataRow["SqlInstance"] = SPHttpUtility.HtmlEncode(item.ServiceInstance.NormalizedDataSource);
			dataRow["Type"] = SPHttpUtility.HtmlEncode(TypeName(((SPPersistedObject)item).TypeName));
			dataRow["Status"] = SPHttpUtility.NoEncode(text);
			table.Rows.Add(dataRow);
		}
	}
}
