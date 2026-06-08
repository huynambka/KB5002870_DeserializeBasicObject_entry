using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Metadata;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.NlpBase.RichFields;

public static class Extracts
{
	private static int pos;

	private static readonly IEnumerable<FieldOccurrence> descriptor1 = (IEnumerable<FieldOccurrence>)(object)new FieldOccurrence[4]
	{
		new FieldOccurrence("DocumentId", (ITypeDescriptor)(object)BuiltInTypes.Int64Type, DocIdFieldNumber = pos++),
		new FieldOccurrence("Start", (ITypeDescriptor)(object)BuiltInTypes.Int64Type, StartFieldNumber = pos++),
		new FieldOccurrence("End", (ITypeDescriptor)(object)BuiltInTypes.Int64Type, EndFieldNumber = pos++),
		new FieldOccurrence("Id", (ITypeDescriptor)(object)BuiltInTypes.Int32Type, IdFieldNumber = pos++)
	};

	private static readonly IEnumerable<FieldOccurrence> descriptor2 = descriptor1.Union((IEnumerable<FieldOccurrence>)(object)new FieldOccurrence[4]
	{
		new FieldOccurrence("Weight", (ITypeDescriptor)(object)BuiltInTypes.DoubleType, WeightFieldNumber = pos++),
		new FieldOccurrence("Origin", (ITypeDescriptor)(object)BuiltInTypes.StringType, OriginFieldNumber = pos++),
		new FieldOccurrence("Type", (ITypeDescriptor)(object)BuiltInTypes.StringType, TypeFieldNumber = pos++),
		new FieldOccurrence("Name", (ITypeDescriptor)(object)BuiltInTypes.StringType, NameFieldNumber = pos++)
	});

	private static readonly IEnumerable<FieldOccurrence> descriptor3 = descriptor2.Union((IEnumerable<FieldOccurrence>)(object)new FieldOccurrence[1]
	{
		new FieldOccurrence("Attributes", (ITypeDescriptor)(object)BuiltInTypes.BucketType, AttributesFieldNumber = pos++)
	});

	private static readonly IEnumerable<FieldOccurrence> descriptor41 = descriptor3.Union((IEnumerable<FieldOccurrence>)(object)new FieldOccurrence[1]
	{
		new FieldOccurrence("Text", (ITypeDescriptor)(object)BuiltInTypes.StringType, TextFieldNumber = pos)
	});

	private static readonly IEnumerable<FieldOccurrence> descriptor42 = descriptor3.Union((IEnumerable<FieldOccurrence>)(object)new FieldOccurrence[1]
	{
		new FieldOccurrence("Text", (ITypeDescriptor)(object)TextualType.Singleton, TextFieldNumber = pos)
	});

	private static readonly IRecordTypeDescriptor[] typeDescriptors = (IRecordTypeDescriptor[])(object)new IRecordTypeDescriptor[5]
	{
		RecordTypeDescriptors.Create(descriptor1),
		RecordTypeDescriptors.Create(descriptor2),
		RecordTypeDescriptors.Create(descriptor3),
		RecordTypeDescriptors.Create(descriptor41),
		RecordTypeDescriptors.Create(descriptor42)
	};

	private static readonly IRecordImplDescriptor[] implDescriptors = (IRecordImplDescriptor[])(object)new IRecordImplDescriptor[5]
	{
		RecordImplDescriptors.StandardImplementation(typeDescriptors[0]),
		RecordImplDescriptors.StandardImplementation(typeDescriptors[1]),
		RecordImplDescriptors.StandardImplementation(typeDescriptors[2]),
		RecordImplDescriptors.StandardImplementation(typeDescriptors[3]),
		RecordImplDescriptors.StandardImplementation(typeDescriptors[4])
	};

	private static readonly IRecordSetTypeDescriptor[] recordSetTypeDescriptors = (IRecordSetTypeDescriptor[])(object)new IRecordSetTypeDescriptor[5]
	{
		RecordSetTypeDescriptors.Create(typeDescriptors[0], 3),
		RecordSetTypeDescriptors.Create(typeDescriptors[1], 3),
		RecordSetTypeDescriptors.Create(typeDescriptors[2], 3),
		RecordSetTypeDescriptors.Create(typeDescriptors[3], 3),
		RecordSetTypeDescriptors.Create(typeDescriptors[4], 3)
	};

	public static int DocIdFieldNumber { get; private set; }

	public static int StartFieldNumber { get; private set; }

	public static int EndFieldNumber { get; private set; }

	public static int IdFieldNumber { get; private set; }

	public static int WeightFieldNumber { get; private set; }

	public static int OriginFieldNumber { get; private set; }

	public static int TypeFieldNumber { get; private set; }

	public static int NameFieldNumber { get; private set; }

	public static int AttributesFieldNumber { get; private set; }

	public static int TextFieldNumber { get; private set; }

	public static bool ValidateTypeConforms(OperatorStatus status, Edge edge, int edgeNumber, AnnotationDetail annotationDetail, bool acceptAttributesAsStringOrDictionary)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Invalid comparison between Unknown and I4
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		if (!ValidationUtils.ValidateInputTyped(status, edge))
		{
			return false;
		}
		IRecordTypeDescriptor typeDescriptor = GetTypeDescriptor((AnnotationDetail)(acceptAttributesAsStringOrDictionary ? Math.Min(1, (int)annotationDetail) : ((int)annotationDetail)));
		bool flag = true;
		IRecordTypeDescriptor recordType = edge.RecordSetType.RecordType;
		foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)typeDescriptor)
		{
			FieldOccurrence val = recordType[item.Name];
			if (val != null)
			{
				if (val.Type != item.Type)
				{
					status.AddError(string.Format(CultureInfo.InvariantCulture, "Input {0}: Expected field '{1}' to be of type '{2}', but it was of type '{3}'.", edgeNumber, item.Name, item.Type.TypeName, val.Type.TypeName));
					flag = false;
				}
				else if (val.Position != item.Position)
				{
					status.AddError(string.Format(CultureInfo.InvariantCulture, "Input {0}: Expected field '{1}' to be at position {2}, but it was at position {3}.", edgeNumber, item.Name, item.Position, val.Position));
				}
			}
			else
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "Input {0}: Expected a field '{1}' of type '{2}'.", new object[3]
				{
					edgeNumber,
					item.Name,
					item.Type.TypeName
				}));
				flag = false;
			}
		}
		if (flag && (int)annotationDetail >= 2 && acceptAttributesAsStringOrDictionary)
		{
			string name = GetTypeDescriptor(annotationDetail)[AttributesFieldNumber].Name;
			FieldOccurrence val2 = recordType[name];
			if (val2 == null)
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "Input {0}: Expected a field '{1}' of type 'String', 'Dictionary' or 'Bucket' at position {2}", new object[3] { edgeNumber, name, AttributesFieldNumber }));
				return false;
			}
			Type fieldType = val2.Type.FieldType;
			if (fieldType == typeof(IBucketField) || fieldType == typeof(IStringField) || fieldType == typeof(IDictionaryField))
			{
				return true;
			}
			status.AddError(string.Format(CultureInfo.InvariantCulture, "Input {0}: Expected a field '{1}' of type 'String', 'Dictionary' or 'Bucket', but it was of type '{2}' at position {3}", edgeNumber, name, val2.Type.TypeName, AttributesFieldNumber));
			return false;
		}
		return flag;
	}

	public static IRecordTypeDescriptor GetTypeDescriptor(AnnotationDetail details)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return typeDescriptors[details];
	}

	public static IRecordImplDescriptor GetImplementationDescriptor(AnnotationDetail details)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return implDescriptors[details];
	}

	public static IUpdateableRecord CreateRecord(AnnotationDetail details)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		IUpdateableRecord val = GetImplementationDescriptor(details).CreateUpdatableRecord();
		((IRecord)(object)val).Clear();
		return val;
	}

	public static IRecordSetTypeDescriptor GetRecordSetTypeDescriptor(AnnotationDetail details)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return recordSetTypeDescriptors[details];
	}

	public static bool IsExtractsTypeDescriptor(IRecordTypeDescriptor typeDescriptor)
	{
		IRecordTypeDescriptor[] array = typeDescriptors;
		foreach (IRecordTypeDescriptor obj in array)
		{
			if (((object)typeDescriptor).Equals((object)obj))
			{
				return true;
			}
		}
		return false;
	}

	public static long GetDocId(this IRecord record)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((IInt64Field)((IFieldTuple)record)[DocIdFieldNumber]).Int64Value;
	}

	public static void SetDocId(this IRecord record, long value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((IUpdateableInt64Field)((IFieldTuple)record)[DocIdFieldNumber]).Int64Value = value;
	}

	public static long GetStart(this IRecord record)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((IInt64Field)((IFieldTuple)record)[StartFieldNumber]).Int64Value;
	}

	public static void SetStart(this IRecord record, long value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((IUpdateableInt64Field)((IFieldTuple)record)[StartFieldNumber]).Int64Value = value;
	}

	public static long GetEnd(this IRecord record)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((IInt64Field)((IFieldTuple)record)[EndFieldNumber]).Int64Value;
	}

	public static void SetEnd(this IRecord record, long value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((IUpdateableInt64Field)((IFieldTuple)record)[EndFieldNumber]).Int64Value = value;
	}

	public static Range GetRange(this IRecord record)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new Range(record.GetStart(), record.GetEnd());
	}

	public static int? GetId(this IRecord record)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((IInt32Field)((IFieldTuple)record)[IdFieldNumber]).NullableInt32Value;
	}

	public static void SetId(this IRecord record, int value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((IUpdateableInt32Field)((IFieldTuple)record)[IdFieldNumber]).Int32Value = value;
	}

	public static double GetWeight(this IRecord record)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((IDoubleField)((IFieldTuple)record)[WeightFieldNumber]).DoubleValue;
	}

	public static void SetWeight(this IRecord record, double value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((IUpdateableDoubleField)((IFieldTuple)record)[WeightFieldNumber]).DoubleValue = value;
	}

	public static string GetOrigin(this IRecord record)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((IStringField)((IFieldTuple)record)[OriginFieldNumber]).StringValue;
	}

	public static void SetOrigin(this IRecord record, string value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((IUpdateableStringField)((IFieldTuple)record)[OriginFieldNumber]).StringValue = value;
	}

	public static string GetTypeField(this IRecord record)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((IStringField)((IFieldTuple)record)[TypeFieldNumber]).StringValue;
	}

	public static void SetType(this IRecord record, string value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((IUpdateableStringField)((IFieldTuple)record)[TypeFieldNumber]).StringValue = value;
	}

	public static string GetName(this IRecord record)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((IStringField)((IFieldTuple)record)[NameFieldNumber]).StringValue;
	}

	public static void SetName(this IRecord record, string value)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((IUpdateableStringField)((IFieldTuple)record)[NameFieldNumber]).StringValue = value;
	}

	public static KeyValuePair<string, string>[] GetAttributes(this IRecord record)
	{
		return record.GetAttributes('/', '/');
	}

	public static string GetTextAsString(this IRecord record)
	{
		IField val = ((IFieldTuple)record)[TextFieldNumber];
		if (!val.IsNull())
		{
			return val.Value.ToString();
		}
		return null;
	}

	public static IUpdateableTextualField GetTextAsTextual(this IRecord record)
	{
		IField obj = ((IFieldTuple)record)[TextFieldNumber];
		return (IUpdateableTextualField)(object)((obj is IUpdateableTextualField) ? obj : null);
	}

	public static void SetText(this IRecord record, object text)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ITextualField val = (ITextualField)((text is ITextualField) ? text : null);
		IField val2 = ((IFieldTuple)record)[TextFieldNumber];
		if (val != null)
		{
			IUpdateableTextualField val3 = (IUpdateableTextualField)(object)((val2 is IUpdateableTextualField) ? val2 : null);
			if (val3 != null)
			{
				((IUpdateableField)val3).UpdateFrom((IField)(object)val);
			}
			else
			{
				((IUpdateableField)val2).Value = text.ToString();
			}
			return;
		}
		string text2 = text.ToString();
		IUpdateableTextualField val4 = (IUpdateableTextualField)(object)((val2 is IUpdateableTextualField) ? val2 : null);
		if (val4 != null)
		{
			val4.ResetFieldAndAnnotations(text2);
		}
		else
		{
			((IUpdateableField)val2).Value = text2;
		}
	}

	public static void SetText(this IRecord record, object text, Range range)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ITextualField val = (ITextualField)((text is ITextualField) ? text : null);
		IField val2 = ((IFieldTuple)record)[TextFieldNumber];
		if (val != null)
		{
			IUpdateableTextualField val3 = (IUpdateableTextualField)(object)((val2 is IUpdateableTextualField) ? val2 : null);
			if (val3 != null)
			{
				((IUpdateableField)val3).UpdateFrom((IField)(object)val);
			}
			else
			{
				((IUpdateableField)val2).Value = ((IAnnotatableField)val).Read(((Range)(ref range)).Start, ((Range)(ref range)).End);
			}
			return;
		}
		string text2 = text.ToString().Substring((int)((Range)(ref range)).Start, (int)(((Range)(ref range)).End - ((Range)(ref range)).Start));
		IUpdateableTextualField val4 = (IUpdateableTextualField)(object)((val2 is IUpdateableTextualField) ? val2 : null);
		if (val4 != null)
		{
			val4.ResetFieldAndAnnotations(text2);
		}
		else
		{
			((IUpdateableField)val2).Value = text2;
		}
	}

	public static KeyValuePair<string, string>[] GetAttributes(this IRecord record, char delimiter1, char delimiter2)
	{
		IField val = ((IFieldTuple)record)[AttributesFieldNumber];
		IBucketField val2 = (IBucketField)(object)((val is IBucketField) ? val : null);
		if (val2 != null)
		{
			int fieldCount = val2.FieldCount;
			KeyValuePair<string, string>[] array = new KeyValuePair<string, string>[fieldCount];
			for (int i = 0; i < fieldCount; i++)
			{
				if (val2.BucketValue[i].Value.Value != null)
				{
					ref KeyValuePair<string, string> reference = ref array[i];
					reference = new KeyValuePair<string, string>(val2.BucketValue[i].Key.Name, val2.BucketValue[i].Value.Value.ToString());
				}
				else
				{
					ref KeyValuePair<string, string> reference2 = ref array[i];
					reference2 = new KeyValuePair<string, string>(val2.BucketValue[i].Key.Name, string.Empty);
				}
			}
			return array;
		}
		if (val is IDictionaryField<IStringField, IStringField> val3)
		{
			IEnumerator<KeyValuePair<IStringField, IStringField>> enumerator = ((IEnumerable<KeyValuePair<IStringField, IStringField>>)val3).GetEnumerator();
			int count = ((IDictionaryField)val3).Count;
			KeyValuePair<string, string>[] array = new KeyValuePair<string, string>[count];
			for (int j = 0; j < ((IDictionaryField)val3).Count; j++)
			{
				enumerator.MoveNext();
				ref KeyValuePair<string, string> reference3 = ref array[j];
				reference3 = new KeyValuePair<string, string>(enumerator.Current.Key.StringValue, enumerator.Current.Value.StringValue);
			}
			return array;
		}
		IStringField val4 = (IStringField)(object)((val is IStringField) ? val : null);
		if (val4 != null)
		{
			return ParseAttributesString(val4.StringValue, delimiter1, delimiter2);
		}
		return null;
	}

	public static void SetAttributes(this IRecord record, IEnumerable<KeyValuePair<string, string>> attributes, int count)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		IUpdateableBucketField val = (IUpdateableBucketField)((IFieldTuple)record)[AttributesFieldNumber];
		val.Clear();
		int num = 0;
		foreach (KeyValuePair<string, string> attribute in attributes)
		{
			val.AddField(attribute.Key, (IField)(object)StandardFields.GetStandardStringField(attribute.Value), (ITypeDescriptor)(object)BuiltInTypes.StringType);
			num++;
			if (num >= count)
			{
				break;
			}
		}
	}

	public static void ClearAttributes(this IRecord record)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		IUpdateableBucketField val = (IUpdateableBucketField)((IFieldTuple)record)[AttributesFieldNumber];
		val.Clear();
	}

	public static void Checkpoint(this IRecord record, AnnotationDetail detail, long position)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		record.SetId(0);
		record.SetStart(position);
		record.SetEnd(position);
		if ((int)detail < 1)
		{
			return;
		}
		record.SetWeight(1.0);
		record.SetName(string.Empty);
		record.SetType(string.Empty);
		if ((int)detail >= 2)
		{
			record.ClearAttributes();
			if ((int)detail == 3)
			{
				record.SetText(string.Empty);
			}
		}
	}

	public static void Clear(this IRecord record)
	{
		record.SetId(0);
		record.SetDocId(0L);
		record.SetOrigin(string.Empty);
		record.SetWeight(1.0);
		record.ClearAttributes();
		record.SetStart(0L);
		record.SetEnd(0L);
		record.SetName(string.Empty);
		record.SetType(string.Empty);
	}

	public static IRecord ToRecord(IUpdateableRecord record, IAnnotation annotation, AnnotationDetail details, object text)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		Range range = annotation.Range;
		((IRecord)(object)record).SetStart(((Range)(ref range)).Start);
		Range range2 = annotation.Range;
		((IRecord)(object)record).SetEnd(((Range)(ref range2)).End);
		((IRecord)(object)record).SetId(annotation.Id);
		if ((int)details >= 1)
		{
			((IRecord)(object)record).SetOrigin(annotation.Origin);
			((IRecord)(object)record).SetWeight(1.0);
			((IRecord)(object)record).SetName(annotation.Name);
		}
		if ((int)details >= 2)
		{
			IUpdateableBucketField val = (IUpdateableBucketField)record[AttributesFieldNumber];
			val.Clear();
			foreach (KeyValuePair<string, string> attribute in annotation.Attributes)
			{
				val.AddField(attribute.Key, (IField)(object)StandardFields.GetStandardStringField(attribute.Value), (ITypeDescriptor)(object)BuiltInTypes.StringType);
			}
		}
		if ((int)details == 3)
		{
			((IRecord)(object)record).SetText(text, annotation.Range);
		}
		return (IRecord)(object)record;
	}

	public static IRecord CreateRecord(string origin, long docId, long start, long end, int id, double weight, string name, string type, KeyValuePair<string, string>[] props)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		IRecord val = (IRecord)(object)GetImplementationDescriptor((AnnotationDetail)2).CreateUpdatableRecord();
		val.SetDocId(docId);
		val.SetStart(start);
		val.SetEnd(end);
		val.SetId(id);
		val.SetWeight(1.0);
		val.SetOrigin(origin);
		val.SetName(name);
		val.SetType(type);
		if (props != null)
		{
			IUpdateableBucketField val2 = (IUpdateableBucketField)((IFieldTuple)val)[AttributesFieldNumber];
			val2.Clear();
			for (int i = 0; i < props.Length; i++)
			{
				KeyValuePair<string, string> keyValuePair = props[i];
				val2.AddField(keyValuePair.Key, (IField)(object)StandardFields.GetStandardStringField(keyValuePair.Value), (ITypeDescriptor)(object)BuiltInTypes.StringType);
			}
		}
		return val;
	}

	public static AnnotationCommand ToAnnotationCommand(IAnnotationStoreReadWriter readWriter, IRecord record, AnnotationDetail details, char delimiter1, char delimiter2, TextualType fieldType)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Range val = default(Range);
		((Range)(ref val))._002Ector(record.GetStart(), record.GetEnd());
		int? id = record.GetId();
		string text = string.Empty;
		_ = string.Empty;
		if ((int)details >= 1)
		{
			record.GetTypeField();
			text = record.GetName();
		}
		IUpdatableAnnotation val2;
		if (id.HasValue)
		{
			int? num = id;
			if (num.GetValueOrDefault() != 0 || !num.HasValue)
			{
				val2 = readWriter.Create(text, val);
				val2.Id = id.Value;
				goto IL_007a;
			}
		}
		val2 = readWriter.Create(text, val);
		goto IL_007a;
		IL_007a:
		if ((int)details >= 2)
		{
			val2.Attributes = record.GetAttributes(delimiter1, delimiter2);
		}
		return AnnotationCommand.Add(val2);
	}

	public static IEnumerator<AnnotationCommand> ToAnnotationCommands(IAnnotationStoreReadWriter readWriter, IEnumerator<IRecord> annotations, AnnotationDetail detail, char delimiter1, char delimiter2, TextualType fieldType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		while (annotations.MoveNext())
		{
			yield return ToAnnotationCommand(readWriter, annotations.Current, detail, delimiter1, delimiter2, fieldType);
		}
	}

	private static KeyValuePair<string, string>[] ParseAttributesString(string str, char delimiter1, char delimiter2)
	{
		if (delimiter1 == delimiter2)
		{
			string[] array = str.Split(delimiter1);
			if (array.Length == 1)
			{
				return new KeyValuePair<string, string>[1]
				{
					new KeyValuePair<string, string>(array[0], string.Empty)
				};
			}
			int num = (array.Length + 1) / 2;
			KeyValuePair<string, string>[] array2 = new KeyValuePair<string, string>[num];
			for (int i = 0; i < num; i++)
			{
				ref KeyValuePair<string, string> reference = ref array2[i];
				reference = new KeyValuePair<string, string>(array[i * 2], array[i * 2 + 1]);
			}
			if (num * 2 > array.Length)
			{
				ref KeyValuePair<string, string> reference2 = ref array2[num - 1];
				reference2 = new KeyValuePair<string, string>(array[array.Length - 1], string.Empty);
			}
			return array2;
		}
		string[] array3 = str.Split(delimiter1);
		KeyValuePair<string, string>[] array4 = new KeyValuePair<string, string>[array3.Length];
		for (int j = 0; j < array3.Length; j++)
		{
			string[] array5 = array3[j].Split(delimiter2);
			string key = array5[0];
			string value = ((array5.Length == 1) ? string.Empty : ((array5.Length == 2) ? array5[1] : string.Join(delimiter2.ToString(), array5.Where((string x, int nr) => nr >= 1).ToArray())));
			ref KeyValuePair<string, string> reference3 = ref array4[j];
			reference3 = new KeyValuePair<string, string>(key, value);
		}
		return array4;
	}

	public static IRecord ToRecord(IAnnotation annotation, AnnotationDetail details, ITextualField source)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return ToRecord(CreateRecord(details), annotation, details, source);
	}

	public static IEnumerable<IRecord> ToRecords(IUpdateableRecord holder, IEnumerable<IAnnotation> annotations, AnnotationDetail level, object source)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (IAnnotation ann in annotations)
		{
			ToRecord(holder, ann, level, source);
			IUpdateableRecordMetadata metadata = holder.Metadata;
			((IRecordMetadata)metadata).SequenceId = ((IRecordMetadata)metadata).SequenceId + 1;
			yield return (IRecord)(object)holder;
		}
	}
}
