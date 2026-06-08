using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.JsonLight;

internal static class ODataJsonLightReaderUtils
{
	[Flags]
	internal enum ErrorPropertyBitMask
	{
		None = 0,
		Error = 1,
		Code = 2,
		Message = 4,
		MessageValue = 0x10,
		InnerError = 0x20,
		TypeName = 0x40,
		StackTrace = 0x80,
		Target = 0x100,
		Details = 0x200
	}

	internal static bool ErrorPropertyNotFound(ref ErrorPropertyBitMask propertiesFoundBitField, ErrorPropertyBitMask propertyFoundBitMask)
	{
		if ((propertiesFoundBitField & propertyFoundBitMask) == propertyFoundBitMask)
		{
			return false;
		}
		propertiesFoundBitField |= propertyFoundBitMask;
		return true;
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	internal static object ConvertValue(object value, IEdmPrimitiveTypeReference primitiveTypeReference, ODataMessageReaderSettings messageReaderSettings, bool validateNullValue, string propertyName, ODataPayloadValueConverter converter)
	{
		if (value == null)
		{
			messageReaderSettings.Validator.ValidateNullValue((IEdmTypeReference)(object)primitiveTypeReference, validateNullValue, propertyName, null);
			return null;
		}
		value = converter.ConvertFromPayloadValue(value, (IEdmTypeReference)(object)primitiveTypeReference);
		return value;
	}

	internal static void EnsureInstance<T>(ref T instance) where T : class, new()
	{
		if (instance == null)
		{
			instance = new T();
		}
	}

	internal static bool IsODataAnnotationName(string propertyName)
	{
		return propertyName.StartsWith("odata.", StringComparison.Ordinal);
	}

	internal static bool IsAnnotationProperty(string propertyName)
	{
		return propertyName.IndexOf('.') >= 0;
	}

	internal static void ValidateAnnotationValue(object propertyValue, string annotationName)
	{
		if (propertyValue == null)
		{
			throw new ODataException(Strings.ODataJsonLightReaderUtils_AnnotationWithNullValue(annotationName));
		}
	}

	internal static string GetPayloadTypeName(object payloadItem)
	{
		if (payloadItem == null)
		{
			return null;
		}
		if (payloadItem is bool)
		{
			return "Edm.Boolean";
		}
		if (payloadItem is string)
		{
			return "Edm.String";
		}
		if (payloadItem is int)
		{
			return "Edm.Int32";
		}
		if (payloadItem is double)
		{
			return "Edm.Double";
		}
		if (payloadItem is ODataCollectionValue oDataCollectionValue)
		{
			return EdmLibraryExtensions.GetCollectionTypeFullName(oDataCollectionValue.TypeName);
		}
		if (payloadItem is ODataResource oDataResource)
		{
			return oDataResource.TypeName;
		}
		throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightReader_ReadResourceStart));
	}
}
