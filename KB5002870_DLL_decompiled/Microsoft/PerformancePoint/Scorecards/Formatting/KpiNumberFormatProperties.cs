using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Formatting;

[Serializable]
public class KpiNumberFormatProperties : INumericFormatProperties, ICloneable, IDiffable, IValidate
{
	public const int MAX_DECIMAL_PLACES = 28;

	public const int MIN_DECIMAL_PLACES = 0;

	public const int MAX_CHARS_IN_ADITIONAL_TEXT = 8;

	[XmlAttribute]
	public decimal Multiplier { get; set; }

	[XmlAttribute]
	public FormatType FormatType { get; set; }

	[XmlAttribute]
	public string CurrencySymbol { get; set; }

	[XmlAttribute]
	public int DecimalPlaces { get; set; }

	[XmlAttribute]
	public FormatNegativeSymbol NegativeSymbol { get; set; }

	[XmlAttribute]
	public string ShowZeroAs { get; set; }

	[XmlAttribute]
	public bool UseThousandsSeparator { get; set; }

	[XmlAttribute]
	public string AdditionalTextLeft { get; set; }

	[XmlAttribute]
	public string AdditionalTextRight { get; set; }

	[XmlIgnore]
	public bool CanIncreaseDecimalPlace => DecimalPlaces <= 28;

	[XmlIgnore]
	public bool CanDecreaseDecimalPlace => DecimalPlaces > 0;

	public KpiNumberFormatProperties()
	{
		FormatType = FormatType.Default;
		Multiplier = 1m;
		NegativeSymbol = FormatNegativeSymbol.NegativeSign;
		UseThousandsSeparator = true;
	}

	public void IncreaseDecimalPlace()
	{
		DecimalPlaces = (CanIncreaseDecimalPlace ? (DecimalPlaces + 1) : DecimalPlaces);
	}

	public void DecreaseDecimalPlace()
	{
		DecimalPlaces = (CanDecreaseDecimalPlace ? (DecimalPlaces - 1) : DecimalPlaces);
	}

	public object Clone()
	{
		KpiNumberFormatProperties kpiNumberFormatProperties = new KpiNumberFormatProperties();
		kpiNumberFormatProperties.Multiplier = Multiplier;
		kpiNumberFormatProperties.FormatType = FormatType;
		kpiNumberFormatProperties.CurrencySymbol = CurrencySymbol;
		kpiNumberFormatProperties.DecimalPlaces = DecimalPlaces;
		kpiNumberFormatProperties.NegativeSymbol = NegativeSymbol;
		kpiNumberFormatProperties.ShowZeroAs = ShowZeroAs;
		kpiNumberFormatProperties.UseThousandsSeparator = UseThousandsSeparator;
		kpiNumberFormatProperties.AdditionalTextLeft = AdditionalTextLeft;
		kpiNumberFormatProperties.AdditionalTextRight = AdditionalTextRight;
		return kpiNumberFormatProperties;
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is KpiNumberFormatProperties kpiNumberFormatProperties))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, Helper.GetString("KpiMeasure_OverrideFormatProperties_AdditionalTextLeft", Helper.GetCurrentUICulture()), AdditionalTextLeft, kpiNumberFormatProperties.AdditionalTextLeft);
		Helper.CheckDiff(diffCollection, Helper.GetString("KpiMeasure_OverrideFormatProperties_AdditionalTextRight", Helper.GetCurrentUICulture()), AdditionalTextRight, kpiNumberFormatProperties.AdditionalTextRight);
		Helper.CheckDiff(diffCollection, Helper.GetString("KpiMeasure_OverrideFormatProperties_CurrencySymbol", Helper.GetCurrentUICulture()), CurrencySymbol, kpiNumberFormatProperties.CurrencySymbol);
		Helper.CheckDiff(diffCollection, Helper.GetString("KpiMeasure_OverrideFormatProperties_DecimalPlaces", Helper.GetCurrentUICulture()), DecimalPlaces, kpiNumberFormatProperties.DecimalPlaces);
		Helper.CheckDiff(diffCollection, Helper.GetString("KpiMeasure_OverrideFormatProperties_FormatType", Helper.GetCurrentUICulture()), FormatType, kpiNumberFormatProperties.FormatType);
		Helper.CheckDiff(diffCollection, Helper.GetString("KpiMeasure_OverrideFormatProperties_Multiplier", Helper.GetCurrentUICulture()), Multiplier, kpiNumberFormatProperties.Multiplier);
		Helper.CheckDiff(diffCollection, Helper.GetString("KpiMeasure_OverrideFormatProperties_NegativeSymbol", Helper.GetCurrentUICulture()), NegativeSymbol, kpiNumberFormatProperties.NegativeSymbol);
		Helper.CheckDiff(diffCollection, Helper.GetString("KpiMeasure_OverrideFormatProperties_ShowZeroAs", Helper.GetCurrentUICulture()), ShowZeroAs, kpiNumberFormatProperties.ShowZeroAs);
		Helper.CheckDiff(diffCollection, Helper.GetString("KpiMeasure_OverrideFormatProperties_UseThousandsSeparator", Helper.GetCurrentUICulture()), UseThousandsSeparator, kpiNumberFormatProperties.UseThousandsSeparator);
		return diffCollection;
	}

	public void Validate()
	{
		Helper.ValidateIntField(DecimalPlaces, 0, int.MinValue, 28, "DecimalPlaces", GetType().ToString(), RepositoryLocation.Empty(), Helper.GetString("ErrorCode_InvalidOverrideFormatProperties", Helper.GetCurrentUICulture()), ErrorCode.InvalidOverrideFormatProperties);
		Helper.ValidateStringFieldLength(AdditionalTextLeft, "AdditionalTextLeft", GetType().ToString(), RepositoryLocation.Empty(), Helper.GetString("ErrorCode_InvalidOverrideFormatProperties", Helper.GetCurrentUICulture()), ErrorCode.InvalidOverrideFormatProperties, 8);
		Helper.ValidateStringFieldLength(AdditionalTextRight, "AdditionalTextRight", GetType().ToString(), RepositoryLocation.Empty(), Helper.GetString("ErrorCode_InvalidOverrideFormatProperties", Helper.GetCurrentUICulture()), ErrorCode.InvalidOverrideFormatProperties, 8);
		Helper.ValidateStringFieldLength(ShowZeroAs, "ShowZeroAs", GetType().ToString(), RepositoryLocation.Empty(), Helper.GetString("ErrorCode_InvalidOverrideFormatProperties", Helper.GetCurrentUICulture()), ErrorCode.InvalidOverrideFormatProperties, 8);
	}

	public virtual void CopyFrom(KpiNumberFormatProperties from)
	{
		if (from == null)
		{
			throw new ArgumentNullException("from");
		}
		Multiplier = from.Multiplier;
		FormatType = from.FormatType;
		CurrencySymbol = from.CurrencySymbol;
		DecimalPlaces = from.DecimalPlaces;
		NegativeSymbol = from.NegativeSymbol;
		ShowZeroAs = from.ShowZeroAs;
		UseThousandsSeparator = from.UseThousandsSeparator;
		AdditionalTextLeft = from.AdditionalTextLeft;
		AdditionalTextRight = from.AdditionalTextRight;
	}
}
