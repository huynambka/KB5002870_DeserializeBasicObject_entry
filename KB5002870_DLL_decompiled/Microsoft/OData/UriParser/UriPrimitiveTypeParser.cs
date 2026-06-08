using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;
using Microsoft.Spatial;

namespace Microsoft.OData.UriParser;

internal sealed class UriPrimitiveTypeParser : IUriLiteralParser
{
	private static UriPrimitiveTypeParser singleInstance = new UriPrimitiveTypeParser();

	public static UriPrimitiveTypeParser Instance => singleInstance;

	private UriPrimitiveTypeParser()
	{
	}

	public object ParseUriStringToType(string text, IEdmTypeReference targetType, out UriLiteralParsingException parsingException)
	{
		if (TryUriStringToPrimitive(text, targetType, out var targetValue, out parsingException))
		{
			return targetValue;
		}
		return null;
	}

	internal bool TryParseUriStringToType(string text, IEdmTypeReference targetType, out object targetValue, out UriLiteralParsingException parsingException)
	{
		return TryUriStringToPrimitive(text, targetType, out targetValue, out parsingException);
	}

	[SuppressMessage("DataWeb.Usage", "AC0014:DoNotHandleProhibitedExceptionsRule", Justification = "We're calling this correctly")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Complexity is not too high; handling all the cases in one method is preferable to refactoring.")]
	private bool TryUriStringToPrimitive(string text, IEdmTypeReference targetType, out object targetValue, out UriLiteralParsingException exception)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and I4
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Invalid comparison between Unknown and I4
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Invalid comparison between Unknown and I4
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Invalid comparison between Unknown and I4
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Invalid comparison between Unknown and I4
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Invalid comparison between Unknown and I4
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected I4, but got Unknown
		exception = null;
		try
		{
			if (targetType.IsNullable && text == "null")
			{
				targetValue = null;
				return true;
			}
			IEdmPrimitiveTypeReference val = targetType.AsPrimitiveOrNull();
			if (val == null)
			{
				targetValue = null;
				return false;
			}
			EdmPrimitiveTypeKind val2 = ExtensionMethods.PrimitiveKind(val);
			byte[] targetValue2;
			bool flag = TryUriStringToByteArray(text, out targetValue2);
			if ((int)val2 == 1)
			{
				targetValue = targetValue2;
				return flag;
			}
			if (flag)
			{
				string text2 = Encoding.UTF8.GetString(targetValue2, 0, targetValue2.Length);
				return TryUriStringToPrimitive(text2, targetType, out targetValue);
			}
			if ((int)val2 == 7)
			{
				Guid targetValue3;
				bool result = UriUtils.TryUriStringToGuid(text, out targetValue3);
				targetValue = targetValue3;
				return result;
			}
			if ((int)val2 == 32)
			{
				Date targetValue4;
				bool result2 = UriUtils.TryUriStringToDate(text, out targetValue4);
				targetValue = targetValue4;
				return result2;
			}
			if ((int)val2 == 4)
			{
				DateTimeOffset targetValue5;
				bool result3 = UriUtils.ConvertUriStringToDateTimeOffset(text, out targetValue5);
				targetValue = targetValue5;
				return result3;
			}
			if ((int)val2 == 15)
			{
				TimeSpan targetValue6;
				bool result4 = TryUriStringToDuration(text, out targetValue6);
				targetValue = targetValue6;
				return result4;
			}
			if ((int)val2 == 16)
			{
				Geography targetValue7;
				bool result5 = TryUriStringToGeography(text, out targetValue7, out exception);
				targetValue = targetValue7;
				return result5;
			}
			if ((int)val2 == 24)
			{
				Geometry targetValue8;
				bool result6 = TryUriStringToGeometry(text, out targetValue8, out exception);
				targetValue = targetValue8;
				return result6;
			}
			if ((int)val2 == 33)
			{
				TimeOfDay targetValue9;
				bool result7 = UriUtils.TryUriStringToTimeOfDay(text, out targetValue9);
				targetValue = targetValue9;
				return result7;
			}
			bool flag2 = (int)val2 == 13;
			if (flag2 != UriParserHelper.IsUriValueQuoted(text))
			{
				targetValue = null;
				return false;
			}
			if (flag2)
			{
				text = UriParserHelper.RemoveQuotes(text);
			}
			try
			{
				EdmPrimitiveTypeKind val3 = val2;
				switch (val3 - 2)
				{
				case 11:
					targetValue = text;
					break;
				case 0:
					targetValue = XmlConvert.ToBoolean(text);
					break;
				case 1:
					targetValue = XmlConvert.ToByte(text);
					break;
				case 9:
					targetValue = XmlConvert.ToSByte(text);
					break;
				case 6:
					targetValue = XmlConvert.ToInt16(text);
					break;
				case 7:
					targetValue = XmlConvert.ToInt32(text);
					break;
				case 8:
					UriParserHelper.TryRemoveLiteralSuffix("L", ref text);
					targetValue = XmlConvert.ToInt64(text);
					break;
				case 10:
					UriParserHelper.TryRemoveLiteralSuffix("f", ref text);
					targetValue = XmlConvert.ToSingle(text);
					break;
				case 4:
					UriParserHelper.TryRemoveLiteralSuffix("D", ref text);
					targetValue = XmlConvert.ToDouble(text);
					break;
				case 3:
					UriParserHelper.TryRemoveLiteralSuffix("M", ref text);
					try
					{
						targetValue = XmlConvert.ToDecimal(text);
					}
					catch (FormatException)
					{
						if (decimal.TryParse(text, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out var result8))
						{
							targetValue = result8;
							break;
						}
						targetValue = 0m;
						return false;
					}
					break;
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.UriPrimitiveTypeParser_TryUriStringToPrimitive));
				}
				return true;
			}
			catch (FormatException)
			{
				targetValue = null;
				return false;
			}
			catch (OverflowException)
			{
				targetValue = null;
				return false;
			}
		}
		catch (Exception ex4)
		{
			exception = new UriLiteralParsingException(string.Format(CultureInfo.InvariantCulture, Strings.UriPrimitiveTypeParsers_FailedToParseTextToPrimitiveValue(text, targetType), new object[1] { ex4 }));
			targetValue = null;
			return false;
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Complexity is not too high; handling all the cases in one method is preferable to refactoring.")]
	private bool TryUriStringToPrimitive(string text, IEdmTypeReference targetType, out object targetValue)
	{
		UriLiteralParsingException exception;
		return TryUriStringToPrimitive(text, targetType, out targetValue, out exception);
	}

	private static bool TryUriStringToByteArray(string text, out byte[] targetValue)
	{
		if (!UriParserHelper.TryRemoveLiteralPrefix("binary", ref text))
		{
			targetValue = null;
			return false;
		}
		if (!UriParserHelper.TryRemoveQuotes(ref text))
		{
			targetValue = null;
			return false;
		}
		try
		{
			targetValue = Convert.FromBase64String(text);
		}
		catch (FormatException)
		{
			targetValue = null;
			return false;
		}
		return true;
	}

	private static bool TryUriStringToDuration(string text, out TimeSpan targetValue)
	{
		if (!UriParserHelper.TryRemoveLiteralPrefix("duration", ref text))
		{
			targetValue = default(TimeSpan);
			return false;
		}
		if (!UriParserHelper.TryRemoveQuotes(ref text))
		{
			targetValue = default(TimeSpan);
			return false;
		}
		try
		{
			targetValue = EdmValueParser.ParseDuration(text);
			return true;
		}
		catch (FormatException)
		{
			targetValue = default(TimeSpan);
			return false;
		}
	}

	private static bool TryUriStringToGeography(string text, out Geography targetValue, out UriLiteralParsingException parsingException)
	{
		//IL_0031: Expected O, but got Unknown
		parsingException = null;
		if (!UriParserHelper.TryRemoveLiteralPrefix("geography", ref text))
		{
			targetValue = null;
			return false;
		}
		if (!UriParserHelper.TryRemoveQuotes(ref text))
		{
			targetValue = null;
			return false;
		}
		try
		{
			targetValue = LiteralUtils.ParseGeography(text);
			return true;
		}
		catch (ParseErrorException ex)
		{
			ParseErrorException ex2 = ex;
			targetValue = null;
			parsingException = new UriLiteralParsingException(((Exception)(object)ex2).Message);
			return false;
		}
	}

	private static bool TryUriStringToGeometry(string text, out Geometry targetValue, out UriLiteralParsingException parsingFailureReasonException)
	{
		//IL_0031: Expected O, but got Unknown
		parsingFailureReasonException = null;
		if (!UriParserHelper.TryRemoveLiteralPrefix("geometry", ref text))
		{
			targetValue = null;
			return false;
		}
		if (!UriParserHelper.TryRemoveQuotes(ref text))
		{
			targetValue = null;
			return false;
		}
		try
		{
			targetValue = LiteralUtils.ParseGeometry(text);
			return true;
		}
		catch (ParseErrorException ex)
		{
			ParseErrorException ex2 = ex;
			targetValue = null;
			parsingFailureReasonException = new UriLiteralParsingException(((Exception)(object)ex2).Message);
			return false;
		}
	}
}
