using System;
using System.Globalization;
using Microsoft.PerformancePoint.Scorecards.Formatting;

namespace Microsoft.PerformancePoint.Scorecards;

public class Variance
{
	private decimal value;

	private bool isNull;

	private int isInfinity;

	private bool isError;

	private bool isNaN;

	private GridVarianceSettings settings;

	public decimal Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
		}
	}

	public bool IsNull
	{
		get
		{
			return isNull;
		}
		set
		{
			isNull = value;
		}
	}

	public bool IsError
	{
		get
		{
			return isError;
		}
		set
		{
			isError = value;
		}
	}

	public GridVarianceSettings Settings
	{
		get
		{
			return settings;
		}
		set
		{
			settings = value;
		}
	}

	public int IsInfinity
	{
		get
		{
			return isInfinity;
		}
		set
		{
			isInfinity = value;
		}
	}

	public bool IsNaN
	{
		get
		{
			return isNaN;
		}
		set
		{
			isNaN = value;
		}
	}

	public string GetFormattedValue(string errorString, string nullString, KpiNumberFormatProperties kpiFormat, CultureInfo currentCulture, out GridCellElmentStatus status)
	{
		if (errorString == null)
		{
			throw new ArgumentNullException("errorString");
		}
		if (currentCulture == null)
		{
			throw new ArgumentNullException("currentCulture");
		}
		if (kpiFormat == null)
		{
			throw new ArgumentNullException("kpiFormat");
		}
		if (nullString == null)
		{
			nullString = string.Empty;
		}
		if (IsNull)
		{
			status = GridCellElmentStatus.IsNull;
			return nullString;
		}
		if (IsError)
		{
			status = GridCellElmentStatus.InError;
			return errorString;
		}
		status = GridCellElmentStatus.OK;
		if (IsNaN)
		{
			return currentCulture.NumberFormat.NaNSymbol;
		}
		if (IsInfinity != 0)
		{
			return GetInfinitySymbol();
		}
		if (settings.DisplayType == VarianceDisplayType.ShowValue)
		{
			decimal raw = Value;
			if (kpiFormat.FormatType == FormatType.Percentage)
			{
				raw /= 100m;
			}
			return NumberFormatterFactory.GetInstance().GetNumberFormatAlgorithm(kpiFormat.FormatType).FormatValue(raw, kpiFormat, CultureInfo.CurrentCulture);
		}
		KpiNumberFormatProperties kpiNumberFormatProperties = new KpiNumberFormatProperties();
		kpiNumberFormatProperties.UseThousandsSeparator = true;
		kpiNumberFormatProperties.DecimalPlaces = 0;
		if (kpiFormat.FormatType != FormatType.Default)
		{
			kpiNumberFormatProperties.NegativeSymbol = kpiFormat.NegativeSymbol;
			kpiNumberFormatProperties.UseThousandsSeparator = kpiFormat.UseThousandsSeparator;
		}
		kpiNumberFormatProperties.DecimalPlaces = settings.NumDecimalPlaces;
		return NumberFormatterFactory.GetInstance().GetNumberFormatAlgorithm(FormatType.Percentage).FormatValue(Value, kpiNumberFormatProperties, CultureInfo.CurrentCulture);
	}

	public string GetFormattedValue(string errorString, string nullString, KpiNumberFormatProperties kpiFormat, CultureInfo currentCulture)
	{
		GridCellElmentStatus status;
		return GetFormattedValue(errorString, nullString, kpiFormat, currentCulture, out status);
	}

	public decimal GetOverrideValue()
	{
		if (Settings.DisplayType != VarianceDisplayType.ShowValue)
		{
			return Math.Round(value * 100m, settings.NumDecimalPlaces, MidpointRounding.AwayFromZero);
		}
		return value;
	}

	private string GetInfinitySymbol()
	{
		string text = ((isInfinity > 0) ? Constants.PositiveInfinity : Constants.NegativeInfinity);
		if (settings.DisplayType == VarianceDisplayType.ShowPercent || settings.DisplayType == VarianceDisplayType.ShowInvertedPercent)
		{
			text += CultureInfo.CurrentCulture.NumberFormat.PercentSymbol;
		}
		return text;
	}
}
