using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class SharedFont : SpreadsheetMLSharedResource
{
	private string fontColor;

	private GridFontInfo fontInfo;

	public string FontColor => fontColor;

	public GridFontInfo FontInfo => fontInfo;

	public override bool IsEmpty => null == fontInfo;

	public SharedFont(GridFontInfo fontInfo, string fontColor)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Invalid comparison between I4 and Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Invalid comparison between I4 and Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Invalid comparison between I4 and Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Invalid comparison between I4 and Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between I4 and Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between I4 and Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between I4 and Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between I4 and Unknown
		this.fontColor = fontColor;
		this.fontInfo = fontInfo;
		if (this.fontInfo != null && string.IsNullOrEmpty(this.fontInfo.FamilyName) && this.fontInfo.SizeInPoints == 0f && 1 != (int)this.fontInfo.Bold && 1 != (int)this.fontInfo.Italic && 1 != (int)this.fontInfo.Strikeout && 1 != (int)this.fontInfo.Underline && string.IsNullOrEmpty(this.fontColor))
		{
			this.fontInfo = null;
		}
		key = string.Empty;
		if (this.fontInfo != null)
		{
			key = key + this.fontInfo.FamilyName + "|";
			key = key + this.fontInfo.SizeInPoints.ToString(CultureInfo.InvariantCulture) + "|";
			key = key + (1 == (int)this.fontInfo.Bold).ToString(CultureInfo.InvariantCulture) + "|";
			key = key + (1 == (int)this.fontInfo.Italic).ToString(CultureInfo.InvariantCulture) + "|";
			key = key + (1 == (int)this.fontInfo.Strikeout).ToString(CultureInfo.InvariantCulture) + "|";
			key = key + (1 == (int)this.fontInfo.Underline).ToString(CultureInfo.InvariantCulture) + "|";
			key += this.fontColor;
		}
	}
}
