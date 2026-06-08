using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages;

public class UsageDetailsPage : WebAdminPageBase, IPostBackEventHandler
{
	private const string DateRangeKey = "range";

	private const string ReportIdKey = "report";

	private const string RibbonStateKey = "ribbon";

	private const string RibbonUsageReportTabId = "Ribbon.UsageReport";

	private const string RibbonUsageReportTabCommand = "UsageReport";

	private const string RibbonUsageReportDateRangeGroupCommand = "UsageReportDateRangeGroup";

	private const string RibbonUsageReportDateRangeDayCommand = "UsageReportDay";

	private const string RibbonUsageReportDateRangeMonthCommand = "UsageReportMonth";

	private const string RibbonUsageReportDateRangeDayQueryCommand = "QueryUsageReportDay";

	private const string RibbonUsageReportDateRangeMonthQueryCommand = "QueryUsageReportMonth";

	private const string RibbonUsageReportExportSpreadsheetCommand = "UsageReportExport";

	protected SPGridView UsageReportGridView;

	protected Label UsageReportMessageLabel;

	protected Label UsageReportNameLabel;

	protected Label UsageReportDescriptionLabel;

	protected Menu UsageReportLinks;

	protected HiddenField RibbonActiveTabHiddenField;

	protected SPWeb m_Web;

	protected SPUsageReportType m_SelectedReport;

	protected SPUsagePeriodType m_SelectedPeriod;

	protected int m_ReportId;

	protected int m_ReportDateRange;

	protected bool m_RibbonEnabled;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2097152;

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (m_Web == null || m_Web.UIVersion <= 3)
		{
			UsageReportMessageLabel.Text = SPHttpUtility.HtmlEncode(SPUtility.GetIncorrectUIVersionMessage(true));
			UsageReportMessageLabel.Visible = true;
			((Control)(object)UsageReportGridView).Visible = false;
			return;
		}
		if (((Page)(object)this).IsPostBack)
		{
			RestoreViewState();
		}
		UpdateReportLinks();
		UsageReportNameLabel.Text = SPHttpUtility.HtmlEncode(GetReportName());
		SetDescription();
		RibbonActiveTabHiddenField.Value = (m_RibbonEnabled ? "UsageReport" : string.Empty);
		InitializeRibbon();
		DataTable reportData = GetReportData();
		if (reportData != null && reportData.Rows.Count > 0)
		{
			((GridView)(object)UsageReportGridView).Columns.Clear();
			BindReportGridView(reportData);
			((Control)(object)UsageReportGridView).Visible = true;
			UsageReportMessageLabel.Text = string.Empty;
		}
		else
		{
			((Control)(object)UsageReportGridView).Visible = false;
			if (SPUsageService.IsUsageReportingEnabled())
			{
				UsageReportMessageLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("usagedetails_id_nousagedata", new object[0]));
			}
			else
			{
				UsageReportMessageLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportLoggingDisabled", new object[0]));
			}
		}
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		if (m_Web == null)
		{
			m_Web = SPControl.GetContextWeb(((Control)(object)this).Context);
		}
		if (!((Page)(object)this).IsPostBack)
		{
			m_ReportId = 0;
			m_ReportDateRange = 1;
			m_RibbonEnabled = false;
			LoadQueryStringSettings();
		}
	}

	private void InitializeRibbon()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		if (((UnsecuredLayoutsPageBase)this).Ribbon != null)
		{
			if (RibbonActiveTabHiddenField.Value == "UsageReport")
			{
				((Ribbon)(object)((UnsecuredLayoutsPageBase)this).Ribbon).Minimized = false;
				((Ribbon)(object)((UnsecuredLayoutsPageBase)this).Ribbon).InitialTabId = "Ribbon.UsageReport";
			}
			else
			{
				((Ribbon)(object)((UnsecuredLayoutsPageBase)this).Ribbon).Minimized = true;
				((Ribbon)(object)((UnsecuredLayoutsPageBase)this).Ribbon).InitialTabId = "Ribbon.Read";
			}
			((Control)(object)((UnsecuredLayoutsPageBase)this).Ribbon).Visible = true;
			((Ribbon)(object)((UnsecuredLayoutsPageBase)this).Ribbon).CommandUIVisible = true;
			((Ribbon)(object)((UnsecuredLayoutsPageBase)this).Ribbon).MakeTabAvailable("Ribbon.Read");
			((Ribbon)(object)((UnsecuredLayoutsPageBase)this).Ribbon).MakeTabAvailable("Ribbon.UsageReport");
			SPRibbonScriptManager val = new SPRibbonScriptManager();
			List<IRibbonCommand> list = new List<IRibbonCommand>();
			val.RegisterInitializeFunction((Control)(object)this, "InitPageComponent", "SP.Ribbon.js", false, "SP.Ribbon.UsageReportPageComponent.initialize()");
			list.Add((IRibbonCommand)new SPRibbonCommand("ReadTab", (string)null, "RibbonTabClicked(commandId)"));
			list.Add((IRibbonCommand)new SPRibbonCommand("UsageReport", (string)null, "RibbonTabClicked(commandId)"));
			list.Add((IRibbonCommand)new SPRibbonCommand("UsageReportDateRangeGroup"));
			list.Add((IRibbonCommand)new SPRibbonPostBackCommand("UsageReportDay", (IPostBackEventHandler)this));
			list.Add((IRibbonCommand)new SPRibbonPostBackCommand("UsageReportMonth", (IPostBackEventHandler)this));
			list.Add((IRibbonCommand)new SPRibbonQueryCommand("QueryUsageReportDay", m_ReportDateRange == 0));
			list.Add((IRibbonCommand)new SPRibbonQueryCommand("QueryUsageReportMonth", m_ReportDateRange == 1));
			val.RegisterGetCommandsFunction((Control)(object)this, "getGlobalCommands", (IEnumerable<IRibbonCommand>)list);
			val.RegisterCommandEnabledFunction((Control)(object)this, "commandEnabled", (IEnumerable<IRibbonCommand>)list);
			val.RegisterHandleCommandFunction((Control)(object)this, "handleCommand", (IEnumerable<IRibbonCommand>)list);
		}
	}

	private void RestoreViewState()
	{
		int? num = ((Control)(object)this).ViewState["report"] as int?;
		m_ReportId = ((num.HasValue && num.Value >= 0 && num.Value <= 7) ? num.Value : 0);
		int? num2 = ((Control)(object)this).ViewState["range"] as int?;
		m_ReportDateRange = ((!num2.HasValue || num2.Value < 0 || num2.Value > 2) ? 1 : num2.Value);
		bool? flag = ((Control)(object)this).ViewState["ribbon"] as bool?;
		m_RibbonEnabled = flag.HasValue && flag.Value;
	}

	private DataTable GetReportData()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		m_ReportId++;
		if (m_ReportId == 1 || m_ReportId == 4)
		{
			m_SelectedReport = (SPUsageReportType)0;
		}
		else if (m_ReportId == 2 || m_ReportId == 5)
		{
			m_SelectedReport = (SPUsageReportType)1;
		}
		else if (m_ReportId == 3 || m_ReportId == 6)
		{
			m_SelectedReport = (SPUsageReportType)4;
		}
		else if (m_ReportId == 7)
		{
			m_SelectedReport = (SPUsageReportType)3;
		}
		if (m_ReportDateRange == 0 || m_ReportDateRange == 1)
		{
			m_SelectedPeriod = (SPUsagePeriodType)0;
		}
		else if (m_ReportDateRange == 2)
		{
			m_SelectedPeriod = (SPUsagePeriodType)1;
		}
		return m_Web.GetUsageData(m_SelectedReport, m_SelectedPeriod);
	}

	private void BindReportGridView(DataTable table)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		if (table == null || table.Rows.Count <= 0)
		{
			return;
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = m_Web.Locale;
		int num = 0;
		int num2 = 0;
		if (m_ReportDateRange == 0)
		{
			num = 1;
			num2 = 1;
		}
		else if (m_ReportDateRange == 1)
		{
			num = 30;
			num2 = 1;
		}
		else
		{
			num = 12;
			num2 = 2;
		}
		num2 += (((int)m_SelectedReport == 0) ? 1 : 0);
		if (IsTrendReport())
		{
			if (num == 0)
			{
				UsageReportMessageLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("usagedetails_id_nousagedata", new object[0]));
			}
			dataTable.Columns.Add(((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportDateColumnHeader", new object[0]), typeof(string));
			dataTable.Columns.Add(((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportCountColumnHeader", new object[0]), typeof(uint));
			DateTime dateTime = DateTime.Now.Subtract(TimeSpan.FromDays(1.0)).ToUniversalTime();
			for (int i = 0; i < num; i++)
			{
				DataRow dataRow = dataTable.NewRow();
				if (m_ReportDateRange != 2)
				{
					dataRow[0] = SPUtility.FormatDate(m_Web, dateTime, (SPDateFormat)1, true);
					dateTime = dateTime.Subtract(TimeSpan.FromDays(1.0));
				}
				else
				{
					dataRow[0] = SPUtility.FormatDate(m_Web, dateTime, (SPDateFormat)5, true);
					dateTime = dateTime.AddMonths(-1);
				}
				dataRow[1] = 0;
				dataTable.Rows.Add(dataRow);
			}
			if (m_ReportId == 2)
			{
				int num3 = 0;
				foreach (DataRow row in table.Rows)
				{
					if (m_ReportDateRange != 2)
					{
						for (int j = 0; j < num && j + num2 < table.Columns.Count; j++)
						{
							uint num4 = (uint)dataTable.Rows[j][1];
							uint num5 = (uint)row[j + num2];
							dataTable.Rows[j][1] = ((num5 != 0) ? (num4 + 1) : num4);
						}
					}
					else
					{
						if (num2 < table.Columns.Count)
						{
							dataTable.Rows[num3][1] = (uint)row[num2];
						}
						num3++;
					}
				}
			}
			else
			{
				int num6 = 0;
				foreach (DataRow row2 in table.Rows)
				{
					if (m_ReportDateRange != 2)
					{
						for (int k = 0; k < num && k + num2 < table.Columns.Count; k++)
						{
							dataTable.Rows[k][1] = (uint)dataTable.Rows[k][1] + (uint)row2[k + num2];
						}
						continue;
					}
					if (num2 < table.Columns.Count)
					{
						dataTable.Rows[num6][1] = (uint)row2[num2];
					}
					num6++;
				}
			}
		}
		else
		{
			if ((int)m_SelectedReport != 0)
			{
				dataTable.Columns.Add(table.Columns[0].ColumnName, typeof(string));
			}
			else
			{
				string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("UsageUrlText", new object[0]);
				resourceString = string.Format(((UnsecuredLayoutsPageBase)this).Web.LanguageCulture, resourceString, new object[1] { ((UnsecuredLayoutsPageBase)this).Web.Url });
				dataTable.Columns.Add(string.Format(((UnsecuredLayoutsPageBase)this).Web.LanguageCulture, "{0} ({1})", new object[2]
				{
					table.Columns[0].ColumnName,
					resourceString
				}), typeof(string));
			}
			dataTable.Columns.Add(((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportCountColumnHeader", new object[0]), typeof(uint));
			dataTable.Columns.Add(((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportPercentageColumnHeader", new object[0]), typeof(double));
			double num7 = 0.0;
			foreach (DataRow row3 in table.Rows)
			{
				DataRow dataRow5 = dataTable.NewRow();
				if ((int)m_SelectedReport != 0)
				{
					dataRow5[0] = SPHttpUtility.HtmlEncode(row3[0].ToString());
				}
				else
				{
					string text = row3[1].ToString();
					string text2 = row3[0].ToString();
					if (!string.IsNullOrEmpty(text) && !text.StartsWith("/"))
					{
						text = SPHttpUtility.HtmlEncode("/" + text);
					}
					if (!string.IsNullOrEmpty(text2) && !text2.StartsWith("/"))
					{
						text2 = SPHttpUtility.HtmlEncode("/" + text2);
					}
					dataRow5[0] = text + text2;
				}
				uint num8 = 0u;
				for (int l = 0; l < num && l + num2 < table.Columns.Count; l++)
				{
					num8 += (uint)row3[l + num2];
				}
				if (num8 != 0)
				{
					num7 += (double)num8;
					dataRow5[1] = num8;
					dataRow5[2] = 0;
					dataTable.Rows.Add(dataRow5);
				}
			}
			if (num7 > 0.0)
			{
				for (int m = 0; m < dataTable.Rows.Count; m++)
				{
					double value = Convert.ToDouble(dataTable.Rows[m][1]) / num7 * 100.0;
					dataTable.Rows[m][2] = Math.Round(value, 2);
				}
			}
		}
		for (int n = 0; n < dataTable.Columns.Count; n++)
		{
			BoundField boundField = new BoundField();
			boundField.HtmlEncode = true;
			boundField.HeaderText = dataTable.Columns[n].ColumnName;
			boundField.DataField = dataTable.Columns[n].ColumnName;
			((GridView)(object)UsageReportGridView).Columns.Add(boundField);
		}
		DataView dataView = new DataView(dataTable);
		if (m_ReportId >= 4 && m_ReportId <= 7)
		{
			dataView.Sort = string.Format(CultureInfo.InvariantCulture.GetFormat(typeof(NumberFormatInfo)) as IFormatProvider, "{0} desc", new object[1] { ((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportCountColumnHeader", new object[0]) });
		}
		((GridView)(object)UsageReportGridView).AllowSorting = true;
		((GridView)(object)UsageReportGridView).PageSize = 30;
		((BaseDataBoundControl)(object)UsageReportGridView).DataSource = dataView;
		((Control)(object)UsageReportGridView).DataBind();
	}

	private string GetReportName()
	{
		if (m_ReportId >= 0 && m_ReportId < UsageReportLinks.Items.Count)
		{
			return UsageReportLinks.Items[m_ReportId].Text;
		}
		return string.Empty;
	}

	private void SetDescription()
	{
		if (UsageReportDescriptionLabel == null)
		{
			UsageReportDescriptionLabel = new Label();
		}
		switch (m_ReportId)
		{
		case 0:
			UsageReportDescriptionLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportPageViewDescription", new object[0]));
			break;
		case 1:
			UsageReportDescriptionLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportUniqueVisitorsDescription", new object[0]));
			break;
		case 2:
			UsageReportDescriptionLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportReferrersDescription", new object[0]));
			break;
		case 3:
			UsageReportDescriptionLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportTopPagesDescription", new object[0]));
			break;
		case 4:
			UsageReportDescriptionLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportTopUniqueVisitorsDescription", new object[0]));
			break;
		case 5:
			UsageReportDescriptionLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportTopReferrersDescription", new object[0]));
			break;
		case 6:
			UsageReportDescriptionLabel.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("UsageReportTopBrowsersDescription", new object[0]));
			break;
		default:
			UsageReportDescriptionLabel.Text = SPHttpUtility.HtmlEncode(string.Empty);
			break;
		}
	}

	private void LoadQueryStringSettings()
	{
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)(object)this).Request, "report");
		if (num.HasValue)
		{
			int? num2 = num;
			m_ReportId = ((num2.GetValueOrDefault() >= 0 && num2.HasValue && num <= 7) ? num.Value : 0);
		}
		int? num3 = SPRequestParameterUtility.TryGetValue<int?>(((Page)(object)this).Request, "range");
		if (num3.HasValue)
		{
			int? num4 = num3;
			m_ReportDateRange = ((num4.GetValueOrDefault() < 0 || !num4.HasValue || !(num3 <= 2)) ? 1 : num3.Value);
		}
		int? num5 = SPRequestParameterUtility.TryGetValue<int?>(((Page)(object)this).Request, "ribbon");
		if (num5.HasValue)
		{
			m_RibbonEnabled = num5.Value == 1;
		}
		((Control)(object)this).ViewState["report"] = m_ReportId;
		((Control)(object)this).ViewState["range"] = m_ReportDateRange;
		((Control)(object)this).ViewState["ribbon"] = m_RibbonEnabled;
	}

	private void UpdateReportLinks()
	{
		for (int i = 0; i < UsageReportLinks.Items.Count; i++)
		{
			MenuItem menuItem = UsageReportLinks.Items[i];
			menuItem.Selected = i == m_ReportId;
			menuItem.NavigateUrl = SPHttpUtility.UrlPathEncode(string.Format("usageDetails.aspx?{0}={1}&{2}={3}&{4}={5}", "report", i, "range", (IsTrendReport(i) && m_ReportDateRange == 0) ? 1 : m_ReportDateRange, "ribbon", m_RibbonEnabled ? 1 : 0), false);
		}
	}

	private bool IsTrendReport()
	{
		return IsTrendReport(m_ReportId);
	}

	private bool IsTrendReport(int reportId)
	{
		if (reportId >= 1)
		{
			return reportId <= 3;
		}
		return false;
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		SPRibbonPostBackEvent val = SPRibbonPostBackCommand.DeserializePostBackEvent(eventArgument);
		if (val != null)
		{
			switch (val.Id)
			{
			case "UsageReportDay":
				m_ReportDateRange = 0;
				break;
			case "UsageReportMonth":
				m_ReportDateRange = 1;
				break;
			}
			((Control)(object)this).ViewState["range"] = m_ReportDateRange;
			((Control)(object)this).ViewState["ribbon"] = (m_RibbonEnabled = true);
		}
	}
}
