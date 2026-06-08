using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class AppMonitoringChart : AppMonitoringPageBase
{
	protected Chart chart;

	private int[] inputData;

	private bool IsLaunches => !string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["Launches"]);

	private AppMonPagesUtil.ChartDataViewRange DataViewRange
	{
		get
		{
			string strA = (IsLaunches ? ((Page)(object)this).Request.QueryString["Launches"] : ((Page)(object)this).Request.QueryString["BCSCalls"]);
			if (string.Compare(strA, AppMonPagesUtil.ChartDataViewRange.Days.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				return AppMonPagesUtil.ChartDataViewRange.Days;
			}
			if (string.Compare(strA, AppMonPagesUtil.ChartDataViewRange.Months.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				return AppMonPagesUtil.ChartDataViewRange.Months;
			}
			if (string.Compare(strA, AppMonPagesUtil.ChartDataViewRange.Years.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				return AppMonPagesUtil.ChartDataViewRange.Years;
			}
			return AppMonPagesUtil.ChartDataViewRange.None;
		}
	}

	private int[] InputData
	{
		get
		{
			if (inputData == null)
			{
				string text = ((Page)(object)this).Request.QueryString["Data"];
				string[] source = text.Split('|');
				inputData = source.Select((string x) => int.Parse(x, CultureInfo.InvariantCulture)).ToArray();
			}
			return inputData;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (AppMonUtil.IsCentralAdminContext)
		{
			ValidateCurrentCentralAdmin();
		}
		else if (AppMonUtil.IsSPOTenantAdminContext)
		{
			AppMonitoringPageBase.ValidateCurrentTenantAdmin();
		}
		else
		{
			AppMonitoringPageBase.ValidateCurrentSiteAdmin();
		}
		PlotChart();
	}

	private void PlotChart()
	{
		if (IsLaunches)
		{
			PlotLaunchesGraph();
		}
		else
		{
			PlotBCSCallsGraph();
		}
	}

	private void PlotLaunchesGraph()
	{
		DateTime utcNow = DateTime.UtcNow;
		string htmlEncodedResourceString = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_graphlaunches");
		string htmlEncodedResourceString2 = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_graphuniqueusers");
		MakeChartData(out var labels, out var data, utcNow, uniqueUsers: false);
		MakeChartData(out labels, out var data2, utcNow, uniqueUsers: true);
		SetChartProperties(htmlEncodedResourceString, labels, data, SeriesChartType.Column, Color.FromArgb(1, 104, 176), "PointWidth = 0.56");
		SetChartProperties(htmlEncodedResourceString2, labels, data2, SeriesChartType.Column, Color.FromArgb(205, 230, 247), "PointWidth = 0.56");
	}

	private void PlotBCSCallsGraph()
	{
		DateTime utcNow = DateTime.UtcNow;
		string htmlEncodedResourceString = AppMonPagesUtil.GetHtmlEncodedResourceString("wss", "appmonitoringdetails_graphbcscalls");
		MakeChartData(out var labels, out var data, utcNow, uniqueUsers: false);
		SetChartProperties(htmlEncodedResourceString, labels, data, SeriesChartType.Column, Color.FromArgb(1, 104, 176), "PointWidth = 0.28");
	}

	private void MakeChartData(out string[] labels, out int[] data, DateTime utcTimeNow, bool uniqueUsers)
	{
		if (DataViewRange == AppMonPagesUtil.ChartDataViewRange.Days)
		{
			if (InputData.Length < 14 * ((!uniqueUsers) ? 1 : 2))
			{
				throw new ArgumentException("Invalid data");
			}
			data = new int[14];
			labels = new string[14];
			for (int i = 0; i < 14; i++)
			{
				labels[i] = SPUtility.FormatDate(((UnsecuredLayoutsPageBase)this).Web, utcTimeNow.AddDays(i - 13), (SPDateFormat)1, false);
				data[i] = (uniqueUsers ? InputData[14 + i] : InputData[i]);
			}
		}
		else if (DataViewRange == AppMonPagesUtil.ChartDataViewRange.Months)
		{
			if (InputData.Length < 12 * ((!uniqueUsers) ? 1 : 2))
			{
				throw new ArgumentException("Invalid data");
			}
			data = new int[12];
			labels = new string[12];
			string text = string.Format(CultureInfo.CurrentCulture, "MM{0}yyyy", new object[1] { SPContext.Current.RegionalSettings.DateOptions.DateSeparator });
			for (int j = 0; j < 12; j++)
			{
				labels[j] = utcTimeNow.AddMonths(j - 11).ToString(text, SPContext.Current.RegionalSettings.DateOptions.DateTimeFormat);
				data[j] = (uniqueUsers ? InputData[12 + j] : InputData[j]);
			}
		}
		else if (DataViewRange == AppMonPagesUtil.ChartDataViewRange.Years)
		{
			if (InputData.Length < 3 * ((!uniqueUsers) ? 1 : 2))
			{
				throw new ArgumentException("Invalid data");
			}
			data = new int[3];
			labels = new string[3];
			string text2 = "yyyy";
			for (int k = 0; k < 3; k++)
			{
				labels[k] = utcTimeNow.AddYears(k - 2).ToString(text2, SPContext.Current.RegionalSettings.DateOptions.DateTimeFormat);
				data[k] += (uniqueUsers ? InputData[3 + k] : InputData[k]);
			}
		}
		else
		{
			labels = new string[0];
			data = new int[0];
		}
	}

	private void SetChartProperties(string seriesName, IEnumerable<string> pointsX, IEnumerable<int> pointsY, SeriesChartType chartType, Color color, string customProperties)
	{
		Series series = new Series(seriesName);
		series.ChartType = chartType;
		series.Color = color;
		series.IsVisibleInLegend = true;
		series.CustomProperties = customProperties;
		series.Legend = chart.Legends[0].Name;
		Series series2 = series;
		series2.BorderColor = Color.Black;
		series2.SmartLabelStyle.Enabled = false;
		series2.Points.DataBindXY(pointsX, pointsY);
		chart.Series.Add(series2);
		chart.RightToLeft = (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? RightToLeft.Yes : RightToLeft.No);
		chart.ImageType = ChartImageType.Jpeg;
		ChartArea chartArea = chart.ChartAreas[0];
		switch (DataViewRange)
		{
		case AppMonPagesUtil.ChartDataViewRange.Days:
			chartArea.InnerPlotPosition.Width = 93f;
			break;
		case AppMonPagesUtil.ChartDataViewRange.Months:
			chartArea.InnerPlotPosition.Width = 80f;
			break;
		case AppMonPagesUtil.ChartDataViewRange.Years:
			chartArea.InnerPlotPosition.Width = 24f;
			break;
		}
	}
}
