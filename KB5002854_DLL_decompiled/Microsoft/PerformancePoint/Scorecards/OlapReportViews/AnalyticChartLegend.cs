using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

[Serializable]
public class AnalyticChartLegend : ICloneable, IDiffable, IDisposable
{
	private bool _visible = true;

	private Color _backColor = AnalyticChartColor.DEFAULT_BACKCOLOR;

	private bool _borderVisible;

	private AnalyticLegendLocation _location = AnalyticLegendLocation.Right;

	private Font _font = new Font(ClientResources.GetString("OLAPChartLegend_FontName"), Convert.ToInt32(ClientResources.GetString("OLAPChartLegend_FontSize"), NumberFormatInfo.CurrentInfo));

	private Color _fontColor = AnalyticChartColor.DEFAULT_FONTCOLOR;

	private bool disposed;

	[DefaultValue(true)]
	[XmlAttribute]
	public bool Visible
	{
		get
		{
			return _visible;
		}
		set
		{
			_visible = value;
		}
	}

	[XmlIgnore]
	public Color BackColor
	{
		get
		{
			return _backColor;
		}
		set
		{
			_backColor = value;
		}
	}

	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[XmlElement("BackColor")]
	public string XmlBackColor
	{
		get
		{
			return ColorSerializer.Serialize(_backColor);
		}
		set
		{
			_backColor = ColorSerializer.Deserialize(value);
		}
	}

	[DefaultValue(false)]
	[XmlAttribute]
	public bool BorderVisible
	{
		get
		{
			return _borderVisible;
		}
		set
		{
			_borderVisible = value;
		}
	}

	[DefaultValue(AnalyticLegendLocation.Right)]
	[XmlAttribute]
	public AnalyticLegendLocation Location
	{
		get
		{
			return _location;
		}
		set
		{
			_location = value;
		}
	}

	[XmlIgnore]
	public Font Font
	{
		get
		{
			return _font;
		}
		set
		{
			_font = value;
		}
	}

	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[XmlElement("Font")]
	public XmlFont SerializedFont
	{
		get
		{
			return FontSerializer.Serialize(_font);
		}
		set
		{
			_font = FontSerializer.Deserialize(value);
		}
	}

	[XmlIgnore]
	public Color FontColor
	{
		get
		{
			return _fontColor;
		}
		set
		{
			_fontColor = value;
		}
	}

	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[XmlElement("FontColor")]
	public string XmlFontColor
	{
		get
		{
			return ColorSerializer.Serialize(_fontColor);
		}
		set
		{
			_fontColor = ColorSerializer.Deserialize(value);
		}
	}

	protected virtual void CopyFrom(AnalyticChartLegend element)
	{
		BackColor = element.BackColor;
		BorderVisible = element.BorderVisible;
		Location = element.Location;
		Font = element.Font;
		FontColor = element.FontColor;
	}

	public virtual object Clone()
	{
		AnalyticChartLegend analyticChartLegend = new AnalyticChartLegend();
		analyticChartLegend.CopyFrom(this);
		return analyticChartLegend;
	}

	public override string ToString()
	{
		return Location.ToString();
	}

	public void ResetBackColor()
	{
		_backColor = AnalyticChartColor.DEFAULT_BACKCOLOR;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed && disposing)
		{
			_font.Dispose();
		}
		disposed = true;
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is AnalyticChartLegend analyticChartLegend))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPChartLegend_BackColor"), BackColor, analyticChartLegend.BackColor);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPChartLegend_BorderVisible"), BorderVisible, analyticChartLegend.BorderVisible);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPChartLegend_Font"), Font, analyticChartLegend.Font);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPChartLegend_FontColor"), FontColor, analyticChartLegend.FontColor);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPChartLegend_Location"), Location, analyticChartLegend.Location);
		return diffCollection;
	}
}
