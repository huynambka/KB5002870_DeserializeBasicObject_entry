using System;
using System.Collections;
using System.Data;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class HealthDataSourceView : AdministrationDataSourceView
{
	private int m_TotalRowCount = -1;

	private DataTable m_HealthReportDataTable;

	protected SPHealthReportFactory m_ReportFactory = new SPHealthReportFactory();

	internal SPHealthReportFactory ReportFactory => m_ReportFactory;

	internal DataTable HealthReportDataTable => m_HealthReportDataTable;

	public override bool CanRetrieveTotalRowCount => true;

	protected override int TotalRowCount => m_TotalRowCount;

	public HealthDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
		: base(owner, viewName, context)
	{
	}//IL_0008: Unknown result type (might be due to invalid IL or missing references)
	//IL_0012: Expected O, but got Unknown


	protected override void ParseParameters(IDictionary parameterValues)
	{
		((AdministrationDataSourceView)this).ParseParameters(parameterValues);
		string text = parameterValues["ServerId"] as string;
		if (!string.IsNullOrEmpty(text) && (SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null)
		{
			SPPersistedObject obj = SPFarm.Local.GetObject(new Guid(text));
			SPServer val = (SPServer)(object)((obj is SPServer) ? obj : null);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				ReportFactory.ServerName = ((SPPersistedObject)val).Name;
			}
		}
		string text2 = parameterValues["WebApplicationId"] as string;
		if (!string.IsNullOrEmpty(text2))
		{
			ReportFactory.Scope = (SPHealthReportScope)1;
			ReportFactory.ScopeId = new Guid(text2);
		}
		string text3 = parameterValues["HealthReportRange"] as string;
		if (!string.IsNullOrEmpty(text3))
		{
			switch (text3)
			{
			case "Daily":
				ReportFactory.StartTime = DateTime.Now.AddDays(-1.0);
				break;
			case "Weekly":
				ReportFactory.StartTime = DateTime.Now.AddDays(-7.0);
				break;
			case "Monthly":
				ReportFactory.StartTime = DateTime.Now.AddMonths(-1);
				break;
			}
		}
		else
		{
			ReportFactory.StartTime = DateTime.Now.AddDays(-1.0);
		}
		if (!int.TryParse(parameterValues["HealthReportReturnItems"].ToString(), out var result))
		{
			result = 25;
		}
		ReportFactory.MaxReturnItems = result;
		if (SPThreadContext.Items["UrlTrimmedFields"] != null)
		{
			ReportFactory.PerformUrlTrimming = true;
			ReportFactory.UrlFields = (string[])SPThreadContext.Items["UrlTrimmedFields"];
		}
	}

	protected override IEnumerable Select(DataSourceSelectArguments selectArguments)
	{
		if (m_HealthReportDataTable == null)
		{
			m_HealthReportDataTable = RetrieveDataTable();
		}
		string text = selectArguments.SortExpression.Trim();
		DataView defaultView = m_HealthReportDataTable.DefaultView;
		if (!string.IsNullOrEmpty(text))
		{
			defaultView.Sort = text;
		}
		return defaultView;
	}

	protected DataTable RetrieveDataTable()
	{
		DataTable reportData = m_ReportFactory.GetReportData(((DataSourceView)this).Name);
		m_TotalRowCount = reportData.Rows.Count;
		return reportData;
	}
}
