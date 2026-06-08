using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;
using Microsoft.OData.JsonLight;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal static class ODataUriConversionUtils
{
	internal static string ConvertToUriPrimitiveLiteral(object value, ODataVersion version)
	{
		ExceptionUtils.CheckArgumentNotNull(value, "value");
		return LiteralFormatter.ForConstantsWithoutEncoding.Format(value);
	}

	internal static string ConvertToUriEnumLiteral(ODataEnumValue value, ODataVersion version)
	{
		ExceptionUtils.CheckArgumentNotNull(value, "value");
		ExceptionUtils.CheckArgumentNotNull(value.TypeName, "value.TypeName");
		ExceptionUtils.CheckArgumentNotNull(value.Value, "value.Value");
		return string.Format(CultureInfo.InvariantCulture, "{0}'{1}'", new object[2] { value.TypeName, value.Value });
	}

	internal static object ConvertFromCollectionValue(string value, IEdmModel model, IEdmTypeReference typeReference)
	{
		ODataMessageReaderSettings oDataMessageReaderSettings = new ODataMessageReaderSettings();
		oDataMessageReaderSettings.Validations &= ~ValidationKinds.ThrowOnUndeclaredPropertyForNonOpenType;
		using StringReader textReader = new StringReader(value);
		ODataMessageInfo oDataMessageInfo = new ODataMessageInfo();
		oDataMessageInfo.MediaType = new ODataMediaType("application", "json");
		oDataMessageInfo.Model = model;
		oDataMessageInfo.IsResponse = false;
		oDataMessageInfo.IsAsync = false;
		oDataMessageInfo.MessageStream = null;
		ODataMessageInfo messageInfo = oDataMessageInfo;
		using ODataJsonLightInputContext jsonLightInputContext = new ODataJsonLightInputContext(textReader, messageInfo, oDataMessageReaderSettings);
		ODataJsonLightPropertyAndValueDeserializer oDataJsonLightPropertyAndValueDeserializer = new ODataJsonLightPropertyAndValueDeserializer(jsonLightInputContext);
		oDataJsonLightPropertyAndValueDeserializer.JsonReader.Read();
		object result = oDataJsonLightPropertyAndValueDeserializer.ReadNonEntityValue(null, typeReference, null, null, validateNullValue: true, isTopLevelPropertyValue: false, insideComplexValue: false, null);
		oDataJsonLightPropertyAndValueDeserializer.ReadPayloadEnd(isReadingNestedPayload: false);
		return result;
	}

	internal static object VerifyAndCoerceUriPrimitiveLiteral(object primitiveValue, string literalValue, IEdmModel model, IEdmTypeReference expectedTypeReference)
	{
		ExceptionUtils.CheckArgumentNotNull(primitiveValue, "primitiveValue");
		ExceptionUtils.CheckArgumentNotNull(literalValue, "literalValue");
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(expectedTypeReference, "expectedTypeReference");
		if (primitiveValue is ODataNullValue result)
		{
			if (!expectedTypeReference.IsNullable)
			{
				throw new ODataException(Strings.ODataUriUtils_ConvertFromUriLiteralNullOnNonNullableType(ExtensionMethods.FullName(expectedTypeReference)));
			}
			return result;
		}
		IEdmPrimitiveTypeReference val = expectedTypeReference.AsPrimitiveOrNull();
		if (val == null)
		{
			throw new ODataException(Strings.ODataUriUtils_ConvertFromUriLiteralTypeVerificationFailure(ExtensionMethods.FullName(expectedTypeReference), literalValue));
		}
		object obj = CoerceNumericType(primitiveValue, ExtensionMethods.PrimitiveDefinition(val));
		if (obj != null)
		{
			return obj;
		}
		obj = CoerceTemporalType(primitiveValue, ExtensionMethods.PrimitiveDefinition(val));
		if (obj != null)
		{
			return obj;
		}
		Type type = primitiveValue.GetType();
		Type nonNullableType = TypeUtils.GetNonNullableType(EdmLibraryExtensions.GetPrimitiveClrType(val));
		if (PlatformHelper.IsAssignableFrom(nonNullableType, type))
		{
			return primitiveValue;
		}
		throw new ODataException(Strings.ODataUriUtils_ConvertFromUriLiteralTypeVerificationFailure(ExtensionMethods.FullName((IEdmTypeReference)(object)val), literalValue));
	}

	internal static string ConvertToUriEntityLiteral(ODataResource resource, IEdmModel model)
	{
		ExceptionUtils.CheckArgumentNotNull(resource, "resource");
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
		return ConverToJsonLightLiteral(model, delegate(ODataOutputContext context)
		{
			ODataWriter oDataWriter = context.CreateODataUriParameterResourceWriter(null, null);
			oDataWriter.WriteStart(resource);
			oDataWriter.WriteEnd();
		});
	}

	internal static string ConvertToUriEntitiesLiteral(IEnumerable<ODataResource> entries, IEdmModel model)
	{
		ExceptionUtils.CheckArgumentNotNull(entries, "entries");
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
		return ConverToJsonLightLiteral(model, delegate(ODataOutputContext context)
		{
			ODataWriter oDataWriter = context.CreateODataUriParameterResourceSetWriter(null, null);
			oDataWriter.WriteStart(new ODataResourceSet());
			foreach (ODataResource entry in entries)
			{
				oDataWriter.WriteStart(entry);
				oDataWriter.WriteEnd();
			}
			oDataWriter.WriteEnd();
		});
	}

	internal static string ConvertToUriEntityReferenceLiteral(ODataEntityReferenceLink link, IEdmModel model)
	{
		ExceptionUtils.CheckArgumentNotNull(link, "link");
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
		return ConverToJsonLightLiteral(model, delegate(ODataOutputContext context)
		{
			context.WriteEntityReferenceLink(link);
		});
	}

	internal static string ConvertToUriEntityReferencesLiteral(ODataEntityReferenceLinks links, IEdmModel model)
	{
		ExceptionUtils.CheckArgumentNotNull(links, "links");
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
		return ConverToJsonLightLiteral(model, delegate(ODataOutputContext context)
		{
			context.WriteEntityReferenceLinks(links);
		});
	}

	internal static string ConvertToUriCollectionLiteral(ODataCollectionValue collectionValue, IEdmModel model, ODataVersion version)
	{
		ExceptionUtils.CheckArgumentNotNull(collectionValue, "collectionValue");
		ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
		StringBuilder stringBuilder = new StringBuilder();
		using (TextWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			ODataMessageWriterSettings oDataMessageWriterSettings = new ODataMessageWriterSettings();
			oDataMessageWriterSettings.Version = version;
			oDataMessageWriterSettings.Validations = ~ValidationKinds.ThrowOnUndeclaredPropertyForNonOpenType;
			ODataMessageWriterSettings messageWriterSettings = oDataMessageWriterSettings;
			WriteJsonLightLiteral(model, messageWriterSettings, textWriter, delegate(ODataJsonLightValueSerializer serializer)
			{
				serializer.WriteCollectionValue(collectionValue, null, null, isTopLevelProperty: false, isInUri: true, isOpenPropertyType: false);
			});
		}
		return stringBuilder.ToString();
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Centralized method for coercing numeric types in easiest to understand.")]
	internal static object CoerceNumericType(object primitiveValue, IEdmPrimitiveType targetEdmType)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected I4, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected I4, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected I4, but got Unknown
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected I4, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected I4, but got Unknown
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected I4, but got Unknown
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Expected I4, but got Unknown
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Expected I4, but got Unknown
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Invalid comparison between Unknown and I4
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull(primitiveValue, "primitiveValue");
		ExceptionUtils.CheckArgumentNotNull<IEdmPrimitiveType>(targetEdmType, "targetEdmType");
		EdmPrimitiveTypeKind primitiveKind = targetEdmType.PrimitiveKind;
		if (primitiveValue is sbyte)
		{
			EdmPrimitiveTypeKind val = primitiveKind;
			switch (val - 5)
			{
			case 6:
				return primitiveValue;
			case 3:
				return Convert.ToInt16((sbyte)primitiveValue);
			case 4:
				return Convert.ToInt32((sbyte)primitiveValue);
			case 5:
				return Convert.ToInt64((sbyte)primitiveValue);
			case 7:
				return Convert.ToSingle((sbyte)primitiveValue);
			case 1:
				return Convert.ToDouble((sbyte)primitiveValue);
			case 0:
				return Convert.ToDecimal((sbyte)primitiveValue);
			}
		}
		if (primitiveValue is byte)
		{
			EdmPrimitiveTypeKind val2 = primitiveKind;
			switch (val2 - 3)
			{
			case 0:
				return primitiveValue;
			case 5:
				return Convert.ToInt16((byte)primitiveValue);
			case 6:
				return Convert.ToInt32((byte)primitiveValue);
			case 7:
				return Convert.ToInt64((byte)primitiveValue);
			case 9:
				return Convert.ToSingle((byte)primitiveValue);
			case 3:
				return Convert.ToDouble((byte)primitiveValue);
			case 2:
				return Convert.ToDecimal((byte)primitiveValue);
			}
		}
		if (primitiveValue is short)
		{
			EdmPrimitiveTypeKind val3 = primitiveKind;
			switch (val3 - 5)
			{
			case 3:
				return primitiveValue;
			case 4:
				return Convert.ToInt32((short)primitiveValue);
			case 5:
				return Convert.ToInt64((short)primitiveValue);
			case 7:
				return Convert.ToSingle((short)primitiveValue);
			case 1:
				return Convert.ToDouble((short)primitiveValue);
			case 0:
				return Convert.ToDecimal((short)primitiveValue);
			}
		}
		if (primitiveValue is int)
		{
			EdmPrimitiveTypeKind val4 = primitiveKind;
			switch (val4 - 5)
			{
			case 4:
				return primitiveValue;
			case 5:
				return Convert.ToInt64((int)primitiveValue);
			case 7:
				return Convert.ToSingle((int)primitiveValue);
			case 1:
				return Convert.ToDouble((int)primitiveValue);
			case 0:
				return Convert.ToDecimal((int)primitiveValue);
			}
		}
		if (primitiveValue is long)
		{
			EdmPrimitiveTypeKind val5 = primitiveKind;
			switch (val5 - 5)
			{
			case 1:
				return Convert.ToDouble((long)primitiveValue);
			case 0:
				return Convert.ToDecimal((long)primitiveValue);
			}
			switch (val5 - 10)
			{
			case 0:
				return primitiveValue;
			case 2:
				return Convert.ToSingle((long)primitiveValue);
			}
		}
		if (primitiveValue is float)
		{
			EdmPrimitiveTypeKind val6 = primitiveKind;
			switch (val6 - 5)
			{
			case 1:
				return double.Parse(((float)primitiveValue).ToString("R", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
			case 0:
				return Convert.ToDecimal((float)primitiveValue);
			}
			if ((int)val6 == 12)
			{
				return primitiveValue;
			}
		}
		if (primitiveValue is double)
		{
			EdmPrimitiveTypeKind val7 = primitiveKind;
			switch (val7 - 5)
			{
			case 1:
				return primitiveValue;
			case 0:
			{
				if (decimal.TryParse(((double)primitiveValue).ToString("R", CultureInfo.InvariantCulture), out var result))
				{
					return result;
				}
				return Convert.ToDecimal((double)primitiveValue);
			}
			}
		}
		if (primitiveValue is decimal)
		{
			EdmPrimitiveTypeKind val8 = primitiveKind;
			if ((int)val8 == 5)
			{
				return primitiveValue;
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Centralized method for coercing temporal types in easiest to understand.")]
	internal static object CoerceTemporalType(object primitiveValue, IEdmPrimitiveType targetEdmType)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		ExceptionUtils.CheckArgumentNotNull(primitiveValue, "primitiveValue");
		ExceptionUtils.CheckArgumentNotNull<IEdmPrimitiveType>(targetEdmType, "targetEdmType");
		EdmPrimitiveTypeKind primitiveKind = targetEdmType.PrimitiveKind;
		EdmPrimitiveTypeKind val = primitiveKind;
		if ((int)val != 4)
		{
			if ((int)val == 32 && primitiveValue is string text)
			{
				return PlatformHelper.ConvertStringToDate(text);
			}
		}
		else if (primitiveValue is Date val2)
		{
			return new DateTimeOffset(((Date)(ref val2)).Year, ((Date)(ref val2)).Month, ((Date)(ref val2)).Day, 0, 0, 0, new TimeSpan(0L));
		}
		return null;
	}

	private static void WriteJsonLightLiteral(IEdmModel model, ODataMessageWriterSettings messageWriterSettings, TextWriter textWriter, Action<ODataJsonLightValueSerializer> writeValue)
	{
		ODataMessageInfo oDataMessageInfo = new ODataMessageInfo();
		oDataMessageInfo.Model = model;
		oDataMessageInfo.IsAsync = false;
		oDataMessageInfo.IsResponse = false;
		ODataMessageInfo messageInfo = oDataMessageInfo;
		using ODataJsonLightOutputContext outputContext = new ODataJsonLightOutputContext(textWriter, messageInfo, messageWriterSettings);
		ODataJsonLightValueSerializer obj = new ODataJsonLightValueSerializer(outputContext);
		writeValue(obj);
	}

	private static string ConverToJsonLightLiteral(IEdmModel model, Action<ODataOutputContext> writeAction)
	{
		using MemoryStream memoryStream = new MemoryStream();
		ODataMessageWriterSettings oDataMessageWriterSettings = new ODataMessageWriterSettings();
		oDataMessageWriterSettings.Version = ODataVersion.V4;
		oDataMessageWriterSettings.Validations = ~ValidationKinds.ThrowOnUndeclaredPropertyForNonOpenType;
		ODataMessageWriterSettings messageWriterSettings = oDataMessageWriterSettings;
		ODataMediaType mediaType = new ODataMediaType("application", "json");
		ODataMessageInfo oDataMessageInfo = new ODataMessageInfo();
		oDataMessageInfo.MessageStream = memoryStream;
		oDataMessageInfo.Encoding = Encoding.UTF8;
		oDataMessageInfo.IsAsync = false;
		oDataMessageInfo.IsResponse = false;
		oDataMessageInfo.MediaType = mediaType;
		oDataMessageInfo.Model = model;
		ODataMessageInfo messageInfo = oDataMessageInfo;
		using ODataJsonLightOutputContext obj = new ODataJsonLightOutputContext(messageInfo, messageWriterSettings);
		writeAction(obj);
		memoryStream.Position = 0L;
		return new StreamReader(memoryStream).ReadToEnd();
	}
}
