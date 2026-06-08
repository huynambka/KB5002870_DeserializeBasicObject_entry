using System;
using System.Collections;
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
public class SelectWebApplicationDataSourceView : DataTableDataSourceView
{
	private const string PortColumnName = "Port";

	private WebApplicationShowMode m_mode;

	private static readonly string[] s_columnNames = new string[4] { "Id", "Name", "Url", "Port" };

	protected override string[] ColumnNames => s_columnNames;

	protected override string DefaultSortExpression => "Name ASC";

	public SelectWebApplicationDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		string value = (string)parameterValues["QueryStringMode"];
		if (!string.IsNullOrEmpty(value))
		{
			m_mode = (WebApplicationShowMode)Enum.Parse(typeof(WebApplicationShowMode), value);
		}
		else
		{
			m_mode = WebApplicationShowMode.All;
		}
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		SPFarm local = SPFarm.Local;
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)local.Services)
		{
			SPWebService val = (SPWebService)(object)((item is SPWebService) ? item : null);
			if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
			{
				continue;
			}
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)val.WebApplications)
			{
				bool flag = true;
				WebApplicationShowMode mode = m_mode;
				if (mode == WebApplicationShowMode.NoAdministration)
				{
					flag = !item2.IsAdministrationWebApplication;
				}
				if (flag)
				{
					DataRow dataRow = table.NewRow();
					table.Rows.Add(dataRow);
					dataRow["Id"] = SPHttpUtility.NoEncode((object)((SPPersistedObject)item2).Id);
					dataRow["Name"] = SPHttpUtility.HtmlEncode(string.IsNullOrEmpty(((SPPersistedObject)item2).Name) ? item2.DefaultServerComment : ((SPPersistedObject)item2).Name);
					Uri responseUri = item2.GetResponseUri((SPUrlZone)0);
					dataRow["Url"] = SPHttpUtility.NoEncode((object)responseUri);
					dataRow["Port"] = SPHttpUtility.NoEncode((object)responseUri.Port);
				}
			}
		}
	}
}
