using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

[Serializable]
public class Title : ICloneable, IDiffable, IDisposable
{
	private Font _font = new Font(ClientResources.GetString("OLAPChartAxis_FontName"), Convert.ToInt32(ClientResources.GetString("OLAPChartAxis_FontSize"), NumberFormatInfo.CurrentInfo));

	private Color _fontColor = AnalyticChartColor.DEFAULT_FONTCOLOR;

	private string _text = string.Empty;

	private AlignmentType _alignment = AlignmentType.Center;

	private bool disposed;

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

	[DefaultValue("")]
	[XmlAttribute]
	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			_text = value;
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

	[DefaultValue(AlignmentType.Center)]
	[XmlAttribute]
	public AlignmentType Alignment
	{
		get
		{
			return _alignment;
		}
		set
		{
			_alignment = value;
		}
	}

	protected virtual void CopyFrom(Title element)
	{
		Font = element.Font;
		FontColor = element.FontColor;
		Text = element.Text;
		Alignment = element.Alignment;
	}

	public virtual object Clone()
	{
		Title title = new Title();
		title.CopyFrom(this);
		return title;
	}

	public override string ToString()
	{
		return Text;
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
		if (!(oldValue is Title title))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPChartTitle_Text"), Text, title.Text);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPChartTitle_Font"), Font, title.Font);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPChartTitle_FontColor"), FontColor, title.FontColor);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPChartTitle_Alignment"), Alignment, title.Alignment);
		return diffCollection;
	}
}
