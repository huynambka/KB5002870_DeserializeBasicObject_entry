using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.OData.Edm;

namespace Microsoft.OData.Json;

internal static class JsonValueUtils
{
	internal static readonly string ODataJsonPositiveInfinitySymbol;

	internal static readonly string ODataJsonNegativeInfinitySymbol;

	internal static readonly NumberFormatInfo ODataNumberFormatInfo;

	private static readonly long JsonDateTimeMinTimeTicks;

	private static readonly char[] DoubleIndicatingCharacters;

	private static readonly string[] SpecialCharToEscapedStringMap;

	static JsonValueUtils()
	{
		ODataJsonPositiveInfinitySymbol = "INF";
		ODataJsonNegativeInfinitySymbol = "-INF";
		JsonDateTimeMinTimeTicks = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks;
		DoubleIndicatingCharacters = new char[3] { '.', 'e', 'E' };
		SpecialCharToEscapedStringMap = CreateSpecialCharToEscapedStringMap();
		ODataNumberFormatInfo = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
		ODataNumberFormatInfo.PositiveInfinitySymbol = ODataJsonPositiveInfinitySymbol;
		ODataNumberFormatInfo.NegativeInfinitySymbol = ODataJsonNegativeInfinitySymbol;
	}

	internal static void WriteValue(TextWriter writer, bool value)
	{
		writer.Write(value ? "true" : "false");
	}

	internal static void WriteValue(TextWriter writer, int value)
	{
		writer.Write(value.ToString(CultureInfo.InvariantCulture));
	}

	internal static void WriteValue(TextWriter writer, float value)
	{
		if (float.IsInfinity(value) || float.IsNaN(value))
		{
			WriteQuoted(writer, value.ToString(ODataNumberFormatInfo));
		}
		else
		{
			writer.Write(XmlConvert.ToString(value));
		}
	}

	internal static void WriteValue(TextWriter writer, short value)
	{
		writer.Write(value.ToString(CultureInfo.InvariantCulture));
	}

	internal static void WriteValue(TextWriter writer, long value)
	{
		writer.Write(value.ToString(CultureInfo.InvariantCulture));
	}

	internal static void WriteValue(TextWriter writer, double value)
	{
		if (JsonSharedUtils.IsDoubleValueSerializedAsString(value))
		{
			WriteQuoted(writer, value.ToString(ODataNumberFormatInfo));
			return;
		}
		string text = XmlConvert.ToString(value);
		writer.Write(text);
		if (text.IndexOfAny(DoubleIndicatingCharacters) < 0)
		{
			writer.Write(".0");
		}
	}

	internal static void WriteValue(TextWriter writer, Guid value)
	{
		WriteQuoted(writer, value.ToString());
	}

	internal static void WriteValue(TextWriter writer, decimal value)
	{
		writer.Write(value.ToString(CultureInfo.InvariantCulture));
	}

	[SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "Microsoft.OData.Json.JsonValueUtils.WriteQuoted(System.IO.TextWriter,System.String)", Justification = "Constant defined by the JSON spec.")]
	internal static void WriteValue(TextWriter writer, DateTimeOffset value, ODataJsonDateTimeFormat dateTimeFormat)
	{
		int num = (int)value.Offset.TotalMinutes;
		switch (dateTimeFormat)
		{
		case ODataJsonDateTimeFormat.ISO8601DateTime:
		{
			string text2 = XmlConvert.ToString(value);
			WriteQuoted(writer, text2);
			break;
		}
		case ODataJsonDateTimeFormat.ODataDateTime:
		{
			string text = string.Format(CultureInfo.InvariantCulture, "\\/Date({0}{1}{2:D4})\\/", new object[3]
			{
				DateTimeTicksToJsonTicks(value.Ticks),
				(num >= 0) ? "+" : string.Empty,
				num
			});
			WriteQuoted(writer, text);
			break;
		}
		}
	}

	internal static void WriteValue(TextWriter writer, TimeSpan value)
	{
		WriteQuoted(writer, EdmValueWriter.DurationAsXml(value));
	}

	internal unsafe static void WriteValue(TextWriter writer, TimeOfDay value)
	{
		WriteQuoted(writer, ((object)(*(TimeOfDay*)(&value))/*cast due to .constrained prefix*/).ToString());
	}

	internal unsafe static void WriteValue(TextWriter writer, Date value)
	{
		WriteQuoted(writer, ((object)(*(Date*)(&value))/*cast due to .constrained prefix*/).ToString());
	}

	internal static void WriteValue(TextWriter writer, byte value)
	{
		writer.Write(value.ToString(CultureInfo.InvariantCulture));
	}

	internal static void WriteValue(TextWriter writer, sbyte value)
	{
		writer.Write(value.ToString(CultureInfo.InvariantCulture));
	}

	internal static void WriteValue(TextWriter writer, string value)
	{
		if (value == null)
		{
			writer.Write("null");
		}
		else
		{
			WriteEscapedJsonString(writer, value);
		}
	}

	internal static void WriteValue(TextWriter writer, byte[] value)
	{
		if (value == null)
		{
			writer.Write("null");
			return;
		}
		writer.Write('"');
		writer.Write(Convert.ToBase64String(value));
		writer.Write('"');
	}

	internal static void WriteEscapedJsonString(TextWriter writer, string inputString)
	{
		writer.Write('"');
		int num = 0;
		int length = inputString.Length;
		int num2;
		for (int i = 0; i < length; i++)
		{
			char c = inputString[i];
			if (SpecialCharToEscapedStringMap[(uint)c] != null)
			{
				num2 = i - num;
				if (num2 > 0)
				{
					writer.Write(inputString.Substring(num, num2));
				}
				writer.Write(SpecialCharToEscapedStringMap[(uint)c]);
				num = i + 1;
			}
		}
		num2 = length - num;
		if (num2 > 0)
		{
			writer.Write(inputString.Substring(num, num2));
		}
		writer.Write('"');
	}

	internal static long JsonTicksToDateTimeTicks(long ticks)
	{
		return ticks * 10000 + JsonDateTimeMinTimeTicks;
	}

	private static void WriteQuoted(TextWriter writer, string text)
	{
		writer.Write('"');
		writer.Write(text);
		writer.Write('"');
	}

	private static long DateTimeTicksToJsonTicks(long ticks)
	{
		return (ticks - JsonDateTimeMinTimeTicks) / 10000;
	}

	private static string[] CreateSpecialCharToEscapedStringMap()
	{
		string[] array = new string[65536];
		for (int i = 0; i <= 65535; i++)
		{
			if (i < 32 || i > 127)
			{
				array[i] = string.Format(CultureInfo.InvariantCulture, "\\u{0:x4}", new object[1] { i });
			}
			else
			{
				array[i] = null;
			}
		}
		array[13] = "\\r";
		array[9] = "\\t";
		array[34] = "\\\"";
		array[92] = "\\\\";
		array[10] = "\\n";
		array[8] = "\\b";
		array[12] = "\\f";
		return array;
	}
}
