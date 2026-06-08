using System;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal static class ODataRawValueUtils
{
	private static readonly char[] XmlWhitespaceChars = new char[4] { ' ', '\t', '\n', '\r' };

	internal static bool TryConvertPrimitiveToString(object value, out string result)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		if (value is bool)
		{
			result = ODataRawValueConverter.ToString((bool)value);
			return true;
		}
		if (value is byte)
		{
			result = ODataRawValueConverter.ToString((byte)value);
			return true;
		}
		if (value is decimal)
		{
			result = ODataRawValueConverter.ToString((decimal)value);
			return true;
		}
		if (value is double)
		{
			result = ODataRawValueConverter.ToString((double)value);
			return true;
		}
		if (value is short)
		{
			result = ODataRawValueConverter.ToString((short)value);
			return true;
		}
		if (value is int)
		{
			result = ODataRawValueConverter.ToString((int)value);
			return true;
		}
		if (value is long)
		{
			result = ODataRawValueConverter.ToString((long)value);
			return true;
		}
		if (value is sbyte)
		{
			result = ODataRawValueConverter.ToString((sbyte)value);
			return true;
		}
		if (value is string text)
		{
			result = text;
			return true;
		}
		if (value is float)
		{
			result = ODataRawValueConverter.ToString((float)value);
			return true;
		}
		if (value is byte[] array)
		{
			result = ODataRawValueConverter.ToString(array);
			return true;
		}
		if (value is DateTimeOffset)
		{
			result = ODataRawValueConverter.ToString((DateTimeOffset)value);
			return true;
		}
		if (value is Guid)
		{
			result = ODataRawValueConverter.ToString((Guid)value);
			return true;
		}
		if (value is TimeSpan)
		{
			result = ODataRawValueConverter.ToString((TimeSpan)value);
			return true;
		}
		if (value is Date)
		{
			result = ODataRawValueConverter.ToString((Date)value);
			return true;
		}
		if (value is TimeOfDay)
		{
			result = ODataRawValueConverter.ToString((TimeOfDay)value);
			return true;
		}
		result = null;
		return false;
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	internal static object ConvertStringToPrimitive(string text, IEdmPrimitiveTypeReference targetTypeReference)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected I4, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			EdmPrimitiveTypeKind val = ExtensionMethods.PrimitiveKind(targetTypeReference);
			EdmPrimitiveTypeKind val2 = val;
			return (int)val2 switch
			{
				1 => Convert.FromBase64String(text), 
				2 => ConvertXmlBooleanValue(text), 
				3 => XmlConvert.ToByte(text), 
				4 => PlatformHelper.ConvertStringToDateTimeOffset(text), 
				5 => XmlConvert.ToDecimal(text), 
				6 => XmlConvert.ToDouble(text), 
				7 => new Guid(text), 
				8 => XmlConvert.ToInt16(text), 
				9 => XmlConvert.ToInt32(text), 
				10 => XmlConvert.ToInt64(text), 
				11 => XmlConvert.ToSByte(text), 
				12 => XmlConvert.ToSingle(text), 
				13 => text, 
				15 => EdmValueParser.ParseDuration(text), 
				32 => PlatformHelper.ConvertStringToDate(text), 
				33 => PlatformHelper.ConvertStringToTimeOfDay(text), 
				_ => throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataRawValueUtils_ConvertStringToPrimitive)), 
			};
		}
		catch (Exception ex)
		{
			if (!ExceptionUtils.IsCatchableExceptionType(ex))
			{
				throw;
			}
			throw ReaderValidationUtils.GetPrimitiveTypeConversionException(targetTypeReference, ex, text);
		}
	}

	private static bool ConvertXmlBooleanValue(string text)
	{
		text = text.Trim(XmlWhitespaceChars);
		switch (text)
		{
		case "true":
		case "True":
		case "1":
			return true;
		case "false":
		case "False":
		case "0":
			return false;
		default:
			return XmlConvert.ToBoolean(text);
		}
	}
}
