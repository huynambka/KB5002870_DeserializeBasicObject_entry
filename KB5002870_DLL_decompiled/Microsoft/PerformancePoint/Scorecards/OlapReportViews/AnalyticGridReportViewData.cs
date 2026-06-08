using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

[XmlRoot("AnalyticGridReportView")]
public class AnalyticGridReportViewData : AnalyticBaseReportViewData, ICloneable, IDiffable
{
	private ReportLayout _reportLayout = ReportLayout.CompactForm;

	private bool _shortenRowLabels = true;

	private int _maxRowLabelLength = 20;

	private bool _shortenColumnLabels = true;

	private int _maxColumnLabelLength = 12;

	[XmlElement]
	public ReportLayout ReportLayout
	{
		get
		{
			return _reportLayout;
		}
		set
		{
			_reportLayout = value;
		}
	}

	[XmlElement]
	public bool ShortenRowLabels
	{
		get
		{
			return _shortenRowLabels;
		}
		set
		{
			_shortenRowLabels = value;
		}
	}

	[XmlElement]
	public int MaxRowLabelLength
	{
		get
		{
			return _maxRowLabelLength;
		}
		set
		{
			_maxRowLabelLength = value;
		}
	}

	[XmlElement]
	public bool ShortenColumnLabels
	{
		get
		{
			return _shortenColumnLabels;
		}
		set
		{
			_shortenColumnLabels = value;
		}
	}

	[XmlElement]
	public int MaxColumnLabelLength
	{
		get
		{
			return _maxColumnLabelLength;
		}
		set
		{
			_maxColumnLabelLength = value;
		}
	}

	public override void CopyPropertiesFrom(AnalyticBaseReportViewData source)
	{
		if (source != null)
		{
			base.CopyPropertiesFrom(source);
			if (source is AnalyticGridReportViewData)
			{
				AnalyticGridReportViewData analyticGridReportViewData = (AnalyticGridReportViewData)source;
				_reportLayout = analyticGridReportViewData.ReportLayout;
				_shortenRowLabels = analyticGridReportViewData.ShortenRowLabels;
				_maxRowLabelLength = analyticGridReportViewData.MaxColumnLabelLength;
				_shortenColumnLabels = analyticGridReportViewData.ShortenRowLabels;
				_maxColumnLabelLength = analyticGridReportViewData.MaxColumnLabelLength;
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
