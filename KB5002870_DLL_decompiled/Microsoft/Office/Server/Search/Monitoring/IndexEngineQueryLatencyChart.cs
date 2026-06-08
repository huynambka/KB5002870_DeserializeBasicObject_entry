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
public class IndexEngineQueryLatencyChart : Microsoft.Office.Server.WebControls.Chart
{
	private bool _dataBound;

	private string MarsLookupSeriesName = "IndexLookup";

	private Series _marsLookupSeries;

	private SortedDictionary<string, Series> _seriesMap = new SortedDictionary<string, Series>(StringComparer.OrdinalIgnoreCase);

	private int _colorIndex;

	public IndexEngineQueryLatencyChart()
	{
		_marsLookupSeries = AddSeries(MarsLookupSeriesName);
		if (_marsLookupSeries != null)
		{
			_marsLookupSeries.BorderWidth = 2;
			_marsLookupSeries.BorderDashStyle = ChartDashStyle.Dash;
			base.Series.Add(_marsLookupSeries);
		}
	}

	internal void AddMachineName(string machineName)
	{
		AddSeries(machineName.ToUpperInvariant());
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
		foreach (Series value2 in _seriesMap.Values)
		{
			if (!base.Series.Contains(value2))
			{
				base.Series.Add(value2);
			}
		}
		foreach (object datum in data)
		{
			string key = Convert.ToString(DataBinder.Eval(datum, "MachineName")).ToUpperInvariant();
			object obj = DataBinder.Eval(datum, "LogTime");
			if (obj == null)
			{
				continue;
			}
			DateTime dateTime = Convert.ToDateTime(obj);
			Series value = null;
			if (_seriesMap.TryGetValue(key, out value))
			{
				double yValue = Convert.ToDouble(DataBinder.Eval(datum, "MsFsQueryLatency"));
				value.Points.AddXY(dateTime.ToOADate(), yValue);
			}
			if (_marsLookupSeries != null)
			{
				object obj2 = DataBinder.Eval(datum, "MsMarsQueryLatency");
				if (obj2 != DBNull.Value)
				{
					_marsLookupSeries.Points.AddXY(dateTime.ToOADate(), Convert.ToDouble(obj2));
				}
			}
		}
		_dataBound = true;
		stopwatch.Stop();
		ULS.SendTraceTag(1120206u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "HealthReport IndexEngineQueryLatencyChart data binding time: {0} ms", stopwatch.ElapsedMilliseconds);
	}

	protected override void OnDataSourceViewChanged(object sender, EventArgs e)
	{
		base.OnDataSourceViewChanged(sender, e);
		_dataBound = false;
	}

	private Series AddSeries(string seriesName)
	{
		Series value = null;
		if (!_seriesMap.TryGetValue(seriesName, out value))
		{
			value = new Series(seriesName);
			value.ChartType = SeriesChartType.Line;
			value.Color = QueryReportPage.ChartColors[_colorIndex++ % QueryReportPage.ChartColors.Length];
			value.BorderWidth = 2;
			value.XValueType = ChartValueType.DateTime;
			value.LabelFormat = "g";
			_seriesMap.Add(seriesName, value);
		}
		return value;
	}
}
