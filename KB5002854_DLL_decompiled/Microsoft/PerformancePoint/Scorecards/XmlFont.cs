using System;
using System.Drawing;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class XmlFont
{
	public string FontFamily { get; set; }

	public GraphicsUnit GraphicsUnit { get; set; }

	public float Size { get; set; }

	public FontStyle Style { get; set; }

	public XmlFont()
	{
	}

	public XmlFont(Font f)
	{
		if (f == null)
		{
			throw new ArgumentException(Helper.GetString("Parameter_Null", Helper.GetCurrentUICulture()), Helper.GetString("Font", Helper.GetCurrentUICulture()));
		}
		FontFamily = f.FontFamily.Name;
		GraphicsUnit = f.Unit;
		Size = f.Size;
		Style = f.Style;
	}

	public Font ToFont()
	{
		return new Font(FontFamily, Size, Style, GraphicsUnit);
	}
}
