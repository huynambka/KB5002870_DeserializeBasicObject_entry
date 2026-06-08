using System;
using System.Collections;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.Office.Server.Search.Monitoring;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DocumentProcessingActivityChart : Microsoft.Office.Server.WebControls.Chart
{
	private bool dataBound;

	private Color[] seriesDataPointColors = new Color[20]
	{
		Color.Aqua,
		Color.Black,
		Color.DarkBlue,
		Color.DarkGreen,
		Color.DarkOrange,
		Color.DarkRed,
		Color.DarkViolet,
		Color.DeepPink,
		Color.DimGray,
		Color.Gold,
		Color.Indigo,
		Color.LightBlue,
		Color.LightGreen,
		Color.Magenta,
		Color.Olive,
		Color.Pink,
		Color.Red,
		Color.Silver,
		Color.Violet,
		Color.Yellow
	};

	protected override void PerformDataBinding(IEnumerable data)
	{
		if (data == null || dataBound)
		{
			return;
		}
		string value = string.Empty;
		int num = 0;
		foreach (object datum in data)
		{
			string text = Convert.ToString(DataBinder.Eval(datum, "FullSubFlowName"), CultureInfo.CurrentCulture);
			if (!text.Equals(value, StringComparison.Ordinal))
			{
				if (num == seriesDataPointColors.Length)
				{
					num = 0;
				}
				Series series = base.Series.Add(text);
				series.ChartType = SeriesChartType.StackedColumn;
				series.BorderWidth = 2;
				series.XValueType = ChartValueType.DateTime;
				series.YValueType = ChartValueType.Int32;
				series.LabelFormat = "g";
				series.Color = seriesDataPointColors[num++];
				value = text;
			}
			DateTime dateTime = Convert.ToDateTime(DataBinder.Eval(datum, "LogTime"), CultureInfo.InvariantCulture);
			int num2 = Convert.ToInt32(DataBinder.Eval(datum, "SubFlowTimeAvgInMs"), CultureInfo.InvariantCulture);
			base.Series[text].Points.AddXY(dateTime, num2);
		}
		dataBound = true;
	}

	protected override void OnDataSourceViewChanged(object sender, EventArgs e)
	{
		base.OnDataSourceViewChanged(sender, e);
		dataBound = false;
	}
}
