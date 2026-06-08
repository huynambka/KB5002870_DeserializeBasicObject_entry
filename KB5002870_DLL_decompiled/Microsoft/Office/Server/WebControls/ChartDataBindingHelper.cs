using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.Internal.Charting.WebParts.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class ChartDataBindingHelper
{
	private const int RANDOM_X_COUNT = 5;

	private const int RANDOM_GROUP_COUNT = 3;

	private const double RANDOM_Y_RANGE = 100.0;

	private const int RANDOM_Y_RANGE_DATETIME = 30;

	private const int MAX_STRING_DATA_LENGTH = 512;

	public static void GuessSeriesBindingFields(ChartDataBinding chartDataBinding, int index, DataTable table)
	{
		if (index >= chartDataBinding.SeriesBindings.Count)
		{
			return;
		}
		SeriesDataBinding seriesDataBinding = chartDataBinding.SeriesBindings[index];
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (DataColumn column in table.Columns)
		{
			Type dataType = column.DataType;
			if (dataType == typeof(byte) || dataType == typeof(decimal) || dataType == typeof(double) || dataType == typeof(short) || dataType == typeof(int) || dataType == typeof(long) || dataType == typeof(sbyte) || dataType == typeof(float) || dataType == typeof(ushort) || dataType == typeof(uint) || dataType == typeof(ulong) || dataType == typeof(DateTime))
			{
				list.Add(column.ColumnName);
			}
			else
			{
				list2.Add(column.ColumnName);
			}
		}
		seriesDataBinding.YFields = ((index < list.Count) ? list[index] : ((list.Count > 0) ? list[checked(list.Count - 1)] : ""));
		seriesDataBinding.XField = ((list2.Count > 0) ? list2[0] : "");
	}

	internal static void BindSeriesToDesignTimeEnumerableData(System.Web.UI.DataVisualization.Charting.Chart designtimeChart, Series series)
	{
		series.Points.Clear();
		DataTable dataTable = new DataTable();
		dataTable.Locale = GetCultureInfo();
		List<string> groupFields = new List<string>();
		List<string> list = new List<string>();
		List<List<string>> list2 = new List<List<string>>();
		dataTable.Columns.Add("X", ChartHelper.GetValueType(series.XValueType));
		list.Add("X");
		list2.Add(new List<string>());
		string text = "";
		checked
		{
			for (int i = 0; i < series.YValuesPerPoint; i++)
			{
				string text2 = "Y" + i.ToString(CultureInfo.InvariantCulture);
				dataTable.Columns.Add(text2, ChartHelper.GetValueType(series.YValueType));
				list2[0].Add(text2);
				text = text + text2 + ((i < series.YValuesPerPoint - 1) ? "," : "");
			}
			double minXValue = double.NaN;
			double maxXValue = double.NaN;
			double num = double.NaN;
			double maxYValue = double.NaN;
			if (designtimeChart.ChartAreas.Count > 0)
			{
				ChartArea chartArea = designtimeChart.ChartAreas[0];
				minXValue = chartArea.AxisX.Minimum;
				maxXValue = chartArea.AxisX.Maximum;
				num = chartArea.AxisY.Minimum;
				maxYValue = chartArea.AxisY.Maximum;
				if (double.IsNaN(num) && designtimeChart.ChartAreas.Count > 0 && designtimeChart.ChartAreas[0].AxisY.IsStartedFromZero)
				{
					num = 0.0;
				}
			}
			FillRandomData(dataTable, groupFields, list, list2, minXValue, maxXValue, num, maxYValue);
			series.Points.DataBind(dataTable.DefaultView, "X", text, "");
		}
	}

	public static void BindChartToDesignTimeEnumerableData(System.Web.UI.DataVisualization.Charting.Chart designtimeChart)
	{
		Verify.ArgumentNotNull(designtimeChart, "designtimeChart", 0u, ULSCat.msoulscat_mosschart);
		foreach (Series item in designtimeChart.Series)
		{
			BindSeriesToDesignTimeEnumerableData(designtimeChart, item);
		}
	}

	public static bool IsValueColumn(DataColumn col)
	{
		Verify.ArgumentNotNull(col, "col", 0u, ULSCat.msoulscat_mosschart);
		Type dataType = col.DataType;
		if (!(dataType == typeof(byte)) && !(dataType == typeof(decimal)) && !(dataType == typeof(double)) && !(dataType == typeof(short)) && !(dataType == typeof(int)) && !(dataType == typeof(long)) && !(dataType == typeof(decimal)) && !(dataType == typeof(sbyte)) && !(dataType == typeof(float)) && !(dataType == typeof(ushort)) && !(dataType == typeof(uint)) && !(dataType == typeof(ulong)) && !(dataType == typeof(TimeSpan)))
		{
			return dataType == typeof(DateTime);
		}
		return true;
	}

	internal static void FillRandomData(DataTable table, List<string> groupFields, List<string> xFields, List<List<string>> yFields, double minXValue, double maxXValue, double minYValue, double maxYValue)
	{
		byte[] array = Guid.NewGuid().ToByteArray();
		checked
		{
			Random random = new Random(array[array.Length - 1]);
			List<string> list = new List<string>();
			int num = ((groupFields == null || groupFields.Count <= 0) ? 1 : 3);
			for (int i = 0; i < 5 * num; i++)
			{
				table.Rows.Add(table.NewRow());
			}
			int num2 = 0;
			foreach (DataColumn column in table.Columns)
			{
				if (list.IndexOf(column.ColumnName) < 0)
				{
					if (column.DataType == typeof(DateTime))
					{
						FillColumnWithDateTimeRandomData(table, num2, groupFields, xFields, yFields, minXValue, maxXValue, minYValue, maxYValue, random, list);
					}
					else if (column.DataType == typeof(TimeSpan))
					{
						FillColumnWithTimeSpanRandomData(table, num2, groupFields, xFields, yFields, minXValue, maxXValue, minYValue, maxYValue, random, list);
					}
					else if (column.DataType == typeof(string))
					{
						FillColumnWithStringRandomData(table, num2, groupFields, xFields, list);
					}
					else
					{
						FillColumnWithNumericRandomData(table, num2, groupFields, xFields, yFields, minXValue, maxXValue, minYValue, maxYValue, random, list);
					}
				}
				num2++;
			}
		}
	}

	private static void FillColumnWithDateTimeRandomData(DataTable table, int colIndex, List<string> groupFields, List<string> xFields, List<List<string>> yFields, double minXValue, double maxXValue, double minYValue, double maxYValue, Random random, List<string> filledColumns)
	{
		string columnName = table.Columns[colIndex].ColumnName;
		int num = table.Rows.Count / 5;
		checked
		{
			if (groupFields.IndexOf(columnName) > -1)
			{
				for (int i = 0; i < num; i++)
				{
					for (int j = 0; j < 5; j++)
					{
						table.Rows[i * 5 + j][colIndex] = DateTime.Today.AddDays(i);
					}
				}
				filledColumns.Add(columnName);
				return;
			}
			if (xFields.IndexOf(columnName) > -1)
			{
				double num2 = ((!double.IsNaN(minXValue)) ? minXValue : ((!double.IsNaN(maxXValue)) ? DateTime.FromOADate(maxXValue).AddDays(-6.0).ToOADate() : DateTime.Today.ToOADate()));
				double num3 = ((!double.IsNaN(maxXValue)) ? maxXValue : ((!double.IsNaN(minXValue)) ? DateTime.FromOADate(minXValue).AddDays(6.0).ToOADate() : DateTime.Today.AddDays(6.0).ToOADate()));
				double num4 = (num3 - num2) / 6.0;
				for (int k = 0; k < num; k++)
				{
					for (int l = 0; l < 5; l++)
					{
						table.Rows[k * 5 + l][colIndex] = DateTime.FromOADate(num2 + (double)(l + 1) * num4);
					}
				}
				filledColumns.Add(columnName);
				return;
			}
			List<string> list = FindDependentYFieldGroup(yFields, columnName);
			if (list == null)
			{
				for (int m = 0; m < table.Rows.Count; m++)
				{
					table.Rows[m][colIndex] = DateTime.Today.AddDays(random.Next(0, 30)).ToOADate();
				}
				filledColumns.Add(columnName);
				return;
			}
			double num5 = ((!double.IsNaN(minYValue)) ? minYValue : ((!double.IsNaN(maxYValue)) ? DateTime.FromOADate(maxYValue).AddDays(-31.0).ToOADate() : DateTime.Today.ToOADate()));
			double num6 = ((!double.IsNaN(maxYValue)) ? maxYValue : ((!double.IsNaN(minYValue)) ? DateTime.FromOADate(minYValue).AddDays(31.0).ToOADate() : DateTime.Today.AddDays(31.0).ToOADate()));
			double num7 = (num6 - num5) / 31.0;
			for (int n = 0; n < table.Rows.Count; n++)
			{
				switch (list.Count)
				{
				case 1:
				{
					int num9 = random.Next(0, 30);
					table.Rows[n][list[0]] = DateTime.FromOADate(num5 + (double)num9 * num7);
					break;
				}
				case 2:
				{
					int num8 = random.Next(0, 20);
					int num9 = Math.Max(random.Next(10, 30), num8);
					table.Rows[n][list[0]] = DateTime.FromOADate(num5 + (double)num9 * num7);
					table.Rows[n][list[1]] = DateTime.FromOADate(num5 + (double)num8 * num7);
					break;
				}
				}
			}
			foreach (string item in list)
			{
				filledColumns.Add(item);
			}
		}
	}

	private static void FillColumnWithTimeSpanRandomData(DataTable table, int colIndex, List<string> groupFields, List<string> xFields, List<List<string>> yFields, double minXValue, double maxXValue, double minYValue, double maxYValue, Random random, List<string> filledColumns)
	{
		throw new NotImplementedException("FillColumnWithTimeSpanRandomData - not implemented");
	}

	private static void FillColumnWithStringRandomData(DataTable table, int colIndex, List<string> groupFields, List<string> xFields, List<string> filledColumns)
	{
		string columnName = table.Columns[colIndex].ColumnName;
		int num = table.Rows.Count / 5;
		checked
		{
			if (groupFields.IndexOf(columnName) > -1)
			{
				for (int i = 0; i < num; i++)
				{
					for (int j = 0; j < 5; j++)
					{
						table.Rows[i * 5 + j][colIndex] = string.Format(CultureInfo.InvariantCulture, GlobalResources.StringGroupByPattern, new object[1] { i + 1 });
					}
				}
				filledColumns.Add(columnName);
				return;
			}
			bool flag = xFields.IndexOf(columnName) > -1;
			for (int k = 0; k < num; k++)
			{
				for (int l = 0; l < 5; l++)
				{
					if (flag)
					{
						table.Rows[k * 5 + l][colIndex] = string.Format(CultureInfo.InvariantCulture, GlobalResources.StringXPattern, new object[1] { l + 1 });
					}
					else
					{
						table.Rows[k * 5 + l][colIndex] = string.Format(CultureInfo.InvariantCulture, GlobalResources.StringValuePattern, new object[1] { l + 1 });
					}
				}
			}
			filledColumns.Add(columnName);
		}
	}

	private static void FillColumnWithNumericRandomData(DataTable table, int colIndex, List<string> groupFields, List<string> xFields, List<List<string>> yFields, double minXValue, double maxXValue, double minYValue, double maxYValue, Random random, List<string> filledColumns)
	{
		string columnName = table.Columns[colIndex].ColumnName;
		int num = table.Rows.Count / 5;
		checked
		{
			if (groupFields.IndexOf(columnName) > -1)
			{
				for (int i = 0; i < num; i++)
				{
					for (int j = 0; j < 5; j++)
					{
						table.Rows[i * 5 + j][colIndex] = i + 1;
					}
				}
				filledColumns.Add(columnName);
				return;
			}
			if (xFields.IndexOf(columnName) > -1)
			{
				double num2 = ((!double.IsNaN(minXValue)) ? minXValue : ((!double.IsNaN(maxXValue)) ? (maxXValue - 5.0 - 1.0) : 0.0));
				double num3 = ((!double.IsNaN(maxXValue)) ? maxXValue : ((!double.IsNaN(minXValue)) ? (minXValue + 5.0 + 1.0) : 6.0));
				double num4 = (num3 - num2) / 6.0;
				for (int k = 0; k < num; k++)
				{
					for (int l = 0; l < 5; l++)
					{
						table.Rows[k * 5 + l][colIndex] = num2 + (double)(l + 1) * num4;
					}
				}
				filledColumns.Add(columnName);
				return;
			}
			List<string> list = FindDependentYFieldGroup(yFields, columnName);
			if (list == null)
			{
				for (int m = 0; m < table.Rows.Count; m++)
				{
					table.Rows[m][colIndex] = random.Next(0, 100);
				}
				filledColumns.Add(columnName);
				return;
			}
			double num5 = ((!double.IsNaN(minYValue)) ? minYValue : ((!double.IsNaN(maxYValue)) ? (maxYValue - 100.0) : 0.0));
			double num6 = ((!double.IsNaN(maxYValue)) ? maxYValue : ((!double.IsNaN(minYValue)) ? (minYValue + 100.0) : 100.0));
			double num7 = (num6 - num5) / 100.0;
			for (int n = 0; n < table.Rows.Count; n++)
			{
				switch (list.Count)
				{
				case 1:
				{
					int num8 = random.Next(0, 100);
					table.Rows[n][list[0]] = num5 + (double)num8 * num7;
					break;
				}
				case 2:
				{
					int num9 = random.Next(5, 80);
					int num8 = random.Next(10, 95);
					table.Rows[n][list[0]] = num5 + (double)(Math.Max(num8, num9) + 1) * num7;
					table.Rows[n][list[1]] = num5 + (double)Math.Min(num8, num9) * num7;
					break;
				}
				case 3:
				{
					int num8 = random.Next(0, 100);
					int num9 = num8 - random.Next(30, 90);
					int num10 = num8 + random.Next(30, 90);
					table.Rows[n][list[0]] = num5 + (double)num8 * num7;
					table.Rows[n][list[1]] = num5 + (double)num9 * num7;
					table.Rows[n][list[2]] = num5 + (double)num10 * num7;
					break;
				}
				case 4:
				{
					int num9 = random.Next(5, 80);
					int num8 = Math.Max(random.Next(10, 90), num9 + 5);
					int num10 = random.Next(num9, num8);
					int num11 = random.Next(num9, num8);
					table.Rows[n][list[0]] = num5 + (double)num8 * num7;
					table.Rows[n][list[1]] = num5 + (double)num9 * num7;
					table.Rows[n][list[2]] = num5 + (double)num10 * num7;
					table.Rows[n][list[3]] = num5 + (double)num11 * num7;
					break;
				}
				case 6:
				{
					int num8 = random.Next(50, 200);
					int num9 = random.Next(800, 950);
					int num10 = random.Next(num8, 400);
					int num11 = random.Next(600, num9);
					int num12 = random.Next(num10 + 10, num11 - 10);
					int num13 = random.Next(num10 + 10, num11 - 10);
					table.Rows[n][list[0]] = num5 + (double)num8 * num7;
					table.Rows[n][list[1]] = num5 + (double)num9 * num7;
					table.Rows[n][list[2]] = num5 + (double)num10 * num7;
					table.Rows[n][list[3]] = num5 + (double)num11 * num7;
					table.Rows[n][list[4]] = num5 + (double)num12 * num7;
					table.Rows[n][list[5]] = num5 + (double)num13 * num7;
					break;
				}
				}
			}
			foreach (string item in list)
			{
				filledColumns.Add(item);
			}
		}
	}

	private static List<string> FindDependentYFieldGroup(List<List<string>> yFields, string columnName)
	{
		foreach (List<string> yField in yFields)
		{
			foreach (string item in yField)
			{
				if (item == columnName)
				{
					return yField;
				}
			}
		}
		return null;
	}

	internal static List<Series> BackupSeries(System.Web.UI.DataVisualization.Charting.Chart chart)
	{
		List<Series> list = new List<Series>();
		foreach (Series item in chart.Series)
		{
			list.Add(item);
		}
		return list;
	}

	internal static void RestoreSeries(System.Web.UI.DataVisualization.Charting.Chart chart, List<Series> backupList)
	{
		foreach (Series backup in backupList)
		{
			while (chart.Series.IndexOf(backup.Name) > -1)
			{
				backup.Name += "_";
			}
			chart.Series.Add(backup);
		}
	}

	internal static void SortSeries(System.Web.UI.DataVisualization.Charting.Chart renderChart, PointSortOrder? sorting, string sortBy, int orgChartCount)
	{
		if (sorting.HasValue && !string.IsNullOrEmpty(sortBy))
		{
			for (int i = orgChartCount; i < renderChart.Series.Count; i = checked(i + 1))
			{
				renderChart.Series[i].Sort(sorting.Value, sortBy);
			}
		}
	}

	public static void CopySeriesProperties(Series source, Series destination)
	{
		if (destination != null && source != null)
		{
			destination.AxisLabel = source.AxisLabel;
			destination.BackSecondaryColor = source.BackSecondaryColor;
			destination.BackGradientStyle = source.BackGradientStyle;
			destination.BackHatchStyle = source.BackHatchStyle;
			destination.BackImage = source.BackImage;
			destination.BackImageAlignment = source.BackImageAlignment;
			destination.BackImageWrapMode = source.BackImageWrapMode;
			destination.BackImageTransparentColor = source.BackImageTransparentColor;
			destination.BorderColor = source.BorderColor;
			destination.BorderDashStyle = source.BorderDashStyle;
			destination.BorderWidth = source.BorderWidth;
			destination.ChartArea = source.ChartArea;
			destination.EmptyPointStyle = source.EmptyPointStyle;
			destination.Font = source.Font;
			destination.LabelAngle = source.LabelAngle;
			destination.Color = source.Color;
			destination.Url = source.Url;
			destination.Label = source.Label;
			destination.LabelBackColor = source.LabelBackColor;
			destination.LabelBorderColor = source.LabelBorderColor;
			destination.LabelBorderDashStyle = source.LabelBorderDashStyle;
			destination.LabelBorderWidth = source.LabelBorderWidth;
			destination.LabelFormat = source.LabelFormat;
			destination.LabelUrl = source.LabelUrl;
			destination.LabelMapAreaAttributes = source.LabelMapAreaAttributes;
			destination.LabelToolTip = source.LabelToolTip;
			destination.Legend = source.Legend;
			destination.LegendUrl = source.LegendUrl;
			destination.LegendMapAreaAttributes = source.LegendMapAreaAttributes;
			destination.LegendText = source.LegendText;
			destination.LegendToolTip = source.LegendToolTip;
			destination.MapAreaAttributes = source.MapAreaAttributes;
			destination.MarkerBorderColor = source.MarkerBorderColor;
			destination.MarkerBorderWidth = source.MarkerBorderWidth;
			destination.MarkerColor = source.MarkerColor;
			destination.MarkerImage = source.MarkerImage;
			destination.MarkerImageTransparentColor = source.MarkerImageTransparentColor;
			destination.MarkerSize = source.MarkerSize;
			destination.MarkerStep = source.MarkerStep;
			destination.MarkerStyle = source.MarkerStyle;
			destination.Palette = source.Palette;
			destination.ShadowColor = source.ShadowColor;
			destination.ShadowOffset = source.ShadowOffset;
			destination.IsVisibleInLegend = source.IsVisibleInLegend;
			destination.IsValueShownAsLabel = source.IsValueShownAsLabel;
			destination.SmartLabelStyle = source.SmartLabelStyle;
			destination.ToolTip = source.ToolTip;
			destination.ChartType = source.ChartType;
			destination.CustomPropertiesExtended = source.CustomPropertiesExtended;
		}
	}

	internal static void SetSeriesProperties(System.Web.UI.DataVisualization.Charting.Chart renderChart, SeriesChartType? seriesType, int index, Series source)
	{
		for (int i = index; i < renderChart.Series.Count; i = checked(i + 1))
		{
			SetSeriesProperties(seriesType, renderChart.Series[i], source);
		}
	}

	internal static void SetSeriesProperties(SeriesChartType? seriesType, Series destination, Series source)
	{
		if (source != null)
		{
			CopySeriesProperties(source, destination);
		}
		if (seriesType.HasValue)
		{
			destination.ChartType = seriesType.Value;
		}
	}

	internal static void SetSeriesChartAreaName(System.Web.UI.DataVisualization.Charting.Chart renderChart, string chartAreaName, int orgChartCount)
	{
		if (!string.IsNullOrEmpty(chartAreaName))
		{
			for (int i = orgChartCount; i < renderChart.Series.Count; i = checked(i + 1))
			{
				renderChart.Series[i].ChartArea = chartAreaName;
			}
		}
	}

	public static CultureInfo GetCultureInfo()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected I4, but got Unknown
		Calendar calendar = null;
		SPCalendarType val = (SPCalendarType)SPContext.Current.RegionalSettings.CalendarType;
		SPCalendarType val2 = val;
		switch (val2 - 3)
		{
		case 0:
			calendar = new JapaneseCalendar();
			break;
		case 1:
			calendar = new TaiwanCalendar();
			break;
		case 2:
			calendar = new KoreanCalendar();
			break;
		case 3:
			calendar = new HijriCalendar();
			break;
		case 4:
			calendar = new ThaiBuddhistCalendar();
			break;
		case 5:
			calendar = new HebrewCalendar();
			break;
		case 6:
			calendar = new GregorianCalendar(GregorianCalendarTypes.MiddleEastFrench);
			break;
		case 7:
			calendar = new GregorianCalendar(GregorianCalendarTypes.Arabic);
			break;
		case 8:
			calendar = new GregorianCalendar(GregorianCalendarTypes.TransliteratedEnglish);
			break;
		case 9:
			calendar = new GregorianCalendar(GregorianCalendarTypes.TransliteratedFrench);
			break;
		case 13:
			calendar = new GregorianCalendar();
			calendar.TwoDigitYearMax = 1960;
			break;
		case 12:
			calendar = new ChineseLunisolarCalendar();
			break;
		default:
			calendar = new GregorianCalendar();
			break;
		}
		CultureInfo locale = SPContext.Current.Web.Locale;
		try
		{
			locale.DateTimeFormat.Calendar = calendar;
		}
		catch (ArgumentOutOfRangeException)
		{
			locale.DateTimeFormat.Calendar = new GregorianCalendar();
		}
		return locale;
	}

	public static int GetLCIDFromLocaleDisplayName(string displayName)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		SPRegionalSettings regionalSettings = SPContext.Current.Web.RegionalSettings;
		SPLocaleCollection locales = regionalSettings.Locales;
		foreach (SPLocale item in (SPBaseCollection)locales)
		{
			SPLocale val = item;
			if (string.Compare(displayName, val.DisplayName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return val.LCID;
			}
		}
		return 0;
	}

	public static string GetAccessDeniedErrorString(AuthenticationException bdcAuthenticationException)
	{
		string result = null;
		if (bdcAuthenticationException != null)
		{
			string text = null;
			if (bdcAuthenticationException.CredentialEntryUrl != null)
			{
				string text2 = null;
				if (bdcAuthenticationException.CredentialEntryUrl.IsAbsoluteUri)
				{
					text2 = bdcAuthenticationException.CredentialEntryUrl.AbsoluteUri;
				}
				else
				{
					string text3 = bdcAuthenticationException.CredentialEntryUrl.ToString();
					if (text3.StartsWith(SPUtility.WebRelativeUrlPrefix, StringComparison.OrdinalIgnoreCase))
					{
						text3 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text3);
						text2 = SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, text3);
					}
					else
					{
						text3 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text3);
						text2 = SPUrlUtility.CombineUrl(SPContext.Current.Site.Url, text3);
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					text2 = GetMappedUrl(text2);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<a href=\"");
					stringBuilder.Append(text2);
					stringBuilder.Append("\">");
					stringBuilder.Append(SPEncode.HtmlEncode(SPResource.GetString("BusinessData_InvalidCredentials_Url", new object[0])));
					stringBuilder.Append("</a>");
					text = stringBuilder.ToString();
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = SPEncode.HtmlEncode(SPResource.GetString("BusinessData_InvalidCredentials_NoUrl", new object[0]));
			}
			result = string.Format(CultureInfo.CurrentUICulture, SPEncode.HtmlEncode(SPResource.GetString("BusinessData_InvalidCredentials", new object[0])), new object[1] { text });
		}
		return result;
	}

	public static string GetMappedUrl(string url)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(url))
		{
			return url;
		}
		int num = url.IndexOf('?');
		string text;
		if (num == -1)
		{
			text = null;
		}
		else
		{
			text = url.Substring(num);
			url = url.Substring(0, num);
		}
		SPFarm local = SPFarm.Local;
		SPSite site = SPContext.Current.Site;
		url = local.AlternateUrlCollections.SerializeUrlForStorage(url);
		url = local.AlternateUrlCollections.DeserializeUrlFromStorage(url, site.Zone);
		url = SPHttpUtility.UrlPathDecode(url, true);
		if (text != null)
		{
			return url + text;
		}
		return url;
	}

	public static string GetDisplayNameFromInternalName(IDictionary<string, string> dict, string key)
	{
		string text = GetValueFromDictionary(dict, key);
		if (string.IsNullOrEmpty(text))
		{
			text = key;
		}
		return text;
	}

	public static string GetInternalNameFromDisplayName(IDictionary<string, string> dict, string value)
	{
		string text = GetKeyFromDictionary(dict, value);
		if (string.IsNullOrEmpty(text))
		{
			text = value;
		}
		return text;
	}

	public static string GetValueFromDictionary(IDictionary<string, string> dict, string key)
	{
		string result = null;
		if (dict == null || string.IsNullOrEmpty(key))
		{
			return result;
		}
		if (dict.ContainsKey(key))
		{
			result = dict[key];
		}
		return result;
	}

	public static string GetKeyFromDictionary(IDictionary<string, string> dict, string value)
	{
		string result = null;
		if (dict == null || string.IsNullOrEmpty(value))
		{
			return result;
		}
		foreach (KeyValuePair<string, string> item in dict)
		{
			if (string.Compare(item.Value, value, StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = item.Key;
				break;
			}
		}
		return result;
	}

	internal static void ChangeSeriesNames(System.Web.UI.DataVisualization.Charting.Chart renderChart, string internalName, IDictionary<string, string> dict)
	{
		string displayNameFromInternalName = GetDisplayNameFromInternalName(dict, internalName);
		for (int i = 0; i < renderChart.Series.Count; i = checked(i + 1))
		{
			renderChart.Series[i].Name = renderChart.Series[i].Name.Replace(internalName, displayNameFromInternalName);
		}
	}

	internal static string TruncateStringData(IDictionary<string, string> dict, string columnName, string data)
	{
		if (data != null && data.Length > 512 && dict != null && dict.ContainsKey(columnName))
		{
			data = data.Substring(0, 512);
		}
		return data;
	}

	internal static string GetCurrentUserCredentials()
	{
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		if (currentUser == null)
		{
			return "anonymous";
		}
		return ((SPPrincipal)currentUser).LoginName;
	}
}
