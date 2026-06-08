using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

[Serializable]
public class CellRange
{
	private GridFormatInfo format;

	private string borderLineStyle;

	private string borderWeight;

	private string borderColor;

	private string coordinates;

	private string interiorColor;

	private bool isMerged;

	private bool isSpillOver;

	private string text;

	private string hyperlink;

	public GridFormatInfo Format
	{
		get
		{
			return format;
		}
		set
		{
			format = value;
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

	public string BorderWeight
	{
		get
		{
			return borderWeight;
		}
		set
		{
			borderWeight = value;
		}
	}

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

	public string Coordinates
	{
		get
		{
			return coordinates;
		}
		set
		{
			coordinates = value;
		}
	}

	public string InteriorColor
	{
		get
		{
			return interiorColor;
		}
		set
		{
			interiorColor = value;
		}
	}

	public bool IsMerged
	{
		get
		{
			return isMerged;
		}
		set
		{
			isMerged = value;
		}
	}

	public bool IsSpillOver
	{
		get
		{
			return isSpillOver;
		}
		set
		{
			isSpillOver = value;
		}
	}

	public string Text
	{
		get
		{
			return text;
		}
		set
		{
			text = value;
		}
	}

	public string Hyperlink
	{
		get
		{
			return hyperlink;
		}
		set
		{
			hyperlink = value;
		}
	}

	public override string ToString()
	{
		try
		{
			return NativeExport.GetExcelAlphaCoordinates(NativeExport.ConvertCoordinatesToRectangle(coordinates));
		}
		catch
		{
			return base.ToString();
		}
	}
}
