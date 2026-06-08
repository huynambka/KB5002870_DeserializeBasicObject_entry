using System;
using System.Data;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class ManageWebApplicationsDataSourceView : DataTableDataSourceView
{
	private const string PortColumnName = "Port";

	private const string IsCentralAdminColumnName = "IsCentralAdmin";

	protected override string[] ColumnNames => new string[5] { "Id", "Name", "Url", "Port", "IsCentralAdmin" };

	protected override string DefaultSortExpression => "Url ASC";

	public ManageWebApplicationsDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)local.Services)
		{
			SPWebService val = (SPWebService)(object)((item is SPWebService) ? item : null);
			if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
			{
				continue;
			}
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)val.WebApplications)
			{
				DataRow dataRow = table.NewRow();
				dataRow["Id"] = SPHttpUtility.NoEncode(((SPPersistedObject)item2).Id.ToString("N"));
				dataRow["Name"] = SPHttpUtility.HtmlEncode(string.IsNullOrEmpty(((SPPersistedObject)item2).Name) ? item2.DefaultServerComment : ((SPPersistedObject)item2).Name);
				Uri responseUri = item2.GetResponseUri((SPUrlZone)0);
				dataRow["Url"] = SPHttpUtility.NoEncode((object)responseUri);
				dataRow["Port"] = SPHttpUtility.NoEncode((object)responseUri.Port);
				dataRow["IsCentralAdmin"] = (item2.IsAdministrationWebApplication ? "1" : "0");
				table.Rows.Add(dataRow);
			}
		}
	}
}
