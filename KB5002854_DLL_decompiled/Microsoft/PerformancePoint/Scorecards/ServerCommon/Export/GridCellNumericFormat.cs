using System;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.Formatting;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export;

[Serializable]
public class GridCellNumericFormat
{
	private KpiNumberFormatProperties cellOverrideFormatSettings;

	private bool isMoneyKpiType;

	private bool isPercentKpiType;

	private bool isGridDisplayElementVarianceOrScore;

	public KpiNumberFormatProperties CellOverrideFormatSettings
	{
		get
		{
			return cellOverrideFormatSettings;
		}
		set
		{
			cellOverrideFormatSettings = value;
		}
	}

	public bool IsMoneyKpiType
	{
		get
		{
			return isMoneyKpiType;
		}
		set
		{
			isMoneyKpiType = value;
		}
	}

	public bool IsPercentKpiType
	{
		get
		{
			return isPercentKpiType;
		}
		set
		{
			isPercentKpiType = value;
		}
	}

	[XmlIgnore]
	public bool IsGridDisplayElementVarianceOrScore
	{
		get
		{
			return isGridDisplayElementVarianceOrScore;
		}
		set
		{
			isGridDisplayElementVarianceOrScore = value;
		}
	}

	public static bool IsNullOrEmpty(GridCellNumericFormat numericFormat)
	{
		if (numericFormat == null)
		{
			return true;
		}
		if (numericFormat.cellOverrideFormatSettings == null && !numericFormat.IsMoneyKpiType)
		{
			return !numericFormat.IsPercentKpiType;
		}
		return false;
	}
}
