using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.OData.Edm;
using Microsoft.Spatial;

namespace Microsoft.OData.Evaluation;

internal abstract class LiteralFormatter
{
	private static class SharedUtils
	{
		internal static InvalidOperationException CreateExceptionForUnconvertableType(object value)
		{
			return new ODataException(Strings.ODataUriUtils_ConvertToUriLiteralUnsupportedType(value.GetType().ToString()));
		}

		internal static bool TryConvertToStandardType(object value, out object converted)
		{
			if (TryGetByteArrayFromBinary(value, out var array))
			{
				converted = array;
				return true;
			}
			converted = null;
			return false;
		}

		internal static string AppendDecimalMarkerToDouble(string input)
		{
			IEnumerable<char> source = input.ToCharArray();
			if (input[0] == '-')
			{
				source = source.Skip(1);
			}
			if (source.All(char.IsDigit))
			{
				return input + ".0";
			}
			return input;
		}

		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "Method is compiled into 3 assemblies, and the parameter is used in 2 of them.")]
		private static bool TryGetByteArrayFromBinary(object value, out byte[] array)
		{
			array = null;
			return false;
		}
	}

	private sealed class DefaultLiteralFormatter : LiteralFormatter
	{
		private readonly bool disableUrlEncoding;

		internal DefaultLiteralFormatter()
			: this(disableUrlEncoding: false)
		{
		}

		internal DefaultLiteralFormatter(bool disableUrlEncoding)
		{
			this.disableUrlEncoding = disableUrlEncoding;
		}

		internal override string Format(object value)
		{
			if (SharedUtils.TryConvertToStandardType(value, out var converted))
			{
				value = converted;
			}
			return FormatLiteralWithTypePrefix(value);
		}

		protected override string EscapeResultForUri(string result)
		{
			if (!disableUrlEncoding)
			{
				result = base.EscapeResultForUri(result);
			}
			return result;
		}

		private string FormatLiteralWithTypePrefix(object value)
		{
			if (value is ODataEnumValue oDataEnumValue)
			{
				if (string.IsNullOrEmpty(oDataEnumValue.TypeName))
				{
					throw new ODataException("Type name should not be null or empty when serializing an Enum value for URI key.");
				}
				return oDataEnumValue.TypeName + "'" + FormatAndEscapeLiteral(oDataEnumValue.Value) + "'";
			}
			string text = FormatAndEscapeLiteral(value);
			if (value is byte[])
			{
				return "binary'" + text + "'";
			}
			if (value is Geography)
			{
				return "geography'" + text + "'";
			}
			if (value is Geometry)
			{
				return "geometry'" + text + "'";
			}
			if (value is TimeSpan)
			{
				return "duration'" + text + "'";
			}
			if (value is string)
			{
				return "'" + text + "'";
			}
			return text;
		}
	}

	private sealed class KeysAsSegmentsLiteralFormatter : LiteralFormatter
	{
		internal KeysAsSegmentsLiteralFormatter()
		{
		}

		internal override string Format(object value)
		{
			if (SharedUtils.TryConvertToStandardType(value, out var converted))
			{
				value = converted;
			}
			if (value is string stringValue)
			{
				value = EscapeLeadingDollarSign(stringValue);
			}
			return FormatAndEscapeLiteral(value);
		}

		private static string EscapeLeadingDollarSign(string stringValue)
		{
			if (stringValue.Length > 0 && stringValue[0] == '$')
			{
				stringValue = '$' + stringValue;
			}
			return stringValue;
		}
	}

	private static readonly LiteralFormatter DefaultInstance = new DefaultLiteralFormatter();

	private static readonly LiteralFormatter DefaultInstanceWithoutEncoding = new DefaultLiteralFormatter(disableUrlEncoding: true);

	private static readonly LiteralFormatter KeyAsSegmentInstance = new KeysAsSegmentsLiteralFormatter();

	internal static LiteralFormatter ForConstants => DefaultInstance;

	internal static LiteralFormatter ForConstantsWithoutEncoding => DefaultInstanceWithoutEncoding;

	internal static LiteralFormatter ForKeys(bool keysAsSegment)
	{
		if (!keysAsSegment)
		{
			return DefaultInstance;
		}
		return KeyAsSegmentInstance;
	}

	internal abstract string Format(object value);

	[SuppressMessage("DataWeb.Usage", "AC0018:SystemUriEscapeDataStringRule", Justification = "Values are correctly being escaped before the literal delimiters are added.")]
	protected virtual string EscapeResultForUri(string result)
	{
		return Uri.EscapeDataString(result);
	}

	[SuppressMessage("DataWeb.Usage", "AC0018:SystemUriEscapeDataStringRule", Justification = "Usage is in Debug.Assert only")]
	private static string ConvertByteArrayToKeyString(byte[] byteArray)
	{
		return Convert.ToBase64String(byteArray, 0, byteArray.Length);
	}

	private static string FormatRawLiteral(object value)
	{
		if (value is string result)
		{
			return result;
		}
		if (value is bool)
		{
			return XmlConvert.ToString((bool)value);
		}
		if (value is byte)
		{
			return XmlConvert.ToString((short)(byte)value);
		}
		if (value is decimal)
		{
			return XmlConvert.ToString((decimal)value);
		}
		if (value is double)
		{
			string input = XmlConvert.ToString((double)value);
			return SharedUtils.AppendDecimalMarkerToDouble(input);
		}
		if (value is Guid)
		{
			return value.ToString();
		}
		if (value is short)
		{
			return XmlConvert.ToString((short)value);
		}
		if (value is int)
		{
			return XmlConvert.ToString((int)value);
		}
		if (value is long)
		{
			return XmlConvert.ToString((long)value);
		}
		if (value is sbyte)
		{
			return XmlConvert.ToString((sbyte)value);
		}
		if (value is float)
		{
			return XmlConvert.ToString((float)value);
		}
		if (value is byte[] byteArray)
		{
			return ConvertByteArrayToKeyString(byteArray);
		}
		if (value is Date)
		{
			return value.ToString();
		}
		if (value is DateTimeOffset)
		{
			return XmlConvert.ToString((DateTimeOffset)value);
		}
		if (value is TimeOfDay)
		{
			return value.ToString();
		}
		if (value is TimeSpan)
		{
			return EdmValueWriter.DurationAsXml((TimeSpan)value);
		}
		Geography val = (Geography)((value is Geography) ? value : null);
		if (val != null)
		{
			return FormatterExtensions.Write((SpatialFormatter<TextReader, TextWriter>)(object)WellKnownTextSqlFormatter.Create(true), (ISpatial)(object)val);
		}
		Geometry val2 = (Geometry)((value is Geometry) ? value : null);
		if (val2 != null)
		{
			return FormatterExtensions.Write((SpatialFormatter<TextReader, TextWriter>)(object)WellKnownTextSqlFormatter.Create(true), (ISpatial)(object)val2);
		}
		throw SharedUtils.CreateExceptionForUnconvertableType(value);
	}

	private string FormatAndEscapeLiteral(object value)
	{
		string text = FormatRawLiteral(value);
		if (value is string)
		{
			text = text.Replace("'", "''");
		}
		return EscapeResultForUri(text);
	}
}
