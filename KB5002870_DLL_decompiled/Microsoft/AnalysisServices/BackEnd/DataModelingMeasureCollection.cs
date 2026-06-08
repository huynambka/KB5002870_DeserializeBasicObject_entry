using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingMeasureCollection : DataModelingObjectCollection<DataModelingMeasure>, IDataModelingMeasureCollection, IDataModelingObjectCollection<DataModelingMeasure>, ICollection<DataModelingMeasure>, IEnumerable<DataModelingMeasure>, IEnumerable
{
	private FilteredView<DataModelingUserMeasure, DataModelingMeasure> userMeasures;

	private FilteredView<DataModelingImplicitMeasure, DataModelingMeasure> implicitMeasures;

	public DataModelingMeasureCollection(DataModelingSandbox inputSandbox)
		: base(inputSandbox)
	{
		userMeasures = new FilteredView<DataModelingUserMeasure, DataModelingMeasure>(this, (DataModelingUserMeasure item) => true);
		implicitMeasures = new FilteredView<DataModelingImplicitMeasure, DataModelingMeasure>(this, (DataModelingImplicitMeasure item) => true);
	}

	protected override void OnItemAdded(DataModelingMeasure newItem)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		if (!DataModelingSandbox.IsCalledFromExcel)
		{
			base.Sandbox.RegisterImpactCreate(new ObjectPath(new string[4] { "Tables", newItem.Table, "Measures", newItem.Name }));
		}
		base.OnItemAdded(newItem);
	}

	protected override void OnItemRemoved(DataModelingMeasure item)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		base.Sandbox.RegisterImpactDelete(new ObjectPath(new string[4] { "Tables", item.Table, "Measures", item.Name }));
		foreach (DataModelingPerspective item2 in base.Sandbox.Perspectives.Where((DataModelingPerspective p) => p.Contains(item)))
		{
			item2.Remove(item);
		}
		base.OnItemRemoved(item);
	}

	protected override void OnItemPropertyChanged(DataModelingMeasure item, PropertyValueChangedEventArgs e)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_0181: Expected O, but got Unknown
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected O, but got Unknown
		//IL_0262: Expected O, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected O, but got Unknown
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Expected O, but got Unknown
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<bool>((Expression<Func<bool>>)(() => item.IsPrivate))) == 0)
		{
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", item.Table, "Measures", item.Name, "PrivateState" }));
			base.OnItemPropertyChanged(item, e);
			return;
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => item.Name))) == 0)
		{
			base.Sandbox.RegisterImpactMove(new ObjectPath(new string[4]
			{
				"Tables",
				item.Table,
				"Measures",
				(string)e.OldValue
			}), new ObjectPath(new string[4] { "Tables", item.Table, "Measures", item.Name }));
			base.OnItemPropertyChanged(item, e);
			return;
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => item.Table))) == 0)
		{
			base.Sandbox.RegisterImpactMove(new ObjectPath(new string[4]
			{
				"Tables",
				(string)e.OldValue,
				"Measures",
				item.Name
			}), new ObjectPath(new string[4] { "Tables", item.Table, "Measures", item.Name }));
			base.OnItemPropertyChanged(item, e);
			return;
		}
		string measurePropertyName = GetMeasurePropertyName(item, e);
		if (!string.IsNullOrEmpty(measurePropertyName))
		{
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[5] { "Tables", item.Table, "Measures", item.Name, measurePropertyName }));
		}
		else if (item is DataModelingKpi kpi)
		{
			measurePropertyName = GetKpiPropertyName(kpi, e);
			if (!string.IsNullOrEmpty(measurePropertyName))
			{
				base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[6] { "Tables", item.Table, "Measures", item.Name, "KPI", measurePropertyName }));
			}
		}
		base.OnItemPropertyChanged(item, e);
	}

	private string GetMeasurePropertyName(DataModelingMeasure measure, PropertyValueChangedEventArgs e)
	{
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => measure.Description))) == 0)
		{
			return "Description";
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<FormatInformation>((Expression<Func<FormatInformation>>)(() => measure.FormatInformation))) == 0)
		{
			return "Format";
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => measure.Formula))) == 0)
		{
			return "Formula";
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<int?>((Expression<Func<int?>>)(() => measure.TableDetailsPosition))) == 0)
		{
			return "TableDetails";
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<bool>((Expression<Func<bool>>)(() => measure.IsPrivate))) == 0)
		{
			return "PrivateState";
		}
		return null;
	}

	private string GetKpiPropertyName(DataModelingKpi kpi, PropertyValueChangedEventArgs e)
	{
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => kpi.GoalDescription))) == 0)
		{
			return "GoalDescription";
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<MeasureRef>((Expression<Func<MeasureRef>>)(() => kpi.GoalMeasure))) == 0 || string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<KpiGoalType>((Expression<Func<KpiGoalType>>)(() => kpi.GoalType))) == 0 || string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<double>((Expression<Func<double>>)(() => kpi.GoalValue))) == 0)
		{
			return "Goal";
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<KpiStatus>((Expression<Func<KpiStatus>>)(() => kpi.Status))) == 0)
		{
			return "Status";
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => kpi.StatusDescription))) == 0)
		{
			return "StatusDescription";
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<IKpiGraphicSet>((Expression<Func<IKpiGraphicSet>>)(() => kpi.StatusGraphicSet))) == 0)
		{
			return "StatusGraphics";
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => kpi.TrendDescription))) == 0)
		{
			return "TrendDescription";
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<IKpiGraphicSet>((Expression<Func<IKpiGraphicSet>>)(() => kpi.TrendGraphicSet))) == 0)
		{
			return "TrendGraphics";
		}
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => kpi.ValueDescription))) == 0)
		{
			return "ValueDescription";
		}
		return null;
	}

	public int UpdateTableName(string oldName, string newName)
	{
		int num = 0;
		SuspendUpdate();
		base.Sandbox.SuspendImpact();
		foreach (DataModelingUserMeasure userMeasure in userMeasures)
		{
			if (string.CompareOrdinal(userMeasure.Table, oldName) == 0)
			{
				userMeasure.Table = newName;
				num++;
			}
		}
		base.Sandbox.ResumeImpact();
		List<DataModelingImplicitMeasure> list = implicitMeasures.Where((DataModelingImplicitMeasure measure) => string.CompareOrdinal(measure.Table, oldName) == 0).ToList();
		foreach (DataModelingImplicitMeasure item in list)
		{
			Remove(item);
			num++;
		}
		ResumeUpdate();
		return num;
	}

	public void DeleteMeasuresInTable(string tableName, SandboxUpdateOptions updateOptions)
	{
		SuspendUpdate();
		List<DataModelingMeasure> list = base.Items.Where((DataModelingMeasure m) => string.CompareOrdinal(m.Table, tableName) == 0).ToList();
		foreach (DataModelingMeasure item in list)
		{
			Remove(item);
		}
		ResumeUpdate(updateOptions);
	}

	public abstract object GetDefaultScript(bool createIfNotFound);

	public IEnumerable<string> GetAllExistingNames()
	{
		return this.Select((DataModelingMeasure measure) => measure.Name);
	}

	public DataModelingImplicitMeasure GetImplicitMeasure(string tableName, string columnName, DAXAggregation aggregation)
	{
		foreach (DataModelingImplicitMeasure implicitMeasure in implicitMeasures)
		{
			if (ObjectComparingUtil.NamesEqual(implicitMeasure.Table, tableName) && implicitMeasure.AggregatedColumn.IsValid(base.Sandbox) && ObjectComparingUtil.NamesEqual(implicitMeasure.AggregatedColumn.Resolve(base.Sandbox).Name, columnName) && implicitMeasure.Aggregation == aggregation)
			{
				return implicitMeasure;
			}
		}
		return null;
	}

	public void DeleteMeasuresInTable(string tableName)
	{
		DeleteMeasuresInTable(tableName, SandboxUpdateOptions.Default);
	}

	public abstract void CopyExplicitMeasures(IDataModelingMeasureCollection srcMeasures, Dictionary<string, string> tableMap, List<string> skippedMeasures);

	protected string GetMeasureFormatString(DataModelingImplicitMeasure measure)
	{
		if (measure.Aggregation == DAXAggregation.Count || measure.Aggregation == DAXAggregation.DistinctCount)
		{
			return null;
		}
		DataModelingColumn dataModelingColumn = measure.AggregatedColumn.Resolve(base.Sandbox);
		string formatString = dataModelingColumn.FormatString;
		if (string.IsNullOrEmpty(formatString))
		{
			return null;
		}
		return string.Format(CultureInfo.InvariantCulture, "'{0}'", formatString.Replace("'", "''"));
	}
}
