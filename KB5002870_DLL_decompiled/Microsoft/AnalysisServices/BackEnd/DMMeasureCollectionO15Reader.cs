using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

internal class DMMeasureCollectionO15Reader : DMMeasureCollectionReader
{
	private const string NoMeasureName = "__No measures defined";

	private const string COUNTOF = "__Count of";

	private DataModelingSandboxAmo sandboxImpl;

	private DataModelingSandbox sandbox;

	public override IEnumerable<DataModelingMeasure> ReadFromServer(DataModelingMeasureCollection measureCollection, DataModelingSandbox sandbox)
	{
		sandboxImpl = (DataModelingSandboxAmo)sandbox.Impl;
		this.sandbox = sandbox;
		if (sandboxImpl.Cube == null)
		{
			yield break;
		}
		MdxScript script = DMMeasureCollectionReaderWriter.GetDefaultScript(sandboxImpl, createIfNotFound: false);
		if (script == null)
		{
			yield break;
		}
		MeasureCollectionDiscoverer discoverer = new MeasureCollectionDiscoverer(script, sandboxImpl);
		List<DataModelingMeasure> measures = new List<DataModelingMeasure>();
		foreach (string measureName in discoverer.GetMeasureNames())
		{
			DataModelingMeasure dataModelingMeasure = LoadMeasure(discoverer, script, measureName, isKpi: false, sandbox);
			if (dataModelingMeasure != null)
			{
				measures.Add(dataModelingMeasure);
			}
		}
		foreach (string kPIName in discoverer.GetKPINames())
		{
			DataModelingMeasure dataModelingMeasure2 = LoadMeasure(discoverer, script, kPIName, isKpi: true, sandbox);
			if (dataModelingMeasure2 != null)
			{
				measures.Add(dataModelingMeasure2);
			}
		}
		foreach (DataModelingMeasure item in measures)
		{
			yield return item;
		}
	}

	private DataModelingMeasure LoadMeasure(MeasureCollectionDiscoverer discoverer, MdxScript script, string measureName, bool isKpi, DataModelingSandbox sandbox)
	{
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		CalculationProperty calculationProperty = DMMeasureCollectionReader.GetCalculationProperty(script, string.Format(CultureInfo.InvariantCulture, "[{0}]", SandboxNameValidators.EscapeCharacters(measureName, ']')));
		if (discoverer.HasKpi(measureName) && !isKpi)
		{
			return null;
		}
		if (string.Compare(measureName, "__No measures defined", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return null;
		}
		if (sandbox.ClientCompatLevel >= 200 && calculationProperty == null && measureName.StartsWith("__Count of", StringComparison.Ordinal))
		{
			return null;
		}
		string text;
		string description;
		if (isKpi)
		{
			text = discoverer.GetKpiTable(measureName);
			description = discoverer.GetKpiDescription(measureName);
		}
		else
		{
			text = discoverer.GetMeasureTable(measureName);
			description = discoverer.GetMeasureDescription(measureName);
		}
		if (string.IsNullOrEmpty(text))
		{
			throw new StorageException(StorageSR.Measure_No_Table_Name);
		}
		string measureExpression = discoverer.GetMeasureExpression(measureName);
		bool flag = IsImplicitMeasure(calculationProperty, sandbox);
		DataModelingMeasureDescription dataModelingMeasureDescription = new DataModelingMeasureDescription();
		dataModelingMeasureDescription.Name = measureName;
		dataModelingMeasureDescription.TableName = text;
		dataModelingMeasureDescription.Description = description;
		dataModelingMeasureDescription.Annotations = new Dictionary<string, string>();
		dataModelingMeasureDescription.Formula = measureExpression;
		DataModelingMeasureDescription dataModelingMeasureDescription2 = dataModelingMeasureDescription;
		DataModelingMeasure dataModelingMeasure = null;
		if (flag)
		{
			dataModelingMeasureDescription2.AggregatedColumnString = GetMeasureColumn(measureExpression, calculationProperty);
		}
		else if (sandbox.ClientCompatLevel == 100)
		{
			dataModelingMeasureDescription2.CalculationPropertyVisible = discoverer.GetMeasureVisible(measureName);
			dataModelingMeasure = new DataModelingUserMeasure(dataModelingMeasureDescription2);
			SetMeasureTranslations(calculationProperty, dataModelingMeasure);
			return dataModelingMeasure;
		}
		string value = string.Empty;
		if (calculationProperty != null)
		{
			dataModelingMeasureDescription2.CalculationPropertyVisible = calculationProperty.Visible;
			dataModelingMeasureDescription2.TableDetailPosition = GetTableDetailPosition(calculationProperty);
			dataModelingMeasureDescription2.FormatInformation = GetFormatInformation(calculationProperty);
			foreach (Annotation item in (IEnumerable)((ModelComponent)calculationProperty).Annotations)
			{
				Annotation val = item;
				if (string.CompareOrdinal(val.Name, "IsPrivate") == 0)
				{
					value = ((ModelComponent)calculationProperty).Annotations.GetText("IsPrivate");
				}
				if (!FormatInformation.IsFormatAnnotation(val.Name))
				{
					dataModelingMeasureDescription2.Annotations[val.Name] = ((ModelComponent)calculationProperty).Annotations.GetText(val.Name);
				}
			}
			if (!string.IsNullOrEmpty(value))
			{
				try
				{
					dataModelingMeasureDescription2.IsPrivate = bool.Parse(value);
				}
				catch
				{
					dataModelingMeasureDescription2.IsPrivate = false;
				}
			}
		}
		if (flag)
		{
			dataModelingMeasure = LoadImplicitMeasure(dataModelingMeasureDescription2, sandbox);
		}
		else if (discoverer.HasKpi(measureName) && isKpi)
		{
			IList<MdxSupportMeasure> kPIMDXSupportMeasures = discoverer.GetKPIMDXSupportMeasures(measureName);
			MdxSupportKpi kPIMDXSupportKpi = discoverer.GetKPIMDXSupportKpi(measureName);
			dataModelingMeasureDescription2.MdxSupportMeasures = kPIMDXSupportMeasures;
			dataModelingMeasureDescription2.MdxSupportKpi = kPIMDXSupportKpi;
			FillAnnotations(dataModelingMeasureDescription2, calculationProperty);
			dataModelingMeasure = new DataModelingKpi(this.sandbox, dataModelingMeasureDescription2, discoverer);
		}
		else
		{
			FillAnnotations(dataModelingMeasureDescription2, calculationProperty);
			dataModelingMeasure = new DataModelingUserMeasure(dataModelingMeasureDescription2);
		}
		SetMeasureTranslations(calculationProperty, dataModelingMeasure);
		return dataModelingMeasure;
	}

	private bool IsImplicitMeasure(CalculationProperty calcProperty, DataModelingSandbox sandbox)
	{
		int clientCompatLevel = sandbox.ClientCompatLevel;
		if (clientCompatLevel == 100)
		{
			if (calcProperty == null)
			{
				return false;
			}
			string text = ((ModelComponent)calcProperty).Annotations.GetText("Type");
			if (!string.IsNullOrEmpty(text) && string.Compare(text, "Implicit", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		if (calcProperty != null && calcProperty.VisualizationProperties != null)
		{
			return calcProperty.VisualizationProperties.IsSimpleMeasure;
		}
		return false;
	}

	private int? GetTableDetailPosition(CalculationProperty calcProperty)
	{
		if (calcProperty != null && calcProperty.VisualizationProperties != null)
		{
			return calcProperty.VisualizationProperties.DefaultDetailsPosition;
		}
		return null;
	}

	private static FormatInformation GetFormatInformation(CalculationProperty calcProperty)
	{
		FormatInformation formatInformation = null;
		if (!FormatInformation.TryLoadFromAnnotations(((ModelComponent)calcProperty).Annotations, out formatInformation))
		{
			formatInformation = FormatInformation.DefaultFormating;
		}
		return formatInformation;
	}

	private string GetMeasureColumn(string expression, CalculationProperty calcProperty)
	{
		return ImplicitMeasureParser.ParseAggregatedColumn(expression);
	}

	internal static DataModelingImplicitMeasure LoadImplicitMeasure(DataModelingMeasureDescription description, DataModelingSandbox sandbox)
	{
		DataModelingImplicitMeasure dataModelingImplicitMeasure = new DataModelingImplicitMeasure(description);
		dataModelingImplicitMeasure.Aggregation = ImplicitMeasureParser.GetAggregation(description.Formula);
		if (dataModelingImplicitMeasure.AggregatedColumn.IsValid(sandbox))
		{
			ImplicitFormatInformationProvider formatInformationProvider = ImplicitFormatInformationProvider.CreateIfNeeded(sandbox, dataModelingImplicitMeasure.Table, dataModelingImplicitMeasure.AggregatedColumn.Resolve(sandbox).Name, dataModelingImplicitMeasure.Aggregation);
			dataModelingImplicitMeasure.SetFormatInformationProvider(formatInformationProvider);
			if (!dataModelingImplicitMeasure.ForceInvisible && sandbox.Tables[dataModelingImplicitMeasure.Table].Columns[dataModelingImplicitMeasure.AggregatedColumn.ColumnName].IsPrivate)
			{
				dataModelingImplicitMeasure.ForceInvisible = true;
			}
			return dataModelingImplicitMeasure;
		}
		return null;
	}

	private void FillAnnotations(DataModelingMeasureDescription description, CalculationProperty calcProperty)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		if (calcProperty == null)
		{
			return;
		}
		foreach (Annotation item in (IEnumerable)((ModelComponent)calcProperty).Annotations)
		{
			Annotation val = item;
			if (!FormatInformation.IsFormatAnnotation(val.Name))
			{
				description.Annotations[val.Name] = ((ModelComponent)calcProperty).Annotations.GetText(val.Name);
			}
		}
	}
}
