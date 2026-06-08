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
public sealed class JobDefinitionsDataSourceView : TimerJobDataSourceView
{
	private const string ScheduleColumnName = "Schedule";

	private int m_pageIndex;

	private static readonly string[] s_columnNames = new string[5] { "Id", "ItemName", "ManageLink", "WebApplication", "Schedule" };

	protected override string[] ColumnNames => s_columnNames;

	protected override string DefaultSortExpression => "ItemName ASC";

	public JobDefinitionsDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}

	protected override void ParseParameters(IDictionary parameterValues)
	{
		m_pageIndex = (int)parameterValues["PageIndex"];
		base.ParseParameters(parameterValues);
	}

	protected override void AddFarm(SPFarm farm, DataTable table, DataSourceSelectArguments selectArguments)
	{
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)farm.Services)
		{
			AddService(item, table, selectArguments);
		}
	}

	protected override void AddService(SPService service, DataTable table, DataSourceSelectArguments selectArguments)
	{
		SPJobDefinitionCollection jobDefinitions = service.JobDefinitions;
		foreach (SPJobDefinition item in (SPPersistedObjectCollection<SPJobDefinition>)(object)jobDefinitions)
		{
			AddRow(item, table, selectArguments);
		}
		SPWebService val = (SPWebService)(object)((service is SPWebService) ? service : null);
		if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
		{
			return;
		}
		SPWebApplicationCollection webApplications = val.WebApplications;
		foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)webApplications)
		{
			AddWebApplication(item2, table, selectArguments);
		}
	}

	protected override void AddWebApplication(SPWebApplication webapp, DataTable table, DataSourceSelectArguments selectArguments)
	{
		SPJobDefinitionCollection jobDefinitions = webapp.JobDefinitions;
		foreach (SPJobDefinition item in (SPPersistedObjectCollection<SPJobDefinition>)(object)jobDefinitions)
		{
			AddRow(item, table, selectArguments);
		}
	}

	private void AddRow(SPJobDefinition jd, DataTable table, DataSourceSelectArguments selectArguments)
	{
		if (!(jd is SPConfigurationRefreshJobDefinition) && !(jd is SPDatabaseLocksJobDefinition))
		{
			DataRow dataRow = table.NewRow();
			dataRow["Id"] = SPHttpUtility.NoEncode((object)((SPPersistedObject)jd).Id);
			dataRow["ItemName"] = SPHttpUtility.NoEncode((!string.IsNullOrEmpty(((SPPersistedObject)jd).DisplayName)) ? ((SPPersistedObject)jd).DisplayName : (string.IsNullOrEmpty(((SPPersistedObject)jd).Name) ? AdminUtil.GetResource("TimerJobs_Empty") : ((SPPersistedObject)jd).Name));
			string text = SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/JobEdit.aspx", "JobId", ((SPPersistedObject)jd).Id.ToString());
			string text2 = ((AdministrationDataSourceView)this).Context.Request.Path;
			if (m_pageIndex > 0)
			{
				text2 = SPUtilityInternal.AppendQueryStringParameterToUrl(text2, "PageIndex", m_pageIndex);
			}
			text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "Source", text2);
			dataRow["ManageLink"] = SPHttpUtility.NoEncode(text);
			if ((SPPersistedObject)(object)jd.WebApplication != (SPPersistedObject)null)
			{
				dataRow["WebApplication"] = SPHttpUtility.NoEncode(((SPPersistedObject)jd.WebApplication).DisplayName);
			}
			string text3 = string.Empty;
			try
			{
				text3 = ((!jd.IsDisabled) ? jd.Schedule.Description : AdminUtil.GetResource("TimerJobs_Disabled"));
			}
			catch (Exception)
			{
			}
			dataRow["Schedule"] = SPHttpUtility.NoEncode(text3);
			table.Rows.Add(dataRow);
		}
	}
}
