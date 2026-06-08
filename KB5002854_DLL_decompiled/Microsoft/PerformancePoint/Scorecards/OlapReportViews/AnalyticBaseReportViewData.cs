using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

[XmlRoot("AnalyticBaseReportViewData")]
public class AnalyticBaseReportViewData : IDisposable
{
	private const int UseDefaultFontSize = -1;

	private Font _font = new Font(ClientResources.GetString("OLAPGrid_FontName"), Convert.ToInt32(ClientResources.GetString("OLAPGrid_FontSize"), NumberFormatInfo.CurrentInfo));

	private Color _fontColor = AnalyticChartColor.DEFAULT_FONTCOLOR;

	private Color _backgroundColor = AnalyticChartColor.DEFAULT_BACKCOLOR;

	private NumericFormatsHashtable _numericFormats = new NumericFormatsHashtable();

	private string _originalFontName = ClientResources.GetString("OLAPGrid_FontDisplayName");

	private float _originalFontSize = -1f;

	[XmlElement("NumericFormats")]
	public NumericFormatsHashtable NumericFormats
	{
		get
		{
			return _numericFormats;
		}
		set
		{
			_numericFormats = value;
		}
	}

	[XmlIgnore]
	public Font Font => _font;

	[XmlElement]
	public string OriginalFontName
	{
		get
		{
			return _originalFontName;
		}
		set
		{
			_originalFontName = value;
		}
	}

	[XmlElement]
	public float OriginalFontSize
	{
		get
		{
			return _originalFontSize;
		}
		set
		{
			_originalFontSize = value;
		}
	}

	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[XmlElement("Font")]
	public XmlFont XmlFont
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

	[XmlIgnore]
	public Color BackgroundColor
	{
		get
		{
			return _backgroundColor;
		}
		set
		{
			_backgroundColor = value;
		}
	}

	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[XmlElement("BackgroundColor")]
	public string XmlBackgroundColor
	{
		get
		{
			return ColorSerializer.Serialize(_backgroundColor);
		}
		set
		{
			_backgroundColor = ColorSerializer.Deserialize(value);
		}
	}

	public virtual void CopyPropertiesFrom(AnalyticBaseReportViewData source)
	{
		if (source != null)
		{
			_font = (Font)source.Font.Clone();
			_fontColor = source.FontColor;
			_backgroundColor = source.BackgroundColor;
			_numericFormats = (NumericFormatsHashtable)source.NumericFormats.Clone();
			_originalFontName = source._originalFontName;
			_originalFontSize = source._originalFontSize;
		}
	}

	public void ResetBackgroundColor()
	{
		_backgroundColor = AnalyticChartColor.DEFAULT_BACKCOLOR;
	}

	public void SetFont(string fontName, float sizeInPoints, FontStyle fontStyle)
	{
		_originalFontName = fontName;
		_originalFontSize = sizeInPoints;
		string familyName = (fontName.Equals(ClientResources.GetString("OLAPGrid_FontDisplayName"), StringComparison.OrdinalIgnoreCase) ? ClientResources.GetString("OLAPGrid_FontName") : fontName);
		float emSize = ((sizeInPoints == -1f) ? ((float)Convert.ToInt32(ClientResources.GetString("OLAPGrid_FontSize"), NumberFormatInfo.CurrentInfo)) : sizeInPoints);
		try
		{
			_font = new Font(familyName, emSize, fontStyle);
		}
		catch
		{
			_font = new Font(ClientResources.GetString("OLAPGrid_FontName"), Convert.ToInt32(ClientResources.GetString("OLAPGrid_FontSize"), NumberFormatInfo.CurrentInfo));
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && _font != null)
		{
			_font.Dispose();
			_font = null;
		}
	}
}
