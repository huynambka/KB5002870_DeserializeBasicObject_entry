namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class SharedFill : SpreadsheetMLSharedResource
{
	private string backgroundColor;

	private string foregroundColor;

	private string patternType;

	public string BackgroundColor => backgroundColor;

	public string ForegroundColor => foregroundColor;

	public string PatternType => patternType;

	public override bool IsEmpty => string.IsNullOrEmpty(patternType);

	public SharedFill(string patternType, string foregroundColor, string backgroundColor)
	{
		this.backgroundColor = backgroundColor;
		this.foregroundColor = foregroundColor;
		this.patternType = patternType;
		key = this.backgroundColor + "|" + this.foregroundColor + "|" + this.patternType;
	}
}
