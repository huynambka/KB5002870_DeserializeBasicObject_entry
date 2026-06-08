using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

[XmlRoot("AnalyticChartReportView")]
public class AnalyticChartReportViewData : AnalyticBaseReportViewData, ICloneable, IDiffable
{
	private AnalyticChartType _chartType = AnalyticChartType.Column;

	private AnalyticMarkerStyle _lineMarkerStyle;

	private bool _chartColorVisible = true;

	private Color _plotAreaBackColor = AnalyticChartColor.DEFAULT_PLOTAREABACKCOLOR;

	private bool _chartPointersVisible;

	private int _lineWidth = 2;

	private AnalyticChartLegend _legend = new AnalyticChartLegend();

	private Title _title;

	[DefaultValue(AnalyticChartType.Column)]
	[XmlAttribute]
	public AnalyticChartType ChartType
	{
		get
		{
			return _chartType;
		}
		set
		{
			_chartType = value;
		}
	}

	[DefaultValue(AnalyticMarkerStyle.None)]
	[XmlAttribute]
	public AnalyticMarkerStyle LineMarkerStyle
	{
		get
		{
			return _lineMarkerStyle;
		}
		set
		{
			_lineMarkerStyle = value;
		}
	}

	[DefaultValue(true)]
	[XmlAttribute]
	public bool ChartColorVisible
	{
		get
		{
			return _chartColorVisible;
		}
		set
		{
			_chartColorVisible = value;
		}
	}

	[XmlIgnore]
	public Color PlotAreaBackColor
	{
		get
		{
			return _plotAreaBackColor;
		}
		set
		{
			_plotAreaBackColor = value;
		}
	}

	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[XmlElement("PlotAreaBackColor")]
	public string XmlPlotAreaBackColor
	{
		get
		{
			return ColorSerializer.Serialize(_plotAreaBackColor);
		}
		set
		{
			_plotAreaBackColor = ColorSerializer.Deserialize(value);
		}
	}

	[DefaultValue(false)]
	[XmlAttribute]
	public bool ChartPointersVisible
	{
		get
		{
			return _chartPointersVisible;
		}
		set
		{
			_chartPointersVisible = value;
		}
	}

	[DefaultValue(2)]
	[XmlAttribute]
	public int LineWidth
	{
		get
		{
			return _lineWidth;
		}
		set
		{
			_lineWidth = value;
		}
	}

	[XmlElement]
	public Title Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
		}
	}

	[XmlElement]
	public AnalyticChartLegend Legend
	{
		get
		{
			return _legend;
		}
		set
		{
			_legend = value;
		}
	}

	public void ResetPlotAreaBackColor()
	{
		_plotAreaBackColor = AnalyticChartColor.DEFAULT_PLOTAREABACKCOLOR;
	}

	public override void CopyPropertiesFrom(AnalyticBaseReportViewData source)
	{
		if (source != null)
		{
			base.CopyPropertiesFrom(source);
			if (source is AnalyticChartReportViewData)
			{
				AnalyticChartReportViewData analyticChartReportViewData = (AnalyticChartReportViewData)source;
				_chartType = analyticChartReportViewData.ChartType;
				_lineMarkerStyle = analyticChartReportViewData.LineMarkerStyle;
				_chartColorVisible = analyticChartReportViewData.ChartColorVisible;
				_plotAreaBackColor = analyticChartReportViewData.PlotAreaBackColor;
				_chartPointersVisible = analyticChartReportViewData.ChartPointersVisible;
				_lineWidth = analyticChartReportViewData.LineWidth;
				_legend = (AnalyticChartLegend)analyticChartReportViewData.Legend.Clone();
				_title = (Title)analyticChartReportViewData.Title.Clone();
			}
		}
	}

	public object Clone()
	{
		throw new BpmDevException();
	}

	public DiffCollection Diff(object oldValue)
	{
		throw new BpmDevException();
	}
}
