using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

[Serializable]
[XmlInclude(typeof(ImageRendering))]
[XmlInclude(typeof(NumericRendering))]
[XmlInclude(typeof(TextRendering))]
public class GridCellRendering
{
	private GridCell cell;

	private int columnLeafItemId;

	private GridDisplayElementRendering[] elements;

	private int rowHeaderId;

	private GridCellNumericFormat numericFormat;

	public GridCell Cell
	{
		get
		{
			return cell;
		}
		set
		{
			cell = value;
		}
	}

	public int ColumnLeafItemId
	{
		get
		{
			return columnLeafItemId;
		}
		set
		{
			columnLeafItemId = value;
		}
	}

	public GridDisplayElementRendering[] Elements
	{
		get
		{
			return elements;
		}
		set
		{
			elements = value;
		}
	}

	public int RowHeaderId
	{
		get
		{
			return rowHeaderId;
		}
		set
		{
			rowHeaderId = value;
		}
	}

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
}
