using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.Office.Server.Search.Monitoring;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class FederationQueryLatencyChart : Microsoft.Office.Server.WebControls.Chart
{
	private bool _dataBound;

	private Dictionary<string, Series> _seriesMap = new Dictionary<string, Series>();

	private int _colorIndex;

	internal void AddProvider(string flowName, string sourceTypeName)
	{
		Series value = null;
		if (!_seriesMap.TryGetValue(flowName, out value))
		{
			value = new Series(sourceTypeName);
			value.ChartType = SeriesChartType.Line;
			value.Color = QueryReportPage.ChartColors[_colorIndex++ % QueryReportPage.ChartColors.Length];
			value.BorderWidth = 2;
			value.XValueType = ChartValueType.DateTime;
			value.LabelFormat = "g";
			_seriesMap.Add(flowName, value);
			base.Series.Add(value);
		}
	}

	protected override void PerformDataBinding(IEnumerable data)
	{
		base.PerformDataBinding((IEnumerable)null);
		if (_dataBound)
		{
			return;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		foreach (object datum in data)
		{
			string key = Convert.ToString(DataBinder.Eval(datum, "FlowName"));
			Series value = null;
			if (_seriesMap.TryGetValue(key, out value))
			{
				DateTime dateTime = Convert.ToDateTime(DataBinder.Eval(datum, "LogTime"));
				double yValue = Convert.ToDouble(DataBinder.Eval(datum, "LatencyMs"));
				value.Points.AddXY(dateTime.ToOADate(), yValue);
			}
		}
		_dataBound = true;
		stopwatch.Stop();
		ULS.SendTraceTag(906373u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "HealthReport FederationQueryLatencyChart data binding time: {0} ms", stopwatch.ElapsedMilliseconds);
	}

	protected override void OnDataSourceViewChanged(object sender, EventArgs e)
	{
		base.OnDataSourceViewChanged(sender, e);
		_dataBound = false;
	}
}
