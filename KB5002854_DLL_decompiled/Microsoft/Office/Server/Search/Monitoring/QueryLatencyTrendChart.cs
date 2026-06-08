using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Monitoring;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class QueryLatencyTrendChart : Microsoft.Office.Server.WebControls.Chart
{
	private const string NormFactorRowName = "SuggestedNormFactor";

	private const string PupsRowName = "PUPS";

	private bool dataBound;

	private readonly Dictionary<string, string> normalColumnMapping = new Dictionary<string, string>
	{
		{
			"DPS",
			StringResourceManager.GetString(LocStringId.HealthReport_CrawlRate_Label)
		},
		{
			"Percentile_5",
			StringResourceManager.GetString(LocStringId.HealthReport_5_Percentile_Label)
		},
		{
			"Percentile_50",
			StringResourceManager.GetString(LocStringId.HealthReport_50_Percentile_Label)
		},
		{
			"Percentile_70",
			StringResourceManager.GetString(LocStringId.HealthReport_70_Percentile_Label)
		},
		{
			"Percentile_80",
			StringResourceManager.GetString(LocStringId.HealthReport_80_Percentile_Label)
		},
		{
			"Percentile_90",
			StringResourceManager.GetString(LocStringId.HealthReport_90_Percentile_Label)
		},
		{
			"Percentile_95",
			StringResourceManager.GetString(LocStringId.HealthReport_95_Percentile_Label)
		}
	};

	protected override void PerformDataBinding(IEnumerable data)
	{
		base.PerformDataBinding((IEnumerable)null);
		if (data == null || dataBound)
		{
			return;
		}
		Dictionary<string, Series> dictionary = new Dictionary<string, Series>();
		foreach (string key in normalColumnMapping.Keys)
		{
			dictionary[key] = base.Series.FindByName(normalColumnMapping[key]);
		}
		string format = StringResourceManager.GetString(LocStringId.HealthReport_APEUpdateRate_Label);
		int num = -1;
		string name = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, format, new object[1] { "" }));
		Series series = new Series(name);
		series.ChartType = SeriesChartType.Line;
		series.BorderWidth = 2;
		series.Legend = "Legend2";
		series.BorderDashStyle = ChartDashStyle.Dash;
		series.XValueType = ChartValueType.DateTime;
		series.YAxisType = AxisType.Secondary;
		series.LabelFormat = "g";
		series.Color = ColorTranslator.FromHtml("#008200");
		Series series2 = series;
		base.Series.Add(series2);
		dictionary["PUPS"] = series2;
		foreach (object datum in data)
		{
			object obj = DataBinder.Eval(datum, "PUPS");
			if (num == -1)
			{
				object obj2 = DataBinder.Eval(datum, "SuggestedNormFactor");
				if (obj2 == null || obj2 == DBNull.Value)
				{
					if (obj != null && obj != DBNull.Value)
					{
						num = 1;
					}
				}
				else
				{
					try
					{
						num = (int)obj2;
					}
					catch (InvalidCastException)
					{
						ULS.SendTraceTag(1909656u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "HealthReport QueryLatencyTrendChart unable to convert normalization factor");
					}
					if (num <= 0)
					{
						num = 1;
					}
					if (num != 1)
					{
						string text = string.Format(CultureInfo.InvariantCulture, " (1/{0})", new object[1] { num });
						name = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, format, new object[1] { text }));
						dictionary["PUPS"].Name = name;
					}
				}
			}
			DateTime dateTime = Convert.ToDateTime(DataBinder.Eval(datum, "LogTime"), CultureInfo.InvariantCulture);
			foreach (string key2 in normalColumnMapping.Keys)
			{
				object obj3 = DataBinder.Eval(datum, key2);
				if (obj3 != null && obj3 != DBNull.Value && dictionary.ContainsKey(key2) && dictionary[key2] != null)
				{
					double num2 = Convert.ToDouble(obj3, CultureInfo.InvariantCulture);
					dictionary[key2].Points.AddXY(dateTime, num2);
				}
			}
			if (num > 0 && dictionary.ContainsKey("PUPS") && obj != null && obj != DBNull.Value)
			{
				double num3 = Convert.ToDouble(obj, CultureInfo.InvariantCulture);
				dictionary["PUPS"].Points.AddXY(dateTime, num3 / (double)num);
			}
		}
		dataBound = true;
	}

	protected override void OnDataSourceViewChanged(object sender, EventArgs e)
	{
		base.OnDataSourceViewChanged(sender, e);
		dataBound = false;
	}
}
