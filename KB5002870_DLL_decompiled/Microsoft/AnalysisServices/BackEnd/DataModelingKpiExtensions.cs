using System;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public static class DataModelingKpiExtensions
{
	public static DataModelingKpi UpgradeToKpi(this IDataModelingObjectCollection<DataModelingMeasure> thisCollection, DataModelingUserMeasure measureToConvert, DataModelingUserMeasure goalMeasure, KpiStatus status, IKpiGraphicSet statusGraphic, IKpiGraphicSet trendGraphic)
	{
		return thisCollection.UpgradeToKpi(measureToConvert, KpiGoalType.Measure, goalMeasure, 0.0, status, statusGraphic, trendGraphic);
	}

	public static DataModelingKpi UpgradeToKpi(this IDataModelingObjectCollection<DataModelingMeasure> thisCollection, DataModelingUserMeasure measureToConvert, double goalValue, KpiStatus status, IKpiGraphicSet statusGraphic, IKpiGraphicSet trendGraphic)
	{
		return thisCollection.UpgradeToKpi(measureToConvert, KpiGoalType.StaticValue, null, goalValue, status, statusGraphic, trendGraphic);
	}

	public static DataModelingUserMeasure DowngradeKpi(this IDataModelingObjectCollection<DataModelingMeasure> thisCollection, DataModelingKpi kpiToDowngrade)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		if (kpiToDowngrade == null)
		{
			throw new ArgumentNullException("kpiToDowngrade");
		}
		if (!thisCollection.Contains(kpiToDowngrade))
		{
			throw new ArgumentException("The KPI is not in the collection.");
		}
		DataModelingUserMeasure dataModelingUserMeasure = kpiToDowngrade.ToUserMeasure();
		thisCollection.Sandbox.SuspendImpact();
		thisCollection.SuspendUpdate();
		thisCollection.Remove(kpiToDowngrade);
		thisCollection.Add(dataModelingUserMeasure);
		thisCollection.ResumeUpdate();
		thisCollection.Sandbox.ResumeImpact();
		thisCollection.Sandbox.RegisterImpactDelete(new ObjectPath(new string[5] { "Tables", dataModelingUserMeasure.Table, "Measures", dataModelingUserMeasure.Name, "KPI" }));
		return dataModelingUserMeasure;
	}

	public static IDataModelingObjectCollection<DataModelingKpi> Kpis(this IDataModelingObjectCollection<DataModelingMeasure> thisCollection)
	{
		return new FilteredView<DataModelingKpi, DataModelingMeasure>(thisCollection, (DataModelingKpi item) => true);
	}

	private static DataModelingKpi UpgradeToKpi(this IDataModelingObjectCollection<DataModelingMeasure> thisCollection, DataModelingUserMeasure measureToConvert, KpiGoalType goalType, DataModelingUserMeasure goalMeasure, double goalValue, KpiStatus status, IKpiGraphicSet statusGraphic, IKpiGraphicSet trendGraphic)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		if (thisCollection == null)
		{
			throw new NullReferenceException();
		}
		if (!thisCollection.Contains(measureToConvert))
		{
			throw new ArgumentException("Collection does not contain the measure.");
		}
		DataModelingKpi dataModelingKpi = new DataModelingKpi(thisCollection.Sandbox, measureToConvert, cloneKpi: false);
		switch (goalType)
		{
		case KpiGoalType.Measure:
			dataModelingKpi.SetGoal(new MeasureRef(goalMeasure));
			break;
		case KpiGoalType.StaticValue:
			dataModelingKpi.SetGoal(goalValue);
			break;
		default:
			throw new ArgumentOutOfRangeException("goalType");
		}
		dataModelingKpi.Status = status;
		dataModelingKpi.StatusGraphicSet = statusGraphic;
		dataModelingKpi.TrendGraphicSet = trendGraphic;
		thisCollection.Sandbox.SuspendImpact();
		thisCollection.SuspendUpdate();
		thisCollection.Remove(measureToConvert);
		thisCollection.Add(dataModelingKpi);
		thisCollection.ResumeUpdate();
		thisCollection.Sandbox.ResumeImpact();
		thisCollection.Sandbox.RegisterImpactCreate(new ObjectPath(new string[5] { "Tables", dataModelingKpi.Table, "Measures", dataModelingKpi.Name, "KPI" }));
		return dataModelingKpi;
	}
}
