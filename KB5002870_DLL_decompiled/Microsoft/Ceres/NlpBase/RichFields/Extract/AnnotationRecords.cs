using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations.Schema;

namespace Microsoft.Ceres.NlpBase.RichFields.Extract;

public static class AnnotationRecords
{
	public const string Separator = "_";

	private static readonly AnnotationSchema[] AllAnnotationElements = (from AnnotationSchema schema in Enum.GetValues(typeof(AnnotationSchema))
		where !((object)schema).Equals((object)(AnnotationSchema)0)
		select schema).ToArray();

	private static readonly int SchemaCount = AllAnnotationElements.Count();

	public static AnnotationSchema[] AnnotationElements => AllAnnotationElements;

	public static string JoinPrefix(string prefix, AnnotationSchema name)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		string text = (string.IsNullOrEmpty(prefix) ? "_" : (prefix + "_"));
		return text + name;
	}

	public static List<FieldOccurrence> GetAnnotationFieldOccurrence(AnnotationSchema detailLevel, string prefix)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		prefix = (string.IsNullOrEmpty(prefix) ? string.Empty : prefix);
		return AnnotationElements.Where((AnnotationSchema elem) => elem.IsSubsetOf(detailLevel)).Select((Func<AnnotationSchema, int, FieldOccurrence>)((AnnotationSchema elem, int pos) => new FieldOccurrence(JoinPrefix(prefix, elem), elem.Type(), pos))).ToList();
	}

	public static bool IsSubsetOf(this AnnotationSchema element, AnnotationSchema other)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((AnnotationSchema)(element & other) == element)
		{
			return (int)element != 0;
		}
		return false;
	}

	public static int Count(this AnnotationSchema schema)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return AllAnnotationElements.Count((AnnotationSchema element) => element.IsSubsetOf(schema));
	}

	public static ITypeDescriptor Type(this AnnotationSchema annotationElement)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		if ((int)annotationElement <= 8)
		{
			switch (annotationElement - 1)
			{
			default:
				if ((int)annotationElement != 8)
				{
					break;
				}
				return (ITypeDescriptor)(object)BuiltInTypes.Int64Type;
			case 0:
				return (ITypeDescriptor)(object)BuiltInTypes.Int32Type;
			case 1:
				return (ITypeDescriptor)(object)BuiltInTypes.StringType;
			case 3:
				return (ITypeDescriptor)(object)BuiltInTypes.Int64Type;
			case 2:
				break;
			}
		}
		else
		{
			if ((int)annotationElement == 16)
			{
				return (ITypeDescriptor)(object)BuiltInTypes.StringType;
			}
			if ((int)annotationElement == 32)
			{
				return (ITypeDescriptor)(object)BuiltInTypes.BucketType;
			}
			if ((int)annotationElement == 64)
			{
				return (ITypeDescriptor)(object)BuiltInTypes.BucketType;
			}
		}
		string message = $"The provided AnnotationElement had an invalid value: {annotationElement} ";
		throw new ArgumentException(message, "annotationElement");
	}

	public static string Name(this AnnotationSchema annotationElement)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ((object)annotationElement).ToString();
	}

	public static int GetFieldPosition(IUpdateableRecord record, string prefix, AnnotationSchema annotationElement)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		string text = JoinPrefix(prefix, annotationElement);
		FieldOccurrence val = ((IRecord)record).Descriptor.Type[text];
		if (val != null)
		{
			return val.Position;
		}
		return -1;
	}
}
