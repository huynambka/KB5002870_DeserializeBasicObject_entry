using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class AlignmentInstruction : CellPreprocessInstruction
{
	private HorizontalAlignments horizontal;

	private VerticalAlignments vertical;

	public HorizontalAlignments Horizontal
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return horizontal;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			horizontal = value;
		}
	}

	public VerticalAlignments Vertical
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return vertical;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			vertical = value;
		}
	}

	public override string Key => rowIndex.ToString(CultureInfo.InvariantCulture) + "|" + columnIndex.ToString(CultureInfo.InvariantCulture);
}
