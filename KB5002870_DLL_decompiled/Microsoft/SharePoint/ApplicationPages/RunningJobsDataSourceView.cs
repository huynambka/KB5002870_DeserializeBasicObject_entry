using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class RunningJobsDataSourceView : JobStatusDataSourceView
{
	private const string ProgressColumnName = "Progress";

	private int m_pageIndex;

	private static readonly string[] s_columnNames = new string[6] { "ItemName", "ManageLink", "Server", "Status", "Progress", "StartTimeString" };

	protected override string[] ColumnNames => s_columnNames;

	protected override string DefaultSortExpression => "DateTime ASC";

	public RunningJobsDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_pageIndex = (int)parameterValues["PageIndex"];
		base.ParseParameters(parameterValues);
	}

	protected override DataTable CreateDataTable()
	{
		DataTable dataTable = ((DataTableDataSourceView)this).CreateDataTable();
		dataTable.Columns.Add(new DataColumn("DateTime", typeof(DateTime)));
		return dataTable;
	}

	protected override void AddFarm(SPFarm farm, DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SPRunningJobCollection val = new SPRunningJobCollection(farm);
		foreach (SPRunningJob item in (SPBaseCollection)val)
		{
			SPRunningJob rj = item;
			AddRow(rj, table, selectArguments);
		}
	}

	protected override void AddService(SPService service, DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SPRunningJobCollection runningJobs = service.RunningJobs;
		foreach (SPRunningJob item in (SPBaseCollection)runningJobs)
		{
			SPRunningJob rj = item;
			AddRow(rj, table, selectArguments);
		}
	}

	protected override void AddWebApplication(SPWebApplication webapp, DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SPRunningJobCollection runningJobs = webapp.RunningJobs;
		foreach (SPRunningJob item in (SPBaseCollection)runningJobs)
		{
			SPRunningJob rj = item;
			AddRow(rj, table, selectArguments);
		}
	}

	protected override void AddServer(SPServer server, DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SPRunningJobCollection val = new SPRunningJobCollection(server);
		foreach (SPRunningJob item in (SPBaseCollection)val)
		{
			SPRunningJob rj = item;
			AddRow(rj, table, selectArguments);
		}
	}

	protected override void AddJobDefinition(SPJobDefinition jobDefinition, DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SPRunningJobCollection val = new SPRunningJobCollection(jobDefinition);
		foreach (SPRunningJob item in (SPBaseCollection)val)
		{
			SPRunningJob rj = item;
			AddRow(rj, table, selectArguments);
		}
	}

	private void AddRow(SPRunningJob rj, DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = table.NewRow();
		if ((SPPersistedObject)(object)rj.JobDefinition != (SPPersistedObject)null)
		{
			string text = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/JobEdit.aspx", "JobId", rj.JobDefinitionId.ToString());
			string text2 = ((AdministrationDataSourceView)this).Context.Request.Path;
			if (m_pageIndex > 0)
			{
				text2 = SPUtilityInternal.AppendQueryStringParameterToUrl(text2, "RunningIndex", m_pageIndex.ToString());
			}
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "Source", text2);
			dataRow["ManageLink"] = SPHttpUtility.NoEncode(text);
		}
		dataRow["ItemName"] = SPHttpUtility.NoEncode(string.IsNullOrEmpty(rj.JobDefinitionTitle) ? AdminUtil.GetResource("TimerJobs_Empty") : rj.JobDefinitionTitle);
		dataRow["Server"] = SPHttpUtility.NoEncode(rj.ServerName);
		dataRow["Status"] = SPHttpUtility.NoEncode(TimerJobsPage.LocalizeJobStatus(rj.Status));
		dataRow["Progress"] = SPHttpUtility.NoEncode(Unit.Percentage(rj.PercentageDone).ToString(CultureInfo.CurrentCulture));
		DateTime startTime = rj.StartTime;
		dataRow["DateTime"] = startTime;
		dataRow["StartTimeString"] = SPUtility.FormatDate(SPContext.Current.Web, startTime, (SPDateFormat)0);
		table.Rows.Add(dataRow);
	}
}
