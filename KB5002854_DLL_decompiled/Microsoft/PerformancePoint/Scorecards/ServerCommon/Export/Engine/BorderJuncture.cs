using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class BorderJuncture : CellPreprocessInstruction
{
	private string borderColor;

	private string borderLineStyle;

	private int juncture;

	public string BorderColor
	{
		get
		{
			return borderColor;
		}
		set
		{
			borderColor = value;
		}
	}

	public string BorderLineStyle
	{
		get
		{
			return borderLineStyle;
		}
		set
		{
			borderLineStyle = value;
		}
	}

	public int Juncture
	{
		get
		{
			return juncture;
		}
		set
		{
			juncture = value;
		}
	}

	public override string Key => rowIndex.ToString(CultureInfo.InvariantCulture) + "|" + columnIndex.ToString(CultureInfo.InvariantCulture) + "|" + juncture.ToString(CultureInfo.InvariantCulture);
}
