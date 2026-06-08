using System;
using System.Drawing;

namespace Microsoft.PerformancePoint.Scorecards;

public static class FontSerializer
{
	public static XmlFont Serialize(Font font)
	{
		return new XmlFont(font);
	}

	public static Font Deserialize(XmlFont font)
	{
		if (font == null)
		{
			throw new ArgumentNullException("font");
		}
		return font.ToFont();
	}
}
