using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class FillInstruction : CellPreprocessInstruction
{
	private string backgroundColor;

	private string foregroundColor;

	private string patternType;

	public string BackgroundColor
	{
		get
		{
			return backgroundColor;
		}
		set
		{
			backgroundColor = value;
		}
	}

	public string ForegroundColor
	{
		get
		{
			return foregroundColor;
		}
		set
		{
			foregroundColor = value;
		}
	}

	public string PatternType
	{
		get
		{
			return patternType;
		}
		set
		{
			patternType = value;
		}
	}

	public override string Key => rowIndex.ToString(CultureInfo.InvariantCulture) + "|" + columnIndex.ToString(CultureInfo.InvariantCulture);

	public SharedFill CreateSharedInstance()
	{
		return new SharedFill(patternType, foregroundColor, backgroundColor);
	}
}
