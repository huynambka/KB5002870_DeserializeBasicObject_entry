using System;
using System.Data;
using System.Globalization;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.BackEnd.Helpers;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingQueryPropertiesAnnotation : ICloneable
{
	[XmlIgnore]
	public bool IsQueryEditorUsed => !string.IsNullOrEmpty(QueryEditorSerialization);

	[XmlIgnore]
	public string QueryEditorSerialization { get; private set; }

	[XmlIgnore]
	public string TableWidgetSerialization { get; private set; }

	[XmlIgnore]
	public string TableWidgetSourceTableName { get; private set; }

	internal event Action<DataModelingQueryPropertiesAnnotation> PropertyChanged;

	public void SetQueryEditorSerialization(string queryEditorSerialization)
	{
		TableWidgetSourceTableName = string.Empty;
		TableWidgetSerialization = string.Empty;
		QueryEditorSerialization = queryEditorSerialization;
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this);
		}
	}

	public void SetTableWidgetSerialization(string sourceTableName, string tableWidgetSerialization)
	{
		TableWidgetSourceTableName = sourceTableName;
		TableWidgetSerialization = tableWidgetSerialization;
		QueryEditorSerialization = string.Empty;
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this);
		}
	}

	public static string RetrieveRsQueryDesignCommandState(string queryEditorSerialization)
	{
		return GetAnnotationValue("RSQueryDesignState", queryEditorSerialization);
	}

	public static string RetrieveRsQueryDesignCommandText(string queryEditorSerialization)
	{
		return GetAnnotationValue("RSQueryCommandText", queryEditorSerialization);
	}

	public static CommandType RetrieveRsQueryDesignCommandType(string queryEditorSerialization)
	{
		string annotationValue = GetAnnotationValue("RSQueryCommandType", queryEditorSerialization);
		CommandType result = CommandType.Text;
		if (string.Equals(annotationValue, CommandType.StoredProcedure.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			result = CommandType.StoredProcedure;
		}
		else if (string.Equals(annotationValue, CommandType.TableDirect.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			result = CommandType.TableDirect;
		}
		return result;
	}

	internal static DataModelingQueryPropertiesAnnotation LoadFromAnnotations(string tWSerialization, string tWSourceTable, string querySerialization)
	{
		DataModelingQueryPropertiesAnnotation dataModelingQueryPropertiesAnnotation = new DataModelingQueryPropertiesAnnotation();
		try
		{
			if (!string.IsNullOrEmpty(tWSerialization))
			{
				dataModelingQueryPropertiesAnnotation.TableWidgetSerialization = StorageUtility.GetAnnotationContent(tWSerialization.Trim());
			}
			if (!string.IsNullOrEmpty(tWSourceTable))
			{
				dataModelingQueryPropertiesAnnotation.TableWidgetSourceTableName = tWSourceTable;
			}
			if (!string.IsNullOrEmpty(querySerialization))
			{
				dataModelingQueryPropertiesAnnotation.QueryEditorSerialization = StorageUtility.GetAnnotationContent(querySerialization.Trim());
			}
		}
		catch (Exception)
		{
		}
		return dataModelingQueryPropertiesAnnotation;
	}

	internal static DataModelingQueryPropertiesAnnotation LoadFromAnnotations(AnnotationCollection annotations)
	{
		string tWSerialization = null;
		string tWSourceTable = null;
		string querySerialization = null;
		if (annotations.Contains("TableWidgetSerialization"))
		{
			tWSerialization = annotations.GetText("TableWidgetSerialization");
		}
		if (annotations.Contains("TableWidgetSourceTable"))
		{
			tWSourceTable = annotations.GetText("TableWidgetSourceTable");
		}
		if (annotations.Contains("QueryEditorSerialization"))
		{
			querySerialization = annotations.GetText("QueryEditorSerialization");
		}
		return LoadFromAnnotations(tWSerialization, tWSourceTable, querySerialization);
	}

	internal static DataModelingQueryPropertiesAnnotation LoadFromAnnotations(PartitionAnnotationCollection annotations)
	{
		string annotationValue = ((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).GetAnnotationValue<Partition>("TableWidgetSerialization");
		string annotationValue2 = ((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).GetAnnotationValue<Partition>("TableWidgetSourceTable");
		string annotationValue3 = ((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).GetAnnotationValue<Partition>("QueryEditorSerialization");
		return LoadFromAnnotations(annotationValue, annotationValue2, annotationValue3);
	}

	public static void WriteToAnnotation(AnnotationCollection annotations, DataModelingQueryPropertiesAnnotation partitionProperties)
	{
		annotations.Remove("TableWidgetSerialization");
		annotations.Remove("TableWidgetSourceTable");
		annotations.Remove("QueryEditorSerialization");
		annotations.Remove("IsQueryEditorUsed");
		if (!string.IsNullOrEmpty(partitionProperties.TableWidgetSerialization))
		{
			annotations.Add("TableWidgetSerialization", StorageUtility.PrepareAnnotationContent(partitionProperties.TableWidgetSerialization, "TableWidgetSerialization"));
		}
		if (!string.IsNullOrEmpty(partitionProperties.TableWidgetSourceTableName))
		{
			annotations.Add("TableWidgetSourceTable", partitionProperties.TableWidgetSourceTableName);
		}
		if (!string.IsNullOrEmpty(partitionProperties.QueryEditorSerialization))
		{
			annotations.Add("QueryEditorSerialization", StorageUtility.PrepareAnnotationContent(partitionProperties.QueryEditorSerialization, "QueryEditorSerialization"));
		}
	}

	public static void WriteToAnnotation(PartitionAnnotationCollection annotations, DataModelingQueryPropertiesAnnotation partitionProperties)
	{
		if (((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).ContainsName("TableWidgetSerialization"))
		{
			((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).Remove("TableWidgetSerialization");
		}
		if (((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).ContainsName("TableWidgetSourceTable"))
		{
			((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).Remove("TableWidgetSourceTable");
		}
		if (((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).ContainsName("QueryEditorSerialization"))
		{
			((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).Remove("QueryEditorSerialization");
		}
		if (((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).ContainsName("IsQueryEditorUsed"))
		{
			((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).Remove("IsQueryEditorUsed");
		}
		if (!string.IsNullOrEmpty(partitionProperties.TableWidgetSerialization))
		{
			((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).SetAnnotationValue<Partition>("TableWidgetSerialization", StorageUtility.PrepareAnnotationContent(partitionProperties.TableWidgetSerialization, "TableWidgetSerialization"));
		}
		if (!string.IsNullOrEmpty(partitionProperties.TableWidgetSourceTableName))
		{
			((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).SetAnnotationValue<Partition>("TableWidgetSourceTable", partitionProperties.TableWidgetSourceTableName);
		}
		if (!string.IsNullOrEmpty(partitionProperties.QueryEditorSerialization))
		{
			((NamedMetadataObjectCollection<Annotation, Partition>)(object)annotations).SetAnnotationValue<Partition>("QueryEditorSerialization", StorageUtility.PrepareAnnotationContent(partitionProperties.QueryEditorSerialization, "QueryEditorSerialization"));
		}
	}

	private static string GetAnnotationValue(string key, string value)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "<{0}>", key);
		string value2 = string.Format(CultureInfo.InvariantCulture, "</{0}>", key);
		int num = value.IndexOf(text, 0, StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			return string.Empty;
		}
		num += text.Length;
		int num2 = value.IndexOf(value2, num, StringComparison.OrdinalIgnoreCase);
		if (num2 == -1)
		{
			return string.Empty;
		}
		return value.Substring(num, num2 - num);
	}

	public object Clone()
	{
		return MemberwiseClone();
	}
}
