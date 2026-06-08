using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class JobHistoryDataSourceView : JobStatusDataSourceView
{
	private const string EndTimeColumnName = "EndTime";

	internal const string EndTimeStringColumnName = "EndTimeString";

	private const string DurationColumnName = "Duration";

	internal const string DurationStringColumnName = "DurationString";

	private const string StatusUrlColumnName = "StatusUrl";

	private int m_previousPageIndex = -1;

	private long m_previousPageFirstRowId = -1L;

	private long m_previousPageLastRowId = -1L;

	private int m_totalRowCount = -1;

	private static readonly string[] s_columnNames = new string[10] { "Id", "ItemName", "ManageLink", "JobId", "Server", "WebApplication", "Status", "StatusUrl", "EndTimeString", "DurationString" };

	protected override string[] ColumnNames => s_columnNames;

	public override bool CanPage => true;

	public override bool CanRetrieveTotalRowCount => true;

	protected override string DefaultSortExpression => "EndTime DESC";

	protected override int TotalRowCount => m_totalRowCount;

	public JobHistoryDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_previousPageIndex = (int)parameterValues["PreviousPageIndex"];
		if (!long.TryParse((string)parameterValues["PreviousPageFirstRowDataKey"], out m_previousPageFirstRowId))
		{
			m_previousPageFirstRowId = -1L;
		}
		if (!long.TryParse((string)parameterValues["PreviousPageLastRowDataKey"], out m_previousPageLastRowId))
		{
			m_previousPageLastRowId = -1L;
		}
		base.ParseParameters(parameterValues);
	}

	protected override DataTable CreateDataTable()
	{
		DataTable dataTable = ((DataTableDataSourceView)this).CreateDataTable();
		dataTable.Columns.Add(new DataColumn("EndTime", typeof(DateTime)));
		dataTable.Columns.Add(new DataColumn("Duration", typeof(TimeSpan)));
		return dataTable;
	}

	protected override void FillDataTable(DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)base.Mode == 5)
		{
			GetJobHistory((SPPersistedObject)(object)SPFarm.Local, (SPRunningJobStatus)3, table, selectArguments);
		}
		base.FillDataTable(table, selectArguments);
	}

	protected override void AddFarm(SPFarm farm, DataTable table, DataSourceSelectArguments selectArguments)
	{
		GetJobHistory((SPPersistedObject)(object)farm, table, selectArguments);
	}

	protected override void AddService(SPService service, DataTable table, DataSourceSelectArguments selectArguments)
	{
		GetJobHistory((SPPersistedObject)(object)service, table, selectArguments);
	}

	protected override void AddWebApplication(SPWebApplication webapp, DataTable table, DataSourceSelectArguments selectArguments)
	{
		GetJobHistory((SPPersistedObject)(object)webapp, table, selectArguments);
	}

	protected override void AddServer(SPServer server, DataTable table, DataSourceSelectArguments selectArguments)
	{
		GetJobHistory((SPPersistedObject)(object)server, table, selectArguments);
	}

	protected override void AddJobDefinition(SPJobDefinition jobDefinition, DataTable table, DataSourceSelectArguments selectArguments)
	{
		GetJobHistory((SPPersistedObject)(object)jobDefinition, table, selectArguments);
	}

	private void GetJobHistory(SPPersistedObject parent, DataTable table, DataSourceSelectArguments selectArguments)
	{
		GetJobHistory(parent, null, table, selectArguments);
	}

	private void GetJobHistory(SPPersistedObject parent, SPRunningJobStatus? jobStatus, DataTable table, DataSourceSelectArguments selectArguments)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		long num = -1L;
		long num2 = -1L;
		int num3 = 0;
		if (selectArguments.MaximumRows > 0)
		{
			num3 = selectArguments.StartRowIndex / selectArguments.MaximumRows;
		}
		bool flag = num3 > m_previousPageIndex;
		if (flag)
		{
			if (m_previousPageLastRowId >= 0)
			{
				num = m_previousPageLastRowId - 1;
			}
		}
		else
		{
			num2 = m_previousPageFirstRowId + 1;
		}
		HistoryScope historyScope = SPJobHistoryEnumerator.GetHistoryScope(parent);
		uint num4 = (uint)(selectArguments.MaximumRows + 1);
		IEnumerator<SPJobHistory> enumerator = (IEnumerator<SPJobHistory>)(jobStatus.HasValue ? new SPJobHistoryEnumerator(parent.Farm, jobStatus.Value, num2, num, num4) : new SPJobHistoryEnumerator(parent.Farm, historyScope, parent.Id, num2, num, num4));
		using (enumerator)
		{
			SPFarm local = SPFarm.Local;
			int num5 = 0;
			while (enumerator.MoveNext())
			{
				num5++;
				if (num5 > selectArguments.MaximumRows)
				{
					break;
				}
				DataRow dataRow = table.NewRow();
				SPJobHistory current = enumerator.Current;
				Guid jobDefinitionId = current.JobDefinitionId;
				SPPersistedObject obj = local.GetObject(jobDefinitionId);
				SPJobDefinition val = (SPJobDefinition)(object)((obj is SPJobDefinition) ? obj : null);
				if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
				{
					string text = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/JobEdit.aspx", "JobId", jobDefinitionId.ToString());
					string text2 = ((AdministrationDataSourceView)this).Context.Request.Path;
					if (num3 > 0)
					{
						text2 = AppendPageParameters(text2, flag, selectArguments);
					}
					text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "Source", text2);
					dataRow["ManageLink"] = SPHttpUtility.NoEncode(text);
				}
				long historyId = current.HistoryId;
				dataRow["Id"] = SPHttpUtility.NoEncode((object)historyId);
				string text3 = "/_admin/TimerJobHistory.aspx";
				if (num3 > 0)
				{
					text3 = AppendPageParameters(text3, flag, selectArguments);
				}
				text3 = SPUtilityInternal.AppendQueryStringParameterToUrl(text3, "SelectedId", historyId.ToString(CultureInfo.InvariantCulture.NumberFormat));
				dataRow["StatusUrl"] = SPHttpUtility.NoEncode(text3);
				FillRow(dataRow, current, addDateTimeColumns: true);
				table.Rows.Add(dataRow);
			}
			m_totalRowCount = selectArguments.StartRowIndex + num5;
		}
	}

	private string AppendPageParameters(string sourceUrl, bool movePageForward, DataSourceSelectArguments selectArguments)
	{
		sourceUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(sourceUrl, "HistoryIndex", selectArguments.StartRowIndex.ToString(CultureInfo.InvariantCulture));
		sourceUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(sourceUrl, "HistoryPageForward", (!movePageForward) ? "false" : "true");
		sourceUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(sourceUrl, "HistoryId", (!movePageForward) ? m_previousPageFirstRowId.ToString(CultureInfo.InvariantCulture) : m_previousPageLastRowId.ToString(CultureInfo.InvariantCulture));
		return sourceUrl;
	}

	internal static void FillRow(DataRow row, SPJobHistory jobHistory, bool addDateTimeColumns)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		row["ItemName"] = SPHttpUtility.NoEncode(jobHistory.JobDefinitionTitle);
		row["Server"] = SPHttpUtility.NoEncode(jobHistory.ServerName);
		row["WebApplication"] = SPHttpUtility.NoEncode(jobHistory.WebApplicationName);
		row["Status"] = SPHttpUtility.NoEncode(TimerJobsPage.LocalizeJobStatus(jobHistory.Status));
		TimeSpan timeSpan = jobHistory.EndTime - jobHistory.StartTime;
		if (addDateTimeColumns)
		{
			row["EndTime"] = jobHistory.EndTime;
			row["Duration"] = timeSpan;
		}
		row["EndTimeString"] = SPUtility.FormatDate(SPContext.Current.Web, jobHistory.EndTime, (SPDateFormat)0);
		row["DurationString"] = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, AdminUtil.GetResource("Timer_DurationFormat"), new object[3]
		{
			(int)timeSpan.TotalHours,
			timeSpan.Minutes,
			timeSpan.Seconds
		}));
	}
}
