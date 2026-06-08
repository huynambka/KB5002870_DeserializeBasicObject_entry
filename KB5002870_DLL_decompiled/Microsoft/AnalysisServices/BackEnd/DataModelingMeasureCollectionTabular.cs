using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class DataModelingMeasureCollectionTabular : DataModelingMeasureCollection
{
	internal DataModelingSandboxTabular SandboxImpl => (DataModelingSandboxTabular)base.Sandbox.Impl;

	public DataModelingMeasureCollectionTabular(DataModelingSandboxTabular impl)
		: base(impl.Sandbox)
	{
		base.Sandbox.SuspendImpact();
		Load();
		base.Sandbox.ResumeImpact();
	}

	protected override void OnItemRemoved(DataModelingMeasure item)
	{
		if (item is DataModelingKpi)
		{
			if (item.TabularMeasure != null && ((DataModelingKpi)item).TabularMeasure.KPI != null)
			{
				if (((DataModelingKpi)item).DeleteMeasure)
				{
					((MetadataObjectCollection<Measure, Table>)(object)item.TabularMeasure.Table.Measures).Remove(item.TabularMeasure);
				}
				else
				{
					item.TabularMeasure.KPI = null;
				}
			}
		}
		else if (item.TabularMeasure != null && ((NamedMetadataObjectCollection<Measure, Table>)(object)item.TabularMeasure.Table.Measures).ContainsName(item.Name))
		{
			((NamedMetadataObjectCollection<Measure, Table>)(object)item.TabularMeasure.Table.Measures).Remove(item.Name);
		}
		base.OnItemRemoved(item);
	}

	protected override IEnumerable<DataModelingMeasure> ReadFromServer()
	{
		if (SandboxImpl.Model == null)
		{
			yield break;
		}
		foreach (Table table in (MetadataObjectCollection<Table, Model>)(object)SandboxImpl.Model.Tables)
		{
			foreach (Measure measure in (MetadataObjectCollection<Measure, Table>)(object)table.Measures)
			{
				DataModelingMeasure dataModelingMeasure = LoadMeasure(measure);
				if (measure.KPI != null)
				{
					DataModelingKpi dataModelingKpi = new DataModelingKpi(base.Sandbox, dataModelingMeasure, cloneKpi: false);
					UpdateDataModelingKPI(dataModelingKpi);
					dataModelingMeasure = dataModelingKpi;
				}
				yield return dataModelingMeasure;
			}
		}
	}

	private static FormatInformation GetFormatInformation(Measure tomMeasure)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (!FormatInformation.TryLoadFormatInfoFromDataTypeAndFormatString(tomMeasure.DataType, tomMeasure.FormatString, CultureInfo.GetCultureInfo(((MetadataObject)tomMeasure).Model.Culture), out var formatInformation) && !FormatInformation.TryLoadFromAnnotations<Measure>((NamedMetadataObjectCollection<Annotation, Measure>)(object)tomMeasure.Annotations, out formatInformation))
		{
			if (string.IsNullOrEmpty(tomMeasure.FormatString))
			{
				return null;
			}
			return new FormatInformation(tomMeasure.FormatString);
		}
		return formatInformation;
	}

	protected override void WriteToServer(bool updateAmo)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		HashSet<Measure> hashSet = new HashSet<Measure>();
		using (IEnumerator<DataModelingMeasure> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DataModelingMeasure current = enumerator.Current;
				if (current is DataModelingKpi dataModelingKpi)
				{
					if (dataModelingKpi.TabularMeasure == null)
					{
						dataModelingKpi.TabularMeasure = CreateTOMMeasure(dataModelingKpi, SandboxImpl);
					}
					if (dataModelingKpi.TabularMeasure.KPI == null)
					{
						dataModelingKpi.TabularMeasure.KPI = new KPI();
					}
					UpdateTOMKPI(dataModelingKpi.TabularMeasure.KPI, dataModelingKpi);
				}
				else if (current.TabularMeasure != null)
				{
					UpdateTOMMeasure(current.TabularMeasure, current);
				}
				else
				{
					current.TabularMeasure = CreateTOMMeasure(current, SandboxImpl);
				}
				hashSet.Add(current.TabularMeasure);
			}
		}
		base.Sandbox.RequireProcessRecalc();
		base.Sandbox.RequireMetadataDirty();
	}

	private DataModelingMeasure LoadMeasure(Measure tomMeasure)
	{
		string name = ((NamedMetadataObject)tomMeasure).Name;
		string name2 = ((NamedMetadataObject)tomMeasure.Table).Name;
		string description = tomMeasure.Description;
		string expression = tomMeasure.Expression;
		string displayFolder = tomMeasure.DisplayFolder;
		DataModelingMeasureDescription dataModelingMeasureDescription = new DataModelingMeasureDescription();
		dataModelingMeasureDescription.Name = name;
		dataModelingMeasureDescription.TableName = name2;
		dataModelingMeasureDescription.Description = description;
		dataModelingMeasureDescription.Annotations = new Dictionary<string, string>();
		dataModelingMeasureDescription.Formula = expression;
		dataModelingMeasureDescription.DisplayFolder = displayFolder;
		DataModelingMeasureDescription dataModelingMeasureDescription2 = dataModelingMeasureDescription;
		DataModelingMeasure dataModelingMeasure = null;
		if (tomMeasure.IsSimpleMeasure)
		{
			dataModelingMeasureDescription2.AggregatedColumnString = ImplicitMeasureParser.ParseAggregatedColumn(expression);
			dataModelingMeasureDescription2.Aggregation = ImplicitMeasureParser.GetAggregation(expression);
		}
		_ = string.Empty;
		dataModelingMeasureDescription2.CalculationPropertyVisible = !tomMeasure.IsHidden;
		dataModelingMeasureDescription2.FormatInformation = GetFormatInformation(tomMeasure);
		dataModelingMeasureDescription2.IsPrivate = tomMeasure.IsHidden;
		dataModelingMeasure = ((!tomMeasure.IsSimpleMeasure) ? ((DataModelingMeasure)new DataModelingUserMeasure(dataModelingMeasureDescription2)) : ((DataModelingMeasure)DMMeasureCollectionO15Reader.LoadImplicitMeasure(dataModelingMeasureDescription2, base.Sandbox)));
		dataModelingMeasure.TabularMeasure = tomMeasure;
		return dataModelingMeasure;
	}

	private static void UpdateTOMMeasure(Measure tomMeasure, DataModelingMeasure modelingMeasure)
	{
		((NamedMetadataObject)tomMeasure).Name = modelingMeasure.Name;
		tomMeasure.Description = modelingMeasure.Description;
		tomMeasure.Expression = modelingMeasure.Formula;
		tomMeasure.FormatString = UdmToTabularUpgradeHelper.GetFormatString(modelingMeasure);
		tomMeasure.IsSimpleMeasure = modelingMeasure.IsSimple;
		tomMeasure.DisplayFolder = modelingMeasure.DisplayFolder;
		tomMeasure.IsHidden = modelingMeasure.IsPrivate;
		FormatInformation.WriteToAnnotation<Measure>((NamedMetadataObjectCollection<Annotation, Measure>)(object)tomMeasure.Annotations, modelingMeasure.FormatInformation);
		modelingMeasure.EnumerateAnnotations().ToList().ForEach(delegate(KeyValuePair<string, string> a)
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Expected O, but got Unknown
			if (a.Key != "Format" && !Annotations.KpiAnnotationKeys.Contains(a.Key) && !a.Key.StartsWith("KpiThreshold_{0}".Substring(0, 12)) && a.Key != "IsPrivate" && a.Key != "Type")
			{
				if (!((NamedMetadataObjectCollection<Annotation, Measure>)(object)tomMeasure.Annotations).ContainsName(a.Key))
				{
					MeasureAnnotationCollection annotations = tomMeasure.Annotations;
					Annotation val = new Annotation();
					((NamedMetadataObject)val).Name = a.Key;
					val.Value = a.Value;
					((MetadataObjectCollection<Annotation, Measure>)(object)annotations).Add(val);
				}
				else
				{
					((NamedMetadataObjectCollection<Annotation, Measure>)(object)tomMeasure.Annotations)[a.Key].Value = a.Value;
				}
			}
		});
	}

	internal static Measure CreateTOMMeasure(DataModelingMeasure modelingMeasure)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		Measure val = new Measure();
		UpdateTOMMeasure(val, modelingMeasure);
		return val;
	}

	private static Measure CreateTOMMeasure(DataModelingMeasure modelingMeasure, DataModelingSandboxTabular sandbox)
	{
		Measure val = CreateTOMMeasure(modelingMeasure);
		Table val2 = ((NamedMetadataObjectCollection<Table, Model>)(object)sandbox.Model.Tables)[modelingMeasure.Table];
		((MetadataObjectCollection<Measure, Table>)(object)val2.Measures).Add(val);
		return val;
	}

	internal static KPI CreateTOMKPI(DataModelingKpi modelingKpi, Measure parentMeasure)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		parentMeasure.KPI = new KPI();
		UpdateTOMKPI(parentMeasure.KPI, modelingKpi);
		return parentMeasure.KPI;
	}

	private void UpdateDataModelingKPI(DataModelingKpi dataModelingKpi)
	{
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> annotations = new Dictionary<string, string>();
		dataModelingKpi.TabularKPI = dataModelingKpi.TabularMeasure.KPI;
		((IEnumerable<Annotation>)dataModelingKpi.TabularKPI.Annotations).ToList().ForEach(delegate(Annotation a)
		{
			annotations.Add(((NamedMetadataObject)a).Name, a.Value);
		});
		dataModelingKpi.Description = dataModelingKpi.TabularKPI.Description;
		dataModelingKpi.ValueDescription = dataModelingKpi.TabularMeasure.Description;
		dataModelingKpi.StatusDescription = dataModelingKpi.TabularKPI.StatusDescription;
		if (annotations.Count > 0)
		{
			dataModelingKpi.Status = KpiStatus.FromAnnotations(annotations);
		}
		if (DataModelingKpi.GraphicSetProvider != null)
		{
			dataModelingKpi.StatusGraphicSet = DataModelingKpi.GraphicSetProvider.GetGraphicSet(dataModelingKpi.TabularKPI.StatusGraphic);
		}
		dataModelingKpi.GoalDescription = dataModelingKpi.TabularKPI.TargetDescription;
		if (annotations.Count > 0)
		{
			KpiGoalType kpiGoalType = (KpiGoalType)Enum.Parse(typeof(KpiGoalType), annotations["GoalType"]);
			if (kpiGoalType == KpiGoalType.Measure)
			{
				string text = dataModelingKpi.TabularKPI.TargetExpression.Replace("]]", "]");
				string text2 = text.Substring(0, text.IndexOf('['));
				string measureName = text.Substring(text.IndexOf('[') + 1, text.Length - text2.Length - 2);
				dataModelingKpi.SetGoal(new MeasureRef(text2, measureName));
			}
			else
			{
				dataModelingKpi.SetGoal(Convert.ToDouble(dataModelingKpi.TabularKPI.TargetExpression));
			}
		}
		if (!FormatInformation.TryLoadFormatInfoFromDataTypeAndFormatString(dataModelingKpi.TabularMeasure.DataType, dataModelingKpi.TabularMeasure.FormatString, CultureInfo.GetCultureInfo(((MetadataObject)dataModelingKpi.TabularMeasure).Model.Culture), out var formatInformation) && !FormatInformation.TryLoadFromAnnotations<Measure>((NamedMetadataObjectCollection<Annotation, Measure>)(object)dataModelingKpi.TabularMeasure.Annotations, out formatInformation))
		{
			formatInformation = ((!string.IsNullOrEmpty(dataModelingKpi.TabularMeasure.FormatString)) ? new FormatInformation(dataModelingKpi.TabularMeasure.FormatString) : null);
		}
		dataModelingKpi.FormatInformation = formatInformation;
	}

	private static void UpdateTOMKPI(KPI tomKPI, DataModelingKpi dataModelingKpi)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		tomKPI.Description = dataModelingKpi.Description;
		if (tomKPI.Measure != null)
		{
			tomKPI.Measure.Description = dataModelingKpi.ValueDescription;
			tomKPI.Measure.DisplayFolder = dataModelingKpi.DisplayFolder;
		}
		if (!((NamedMetadataObjectCollection<Annotation, KPI>)(object)tomKPI.Annotations).ContainsName("GoalType"))
		{
			KPIAnnotationCollection annotations = tomKPI.Annotations;
			Annotation val = new Annotation();
			((NamedMetadataObject)val).Name = "GoalType";
			val.Value = dataModelingKpi.GoalType.ToString();
			((MetadataObjectCollection<Annotation, KPI>)(object)annotations).Add(val);
		}
		else
		{
			((NamedMetadataObjectCollection<Annotation, KPI>)(object)tomKPI.Annotations)["GoalType"].Value = dataModelingKpi.GoalType.ToString();
		}
		tomKPI.StatusDescription = dataModelingKpi.StatusDescription;
		tomKPI.StatusExpression = dataModelingKpi.Status.ToDaxExpression(dataModelingKpi.ValueMeasureName, dataModelingKpi.Table);
		tomKPI.StatusGraphic = ((dataModelingKpi.StatusGraphicSet != null) ? dataModelingKpi.StatusGraphicSet.ServerDescriptor : null);
		foreach (KeyValuePair<string, string> item in dataModelingKpi.Status.SaveToAnnotations())
		{
			if (!((NamedMetadataObjectCollection<Annotation, KPI>)(object)tomKPI.Annotations).ContainsName(item.Key))
			{
				KPIAnnotationCollection annotations2 = tomKPI.Annotations;
				Annotation val2 = new Annotation();
				((NamedMetadataObject)val2).Name = item.Key;
				val2.Value = item.Value;
				((MetadataObjectCollection<Annotation, KPI>)(object)annotations2).Add(val2);
			}
			else
			{
				((NamedMetadataObjectCollection<Annotation, KPI>)(object)tomKPI.Annotations)[item.Key].Value = item.Value;
			}
		}
		tomKPI.TargetDescription = dataModelingKpi.GoalDescription;
		string targetExpression = string.Empty;
		if (dataModelingKpi.GoalType == KpiGoalType.Measure)
		{
			DataModelingMeasure result = null;
			if (dataModelingKpi.GoalMeasure.TryResolve(dataModelingKpi.Sandbox, out result))
			{
				result = dataModelingKpi.GoalMeasure.Resolve(dataModelingKpi.Sandbox);
				targetExpression = string.Format(CultureInfo.InvariantCulture, "'{0}'[{1}]", result.Table, SandboxNameValidators.EscapeSpecialCharacters(result.Name));
			}
		}
		else
		{
			targetExpression = dataModelingKpi.GoalValue.ToString();
		}
		tomKPI.TargetExpression = targetExpression;
		tomKPI.TargetFormatString = UdmToTabularUpgradeHelper.GetFormatString(dataModelingKpi);
		if (tomKPI.Measure != null)
		{
			FormatInformation.WriteToAnnotation<Measure>((NamedMetadataObjectCollection<Annotation, Measure>)(object)tomKPI.Measure.Annotations, dataModelingKpi.FormatInformation);
		}
		dataModelingKpi.EnumerateAnnotations().ToList().ForEach(delegate(KeyValuePair<string, string> a)
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected O, but got Unknown
			if (!Annotations.KpiAnnotationKeys.Contains(a.Key) && !a.Key.StartsWith("KpiThreshold_{0}".Substring(0, 12)) && a.Key != "IsPrivate" && a.Key != "Type")
			{
				if (!((NamedMetadataObjectCollection<Annotation, KPI>)(object)tomKPI.Annotations).ContainsName(a.Key))
				{
					KPIAnnotationCollection annotations3 = tomKPI.Annotations;
					Annotation val3 = new Annotation();
					((NamedMetadataObject)val3).Name = a.Key;
					val3.Value = a.Value;
					((MetadataObjectCollection<Annotation, KPI>)(object)annotations3).Add(val3);
				}
				else
				{
					((NamedMetadataObjectCollection<Annotation, KPI>)(object)tomKPI.Annotations)[a.Key].Value = a.Value;
				}
			}
		});
	}

	public override void UpdateNowOrLater()
	{
		base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.Cancellable, delegate
		{
			SandboxImpl.UpdateDatabase();
		});
	}

	public override void CopyExplicitMeasures(IDataModelingMeasureCollection srcMeasures, Dictionary<string, string> tableMap, List<string> skippedMeasures)
	{
		throw new TabularNotImplementedException("TODO: TMXLNOW: CopyExplicitMeasures");
	}

	public override object GetDefaultScript(bool createIfNotFound)
	{
		throw new NotSupportedException();
	}
}
