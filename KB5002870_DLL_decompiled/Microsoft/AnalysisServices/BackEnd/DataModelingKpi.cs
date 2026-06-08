using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingKpi : DataModelingUserMeasure, IDataModelingKpi, IDataModelingObject, ITranslatableObject
{
	internal const string GOAL_SUPPORT_MEASURE_NAME = "_{0} Goal";

	internal const string STATUS_SUPPORT_MEASURE_NAME = "_{0} Status";

	private const string TREND_SUPPORT_MEASURE_NAME = "_{0} Trend";

	private const double DEFAULT_GOAL_VALUE = 100.0;

	internal const string THREE_CIRCLES_COLORED_SERVER = "Traffic Light - Single";

	internal const string THREE_CIRCLES_COLORED_XL = "xl3TrafficLights1";

	internal const string THREE_FLAGS_COLORED_SERVER = "Three Flags Colored";

	internal const string THREE_FLAGS_COLORED_XL = "xl3Flags";

	internal const string THREE_SYMBOLS_CIRCLED_COLORED_SERVER = "Road Signs";

	internal const string THREE_SYMBOLS_CIRCLED_COLORED_XL = "xl3Symbols";

	internal const string THREE_TRAFFIC_LIGHTS_RIMMED_COLORED_SERVER = "Traffic Light";

	internal const string THREE_TRAFFIC_LIGHTS_RIMMED_COLORED_XL = "xl3TrafficLights2";

	internal const string THREE_SIGNS_COLORED_SERVER = "Shapes";

	internal const string THREE_SIGNS_COLORED_XL = "xl3Signs";

	internal const string THREE_SYMBOLS_UNCIRCLED_COLORED_SERVER = "Three Symbols UnCircled Colored";

	internal const string THREE_SYMBOLS_UNCIRCLED_COLORED_XL = "xl3Symbols2";

	internal const string THREE_STARS_COLORED_SERVER = "Three Stars Colored";

	internal const string THREE_STARS_COLORED_XL = "xl3Stars";

	internal const string FIVE_BARS_COLORED_SERVER = "Five Bars Colored";

	internal const string FIVE_BARS_COLORED_XL = "xl5CRV";

	internal const string FIVE_BOXES_COLORED_SERVER = "Five Boxes Colored";

	internal const string FIVE_BOXES_COLORED_XL = "xl5Boxes";

	internal const string FIVE_QUARTERS_COLORED_SERVER = "Gauge - Ascending";

	internal const string FIVE_QUARTERS_COLORED_XL = "xl5Quarters";

	private const string THREE_CIRCLES_COLORED_SERVER_O14 = "Three Circles Colored";

	private const string THREE_SYMBOLS_CIRCLED_COLORED_SERVER_O14 = "Three Symbols Circled Colored";

	private const string THREE_TRAFFIC_LIGHTS_RIMMED_COLORED_SERVER_O14 = "Three Traffic Lights Rimmed Colored";

	private const string THREE_SIGNS_COLORED_SERVER_O14 = "Three Signs Colored";

	private const string FIVE_QUARTERS_COLORED_SERVER_O14 = "Five Quarters Colored";

	internal static Dictionary<string, string> kpiServerDescriptorsMappingTable;

	private KpiGoalType goalType;

	private MeasureRef goalMeasure;

	private double goalValue;

	private KpiStatus status;

	private IKpiGraphicSet statusGraphic;

	private IKpiGraphicSet trendGraphic;

	private MdxSupportMeasure goalSupportMeasure;

	private MdxSupportMeasure statusSupportMeasure;

	private MdxSupportMeasure trendSupportMeasure;

	private MdxSupportKpi supportKpi;

	private string valueDescription;

	private string goalDescription;

	private string statusDescription;

	private string trendDescription;

	private DataModelingSandbox sandbox;

	public override string Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			UpdateBaseMeasure(value, Table);
			base.Name = value;
		}
	}

	public KpiGoalType GoalType => goalType;

	public MeasureRef GoalMeasure => goalMeasure;

	public double GoalValue => goalValue;

	public KpiStatus Status
	{
		get
		{
			return status;
		}
		set
		{
			if (status == null)
			{
				throw new ArgumentNullException("value");
			}
			KpiStatus oldValue = status;
			status = value;
			UpdateBaseMeasure();
			OnPropertyChanged(() => Status, oldValue);
		}
	}

	public IKpiGraphicSet StatusGraphicSet
	{
		get
		{
			return statusGraphic;
		}
		set
		{
			IKpiGraphicSet oldValue = statusGraphic;
			statusGraphic = value;
			UpdateBaseMeasure();
			OnPropertyChanged(() => Status, oldValue);
		}
	}

	public IKpiGraphicSet TrendGraphicSet
	{
		get
		{
			return trendGraphic;
		}
		set
		{
			IKpiGraphicSet oldValue = trendGraphic;
			trendGraphic = value;
			UpdateBaseMeasure();
			OnPropertyChanged(() => TrendGraphicSet, oldValue);
		}
	}

	public string ValueMeasureName => Name;

	public string GoalMeasureName => goalSupportMeasure.Name;

	public string StatusMeasureName => statusSupportMeasure.Name;

	public string TrendMeasureName => trendSupportMeasure.Name;

	public string ValueDescription
	{
		get
		{
			return valueDescription;
		}
		set
		{
			string oldValue = valueDescription;
			valueDescription = value;
			UpdateBaseMeasure();
			OnPropertyChanged(() => ValueDescription, oldValue);
		}
	}

	public string GoalDescription
	{
		get
		{
			return goalDescription;
		}
		set
		{
			string oldValue = goalDescription;
			goalDescription = value;
			UpdateBaseMeasure();
			OnPropertyChanged(() => GoalDescription, oldValue);
		}
	}

	public string StatusDescription
	{
		get
		{
			return statusDescription;
		}
		set
		{
			string oldValue = statusDescription;
			statusDescription = value;
			UpdateBaseMeasure();
			OnPropertyChanged(() => StatusDescription, oldValue);
		}
	}

	public string TrendDescription
	{
		get
		{
			return trendDescription;
		}
		set
		{
			string oldValue = trendDescription;
			trendDescription = value;
			UpdateBaseMeasure();
			OnPropertyChanged(() => TrendDescription, oldValue);
		}
	}

	internal KPI TabularKPI { get; set; }

	internal bool DeleteMeasure { get; set; }

	internal DataModelingSandbox Sandbox => sandbox;

	public static IKpiGraphicSetProvider GraphicSetProvider { get; set; }

	internal static Dictionary<string, string> KpiServerDescriptorsMappingTable
	{
		get
		{
			if (kpiServerDescriptorsMappingTable == null)
			{
				kpiServerDescriptorsMappingTable = GetGraphicStatusMapping();
			}
			return kpiServerDescriptorsMappingTable;
		}
	}

	public override string ObjectType => StorageSR.KPIObjectType;

	public DataModelingKpi(DataModelingSandbox sandbox)
	{
		this.sandbox = sandbox;
		supportKpi = new MdxSupportKpi();
		base.MdxSupportKpi = supportKpi;
		goalType = KpiGoalType.StaticValue;
		goalValue = 100.0;
		status = KpiStatus.Default;
		status.KpiSyntaxCompatLevel = sandbox.DatabaseCompatibilityLevel;
		statusGraphic = null;
		trendGraphic = null;
		valueDescription = string.Empty;
		goalDescription = string.Empty;
		statusDescription = string.Empty;
		trendDescription = string.Empty;
		UpdateBaseMeasure();
	}

	public DataModelingKpi(DataModelingSandbox sandbox, DataModelingMeasure originalMeasure, bool cloneKpi)
		: base(originalMeasure)
	{
		this.sandbox = sandbox;
		supportKpi = new MdxSupportKpi();
		base.MdxSupportKpi = supportKpi;
		goalType = KpiGoalType.StaticValue;
		goalValue = 100.0;
		status = KpiStatus.Default;
		status.KpiSyntaxCompatLevel = sandbox.DatabaseCompatibilityLevel;
		statusGraphic = null;
		trendGraphic = null;
		valueDescription = string.Empty;
		goalDescription = string.Empty;
		statusDescription = string.Empty;
		trendDescription = string.Empty;
		CopyTranslations(sandbox, originalMeasure.Translations);
		UpdateBaseMeasure();
		if (originalMeasure.TabularMeasure != null && !cloneKpi)
		{
			base.TabularMeasure = originalMeasure.TabularMeasure;
			originalMeasure.TabularMeasure = null;
		}
	}

	internal DataModelingKpi(DataModelingSandbox sandbox, DataModelingMeasureDescription description)
		: this(sandbox, description, null)
	{
	}

	internal DataModelingKpi(DataModelingSandbox sandbox, DataModelingMeasureDescription description, MeasureCollectionDiscoverer discoverer)
		: base(description)
	{
		this.sandbox = sandbox;
		supportKpi = base.MdxSupportKpi;
		try
		{
			ReadAnnotations();
			GetStatus();
			GetSupportingMeasureDescriptions();
			foreach (MdxSupportMeasure mdxSupportMeasure in base.MdxSupportMeasures)
			{
				if (mdxSupportMeasure.Name.EndsWith("Goal", StringComparison.OrdinalIgnoreCase))
				{
					goalSupportMeasure = mdxSupportMeasure;
				}
				else if (mdxSupportMeasure.Name.EndsWith("Status", StringComparison.OrdinalIgnoreCase))
				{
					statusSupportMeasure = mdxSupportMeasure;
				}
				else if (mdxSupportMeasure.Name.EndsWith("Trend", StringComparison.OrdinalIgnoreCase))
				{
					trendSupportMeasure = mdxSupportMeasure;
				}
			}
			if (GraphicSetProvider != null)
			{
				statusGraphic = GraphicSetProvider.GetGraphicSet(supportKpi.StatusGraphic);
				trendGraphic = GraphicSetProvider.GetGraphicSet(supportKpi.TrendGraphic);
			}
			UpdateBaseMeasure();
		}
		catch (KeyNotFoundException inner)
		{
			throw new MeasureDescriptionInvalidException(inner);
		}
		catch (FormatException inner2)
		{
			throw new MeasureDescriptionInvalidException(inner2);
		}
		catch (OverflowException inner3)
		{
			throw new MeasureDescriptionInvalidException(inner3);
		}
		catch (ArgumentException inner4)
		{
			throw new MeasureDescriptionInvalidException(inner4);
		}
		catch (InvalidOperationException inner5)
		{
			throw new MeasureDescriptionInvalidException(inner5);
		}
	}

	public void CopyGoal(DataModelingKpi kpi)
	{
		switch (goalType)
		{
		case KpiGoalType.StaticValue:
			kpi.SetGoal(goalValue);
			break;
		case KpiGoalType.Measure:
			kpi.SetGoal(GoalMeasure);
			break;
		}
	}

	public void SetGoal(MeasureRef measure)
	{
		if (measure == null)
		{
			throw new ArgumentNullException("measure");
		}
		KpiGoalType kpiGoalType = goalType;
		goalType = KpiGoalType.Measure;
		MeasureRef oldValue = goalMeasure;
		goalMeasure = measure;
		UpdateBaseMeasure();
		if (kpiGoalType != goalType)
		{
			OnPropertyChanged(() => GoalType, kpiGoalType);
		}
		OnPropertyChanged(() => GoalMeasure, oldValue);
	}

	public void SetGoal(double value)
	{
		KpiGoalType kpiGoalType = goalType;
		goalType = KpiGoalType.StaticValue;
		double num = goalValue;
		goalValue = value;
		UpdateBaseMeasure();
		if (kpiGoalType != goalType)
		{
			OnPropertyChanged(() => GoalType, kpiGoalType);
		}
		OnPropertyChanged(() => GoalValue, num);
	}

	public override DataModelingUserMeasure Clone()
	{
		DataModelingKpi dataModelingKpi = new DataModelingKpi(sandbox, this, cloneKpi: true);
		CopyTo(dataModelingKpi);
		CopyGoal(dataModelingKpi);
		dataModelingKpi.status = status;
		dataModelingKpi.valueDescription = valueDescription;
		dataModelingKpi.goalDescription = goalDescription;
		dataModelingKpi.statusDescription = statusDescription;
		dataModelingKpi.trendDescription = trendDescription;
		dataModelingKpi.statusGraphic = statusGraphic;
		dataModelingKpi.trendGraphic = trendGraphic;
		dataModelingKpi.UpdateBaseMeasure();
		return dataModelingKpi;
	}

	internal DataModelingUserMeasure ToUserMeasure()
	{
		DataModelingUserMeasure dataModelingUserMeasure = new DataModelingUserMeasure();
		dataModelingUserMeasure.Name = Name;
		dataModelingUserMeasure.Description = ValueDescription;
		dataModelingUserMeasure.DisplayFolder = DisplayFolder;
		dataModelingUserMeasure.FormatInformation = base.FormatInformation;
		dataModelingUserMeasure.Formula = Formula;
		dataModelingUserMeasure.Table = Table;
		dataModelingUserMeasure.Translations.CopyFrom(base.Translations);
		if (base.TabularMeasure != null)
		{
			dataModelingUserMeasure.TabularMeasure = base.TabularMeasure;
			DeleteMeasure = false;
		}
		return dataModelingUserMeasure;
	}

	protected internal override string GetAnnotationTypeString()
	{
		return "Kpi";
	}

	private void UpdateBaseMeasure()
	{
		UpdateBaseMeasure(Name, Table);
	}

	private void UpdateBaseMeasure(string newName, string tableName)
	{
		UpdateSupportMeasures(newName, tableName);
		UpdateSupportKpi();
		base.MdxSupportMeasures.Clear();
		if (goalSupportMeasure != null)
		{
			base.MdxSupportMeasures.Add(goalSupportMeasure);
		}
		base.MdxSupportMeasures.Add(statusSupportMeasure);
		if (sandbox.DatabaseCompatibilityLevel <= 1100 && trendSupportMeasure != null)
		{
			base.MdxSupportMeasures.Add(trendSupportMeasure);
		}
		base.Annotations["GoalType"] = goalType.ToString();
		switch (goalType)
		{
		case KpiGoalType.Measure:
			base.Annotations["GoalMeasure"] = goalMeasure.MeasureName;
			base.Annotations["GoalMeasureTableName"] = goalMeasure.TableName;
			base.Annotations.Remove("GoalValue");
			break;
		case KpiGoalType.StaticValue:
			base.Annotations["GoalValue"] = goalValue.ToString(CultureInfo.InvariantCulture);
			base.Annotations.Remove("GoalMeasureTableName");
			base.Annotations.Remove("GoalMeasure");
			break;
		}
		foreach (KeyValuePair<string, string> item in status.SaveToAnnotations())
		{
			base.Annotations[item.Key] = item.Value;
		}
		base.Annotations["ValueDescription"] = valueDescription;
		base.Annotations["GoalDescription"] = goalDescription;
		base.Annotations["StatusDescription"] = statusDescription;
		base.Annotations["TrendDescription"] = trendDescription;
	}

	protected override void UpdateSupportMeasures(string newKpiName, string tableName)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "_{0} Goal", newKpiName);
		if (goalType == KpiGoalType.StaticValue)
		{
			goalSupportMeasure = new MdxSupportMeasure(text, goalValue.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			goalSupportMeasure = ((sandbox.DatabaseCompatibilityLevel >= 1103) ? new MdxSupportMeasure(text, MdxSupportMeasure.DaxMeasureReference(goalMeasure)) : new MdxSupportMeasure(text, MdxSupportMeasure.MdxMeasureReference(goalMeasure.MeasureName)));
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "_{0} Status", newKpiName);
		string mdx = ((sandbox.DatabaseCompatibilityLevel >= 1103) ? status.ToDaxExpression(newKpiName, tableName) : status.ToMdxExpression(newKpiName));
		statusSupportMeasure = new MdxSupportMeasure(text2, mdx);
		string text3 = string.Format(CultureInfo.InvariantCulture, "_{0} Trend", newKpiName);
		trendSupportMeasure = new MdxSupportMeasure(text3, "0");
		base.MdxSupportMeasures.Clear();
		base.MdxSupportMeasures.Add(goalSupportMeasure);
		base.MdxSupportMeasures.Add(statusSupportMeasure);
		base.MdxSupportMeasures.Add(trendSupportMeasure);
	}

	private void UpdateSupportKpi()
	{
		supportKpi.Goal = goalSupportMeasure.Name;
		supportKpi.Status = statusSupportMeasure.Name;
		if (statusGraphic != null)
		{
			supportKpi.StatusGraphic = statusGraphic.ServerDescriptor;
		}
		else
		{
			supportKpi.StatusGraphic = string.Empty;
		}
	}

	private void ReadAnnotations()
	{
		string value = base.Annotations["GoalType"];
		goalType = (KpiGoalType)Enum.Parse(typeof(KpiGoalType), value);
		switch (goalType)
		{
		case KpiGoalType.StaticValue:
		{
			string s = base.Annotations["GoalValue"];
			goalValue = double.Parse(s, CultureInfo.InvariantCulture);
			goalMeasure = null;
			break;
		}
		case KpiGoalType.Measure:
		{
			string measureName = base.Annotations["GoalMeasure"];
			string tableName = string.Empty;
			if (base.Annotations.ContainsKey("GoalMeasureTableName"))
			{
				tableName = base.Annotations["GoalMeasureTableName"];
			}
			goalMeasure = new MeasureRef(tableName, measureName);
			goalValue = 0.0;
			break;
		}
		default:
			throw new MeasureDescriptionInvalidException();
		}
	}

	private void GetStatus()
	{
		status = KpiStatus.FromAnnotations(base.Annotations);
		status.KpiSyntaxCompatLevel = sandbox.DatabaseCompatibilityLevel;
	}

	private void GetSupportingMeasureDescriptions()
	{
		if (base.Annotations != null)
		{
			valueDescription = string.Empty;
			goalDescription = string.Empty;
			statusDescription = string.Empty;
			base.Annotations.TryGetValue("ValueDescription", out valueDescription);
			base.Annotations.TryGetValue("GoalDescription", out goalDescription);
			base.Annotations.TryGetValue("StatusDescription", out statusDescription);
		}
	}

	private static Dictionary<string, string> GetGraphicStatusMapping()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(5);
		dictionary.Add("Three Circles Colored", "Traffic Light - Single");
		dictionary.Add("Three Symbols Circled Colored", "Road Signs");
		dictionary.Add("Three Traffic Lights Rimmed Colored", "Traffic Light");
		dictionary.Add("Three Signs Colored", "Shapes");
		dictionary.Add("Five Quarters Colored", "Gauge - Ascending");
		return dictionary;
	}

	public override IDictionary<string, IDictionary<int, string>> GetAllTranslations()
	{
		return base.GetAllTranslations();
	}

	public override void ReadTranslationsFromModel(ITranslationCollector collector)
	{
		collector.ParseDataModelingKpi(this);
	}

	public override void WriteAllTranslations(IDictionary<string, IDictionary<int, string>> translationFeed, string defaultDescription)
	{
		base.WriteAllTranslations(translationFeed, defaultDescription);
	}

	public override void WriteTranslationsToModel(ITranslationHolder holder)
	{
		holder.WriteDataModelingKpi(this);
	}

	[SpecialName]
	string IDataModelingObject.get_Name()
	{
		return Name;
	}

	[SpecialName]
	string IDataModelingObject.get_Description()
	{
		return Description;
	}
}
