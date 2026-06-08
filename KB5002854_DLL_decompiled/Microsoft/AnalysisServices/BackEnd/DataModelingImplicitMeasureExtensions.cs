using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

public static class DataModelingImplicitMeasureExtensions
{
	public static bool CalculateEffectiveVisiblity(this IDataModelingObjectCollection<DataModelingMeasure> collection, DataModelingMeasure measure)
	{
		if (measure.IsPrivate)
		{
			return false;
		}
		if (!collection.Sandbox.Tables.ContainsName(measure.Table))
		{
			return false;
		}
		DataModelingTable dataModelingTable = collection.Sandbox.Tables[measure.Table];
		if (dataModelingTable.IsPrivate)
		{
			return false;
		}
		return true;
	}

	public static DataModelingImplicitMeasure GetImplicitMeasure(this IDataModelingObjectCollection<DataModelingMeasure> collection, string table, string column, DAXAggregation aggregation, IEnumerable<DataModelingImplicitMeasure> excludedMeasures)
	{
		return collection.GetImplicitMeasure(table, column, aggregation, collection.Sandbox, excludedMeasures, string.Empty);
	}

	public static DataModelingImplicitMeasure GetImplicitMeasure(this IDataModelingObjectCollection<DataModelingMeasure> collection, string table, string column, DAXAggregation aggregation, DataModelingSandbox sandbox, IEnumerable<DataModelingImplicitMeasure> excludedMeasures, string newMeasureName)
	{
		FilteredView<DataModelingImplicitMeasure, DataModelingMeasure> source = new FilteredView<DataModelingImplicitMeasure, DataModelingMeasure>(collection, (DataModelingImplicitMeasure item) => true);
		DataModelingImplicitMeasure dataModelingImplicitMeasure = source.FirstOrDefault((DataModelingImplicitMeasure measure) => string.CompareOrdinal(measure.Table, table) == 0 && measure.AggregatedColumn.IsValid(collection.Sandbox) && string.CompareOrdinal(measure.AggregatedColumn.Resolve(collection.Sandbox).Name, column) == 0 && measure.Aggregation == aggregation && !excludedMeasures.Contains(measure));
		if (dataModelingImplicitMeasure != null)
		{
			return dataModelingImplicitMeasure;
		}
		if (string.IsNullOrEmpty(newMeasureName))
		{
			newMeasureName = GenerateDefaultImplicitMeasureName(column, aggregation);
		}
		newMeasureName = collection.Sandbox.NameValidators.MeasureName().MakeValidName(newMeasureName, considerBaseName: true);
		DataModelingImplicitMeasure dataModelingImplicitMeasure2 = null;
		if (DataModelingSandbox.IsCalledFromExcel)
		{
			dataModelingImplicitMeasure2 = new DataModelingImplicitMeasure(newMeasureName, table, column, aggregation);
		}
		else
		{
			ImplicitFormatInformationProvider formatInformationProvider = ImplicitFormatInformationProvider.CreateIfNeeded(collection.Sandbox, table, column, aggregation);
			dataModelingImplicitMeasure2 = new DataModelingImplicitMeasure(newMeasureName, table, new ColumnRef(table, column), aggregation, 0, formatInformationProvider);
		}
		collection.Add(dataModelingImplicitMeasure2);
		return dataModelingImplicitMeasure2;
	}

	public static Dictionary<string, string> CreateAggregationsInTable(this IDataModelingObjectCollection<DataModelingMeasure> measureCollection, string tableName, IEnumerable<string> columnNames, DAXAggregation aggregation)
	{
		return measureCollection.CreateAggregationsInTable(tableName, columnNames, aggregation, toCreateAggregations: true);
	}

	public static Dictionary<string, string> CreateAggregationsInTable(this IDataModelingObjectCollection<DataModelingMeasure> measureCollection, string tableName, IEnumerable<string> columnNames, DAXAggregation aggregation, bool toCreateAggregations)
	{
		List<string> list = new List<string>();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string columnName in columnNames)
		{
			string baseName = GenerateDefaultImplicitMeasureName(columnName, aggregation);
			INameValidator nameValidator = measureCollection.Sandbox.NameValidators.MeasureName();
			nameValidator.AddInvalidNames(list);
			string text = nameValidator.MakeValidName(baseName, considerBaseName: true);
			dictionary[text] = columnName;
			list.Add(text);
		}
		if (!toCreateAggregations)
		{
			return dictionary;
		}
		using SandboxTransaction sandboxTransaction = measureCollection.Sandbox.CreateTransaction();
		DataModelingTable dataModelingTable = measureCollection.Sandbox.Tables[tableName];
		dataModelingTable.Measures.SuspendUpdate();
		foreach (string key in dictionary.Keys)
		{
			string text2 = dictionary[key];
			ImplicitFormatInformationProvider implicitFormatInformationProvider = ImplicitFormatInformationProvider.CreateIfNeeded(measureCollection.Sandbox, tableName, text2, aggregation);
			DataModelingUserMeasure dataModelingUserMeasure = new DataModelingUserMeasure();
			dataModelingUserMeasure.Name = key;
			dataModelingUserMeasure.Table = tableName;
			dataModelingUserMeasure.Formula = DataModelingImplicitMeasure.AggregationFormula(text2, aggregation);
			if (implicitFormatInformationProvider != null)
			{
				dataModelingUserMeasure.FormatInformation = implicitFormatInformationProvider.GetFormatInformation();
			}
			measureCollection.Sandbox.Measures.Add(dataModelingUserMeasure);
		}
		dataModelingTable.Measures.ResumeUpdate();
		sandboxTransaction.Commit();
		return dictionary;
	}

	public static IDataModelingObjectCollection<DataModelingImplicitMeasure> Implicit(this IDataModelingObjectCollection<DataModelingMeasure> thisCollection)
	{
		return new FilteredView<DataModelingImplicitMeasure, DataModelingMeasure>(thisCollection, (DataModelingImplicitMeasure item) => true);
	}

	public static void RemoveImplicitMeasuresInvolving(this IDataModelingObjectCollection<DataModelingImplicitMeasure> thisCollection, IEnumerable<DataModelingColumn> modelingColumns)
	{
		IEnumerable<ColumnRef> source = modelingColumns.Select((DataModelingColumn column) => new ColumnRef(column));
		List<DataModelingImplicitMeasure> list = new List<DataModelingImplicitMeasure>();
		foreach (DataModelingImplicitMeasure item in thisCollection)
		{
			if (source.Contains(item.AggregatedColumn))
			{
				list.Add(item);
			}
		}
		foreach (DataModelingImplicitMeasure item2 in list)
		{
			thisCollection.Remove(item2);
		}
	}

	public static void RemoveImplicitMeasuresInvolving(this IDataModelingObjectCollection<DataModelingImplicitMeasure> thisCollection, DataModelingColumn modelingColumn)
	{
		List<DataModelingColumn> list = new List<DataModelingColumn>();
		list.Add(modelingColumn);
		List<DataModelingColumn> modelingColumns = list;
		thisCollection.RemoveImplicitMeasuresInvolving(modelingColumns);
	}

	public static void ConvertToExplicit(this IDataModelingObjectCollection<DataModelingImplicitMeasure> thisCollection, string implicitMeasureName)
	{
		if (thisCollection.TryGetObject(implicitMeasureName, out var dataModelingObject))
		{
			thisCollection.Remove(dataModelingObject);
			DataModelingUserMeasure dataModelingUserMeasure = new DataModelingUserMeasure();
			dataModelingUserMeasure.Name = dataModelingObject.Name;
			dataModelingUserMeasure.Formula = dataModelingObject.Formula;
			dataModelingUserMeasure.Table = dataModelingObject.Table;
			dataModelingUserMeasure.FormatInformation = dataModelingObject.FormatInformation;
			dataModelingUserMeasure.IsPrivate = dataModelingObject.IsPrivate;
			thisCollection.Sandbox.Measures.Add(dataModelingUserMeasure);
		}
	}

	public static string GenerateDefaultImplicitMeasureName(string columnName, DAXAggregation aggregation)
	{
		return string.Format(format: aggregation switch
		{
			DAXAggregation.Sum => StorageSR.Implicit_Measure_Sum, 
			DAXAggregation.Min => StorageSR.Implicit_Measure_Minimum, 
			DAXAggregation.Max => StorageSR.Implicit_Measure_Maximum, 
			DAXAggregation.Count => StorageSR.Implicit_Measure_Count, 
			DAXAggregation.Average => StorageSR.Implicit_Measure_Average, 
			DAXAggregation.DistinctCount => StorageSR.Implicit_Measure_DistinctCount, 
			_ => StorageSR.Implicit_Measure_Unknown, 
		}, provider: CultureInfo.CurrentCulture, args: new object[1] { columnName });
	}

	private static string GenerateDefaultImplicitMeasureName(DataModelingSandbox sandbox, string columnName, DAXAggregation aggregation)
	{
		string format = "{0}";
		return string.Format(CultureInfo.CurrentCulture, format, columnName);
	}
}
