using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration.SiteHealth;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteHealthCheckResultsPage : LayoutsPageBase
{
	private const int messageColumn = 0;

	private const int actionColumn = 1;

	protected Label tableHeader;

	protected Label tableBody;

	protected GridView gridView;

	private List<SPSiteHealthRule> siteHealthRules;

	private List<SPSiteHealthResult> passedResults;

	private List<SPSiteHealthResult> failedWarningResults;

	private List<SPSiteHealthResult> failedErrorResults;

	protected override bool RequireSiteAdministrator => true;

	protected void RefreshResults(object sender, EventArgs e)
	{
		SiteUpgradeHelper.PerformSiteHealthCheck(((UnsecuredLayoutsPageBase)this).Site);
	}

	protected void Repair(object sender, EventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (sender is Button button)
		{
			SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
			SPSiteHealthChecker val = new SPSiteHealthChecker(contextSite);
			Guid guid = new Guid(button.ID);
			SPSiteHealthSummary val2 = val.Test(guid, true);
			SPSiteHealthResult val3 = val2.Results[0];
			SPSqlCommand val4 = SPStoredProceduresContent.proc_StoreSiteHealthCheckResults((Guid?)contextSite.ID, (Guid?)val3.Rule.Id, (byte?)(byte)val3.Status, val3.Message);
			try
			{
				contextSite.SqlSession.ExecuteNonQuery(SPSqlCommand.op_Implicit(val4));
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
			PopulateGridView();
		}
	}

	protected override void OnLoad(EventArgs eventArgs)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(eventArgs);
		if (((Page)this).IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		PopulateGridView();
	}

	private void PopulateGridView()
	{
		DataTable table = PopulateDataTable();
		DataView dataSource = new DataView(table);
		if (failedErrorResults.Count > 0)
		{
			tableBody.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("sitehealthcheckresults_TableBody_error", new object[0]);
		}
		else if (failedWarningResults.Count > 0)
		{
			tableBody.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("sitehealthcheckresults_TableBody_warning", new object[0]);
		}
		else
		{
			tableHeader.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("sitehealthcheckresults_TableHeader_pass", new object[0]);
			tableBody.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("sitehealthcheckresults_TableBody_pass", new object[0]);
		}
		gridView.DataSource = dataSource;
		gridView.DataBind();
		int num = 0;
		if (failedErrorResults.Count > 0)
		{
			FormatCategoryRows(num, failedErrorResults, Color.Red);
			num += 1 + failedErrorResults.Count;
		}
		if (failedWarningResults.Count > 0)
		{
			FormatCategoryRows(num, failedWarningResults, Color.Orange);
			num += 1 + failedWarningResults.Count;
		}
		if (passedResults.Count > 0)
		{
			FormatCategoryRows(num, passedResults, Color.LawnGreen);
		}
	}

	private DataTable PopulateDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.CurrentUICulture;
		dataTable.Columns.Add("Message");
		dataTable.Columns.Add("Action");
		GetData();
		PopulateCategoryData(dataTable, failedErrorResults, ((UnsecuredLayoutsPageBase)this).GetResourceString("sitehealthcheckresults_SummaryStatusError", new object[0]));
		PopulateCategoryData(dataTable, failedWarningResults, ((UnsecuredLayoutsPageBase)this).GetResourceString("sitehealthcheckresults_SummaryStatusWarning", new object[0]));
		PopulateCategoryData(dataTable, passedResults, ((UnsecuredLayoutsPageBase)this).GetResourceString("sitehealthcheckresults_SummaryStatusPassed", new object[0]));
		return dataTable;
	}

	private void GetData()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected I4, but got Unknown
		SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
		SPSiteHealthChecker val = new SPSiteHealthChecker(contextSite);
		siteHealthRules = val.Rules;
		passedResults = new List<SPSiteHealthResult>();
		failedWarningResults = new List<SPSiteHealthResult>();
		failedErrorResults = new List<SPSiteHealthResult>();
		foreach (SPSiteHealthRule siteHealthRule in siteHealthRules)
		{
			SPSiteHealthResult val2 = val.RetrieveResult(siteHealthRule);
			SPSiteHealthStatusType status = val2.Status;
			switch ((int)status)
			{
			case 0:
				passedResults.Add(val2);
				break;
			case 1:
				failedWarningResults.Add(val2);
				break;
			case 2:
				failedErrorResults.Add(val2);
				break;
			}
		}
	}

	private void PopulateCategoryData(DataTable resultTable, List<SPSiteHealthResult> results, string header)
	{
		if (results.Count > 0)
		{
			DataRow dataRow = resultTable.NewRow();
			dataRow[0] = "<big><b>" + SPHttpUtility.HtmlEncode(header) + "</b></big>";
			resultTable.Rows.Add(dataRow);
		}
		foreach (SPSiteHealthResult result in results)
		{
			DataRow dataRow2 = resultTable.NewRow();
			dataRow2[0] = "<b>" + result.Rule.Name + "</b><br><br>" + result.MessageAsHTML;
			resultTable.Rows.Add(dataRow2);
		}
	}

	private void FormatCategoryRows(int rowNumber, List<SPSiteHealthResult> results, Color categoryColor)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		gridView.Rows[rowNumber].BackColor = categoryColor;
		for (int i = 0; i < results.Count; i++)
		{
			int index = rowNumber + 1 + i;
			gridView.Rows[index].Cells[1].HorizontalAlign = HorizontalAlign.Center;
			Table table = new Table();
			gridView.Rows[index].Cells[1].Controls.Add(table);
			TableRow tableRow = new TableRow();
			table.Rows.Add(tableRow);
			TableCell tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			HyperLink hyperLink = new HyperLink();
			hyperLink.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("sitehealthcheckresults_MoreInfo", new object[0]);
			hyperLink.NavigateUrl = results[i].Rule.HelpLink.OriginalString;
			tableCell.Controls.Add(hyperLink);
			if (results[i].Rule is SPSiteHealthRepairableRule && (int)results[i].Status != 0)
			{
				TableRow tableRow2 = new TableRow();
				table.Rows.Add(tableRow2);
				TableCell tableCell2 = new TableCell();
				tableRow2.Cells.Add(tableCell2);
				Button button = new Button();
				button.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("sitehealthcheckresults_Repair", new object[0]);
				button.ID = results[i].Rule.Id.ToString();
				button.Click += Repair;
				tableCell2.Controls.Add(button);
			}
		}
	}
}
