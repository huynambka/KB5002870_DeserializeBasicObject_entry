using System;
using System.Globalization;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.Formatting;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class KpiMeasure : SecondClassElement, IDiffable, IEquatable<KpiMeasure>, IComparable<KpiMeasure>
{
	private RepositoryLocation ownerKpiLocation = new RepositoryLocation();

	private RepositoryLocation dataSourceLocation = new RepositoryLocation();

	private DefaultDimensionSettingCollection defaultDimensionSettings = new DefaultDimensionSettingCollection();

	private string timeFilterFormula;

	private decimal modelCurrent = 1m;

	private KpiPattern pattern;

	private string currentFormula;

	private bool isCustomCurrentFormula;

	private string odbcQuery;

	private KpiNumberFormatProperties overrideFormatProperties = new KpiNumberFormatProperties();

	private string overrideHoverText = string.Empty;

	private ValueSources valueSource;

	private CalculatedFormulaInfo calcFormulaInfo;

	[XmlAttribute]
	public AggregateTypeEnum AggregateBy { get; set; }

	[XmlAttribute]
	public bool DisableScorecardFilters { get; set; }

	[XmlElement]
	public RepositoryLocation OwnerKpiLocation
	{
		get
		{
			return ownerKpiLocation;
		}
		set
		{
			ownerKpiLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlAttribute]
	public decimal ModelCurrent
	{
		get
		{
			return modelCurrent;
		}
		set
		{
			modelCurrent = value;
		}
	}

	[XmlAttribute]
	public KpiPattern Pattern
	{
		get
		{
			return pattern;
		}
		set
		{
			pattern = value;
		}
	}

	[XmlAttribute]
	public string CurrentFormula
	{
		get
		{
			return currentFormula;
		}
		set
		{
			currentFormula = value;
		}
	}

	[XmlAttribute]
	public bool IsCustomCurrentFormula
	{
		get
		{
			return isCustomCurrentFormula;
		}
		set
		{
			isCustomCurrentFormula = value;
		}
	}

	[XmlAttribute]
	public string OdbcQuery
	{
		get
		{
			return odbcQuery;
		}
		set
		{
			odbcQuery = value;
		}
	}

	[XmlAttribute]
	public bool OverrideDisplayFormat
	{
		get
		{
			if (overrideFormatProperties != null)
			{
				return overrideFormatProperties.FormatType != FormatType.Default;
			}
			return false;
		}
	}

	[XmlAttribute]
	public string OverrideHoverText
	{
		get
		{
			return overrideHoverText;
		}
		set
		{
			overrideHoverText = value;
		}
	}

	[XmlElement]
	public RepositoryLocation DataSourceLocation
	{
		get
		{
			return dataSourceLocation;
		}
		set
		{
			dataSourceLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlArray]
	public DefaultDimensionSettingCollection DefaultDimensionSettings => defaultDimensionSettings;

	[XmlAttribute]
	public string TimeFilterFormula
	{
		get
		{
			return timeFilterFormula;
		}
		set
		{
			timeFilterFormula = value;
		}
	}

	[XmlElement]
	public KpiNumberFormatProperties OverrideFormatProperties
	{
		get
		{
			return overrideFormatProperties;
		}
		set
		{
			overrideFormatProperties = value;
		}
	}

	[XmlAttribute]
	public ValueSources ValueSource
	{
		get
		{
			return valueSource;
		}
		set
		{
			valueSource = value;
		}
	}

	[XmlElement]
	public CalculatedFormulaInfo CalcFormulaInfo
	{
		get
		{
			return calcFormulaInfo;
		}
		set
		{
			calcFormulaInfo = value;
		}
	}

	public string GetOverrideFormattedValue(decimal raw)
	{
		if (overrideFormatProperties != null)
		{
			return NumberFormatterFactory.GetInstance().FormatValue(raw, overrideFormatProperties, CultureInfo.CurrentCulture);
		}
		return raw.ToString(CultureInfo.CurrentCulture);
	}

	public decimal GetOverrideValue(decimal raw)
	{
		return NumberFormattingAlgorithm.GetOverrideValue(raw, overrideFormatProperties);
	}

	private void SetLeftRightSymbols(ref string valueString)
	{
		if (OverrideFormatProperties != null)
		{
			if (!string.IsNullOrEmpty(OverrideFormatProperties.AdditionalTextLeft))
			{
				valueString = OverrideFormatProperties.AdditionalTextLeft + valueString;
			}
			if (!string.IsNullOrEmpty(OverrideFormatProperties.AdditionalTextRight))
			{
				valueString += OverrideFormatProperties.AdditionalTextRight;
			}
		}
	}

	public override object Clone()
	{
		KpiMeasure kpiMeasure = new KpiMeasure();
		kpiMeasure.CopyFrom(this);
		return kpiMeasure;
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is KpiMeasure kpiMeasure)
		{
			DataSourceLocation = kpiMeasure.dataSourceLocation;
			OwnerKpiLocation = kpiMeasure.ownerKpiLocation;
			Pattern = kpiMeasure.Pattern;
			AggregateBy = kpiMeasure.AggregateBy;
			CopyDataMappingsFrom(kpiMeasure);
			CopyFormatSettingsFrom(kpiMeasure);
			CopyCalcTypeFrom(kpiMeasure);
			CopyCalcFormulaInfo(kpiMeasure);
		}
	}

	public virtual void CopyCalcTypeFrom(KpiMeasure element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		ValueSource = element.ValueSource;
	}

	public void CopyDataMappingsFrom(KpiMeasure element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		DataSourceLocation = element.DataSourceLocation;
		ModelCurrent = element.ModelCurrent;
		AggregateBy = element.AggregateBy;
		DisableScorecardFilters = element.DisableScorecardFilters;
		IsCustomCurrentFormula = element.IsCustomCurrentFormula;
		CurrentFormula = element.CurrentFormula;
		TimeFilterFormula = element.TimeFilterFormula;
		defaultDimensionSettings = (DefaultDimensionSettingCollection)element.defaultDimensionSettings.Clone();
		OdbcQuery = element.OdbcQuery;
	}

	public void CopyFormatSettingsFrom(KpiMeasure element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		OverrideFormatProperties = (KpiNumberFormatProperties)element.OverrideFormatProperties.Clone();
		OverrideHoverText = element.OverrideHoverText;
	}

	public virtual void CopyCalcFormulaInfo(KpiMeasure element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		if (element.CalcFormulaInfo != null)
		{
			CalcFormulaInfo = element.CalcFormulaInfo.Clone();
		}
		else
		{
			CalcFormulaInfo = null;
		}
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is KpiMeasure kpiMeasure))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		if (!dataSourceLocation.Equals(kpiMeasure.dataSourceLocation))
		{
			string oldValue2 = (RepositoryLocation.IsNullOrEmpty(kpiMeasure.dataSourceLocation) ? ClientResources.GetString("OldValueMissing") : ClientResources.GetString("SeeDataSource"));
			string newValue = (RepositoryLocation.IsNullOrEmpty(dataSourceLocation) ? ClientResources.GetString("OldValueMissing") : ClientResources.GetString("SeeDataSource"));
			diffCollection.Add(new Diff(ClientResources.GetString("DataSource"), oldValue2, newValue));
		}
		diffCollection.AddRange(defaultDimensionSettings.Diff(kpiMeasure.defaultDimensionSettings));
		Helper.CheckDiff(diffCollection, ClientResources.GetString("KpiMeasure_ModelCurrent_Name"), ModelCurrent, kpiMeasure.ModelCurrent);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("KpiMeasure_CurrentFormula_Name"), CurrentFormula, kpiMeasure.CurrentFormula);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("KpiMeasure_TimeFilterFormula_Name"), TimeFilterFormula, kpiMeasure.TimeFilterFormula);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("KpiMeasure_OdbcQuery_Name"), OdbcQuery, kpiMeasure.OdbcQuery);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("KpiMeasure_OverrideDisplayFormat_Name"), OverrideDisplayFormat, kpiMeasure.OverrideDisplayFormat);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("KpiMeasure_OverrideDisplayProperties_Name"), OverrideFormatProperties, kpiMeasure.OverrideFormatProperties);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("KpiMeasure_OverrideHoverText"), OverrideHoverText, kpiMeasure.OverrideHoverText);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("KpiMeasure_IsCustomCurrentFormula_Name"), IsCustomCurrentFormula, kpiMeasure.IsCustomCurrentFormula);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("Kpi_Pattern_Name"), Pattern, kpiMeasure.Pattern);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("KpiMeasure_ValueSource"), ValueSource, kpiMeasure.ValueSource);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("KpiMeasure_AggregateBy"), AggregateBy, kpiMeasure.AggregateBy);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("KpiMeasure_DisableScorecardFilters"), DisableScorecardFilters, kpiMeasure.DisableScorecardFilters);
		diffCollection.AddRange(OverrideFormatProperties.Diff(kpiMeasure.OverrideFormatProperties));
		if (calcFormulaInfo != null)
		{
			diffCollection.AddRange(calcFormulaInfo.Diff(kpiMeasure.calcFormulaInfo));
		}
		return diffCollection;
	}

	public override void Validate()
	{
		base.Validate();
		Helper.ValidateStringFieldLength(CurrentFormula, "CurrentFormula", Name.Text, Guid, ClientResources.GetString("ErrorCode_InvalidKpiMeasure"), ErrorCode.InvalidKpiMeasure, Constants.LongTextLength);
		Helper.ValidateStringFieldLength(TimeFilterFormula, "TimeFilterFormula", Name.Text, Guid, ClientResources.GetString("ErrorCode_InvalidKpiMeasure"), ErrorCode.InvalidKpiMeasure, Constants.LongTextLength);
		Helper.ValidateStringFieldLength(OdbcQuery, "OdbcQuery", Name.Text, Guid, ClientResources.GetString("ErrorCode_InvalidKpiMeasure"), ErrorCode.InvalidKpiMeasure, Constants.LongTextLength);
		if (DefaultDimensionSettings != null)
		{
			DefaultDimensionSettings.Validate();
		}
		if (OverrideFormatProperties != null)
		{
			OverrideFormatProperties.Validate();
		}
		Helper.ValidateStringFieldLength(OverrideHoverText, "OverrideHoverText", GetType().ToString(), RepositoryLocation.Empty(), ClientResources.GetString("ErrorCode_InvalidOverrideFormatSettings"), ErrorCode.InvalidKpiMeasure, 256);
		Helper.ValidateStringFieldLength(CurrentFormula, "CurrentFormula", GetType().ToString(), Guid, ClientResources.GetString("ErrorCode_InvalidKpiMeasure"), ErrorCode.InvalidTextLength, Constants.LongTextLength);
		if (IsCustomCurrentFormula)
		{
			Helper.ValidateStringFieldComplete(CurrentFormula, "CurrentFormula", GetType().ToString(), Guid, ClientResources.GetString("ErrorCode_InvalidKpiMeasure"), ErrorCode.InvalidKpiMeasure);
		}
		if (calcFormulaInfo != null)
		{
			calcFormulaInfo.Validate();
		}
	}

	public bool Equals(KpiMeasure other)
	{
		if (other != null)
		{
			return Equals((Element)other);
		}
		return false;
	}

	public int CompareTo(KpiMeasure other)
	{
		return CompareTo((Element)other);
	}
}
