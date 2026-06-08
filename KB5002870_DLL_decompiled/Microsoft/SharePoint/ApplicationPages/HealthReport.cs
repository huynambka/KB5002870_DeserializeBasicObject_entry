using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class HealthReport : GlobalAdminPageBase
{
	private enum ReportRange
	{
		Daily,
		Weekly,
		Monthly
	}

	private const string RETURN_ITEMS = "ReturnItems";

	private const string DEFAULT_RETURN_ITEMS = "25";

	private const string REPORT_RANGE = "ReportRange";

	private const string DEFAULT_REPORT_RANGE = "Daily";

	private CultureInfo m_CultureInfo;

	private SPHealthReportCreationData m_CreationData;

	protected AdministrationDataSourceControl HealthReportDS;

	protected SPGridView GvReportItems;

	protected WebApplicationSelector WebApplicationSelector;

	protected ServerSelector ServerSelector;

	protected DropDownList TimeRangeSelector;

	protected DropDownList ReturnItemsSelector;

	protected Label HealthReportMessageLabel;

	protected Label HealthReportTitleLabel;

	protected PlaceHolder ShowItemPlaceHolder;

	protected PlaceHolder TimeRangePlaceHolder;

	protected ListMenu ReportListMenu;

	protected Button m_SubmitButton;

	internal SPHealthReportCreationData Report
	{
		get
		{
			SPHealthReportStore reportCreationData = SPHealthReportFactory.ReportCreationData;
			if (m_CreationData == null)
			{
				HttpRequest request = HttpContext.Current.Request;
				if (request != null && request["HealthReportType"] != null)
				{
					int result = 0;
					if (int.TryParse(request["HealthReportType"], out result) && (SPPersistedObject)(object)reportCreationData != (SPPersistedObject)null && reportCreationData.AllReports.Count > 0)
					{
						SPHealthReportCreationData creationData = SPHealthReportFactory.ReportCreationData.AllReports[result];
						m_CreationData = creationData;
					}
				}
				if (m_CreationData == null && (SPPersistedObject)(object)reportCreationData != (SPPersistedObject)null && reportCreationData.AllReports.Count > 0)
				{
					SPHealthReportCreationData creationData2 = SPHealthReportFactory.ReportCreationData.AllReports[0];
					m_CreationData = creationData2;
				}
			}
			return m_CreationData;
		}
	}

	internal CultureInfo Locale
	{
		get
		{
			if (m_CultureInfo == null)
			{
				m_CultureInfo = base.Web.Locale;
				if (m_CultureInfo == null)
				{
					m_CultureInfo = CultureInfo.CurrentCulture;
				}
			}
			return m_CultureInfo;
		}
	}

	internal string MaximumReturnItems
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return "25";
			}
			string name = GetType().ToString();
			HttpCookie httpCookie = current.Request.Cookies[name];
			if (httpCookie != null && !string.IsNullOrEmpty(httpCookie.Values["ReturnItems"]))
			{
				return httpCookie.Values["ReturnItems"];
			}
			return "25";
		}
		set
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return;
			}
			string name = GetType().ToString();
			HttpCookie httpCookie = current.Response.Cookies[name];
			if (httpCookie == null)
			{
				httpCookie = new HttpCookie(name);
				if (current.Request.IsSecureConnection)
				{
					httpCookie.Secure = true;
				}
				httpCookie.Expires = DateTime.Now.AddYears(1);
				SPUtility.MarkCookieAsShareable(httpCookie, true);
				current.Response.Cookies.Add(httpCookie);
			}
			httpCookie.Values["ReturnItems"] = value;
		}
	}

	internal string Range
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return "Daily";
			}
			string name = GetType().ToString();
			HttpCookie httpCookie = current.Request.Cookies[name];
			if (httpCookie != null && !string.IsNullOrEmpty(httpCookie.Values["ReportRange"]))
			{
				return httpCookie.Values["ReportRange"];
			}
			return "Daily";
		}
		set
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return;
			}
			string name = GetType().ToString();
			HttpCookie httpCookie = current.Response.Cookies[name];
			if (httpCookie == null)
			{
				httpCookie = new HttpCookie(name);
				if (current.Request.IsSecureConnection)
				{
					httpCookie.Secure = true;
				}
				httpCookie.Expires = DateTime.Now.AddYears(1);
				SPUtility.MarkCookieAsShareable(httpCookie, true);
				current.Response.Cookies.Add(httpCookie);
			}
			httpCookie.Values["ReportRange"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		((Control)(object)GvReportItems).EnableViewState = false;
		HealthReportDS.EnableViewState = false;
		((Control)(object)ReportListMenu).EnableViewState = false;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SetupReport();
		if (!base.IsPostBack)
		{
			ReturnItemsSelector.SelectedValue = MaximumReturnItems;
			TimeRangeSelector.SelectedValue = Range;
			((Control)(object)GvReportItems).Visible = false;
		}
		else
		{
			MaximumReturnItems = ReturnItemsSelector.SelectedValue;
			Range = TimeRangeSelector.SelectedValue;
			((Control)(object)GvReportItems).Visible = true;
			((GridView)(object)GvReportItems).HeaderStyle.HorizontalAlign = HorizontalAlign.Right;
			((GridView)(object)GvReportItems).RowStyle.HorizontalAlign = HorizontalAlign.Right;
		}
		HealthReportTitleLabel.Text = SPHttpUtility.HtmlEncode(Report.Name);
		if (IsHealthReportAvailable())
		{
			HealthReportMessageLabel.Text = SPHttpUtility.HtmlEncode(AdminUtil.GetResource("farmHealthReport_GoLabel"));
			if (base.IsPostBack)
			{
				((BaseDataBoundControl)(object)GvReportItems).DataBound += GvReportItems_DataBound;
				SetReportViewAndSelectParameters();
			}
			if (!Report.SupportSelectWebApplication)
			{
				((Control)(object)WebApplicationSelector).Visible = false;
			}
			if (!Report.SupportMachineName)
			{
				((Control)(object)ServerSelector).Visible = false;
			}
			if (!Report.SupportLogTime)
			{
				TimeRangePlaceHolder.Visible = false;
			}
			if (!Report.SupportMaxRows)
			{
				ShowItemPlaceHolder.Visible = false;
			}
		}
		else
		{
			HealthReportMessageLabel.Text = SPHttpUtility.HtmlEncode(AdminUtil.GetResource("farmHealthReport_Message_NoUsageData"));
			((Control)(object)GvReportItems).Visible = false;
			((Control)(object)WebApplicationSelector).Visible = false;
			TimeRangeSelector.Visible = false;
			((Control)(object)ServerSelector).Visible = false;
			ReturnItemsSelector.Visible = false;
			m_SubmitButton.Visible = false;
			TimeRangePlaceHolder.Visible = false;
			ShowItemPlaceHolder.Visible = false;
		}
	}

	private void GvReportItems_DataBound(object sender, EventArgs e)
	{
		HealthReportMessageLabel.Text = SPHttpUtility.HtmlEncode(string.Format(Locale, AdminUtil.GetResource("farmHealthReport_Message_ReturnedItems"), new object[1] { ((GridView)(object)GvReportItems).Rows.Count }));
	}

	private static bool IsHealthReportAvailable()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		bool flag = SPUsageService.IsUsageReportingEnabled() && (SPPersistedObject)(object)SPUsageApplication.DefaultApplication != (SPPersistedObject)null && (int)((SPPersistedObject)SPUsageApplication.DefaultApplication).Status == 0 && (SPPersistedObject)(object)SPUsageApplication.DefaultApplication.UsageDatabase != (SPPersistedObject)null;
		if (flag)
		{
			SPUsageService local = SPUsageService.Local;
			SPUsageImportJobDefinition usageJobDefinition = local.GetUsageJobDefinition<SPUsageImportJobDefinition>(SPUsageImportJobDefinition.DefaultJobName);
			if ((SPPersistedObject)(object)usageJobDefinition == (SPPersistedObject)null || DateTime.Compare(((SPJobDefinition)usageJobDefinition).LastRunTime, DateTime.MinValue) == 0)
			{
				flag = false;
			}
		}
		return flag;
	}

	private void SetReportViewAndSelectParameters()
	{
		HealthReportView healthReportView = null;
		if (Report.Name.Equals(SPResource.GetString("TopActiveUserHealthReportName", new object[0]), StringComparison.OrdinalIgnoreCase))
		{
			healthReportView = new SPActiveUsersView();
		}
		else if (Report.Name.Equals(SPResource.GetString("SlowestPagesHealthReportName", new object[0]), StringComparison.OrdinalIgnoreCase))
		{
			healthReportView = new SPSlowestPageView();
			SPThreadContext.Items["UrlTrimmedFields"] = new string[1] { "Url" };
		}
		else
		{
			healthReportView = new HealthReportView();
			healthReportView.ReportName = Report.Name;
		}
		healthReportView.Locale = Locale;
		((GridView)(object)GvReportItems).Columns.Clear();
		HealthReportDS.ViewName = Report.Name;
		healthReportView.SetGridViewDisplayFields((GridView)(object)GvReportItems);
		HealthReportDS.SelectParameters.Clear();
		HealthReportDS.SelectParameters.Add(new ControlParameter("WebApplicationId", ((Control)(object)WebApplicationSelector).UniqueID, "CurrentId"));
		HealthReportDS.SelectParameters.Add(new ControlParameter("ServerId", ((Control)(object)ServerSelector).UniqueID, "CurrentId"));
		HealthReportDS.SelectParameters.Add(new ControlParameter("HealthReportReturnItems", ReturnItemsSelector.UniqueID, "SelectedValue"));
		HealthReportDS.SelectParameters.Add(new ControlParameter("HealthReportRange", TimeRangeSelector.UniqueID, "SelectedValue"));
	}

	private void SetupReport()
	{
		SPHealthReportStore reportCreationData = SPHealthReportFactory.ReportCreationData;
		if (!((SPPersistedObject)(object)reportCreationData != (SPPersistedObject)null))
		{
			return;
		}
		int num = 0;
		foreach (SPHealthReportCreationData allReport in reportCreationData.AllReports)
		{
			MenuItem menuItem = new MenuItem();
			menuItem.Text = SPHttpUtility.HtmlEncode(allReport.Name);
			menuItem.NavigateUrl = "/_admin/HealthReport.aspx?HealthReportType=" + num;
			((Menu)(object)ReportListMenu).Items.Add(menuItem);
			num++;
		}
		if (Report != null)
		{
			HealthReportDS.ViewName = Report.Name;
		}
		else
		{
			((Control)(object)GvReportItems).Visible = false;
		}
	}
}
