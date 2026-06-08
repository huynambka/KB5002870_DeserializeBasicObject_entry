using System;
using Microsoft.OData.Edm;
using Microsoft.OData.Edm.Vocabularies;
using Microsoft.Spatial;

namespace Microsoft.OData.Evaluation;

internal static class EdmValueUtils
{
	internal static IEdmDelayedValue ConvertPrimitiveValue(object primitiveValue, IEdmPrimitiveTypeReference type)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		if (primitiveValue is bool)
		{
			type = EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)2);
			return (IEdmDelayedValue)new EdmBooleanConstant(type, (bool)primitiveValue);
		}
		if (primitiveValue is byte)
		{
			type = EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)3);
			return (IEdmDelayedValue)new EdmIntegerConstant(type, (long)(byte)primitiveValue);
		}
		if (primitiveValue is sbyte)
		{
			type = EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)11);
			return (IEdmDelayedValue)new EdmIntegerConstant(type, (long)(sbyte)primitiveValue);
		}
		if (primitiveValue is short)
		{
			type = EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)8);
			return (IEdmDelayedValue)new EdmIntegerConstant(type, (long)(short)primitiveValue);
		}
		if (primitiveValue is int)
		{
			type = EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)9);
			return (IEdmDelayedValue)new EdmIntegerConstant(type, (long)(int)primitiveValue);
		}
		if (primitiveValue is long)
		{
			type = EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)10);
			return (IEdmDelayedValue)new EdmIntegerConstant(type, (long)primitiveValue);
		}
		if (primitiveValue is decimal)
		{
			IEdmDecimalTypeReference val = (IEdmDecimalTypeReference)EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)5);
			return (IEdmDelayedValue)new EdmDecimalConstant(val, (decimal)primitiveValue);
		}
		if (primitiveValue is float)
		{
			type = EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)12);
			return (IEdmDelayedValue)new EdmFloatingConstant(type, (double)(float)primitiveValue);
		}
		if (primitiveValue is double)
		{
			type = EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)6);
			return (IEdmDelayedValue)new EdmFloatingConstant(type, (double)primitiveValue);
		}
		if (primitiveValue is string text)
		{
			IEdmStringTypeReference val2 = (IEdmStringTypeReference)EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)13);
			return (IEdmDelayedValue)new EdmStringConstant(val2, text);
		}
		return ConvertPrimitiveValueWithoutTypeCode(primitiveValue, type);
	}

	internal static object ToClrValue(this IEdmPrimitiveValue edmValue)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected I4, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		EdmPrimitiveTypeKind primitiveKind = EdmTypeSemantics.PrimitiveKind(((IEdmValue)edmValue).Type);
		EdmValueKind valueKind = ((IEdmValue)edmValue).ValueKind;
		return (valueKind - 1) switch
		{
			0 => ((IEdmBinaryValue)edmValue).Value, 
			1 => ((IEdmBooleanValue)edmValue).Value, 
			3 => ((IEdmDateTimeOffsetValue)edmValue).Value, 
			4 => ((IEdmDecimalValue)edmValue).Value, 
			7 => ((IEdmGuidValue)edmValue).Value, 
			10 => ((IEdmStringValue)edmValue).Value, 
			12 => ((IEdmDurationValue)edmValue).Value, 
			6 => ConvertFloatingValue((IEdmFloatingValue)edmValue, primitiveKind), 
			8 => ConvertIntegerValue((IEdmIntegerValue)edmValue, primitiveKind), 
			13 => ((IEdmDateValue)edmValue).Value, 
			14 => ((IEdmTimeOfDayValue)edmValue).Value, 
			_ => throw new ODataException(Strings.EdmValueUtils_CannotConvertTypeToClrValue(((IEdmValue)edmValue).ValueKind)), 
		};
	}

	internal static bool TryGetStreamProperty(IEdmStructuredValue entityInstance, string streamPropertyName, out IEdmProperty streamProperty)
	{
		streamProperty = null;
		if (streamPropertyName != null)
		{
			streamProperty = ExtensionMethods.FindProperty((IEdmStructuredTypeReference)(object)EdmTypeSemantics.AsEntity(((IEdmValue)entityInstance).Type), streamPropertyName);
			if (streamProperty == null)
			{
				return false;
			}
		}
		return true;
	}

	internal static object GetPrimitivePropertyClrValue(this IEdmStructuredValue structuredValue, string propertyName)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		IEdmStructuredTypeReference val = EdmTypeSemantics.AsStructured(((IEdmValue)structuredValue).Type);
		IEdmPropertyValue val2 = structuredValue.FindPropertyValue(propertyName);
		if (val2 == null)
		{
			throw new ODataException(Strings.EdmValueUtils_PropertyDoesntExist(ExtensionMethods.FullName((IEdmTypeReference)(object)val), propertyName));
		}
		if ((int)((IEdmDelayedValue)val2).Value.ValueKind == 10)
		{
			return null;
		}
		IEdmValue value = ((IEdmDelayedValue)val2).Value;
		IEdmPrimitiveValue val3 = (IEdmPrimitiveValue)(object)((value is IEdmPrimitiveValue) ? value : null);
		if (val3 == null)
		{
			throw new ODataException(Strings.EdmValueUtils_NonPrimitiveValue(val2.Name, ExtensionMethods.FullName((IEdmTypeReference)(object)val)));
		}
		return val3.ToClrValue();
	}

	private static object ConvertFloatingValue(IEdmFloatingValue floatingValue, EdmPrimitiveTypeKind primitiveKind)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		double value = floatingValue.Value;
		if ((int)primitiveKind == 12)
		{
			return Convert.ToSingle(value);
		}
		return value;
	}

	private static object ConvertIntegerValue(IEdmIntegerValue integerValue, EdmPrimitiveTypeKind primitiveKind)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected I4, but got Unknown
		long value = integerValue.Value;
		if ((int)primitiveKind != 3)
		{
			return (primitiveKind - 8) switch
			{
				0 => Convert.ToInt16(value), 
				1 => Convert.ToInt32(value), 
				3 => Convert.ToSByte(value), 
				_ => value, 
			};
		}
		return Convert.ToByte(value);
	}

	private static IEdmDelayedValue ConvertPrimitiveValueWithoutTypeCode(object primitiveValue, IEdmPrimitiveTypeReference type)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		if (primitiveValue is byte[] array)
		{
			IEdmBinaryTypeReference val = (IEdmBinaryTypeReference)EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)1);
			return (IEdmDelayedValue)new EdmBinaryConstant(val, array);
		}
		if (primitiveValue is Date)
		{
			IEdmPrimitiveTypeReference val2 = EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)32);
			return (IEdmDelayedValue)new EdmDateConstant(val2, (Date)primitiveValue);
		}
		if (primitiveValue is DateTimeOffset)
		{
			IEdmTemporalTypeReference val3 = (IEdmTemporalTypeReference)EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)4);
			return (IEdmDelayedValue)new EdmDateTimeOffsetConstant(val3, (DateTimeOffset)primitiveValue);
		}
		if (primitiveValue is Guid)
		{
			type = EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)7);
			return (IEdmDelayedValue)new EdmGuidConstant(type, (Guid)primitiveValue);
		}
		if (primitiveValue is TimeOfDay)
		{
			IEdmTemporalTypeReference val4 = (IEdmTemporalTypeReference)EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)33);
			return (IEdmDelayedValue)new EdmTimeOfDayConstant(val4, (TimeOfDay)primitiveValue);
		}
		if (primitiveValue is TimeSpan)
		{
			IEdmTemporalTypeReference val5 = (IEdmTemporalTypeReference)EnsurePrimitiveType(type, (EdmPrimitiveTypeKind)15);
			return (IEdmDelayedValue)new EdmDurationConstant(val5, (TimeSpan)primitiveValue);
		}
		if (primitiveValue is ISpatial)
		{
			throw new NotImplementedException();
		}
		throw new ODataException(Strings.EdmValueUtils_UnsupportedPrimitiveType(primitiveValue.GetType().FullName));
	}

	private static IEdmPrimitiveTypeReference EnsurePrimitiveType(IEdmPrimitiveTypeReference type, EdmPrimitiveTypeKind primitiveKindFromValue)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (type == null)
		{
			type = EdmCoreModel.Instance.GetPrimitive(primitiveKindFromValue, true);
		}
		else
		{
			EdmPrimitiveTypeKind primitiveKind = ExtensionMethods.PrimitiveDefinition(type).PrimitiveKind;
			if (primitiveKind != primitiveKindFromValue)
			{
				string text = ExtensionMethods.FullName((IEdmTypeReference)(object)type);
				if (text == null)
				{
					throw new ODataException(Strings.EdmValueUtils_IncorrectPrimitiveTypeKindNoTypeName(((object)primitiveKind).ToString(), ((object)primitiveKindFromValue).ToString()));
				}
				throw new ODataException(Strings.EdmValueUtils_IncorrectPrimitiveTypeKind(text, ((object)primitiveKindFromValue).ToString(), ((object)primitiveKind).ToString()));
			}
		}
		return type;
	}
}
