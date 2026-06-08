using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.Office.Server.Search.Monitoring;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class CrawlRatePerContentSourceChart : Microsoft.Office.Server.WebControls.Chart
{
	private bool dataBound;

	protected override void PerformDataBinding(IEnumerable data)
	{
		if (dataBound)
		{
			return;
		}
		Dictionary<string, Series> dictionary = new Dictionary<string, Series>();
		if (data != null && ((DataView)data).Count == 0)
		{
			_ = (DataView)data;
			string name = "";
			Series series = null;
			series = new Series(name);
			series.ChartType = SeriesChartType.Line;
			series.BorderWidth = 0;
			series.XValueType = ChartValueType.DateTime;
			series.LabelFormat = "g";
			series.IsVisibleInLegend = false;
			base.Series.Add(series);
		}
		else
		{
			foreach (object datum in data)
			{
				string name2 = Convert.ToString(DataBinder.Eval(datum, "ContentSourceName"));
				string text = Convert.ToString(DataBinder.Eval(datum, "SSAId"));
				string text2 = Convert.ToString(DataBinder.Eval(datum, "CSId"));
				string key = text + text2;
				Series value = null;
				if (!dictionary.TryGetValue(key, out value))
				{
					value = new Series(name2);
					value.ChartType = SeriesChartType.Line;
					value.BorderWidth = 2;
					value.XValueType = ChartValueType.DateTime;
					value.LabelFormat = "g";
					dictionary.Add(key, value);
					base.Series.Add(value);
				}
				DateTime dateTime = Convert.ToDateTime(DataBinder.Eval(datum, "LogTime"));
				double yValue = Convert.ToDouble(DataBinder.Eval(datum, "NumDocumentsTotal"));
				value.Points.AddXY(dateTime.ToOADate(), yValue);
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
