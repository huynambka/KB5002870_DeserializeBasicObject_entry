using System.Drawing;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class GridItemReference
{
	private GridCellNumericFormat numericFormat;

	private Rectangle range;

	private object underlyingElement;

	public GridCellNumericFormat NumericFormat
	{
		get
		{
			return numericFormat;
		}
		set
		{
			numericFormat = value;
		}
	}

	public Rectangle Range
	{
		get
		{
			return range;
		}
		set
		{
			range = value;
		}
	}

	public object UnderlyingElement
	{
		get
		{
			return underlyingElement;
		}
		set
		{
			underlyingElement = value;
		}
	}

	public override string ToString()
	{
		try
		{
			return NativeExport.GetExcelAlphaCoordinates(range);
		}
		catch
		{
			return base.ToString();
		}
	}
}
