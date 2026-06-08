using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Kpi : FirstClassElement, ICloneable, IDiffable, IEquatable<Kpi>, IComparable<Kpi>
{
	private const string ACTUAL_NAME = "Kpi_Actual_Name";

	private TargetCollection targets = new TargetCollection();

	private ActualCollection actuals = new ActualCollection();

	[XmlElement]
	public override RepositoryLocation Location
	{
		get
		{
			return base.Location;
		}
		set
		{
			actuals.OwnerKpiLocation = value;
			targets.OwnerKpiLocation = value;
			base.Location = value;
		}
	}

	[XmlIgnore]
	public virtual KpiMeasure Actual
	{
		get
		{
			if (actuals.Count > 0)
			{
				return actuals[0];
			}
			return null;
		}
		set
		{
			if (value != null)
			{
				if (actuals.Count > 0)
				{
					if (actuals[0].Guid == value.Guid)
					{
						actuals[0] = value;
						return;
					}
					actuals.Insert(1, value);
					actuals.RemoveAt(0);
				}
				else
				{
					actuals.Add(value);
				}
				return;
			}
			string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_KpiActualCanNotBeNull"), new object[1] { Guid });
			throw new BpmException(msg, ErrorCode.InvalidKpi);
		}
	}

	[XmlArray]
	public virtual ActualCollection Actuals => actuals;

	[XmlArray]
	public virtual TargetCollection Targets => targets;

	public Kpi()
	{
		base.ContentType = FCOContentType.PpsKpi;
	}

	public static Kpi CreateNew()
	{
		Kpi kpi = new Kpi();
		KpiMeasure kpiMeasure = new KpiMeasure();
		kpiMeasure.Name.Text = ClientResources.GetString("Kpi_Actual_Name");
		kpiMeasure.Guid = Guid.NewGuid();
		kpi.Actuals.Add(kpiMeasure);
		return kpi;
	}

	public KpiMeasure GetMeasure(Guid guid)
	{
		foreach (KpiMeasure actual in Actuals)
		{
			if (actual.Guid == guid)
			{
				return actual;
			}
		}
		foreach (Target target in Targets)
		{
			if (target.Guid == guid)
			{
				return target;
			}
		}
		return null;
	}

	[Obsolete("use CreateNewTarget(Guid)")]
	public Target CreateNewTarget()
	{
		throw new NotSupportedException();
	}

	public Target CreateNewTarget(Guid relatedActualId)
	{
		Target target = new Target();
		target.Guid = Guid.NewGuid();
		target.OwnerKpiLocation = Location;
		target.RelatedActualId = relatedActualId;
		return target;
	}

	public KpiMeasure CreateNewActual()
	{
		KpiMeasure kpiMeasure = new KpiMeasure();
		kpiMeasure.Guid = Guid.NewGuid();
		kpiMeasure.OwnerKpiLocation = Location;
		return kpiMeasure;
	}

	public override object Clone()
	{
		Kpi kpi = new Kpi();
		kpi.CopyFrom(this);
		return kpi;
	}

	public override List<RepositoryLocation> GetChildFCOLocations()
	{
		List<RepositoryLocation> dataSourceLocations = GetDataSourceLocations();
		List<RepositoryLocation> indicatorLocations = GetIndicatorLocations();
		return dataSourceLocations.Union(indicatorLocations).ToList();
	}

	public List<RepositoryLocation> GetIndicatorLocations()
	{
		IEnumerable<RepositoryLocation> source = from target in Targets
			where !RepositoryLocation.IsNullOrEmpty(target.IndicatorLocation) && !target.IndicatorLocation.IsBuiltInIndicator()
			select target.IndicatorLocation;
		return source.Distinct().ToList();
	}

	public List<RepositoryLocation> GetDataSourceLocations()
	{
		List<RepositoryLocation> list = new List<RepositoryLocation>();
		foreach (KpiMeasure actual in Actuals)
		{
			if (actual.CalcFormulaInfo == null)
			{
				RepositoryLocation dataSourceLocation = actual.DataSourceLocation;
				if (!RepositoryLocation.IsNullOrEmpty(dataSourceLocation) && !dataSourceLocation.IsFixedValuesDataSource() && !list.Contains(dataSourceLocation))
				{
					list.Add(dataSourceLocation);
				}
				continue;
			}
			foreach (AliasInfo item in actual.CalcFormulaInfo.AliasInfoCollection)
			{
				RepositoryLocation dataSourceLocation2 = item.AliasCalculationInfo.DataSourceLocation;
				if (!RepositoryLocation.IsNullOrEmpty(dataSourceLocation2) && !dataSourceLocation2.IsFixedValuesDataSource() && !list.Contains(dataSourceLocation2))
				{
					list.Add(dataSourceLocation2);
				}
			}
		}
		foreach (Target target in Targets)
		{
			if (target.CalcFormulaInfo == null)
			{
				RepositoryLocation dataSourceLocation3 = target.DataSourceLocation;
				if (!RepositoryLocation.IsNullOrEmpty(dataSourceLocation3) && !dataSourceLocation3.IsFixedValuesDataSource() && !list.Contains(dataSourceLocation3))
				{
					list.Add(dataSourceLocation3);
				}
			}
			else
			{
				foreach (AliasInfo item2 in target.CalcFormulaInfo.AliasInfoCollection)
				{
					RepositoryLocation dataSourceLocation4 = item2.AliasCalculationInfo.DataSourceLocation;
					if (!RepositoryLocation.IsNullOrEmpty(dataSourceLocation4) && !dataSourceLocation4.IsFixedValuesDataSource() && !list.Contains(dataSourceLocation4))
					{
						list.Add(dataSourceLocation4);
					}
				}
			}
			if (target.StatedScore != null)
			{
				RepositoryLocation dataSourceLocation5 = target.StatedScore.DataSourceLocation;
				if (!RepositoryLocation.IsNullOrEmpty(dataSourceLocation5) && !dataSourceLocation5.IsFixedValuesDataSource() && !list.Contains(dataSourceLocation5))
				{
					list.Add(dataSourceLocation5);
				}
			}
		}
		return list;
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is Kpi kpi)
		{
			actuals = kpi.actuals.Clone();
			targets = kpi.targets.Clone();
		}
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is Kpi kpi))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		Hashtable hashtable = new Hashtable();
		int num = 0;
		bool flag = false;
		int num2 = 0;
		string text = "";
		string text2 = "";
		ActualCollection actualCollection = kpi.Actuals;
		foreach (KpiMeasure actual in Actuals)
		{
			int num3 = actualCollection.IndexOfGuid(actual.Guid);
			if (num3 != -1)
			{
				if (num3 != num)
				{
					flag = true;
				}
				KpiMeasure oldValue2 = actualCollection[num3];
				DiffCollection diffCollection2 = actual.Diff(oldValue2);
				if (diffCollection2.Count > 0)
				{
					diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ActualCollection_FieldChangedFormat"), new object[1] { actual.Name.Text }), ClientResources.GetString("ActualCollection_FieldChangedValue"), ClientResources.GetString("ActualCollection_FieldChangedValue")));
				}
				else
				{
					num2++;
					text2 = text2 + actual.Name.ToString() + ";";
				}
			}
			else
			{
				diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ActualCollection_FieldChangedFormat"), new object[1] { actual.Name.Text }), ClientResources.GetString("OldValueMissing"), ClientResources.GetString("ActualCollection_FieldChangedValue")));
			}
			hashtable.Add(actual.Guid, actual.Guid);
			num++;
		}
		foreach (KpiMeasure item in actualCollection)
		{
			object obj = hashtable[item.Guid];
			if (obj == null)
			{
				diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ActualCollection_FieldChangedFormat"), new object[1] { item.Name.Text }), ClientResources.GetString("ActualCollection_FieldChangedValue"), ClientResources.GetString("NewValueMissing")));
			}
			text = text + item.Name.ToString() + ";";
		}
		if (Actuals.Count == num2 && flag)
		{
			diffCollection.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ActualCollection_FieldOrderFormat")), text, text2));
		}
		DiffTheTargets(diffCollection, kpi);
		return diffCollection;
	}

	private void DiffTheTargets(DiffCollection diffs, Kpi oldKpi)
	{
		Hashtable hashtable = new Hashtable();
		int num = 0;
		bool flag = false;
		int num2 = 0;
		string text = "";
		string text2 = "";
		TargetCollection targetCollection = oldKpi.targets;
		foreach (Target target in targets)
		{
			int num3 = targetCollection.IndexOfGuid(target.Guid);
			if (num3 != -1)
			{
				if (num3 != num)
				{
					flag = true;
				}
				Target oldValue = targetCollection[num3];
				DiffCollection diffCollection = target.Diff(oldValue);
				if (diffCollection.Count > 0)
				{
					diffs.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TargetCollection_FieldChangedFormat"), new object[1] { target.Name.Text }), ClientResources.GetString("TargetCollection_FieldChangedValue"), ClientResources.GetString("TargetCollection_FieldChangedValue")));
				}
				else
				{
					num2++;
					text2 = text2 + target.Name.ToString() + ";";
				}
			}
			else
			{
				diffs.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TargetCollection_FieldChangedFormat"), new object[1] { target.Name.Text }), ClientResources.GetString("OldValueMissing"), ClientResources.GetString("TargetCollection_FieldChangedValue")));
			}
			hashtable.Add(target.Guid, target.Guid);
			num++;
		}
		foreach (Target item in targetCollection)
		{
			object obj = hashtable[item.Guid];
			if (obj == null)
			{
				diffs.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TargetCollection_FieldChangedFormat"), new object[1] { item.Name.Text }), ClientResources.GetString("TargetCollection_FieldChangedValue"), ClientResources.GetString("NewValueMissing")));
			}
			text = text + item.Name.ToString() + ";";
		}
		if (targets.Count == num2 && flag)
		{
			diffs.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("TargetCollection_FieldOrderFormat")), text, text2));
		}
	}

	public override void Validate()
	{
		base.Validate();
		if (actuals == null || actuals.Count == 0 || Actual == null)
		{
			string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidKpi"), new object[3]
			{
				typeof(KpiMeasure),
				typeof(Kpi),
				Guid
			});
			throw new BpmException(msg, ErrorCode.InvalidKpi);
		}
		actuals.Validate();
		if (targets != null)
		{
			targets.Validate();
		}
	}

	public bool Equals(Kpi other)
	{
		if (other != null)
		{
			return Equals((FirstClassElement)other);
		}
		return false;
	}

	public int CompareTo(Kpi other)
	{
		return CompareTo((Element)other);
	}
}
