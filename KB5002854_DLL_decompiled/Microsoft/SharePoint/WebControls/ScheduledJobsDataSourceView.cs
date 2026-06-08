using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class ScheduledJobsDataSourceView : JobStatusDataSourceView
{
	private enum ScheduledJobsFields
	{
		ServiceId,
		WebApplicationId,
		ServerId,
		JobId,
		StartTime
	}

	private int m_totalRowCount = -1;

	private static readonly string[] s_columnNames = new string[5] { "ItemName", "ManageLink", "Server", "WebApplication", "StartTimeString" };

	protected override string[] ColumnNames => s_columnNames;

	protected override string DefaultSortExpression => string.Format(CultureInfo.InvariantCulture, "{0},{1} ASC", new object[2] { "DateTime", "ItemName" });

	public override bool CanPage => true;

	public override bool CanRetrieveTotalRowCount => true;

	protected override int TotalRowCount => m_totalRowCount;

	public ScheduledJobsDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override DataTable CreateDataTable()
	{
		DataTable dataTable = ((DataTableDataSourceView)this).CreateDataTable();
		dataTable.Columns.Add(new DataColumn("DateTime", typeof(DateTime)));
		return dataTable;
	}

	protected override void AddFarm(SPFarm farm, DataTable table, DataSourceSelectArguments selectArguments)
	{
		GetScheduledJobs(null, null, null, null, table, selectArguments);
	}

	protected override void AddService(SPService service, DataTable table, DataSourceSelectArguments selectArguments)
	{
		GetScheduledJobs(null, service, null, null, table, selectArguments);
	}

	protected override void AddWebApplication(SPWebApplication webapp, DataTable table, DataSourceSelectArguments selectArguments)
	{
		GetScheduledJobs(null, null, webapp, null, table, selectArguments);
	}

	protected override void AddServer(SPServer server, DataTable table, DataSourceSelectArguments selectArguments)
	{
		GetScheduledJobs(server, null, null, null, table, selectArguments);
	}

	protected override void AddJobDefinition(SPJobDefinition jobDefinition, DataTable table, DataSourceSelectArguments selectArguments)
	{
		GetScheduledJobs(null, null, null, jobDefinition, table, selectArguments);
	}

	private void GetScheduledJobs(SPServer server, SPService service, SPWebApplication webApplication, SPJobDefinition jobDefinition, DataTable table, DataSourceSelectArguments selectArguments)
	{
		int value = selectArguments.MaximumRows + 1;
		SPSqlCommand val = SPStoredProceduresConfig.proc_GetTimerScheduledJobs(((SPPersistedObject)(object)service != (SPPersistedObject)null) ? new Guid?(((SPPersistedObject)service).Id) : ((Guid?)null), ((SPPersistedObject)(object)webApplication != (SPPersistedObject)null) ? new Guid?(((SPPersistedObject)webApplication).Id) : ((Guid?)null), ((SPPersistedObject)(object)server != (SPPersistedObject)null) ? new Guid?(((SPPersistedObject)server).Id) : ((Guid?)null), ((SPPersistedObject)(object)jobDefinition != (SPPersistedObject)null) ? new Guid?(((SPPersistedObject)jobDefinition).Id) : ((Guid?)null), (int?)selectArguments.StartRowIndex, (int?)value);
		try
		{
			SPFarm local = SPFarm.Local;
			int num = 0;
			using (SqlDataReader sqlDataReader = ((SPDatabase)SPConfigurationDatabase.Local).SqlSession.ExecuteReader(SPSqlCommand.op_Implicit(val), CommandBehavior.CloseConnection))
			{
				while (sqlDataReader.Read())
				{
					num++;
					if (num > selectArguments.MaximumRows)
					{
						break;
					}
					DataRow dataRow = table.NewRow();
					Guid guid = sqlDataReader.GetGuid(3);
					Guid guid2 = sqlDataReader.GetGuid(2);
					DateTime dateTime = sqlDataReader.GetDateTime(4);
					SPJobDefinition val2 = jobDefinition;
					if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
					{
						SPPersistedObject obj = local.GetObject(guid);
						val2 = (SPJobDefinition)(object)((obj is SPJobDefinition) ? obj : null);
						if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
						{
							continue;
						}
					}
					SPServer val3 = server;
					if ((SPPersistedObject)(object)val3 == (SPPersistedObject)null)
					{
						SPPersistedObject obj2 = local.GetObject(guid2);
						val3 = (SPServer)(object)((obj2 is SPServer) ? obj2 : null);
						if ((SPPersistedObject)(object)val3 == (SPPersistedObject)null)
						{
							continue;
						}
					}
					string text = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/JobEdit.aspx", "JobId", ((SPPersistedObject)val2).Id.ToString());
					int num2 = 0;
					if (selectArguments.MaximumRows > 0)
					{
						num2 = selectArguments.StartRowIndex / selectArguments.MaximumRows;
					}
					string text2 = ((AdministrationDataSourceView)this).Context.Request.Path;
					if (num2 > 0)
					{
						text2 = SPUtilityInternal.AppendQueryStringParameterToUrl(text2, "ScheduledIndex", selectArguments.StartRowIndex.ToString());
					}
					text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "Source", text2);
					dataRow["ManageLink"] = SPHttpUtility.NoEncode(text);
					dataRow["ItemName"] = SPHttpUtility.NoEncode(((SPPersistedObject)val2).DisplayName);
					dataRow["Server"] = SPHttpUtility.NoEncode(((SPPersistedObject)val3).DisplayName);
					dataRow["DateTime"] = dateTime;
					dataRow["StartTimeString"] = SPUtility.FormatDate(SPContext.Current.Web, dateTime, (SPDateFormat)0);
					if ((SPPersistedObject)(object)val2.WebApplication != (SPPersistedObject)null)
					{
						dataRow["WebApplication"] = SPHttpUtility.NoEncode(((SPPersistedObject)val2.WebApplication).DisplayName);
					}
					table.Rows.Add(dataRow);
				}
			}
			m_totalRowCount = selectArguments.StartRowIndex + num;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
