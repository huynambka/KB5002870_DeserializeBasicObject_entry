using Microsoft.OData.Edm;

namespace Microsoft.OData.Json;

internal static class JsonSharedUtils
{
	internal static bool IsDoubleValueSerializedAsString(double value)
	{
		if (!double.IsInfinity(value))
		{
			return double.IsNaN(value);
		}
		return true;
	}

	internal static bool ValueTypeMatchesJsonType(ODataPrimitiveValue primitiveValue, IEdmPrimitiveTypeReference valueTypeReference)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return ValueTypeMatchesJsonType(primitiveValue, ExtensionMethods.PrimitiveKind(valueTypeReference));
	}

	internal static bool ValueTypeMatchesJsonType(ODataPrimitiveValue primitiveValue, EdmPrimitiveTypeKind primitiveTypeKind)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)primitiveTypeKind <= 6)
		{
			if ((int)primitiveTypeKind == 2)
			{
				goto IL_001a;
			}
			if ((int)primitiveTypeKind == 6)
			{
				double value = (double)primitiveValue.Value;
				return !IsDoubleValueSerializedAsString(value);
			}
		}
		else if ((int)primitiveTypeKind == 9 || (int)primitiveTypeKind == 13)
		{
			goto IL_001a;
		}
		return false;
		IL_001a:
		return true;
	}
}
