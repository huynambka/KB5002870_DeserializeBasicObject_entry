using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml.Linq;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class XmlToFieldValueConverterRegister
{
	private const string DefaultAnnotationType = "semantic";

	private static readonly IDictionary<string, DelegateXmlToFieldValue> delegates = new Dictionary<string, DelegateXmlToFieldValue>
	{
		{
			((AbstractTypeDescriptor)BuiltInTypes.StringType).TypeName,
			SetStringFieldValue
		},
		{
			((AbstractTypeDescriptor)BuiltInTypes.Int32Type).TypeName,
			SetInt32FieldValue
		},
		{
			((AbstractTypeDescriptor)BuiltInTypes.Int64Type).TypeName,
			SetInt64FieldValue
		},
		{
			((AbstractTypeDescriptor)BuiltInTypes.DoubleType).TypeName,
			SetDoubleFieldValue
		},
		{
			((AbstractTypeDescriptor)BuiltInTypes.BooleanType).TypeName,
			SetBooleanFieldValue
		},
		{
			((AbstractTypeDescriptor)BuiltInTypes.DateTimeType).TypeName,
			SetDateTimeFieldValue
		},
		{
			((AbstractTypeDescriptor)XmlType.Singleton).TypeName,
			SetXmlFieldValue
		},
		{
			((AbstractTypeDescriptor)TextualType.Singleton).TypeName,
			SetTextualFieldValue
		}
	};

	private XmlToFieldValueConverterRegister()
	{
	}

	public static bool Register(ITypeDescriptor type, DelegateXmlToFieldValue setter)
	{
		if (delegates.ContainsKey(type.TypeName))
		{
			return false;
		}
		delegates[type.TypeName] = setter;
		return true;
	}

	public static bool Unregister(ITypeDescriptor type)
	{
		if (!delegates.ContainsKey(type.TypeName))
		{
			return false;
		}
		delegates.Remove(type.TypeName);
		return true;
	}

	public static DelegateXmlToFieldValue GetSetterForField(ITypeDescriptor typeDescriptor)
	{
		if (!delegates.ContainsKey(typeDescriptor.TypeName))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "XmlParser does not support '{0}' type.", new object[1] { typeDescriptor }));
		}
		return delegates[typeDescriptor.TypeName];
	}

	private static string GetListValueAsString(object result, string delimiter)
	{
		if (result is string result2)
		{
			return result2;
		}
		if (result is IEnumerable enumerable)
		{
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object item in enumerable)
			{
				string singleValueAsString = GetSingleValueAsString(item);
				if (!string.IsNullOrEmpty(singleValueAsString))
				{
					if (flag)
					{
						stringBuilder.Append(singleValueAsString);
						flag = false;
					}
					else
					{
						stringBuilder.Append(delimiter);
						stringBuilder.Append(singleValueAsString);
					}
				}
			}
			return stringBuilder.ToString();
		}
		if (result == null)
		{
			return null;
		}
		if (result.GetType() == typeof(XElement))
		{
			return ((XElement)result).Value;
		}
		if (result.GetType() == typeof(XText))
		{
			return ((XText)result).Value;
		}
		if (result.GetType() == typeof(XAttribute))
		{
			return ((XAttribute)result).Value;
		}
		return result.ToString();
	}

	private static string GetSingleValueAsString(object result)
	{
		if (result is string result2)
		{
			return result2;
		}
		if (result is IEnumerable enumerable)
		{
			result = null;
			{
				IEnumerator enumerator = enumerable.GetEnumerator();
				try
				{
					if (enumerator.MoveNext())
					{
						object current = enumerator.Current;
						result = current;
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
		}
		if (result == null)
		{
			return null;
		}
		if (result.GetType() == typeof(XElement))
		{
			return ((XElement)result).Value;
		}
		if (result.GetType() == typeof(XText))
		{
			return ((XText)result).Value;
		}
		if (result.GetType() == typeof(XAttribute))
		{
			return ((XAttribute)result).Value;
		}
		return result.ToString();
	}

	private static object GetSingleValue(object result)
	{
		if (result is IEnumerable enumerable)
		{
			{
				IEnumerator enumerator = enumerable.GetEnumerator();
				try
				{
					if (enumerator.MoveNext())
					{
						return enumerator.Current;
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
			return null;
		}
		return result;
	}

	private static void SetInt32FieldValue(IUpdateableField field, object result, string label, bool annotate, XmlToFieldMappingDescriptor mappingDescriptor, string delimiter)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (result is int)
		{
			((IUpdateableInt32Field)field).Int32Value = (int)result;
			return;
		}
		string singleValueAsString = GetSingleValueAsString(result);
		if (string.IsNullOrEmpty(singleValueAsString))
		{
			field.Value = null;
		}
		else
		{
			field.Value = int.Parse(singleValueAsString, mappingDescriptor.XmlToFieldMapping.FormatProvider);
		}
	}

	private static void SetInt64FieldValue(IUpdateableField field, object result, string label, bool annotate, XmlToFieldMappingDescriptor mappingDescriptor, string delimiter)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (result is long)
		{
			((IUpdateableInt64Field)field).Int64Value = (long)result;
			return;
		}
		string singleValueAsString = GetSingleValueAsString(result);
		if (string.IsNullOrEmpty(singleValueAsString))
		{
			field.Value = null;
		}
		else
		{
			field.Value = long.Parse(singleValueAsString, mappingDescriptor.XmlToFieldMapping.FormatProvider);
		}
	}

	private static void SetDoubleFieldValue(IUpdateableField field, object result, string label, bool annotate, XmlToFieldMappingDescriptor mappingDescriptor, string delimiter)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (result is double)
		{
			((IUpdateableDoubleField)field).DoubleValue = (double)result;
			return;
		}
		string singleValueAsString = GetSingleValueAsString(result);
		if (string.IsNullOrEmpty(singleValueAsString))
		{
			field.Value = null;
		}
		else
		{
			field.Value = double.Parse(singleValueAsString, mappingDescriptor.XmlToFieldMapping.FormatProvider);
		}
	}

	private static void SetBooleanFieldValue(IUpdateableField field, object result, string label, bool annotate, XmlToFieldMappingDescriptor mappingDescriptor, string delimiter)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (result is bool)
		{
			((IUpdateableBooleanField)field).BooleanValue = (bool)result;
			return;
		}
		string singleValueAsString = GetSingleValueAsString(result);
		if (string.IsNullOrEmpty(singleValueAsString))
		{
			field.Value = null;
		}
		else
		{
			field.Value = bool.Parse(singleValueAsString);
		}
	}

	private static void SetStringFieldValue(IUpdateableField field, object result, string label, bool annotate, XmlToFieldMappingDescriptor mappingDescriptor, string delimiter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		IUpdateableStringField val = (IUpdateableStringField)field;
		if (val.StringValue == null)
		{
			val.StringValue = GetListValueAsString(result, delimiter);
			return;
		}
		val.StringValue = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
		{
			((IUpdateableField)val).Value,
			";",
			GetListValueAsString(result, delimiter)
		});
	}

	private static void SetDateTimeFieldValue(IUpdateableField field, object result, string label, bool annotate, XmlToFieldMappingDescriptor mappingDescriptor, string delimiter)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string singleValueAsString = GetSingleValueAsString(result);
		if (string.IsNullOrEmpty(singleValueAsString))
		{
			field.Value = singleValueAsString;
			return;
		}
		XmlToFieldMapping xmlToFieldMapping = mappingDescriptor.XmlToFieldMapping;
		string inputFormat = xmlToFieldMapping.InputFormat;
		IUpdateableDateTimeField val = (IUpdateableDateTimeField)field;
		if (string.IsNullOrEmpty(inputFormat))
		{
			val.DateTimeValue = DateTime.Parse(singleValueAsString, xmlToFieldMapping.FormatProvider);
		}
		else
		{
			val.DateTimeValue = DateTime.ParseExact(singleValueAsString, inputFormat, xmlToFieldMapping.FormatProvider);
		}
	}

	private static void SetXmlFieldValue(IUpdateableField field, object result, string label, bool annotate, XmlToFieldMappingDescriptor mappingDescriptor, string delimiter)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		result = GetSingleValue(result);
		if (result == null)
		{
			field.Value = null;
		}
		if (result is XElement xmlValue)
		{
			((IUpdateableXmlField)field).XmlValue = xmlValue;
			return;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Result '{0}' is not a System.Xml.Linq.XElement.", new object[1] { result }));
	}

	private static void SetTextualFieldValue(IUpdateableField field, object result, string label, bool annotate, XmlToFieldMappingDescriptor mappingDescriptor, string delimiter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		IUpdateableTextualField val = (IUpdateableTextualField)field;
		if (result == null)
		{
			val.ResetFieldAndAnnotations(string.Empty);
			return;
		}
		if (result is string text)
		{
			val.ResetFieldAndAnnotations(text);
			return;
		}
		if (result is IEnumerable enumerable)
		{
			{
				IEnumerator enumerator = enumerable.GetEnumerator();
				try
				{
					if (enumerator.MoveNext())
					{
						object current = enumerator.Current;
						result = current;
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
		}
		if (result is XElement xElement)
		{
			if (annotate)
			{
				val.ResetFieldAndAnnotations();
				IAnnotationStoreReadWriter val2 = ((IAnnotatableField)val).AnnotationStore.OpenReadWriter(label);
				if (!mappingDescriptor.ContainsAnyAnnotationMapping())
				{
					foreach (XNode item in xElement.Nodes())
					{
						TextRender(val2, item, val, mappingDescriptor);
					}
				}
				else
				{
					TextRender(val2, (XNode)result, val, mappingDescriptor);
				}
				val2.Checkpoint(Range.MaxRange);
				((IAnnotationStoreReader)val2).Close();
				val.Seal();
			}
			else
			{
				val.ResetFieldAndAnnotations(xElement.Value);
			}
		}
		else if (result is XAttribute xAttribute)
		{
			val.ResetFieldAndAnnotations(xAttribute.Value);
		}
		else if (result is XText xText)
		{
			val.ResetFieldAndAnnotations(xText.Value);
		}
		else
		{
			if (!(result is string text2))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Field could not be mapped to a string, node set, XElement or XAttribute. Node value is {0}.", new object[1] { result }));
			}
			val.ResetFieldAndAnnotations(text2);
		}
	}

	private static void TextRender(IAnnotationStoreReadWriter readWriter, XNode node, IUpdateableTextualField textualField, XmlToFieldMappingDescriptor mappingDescriptor)
	{
		if (node is XText xText)
		{
			textualField.Append(xText.Value);
		}
		else
		{
			if (!(node is XElement xElement))
			{
				return;
			}
			string localName = xElement.Name.LocalName;
			long contentSize = ((ITextualField)textualField).ContentSize;
			foreach (XNode item in xElement.Nodes())
			{
				TextRender(readWriter, item, textualField, mappingDescriptor);
			}
			long contentSize2 = ((ITextualField)textualField).ContentSize;
			if (!mappingDescriptor.ContainsAnyAnnotationMapping())
			{
				CreateAnnotation(readWriter, xElement, "semantic", localName, contentSize, contentSize2, keepAttributes: true);
			}
			else if (mappingDescriptor.ContainsAnnotationMapping(localName))
			{
				ElementToAnnotationMapping annotationMarkup = mappingDescriptor.GetAnnotationMarkup(localName);
				CreateAnnotation(readWriter, xElement, annotationMarkup.AnnotationType, annotationMarkup.AnnotationName, contentSize, contentSize2, annotationMarkup.KeepAttributes);
			}
		}
	}

	private static void CreateAnnotation(IAnnotationStoreReadWriter readWriter, XElement element, string annotationType, string annotationName, long start, long end, bool keepAttributes)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		IDictionary<string, string> dictionary = new Dictionary<string, string>();
		if (keepAttributes)
		{
			foreach (XAttribute item in element.Attributes())
			{
				dictionary[item.Name.LocalName] = item.Value;
			}
		}
		readWriter.Add(annotationName, Range.Create(start, end), (IEnumerable<KeyValuePair<string, string>>)dictionary);
	}
}
