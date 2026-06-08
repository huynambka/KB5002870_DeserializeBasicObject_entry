namespace Microsoft.Office.Visio.Server.Model;

internal sealed class HighContrastSettings
{
	private bool isHighContrast;

	private string backgroundColor;

	private string foregroundColor;

	internal bool IsHighContrast => isHighContrast;

	internal string BackgroundColor => backgroundColor;

	internal string ForegroundColor => foregroundColor;

	internal HighContrastSettings(bool isHc, string bgColor, string fgColor)
	{
		isHighContrast = isHc;
		backgroundColor = bgColor;
		foregroundColor = fgColor;
	}
}
