using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class FontInstruction : CellPreprocessInstruction
{
	private string fontColor;

	private GridFontInfo fontInfo;

	public string FontColor
	{
		get
		{
			return fontColor;
		}
		set
		{
			fontColor = value;
		}
	}

	public GridFontInfo FontInfo
	{
		get
		{
			return fontInfo;
		}
		set
		{
			fontInfo = value;
		}
	}

	public override string Key => rowIndex.ToString(CultureInfo.InvariantCulture) + "|" + columnIndex.ToString(CultureInfo.InvariantCulture);

	public SharedFont CreateSharedInstance()
	{
		return new SharedFont(fontInfo, fontColor);
	}
}
