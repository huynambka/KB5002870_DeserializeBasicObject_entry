using System.Collections;
using System.Data;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ContentDatabasesDataSourceView : DataTableDataSourceView
{
	private const string CurrentSiteCountColumnName = "CurrentSiteCount";

	private const string WarningSiteCountColumnName = "WarningSiteCount";

	private const string MaxSitecountColumnName = "MaxSiteCount";

	private const string PreferredTimerServerColumnName = "PreferredTimerServer";

	private SPWebApplication m_webApp;

	protected override string[] ColumnNames => new string[5] { "Name", "NextPage", "Status", "ReadOnly", "PreferredTimerServer" };

	protected override string DefaultSortExpression => "Name ASC";

	public ContentDatabasesDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override DataTable CreateDataTable()
	{
		DataTable dataTable = ((DataTableDataSourceView)this).CreateDataTable();
		dataTable.Columns.Add(new DataColumn("CurrentSiteCount", typeof(int)));
		dataTable.Columns.Add(new DataColumn("WarningSiteCount", typeof(int)));
		dataTable.Columns.Add(new DataColumn("MaxSiteCount", typeof(int)));
		return dataTable;
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_webApp = AdministrationDataSourceView.GetFarmObject<SPWebApplication>(parameterValues, "WebApplicationId");
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)m_webApp == (SPPersistedObject)null)
		{
			return;
		}
		foreach (SPContentDatabase contentDatabase in m_webApp.ContentDatabases)
		{
			contentDatabase.UpdateSiteCount(-1);
			DataRow dataRow = table.NewRow();
			dataRow["Name"] = SPHttpUtility.HtmlEncode(((SPPersistedObject)contentDatabase).Name);
			dataRow["NextPage"] = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/oldcntdb.aspx", "DatabaseId", ((SPPersistedObject)contentDatabase).Id);
			dataRow["CurrentSiteCount"] = contentDatabase.CurrentSiteCount;
			dataRow["Status"] = SPHttpUtility.NoEncode(AdminUtil.GetStatusDisplayName(((SPPersistedObject)contentDatabase).Status));
			dataRow["ReadOnly"] = (((SPDatabase)contentDatabase).IsReadOnly ? SPHttpUtility.NoEncode(SPResource.GetString("Yes", new object[0])) : SPHttpUtility.NoEncode(SPResource.GetString("No", new object[0])));
			dataRow["WarningSiteCount"] = contentDatabase.WarningSiteCount;
			dataRow["MaxSiteCount"] = contentDatabase.MaximumSiteCount;
			if ((SPPersistedObject)(object)contentDatabase.PreferredTimerServiceInstance != (SPPersistedObject)null)
			{
				dataRow["PreferredTimerServer"] = SPHttpUtility.HtmlEncode(((SPPersistedObject)((SPServiceInstance)contentDatabase.PreferredTimerServiceInstance).Server).DisplayName);
			}
			table.Rows.Add(dataRow);
		}
	}
}
