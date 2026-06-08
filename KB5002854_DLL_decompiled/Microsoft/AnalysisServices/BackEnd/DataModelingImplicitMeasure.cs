using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingImplicitMeasure : DataModelingMeasure
{
	private ColumnRef aggregatedColumnRef;

	private DAXAggregation aggregation;

	private string tableString;

	private int referenceCount;

	private bool forceInvisible;

	public int ReferenceCount
	{
		get
		{
			return referenceCount;
		}
		private set
		{
			referenceCount = value;
			UpdateBaseMeasure();
		}
	}

	internal bool ForceInvisible
	{
		get
		{
			return forceInvisible;
		}
		set
		{
			if (forceInvisible != value)
			{
				forceInvisible = value;
				UpdateBaseMeasure();
			}
		}
	}

	public new bool IsPrivate
	{
		get
		{
			return base.IsPrivate;
		}
		private set
		{
			if (base.IsPrivate != value)
			{
				bool flag = base.IsPrivate;
				base.IsPrivate = value;
				OnPropertyChanged(() => IsPrivate, flag);
			}
		}
	}

	public ColumnRef AggregatedColumn
	{
		get
		{
			return aggregatedColumnRef;
		}
		internal set
		{
			aggregatedColumnRef = value;
		}
	}

	public DAXAggregation Aggregation
	{
		get
		{
			return aggregation;
		}
		set
		{
			aggregation = value;
		}
	}

	internal DataModelingImplicitMeasure(string measureName, string tableName, string columnName, DAXAggregation inputAggregation)
		: this(new DataModelingMeasureDescription
		{
			Name = measureName,
			TableName = tableName,
			Formula = AggregationFormula(tableName, columnName, inputAggregation),
			Visible = true,
			AggregatedColumnString = columnName,
			Aggregation = inputAggregation
		})
	{
	}

	internal DataModelingImplicitMeasure(string measureName, string tableName, ColumnRef aggregatedColumn, DAXAggregation inputAggregation, int refCount, IFormatInformationProvider formatInformationProvider)
		: base(measureName, string.Empty, tableName, AggregationFormula(tableName, aggregatedColumn.ColumnName, inputAggregation), inputIsPrivate: false, null, new Dictionary<string, string>(), new List<MdxSupportMeasure>(), null, formatInformationProvider, null)
	{
		referenceCount = refCount;
		aggregatedColumnRef = aggregatedColumn;
		aggregation = inputAggregation;
		base.IsSimple = true;
		UpdateBaseMeasure();
	}

	internal DataModelingImplicitMeasure(DataModelingMeasureDescription description)
		: base(description, null)
	{
		try
		{
			tableString = description.TableName;
			ReadAnnotations();
			if (referenceCount > 0 && IsPrivate)
			{
				forceInvisible = true;
			}
			else if (referenceCount == 0)
			{
				_ = IsPrivate;
			}
			base.IsSimple = true;
			if (string.IsNullOrEmpty(aggregatedColumnRef.TableName) || string.IsNullOrEmpty(aggregatedColumnRef.ColumnName))
			{
				throw new Exception("Invalid table or column name.");
			}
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
	}

	public static DataModelingMeasureDescription ReadAnnotations(AnnotationCollection InputAnnotations)
	{
		DataModelingMeasureDescription dataModelingMeasureDescription = new DataModelingMeasureDescription();
		string text = null;
		string text2 = null;
		dataModelingMeasureDescription.Visible = true;
		text = InputAnnotations.GetText("Column");
		text2 = InputAnnotations.GetText("Aggregation");
		dataModelingMeasureDescription.Name = InputAnnotations.GetText("FullName");
		dataModelingMeasureDescription.TableName = InputAnnotations.GetText("Table");
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(dataModelingMeasureDescription.TableName) && !string.IsNullOrEmpty(dataModelingMeasureDescription.Name))
		{
			dataModelingMeasureDescription.AggregatedColumnString = text;
			dataModelingMeasureDescription.Formula = AggregationFormula(aggregation: dataModelingMeasureDescription.Aggregation = (DAXAggregation)Enum.Parse(typeof(DAXAggregation), text2), table: dataModelingMeasureDescription.TableName, column: text);
			return dataModelingMeasureDescription;
		}
		throw new Exception("missing annotations on an implicit measure");
	}

	internal void SetCommandAnnotations(Command command)
	{
		command.Annotations.Add("Type", "Implicit");
		command.Annotations.Add("Application", "Excel");
		command.Annotations.Add("Column", aggregatedColumnRef.ColumnName);
		command.Annotations.Add("Aggregation", aggregation.ToString());
		command.Annotations.Add("FullName", base.Name);
		command.Annotations.Add("Table", tableString);
	}

	public void IncrementReferenceCount()
	{
		int num = ReferenceCount;
		ReferenceCount++;
		OnPropertyChanged(() => ReferenceCount, num);
	}

	public void DecrementReferenceCount()
	{
		int num = ReferenceCount;
		ReferenceCount--;
		if (ReferenceCount < 0)
		{
			ReferenceCount = 0;
		}
		OnPropertyChanged(() => ReferenceCount, num);
	}

	protected internal override string GetAnnotationTypeString()
	{
		return "Implicit";
	}

	private void ReadAnnotations()
	{
		if (base.Annotations.TryGetValue("RefCount", out var value))
		{
			referenceCount = int.Parse(value, NumberStyles.AllowLeadingWhite, CultureInfo.InvariantCulture);
		}
		else
		{
			referenceCount = 0;
		}
		if (base.Annotations.TryGetValue("Column", out var value2) && base.Annotations.TryGetValue("Aggregation", out var value3))
		{
			aggregatedColumnRef = new ColumnRef(base.Table, value2);
			aggregation = (DAXAggregation)Enum.Parse(typeof(DAXAggregation), value3);
		}
		else
		{
			RecoverAggregationInfo();
		}
	}

	private void UpdateBaseMeasure()
	{
		if (ForceInvisible)
		{
			IsPrivate = true;
		}
		else if (referenceCount > 0)
		{
			IsPrivate = false;
		}
		base.Annotations["RefCount"] = referenceCount.ToString(CultureInfo.InvariantCulture);
		base.Annotations["Column"] = aggregatedColumnRef.ColumnName;
		base.Annotations["Aggregation"] = aggregation.ToString();
	}

	private void RecoverAggregationInfo()
	{
		string text = string.Format(CultureInfo.InvariantCulture, "'{0}'", base.Table);
		int num = base.Formula.IndexOf(text, StringComparison.Ordinal) + text.Length;
		int num2 = num;
		int num3 = base.Formula.LastIndexOf("]", StringComparison.Ordinal);
		string text2 = base.Formula.Substring(num2 + 1, num3 - num2 - 1);
		text2 = SandboxNameValidators.RevertEscapedCharacters(text2, ']');
		foreach (DAXAggregation value in Enum.GetValues(typeof(DAXAggregation)))
		{
			if (string.CompareOrdinal(base.Formula, AggregationFormula(base.Table, text2, value)) == 0)
			{
				aggregation = value;
				aggregatedColumnRef = new ColumnRef(base.Table, text2);
				return;
			}
		}
		throw new MeasureDescriptionInvalidException();
	}

	private static string AggregationFormulaInternal(string table, string column, DAXAggregation aggregation)
	{
		string format = aggregation switch
		{
			DAXAggregation.Sum => "SUM({0}[{1}])", 
			DAXAggregation.Max => "MAX({0}[{1}])", 
			DAXAggregation.Min => "MIN({0}[{1}])", 
			DAXAggregation.Count => "COUNTA({0}[{1}])", 
			DAXAggregation.Average => "AVERAGE({0}[{1}])", 
			DAXAggregation.StdDev => "STDEV.S({0}[{1}])", 
			DAXAggregation.StdDevp => "STDEV.P({0}[{1}])", 
			DAXAggregation.Var => "VAR.S({0}[{1}])", 
			DAXAggregation.Varp => "VAR.P({0}[{1}])", 
			DAXAggregation.DistinctCount => "DISTINCTCOUNT({0}[{1}])", 
			_ => aggregation.ToString() + "({0}[{1}])", 
		};
		if (string.IsNullOrEmpty(table))
		{
			return string.Format(CultureInfo.InvariantCulture, format, string.Empty, SandboxNameValidators.EscapeSpecialCharacters(column));
		}
		string text = DataModelingTable.QuoteTableName(SandboxNameValidators.EscapeSpecialCharacters(table));
		return string.Format(CultureInfo.InvariantCulture, format, text, SandboxNameValidators.EscapeSpecialCharacters(column));
	}

	internal static string AggregationFormula(string table, string column, DAXAggregation aggregation)
	{
		return AggregationFormulaInternal(table, column, aggregation);
	}

	internal static string AggregationFormula(string column, DAXAggregation aggregation)
	{
		return AggregationFormulaInternal(string.Empty, column, aggregation);
	}

	internal static bool IsImplicitMeasureCommand(Command command)
	{
		if (command.Annotations == null)
		{
			return false;
		}
		string text = command.Annotations.GetText("Type");
		string text2 = command.Annotations.GetText("Application");
		if (string.Compare(text2, "Excel", StringComparison.Ordinal) == 0)
		{
			if (!string.IsNullOrEmpty(text))
			{
				return text.Equals("Implicit", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	internal void SetFormatInformationProvider(IFormatInformationProvider formatInformationProvider)
	{
		base.FormatInformationProvider = formatInformationProvider;
	}

	internal void RefreshReferencedObject(ColumnRef reference)
	{
		if (string.CompareOrdinal(aggregatedColumnRef.ColumnName, reference.ColumnName) == 0)
		{
			OnUnknownUpdate();
		}
	}

	public override IDictionary<string, IDictionary<int, string>> GetAllTranslations()
	{
		throw new NotImplementedException();
	}

	public override void ReadTranslationsFromModel(ITranslationCollector collector)
	{
		throw new NotImplementedException();
	}

	public override void WriteTranslationsToModel(ITranslationHolder holder)
	{
		throw new NotImplementedException();
	}

	public override void WriteAllTranslations(IDictionary<string, IDictionary<int, string>> translationFeed, string defaultDescription)
	{
		throw new NotImplementedException();
	}
}
