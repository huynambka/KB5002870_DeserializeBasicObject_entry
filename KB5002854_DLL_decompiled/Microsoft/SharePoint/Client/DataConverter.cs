using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Utilities.Mime;

namespace Microsoft.SharePoint.Client;

public static class DataConverter
{
	private static string MinDoubleValueAsString = double.MinValue.ToString(CultureInfo.InvariantCulture);

	private static string MaxDoubleValueAsString = double.MaxValue.ToString(CultureInfo.InvariantCulture);

	private static WellknownTypeBehavior GetWellKnownTypeBehavior(Type type)
	{
		if (typeof(Stream).IsAssignableFrom(type))
		{
			type = typeof(Stream);
		}
		if (WellknownTypeBehavior.s_wellknownTypeBehaviors.TryGetValue(type, out var value))
		{
			return value;
		}
		return null;
	}

	public static bool ToBoolean(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return false;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return false;
		}
		return Utility.IsBooleanValueTrue(node.InnerText);
	}

	public static void WriteBoolean(JsonWriter writer, bool b, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(b);
	}

	public static void WriteBoolean(JsonWriter writer, bool? b, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (b.HasValue)
		{
			writer.WriteValue(b == true);
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_Boolean(XmlNode node, ProxyContext proxyContext)
	{
		return ToBoolean(node, proxyContext);
	}

	internal static void WriteObject_Boolean(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteBoolean(writer, (bool)obj, proxyContext);
	}

	public static char ToChar(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return '\0';
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToChar(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return '\0';
		}
		return node.InnerText[0];
	}

	public static void WriteChar(JsonWriter writer, char ch, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(ch);
	}

	public static void WriteChar(JsonWriter writer, char? ch, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (ch.HasValue)
		{
			writer.WriteValue(ch.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_Char(XmlNode node, ProxyContext proxyContext)
	{
		return ToChar(node, proxyContext);
	}

	internal static void WriteObject_Char(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteChar(writer, (char)obj, proxyContext);
	}

	public static byte ToByte(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return 0;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToByte(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return 0;
		}
		return byte.Parse(node.InnerText, CultureInfo.InvariantCulture);
	}

	public static void WriteByte(JsonWriter writer, byte b, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue((int)b);
	}

	public static void WriteByte(JsonWriter writer, byte? b, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (b.HasValue)
		{
			writer.WriteValue((int)b.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_Byte(XmlNode node, ProxyContext proxyContext)
	{
		return ToByte(node, proxyContext);
	}

	internal static void WriteObject_Byte(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteByte(writer, (byte)obj, proxyContext);
	}

	public static sbyte ToSByte(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return 0;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToSByte(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return 0;
		}
		return sbyte.Parse(node.InnerText, CultureInfo.InvariantCulture);
	}

	public static void WriteSByte(JsonWriter writer, sbyte b, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(b);
	}

	public static void WriteSByte(JsonWriter writer, sbyte? b, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (b.HasValue)
		{
			writer.WriteValue(b.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_SByte(XmlNode node, ProxyContext proxyContext)
	{
		return ToSByte(node, proxyContext);
	}

	internal static void WriteObject_SByte(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteSByte(writer, (sbyte)obj, proxyContext);
	}

	public static short ToInt16(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return 0;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToInt16(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return 0;
		}
		return short.Parse(node.InnerText, CultureInfo.InvariantCulture);
	}

	public static void WriteInt16(JsonWriter writer, short value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	public static void WriteInt16(JsonWriter writer, short? value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value.HasValue)
		{
			writer.WriteValue(value.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_Int16(XmlNode node, ProxyContext proxyContext)
	{
		return ToInt16(node, proxyContext);
	}

	internal static void WriteObject_Int16(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteInt16(writer, (short)obj, proxyContext);
	}

	public static ushort ToUInt16(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return 0;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToUInt16(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return 0;
		}
		return ushort.Parse(node.InnerText, CultureInfo.InvariantCulture);
	}

	public static void WriteUInt16(JsonWriter writer, ushort value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	public static void WriteUInt16(JsonWriter writer, ushort? value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value.HasValue)
		{
			writer.WriteValue(value.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_UInt16(XmlNode node, ProxyContext proxyContext)
	{
		return ToUInt16(node, proxyContext);
	}

	internal static void WriteObject_UInt16(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteUInt16(writer, (ushort)obj, proxyContext);
	}

	public static int ToInt32(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return 0;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return 0;
		}
		return int.Parse(node.InnerText, CultureInfo.InvariantCulture);
	}

	public static void WriteInt32(JsonWriter writer, int value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	public static void WriteInt32(JsonWriter writer, int? value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value.HasValue)
		{
			writer.WriteValue(value.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_Int32(XmlNode node, ProxyContext proxyContext)
	{
		return ToInt32(node, proxyContext);
	}

	internal static void WriteObject_Int32(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteInt32(writer, (int)obj, proxyContext);
	}

	public static uint ToUInt32(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return 0u;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return 0u;
		}
		return uint.Parse(node.InnerText, CultureInfo.InvariantCulture);
	}

	public static void WriteUInt32(JsonWriter writer, uint value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	public static void WriteUInt32(JsonWriter writer, uint? value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value.HasValue)
		{
			writer.WriteValue(value.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_UInt32(XmlNode node, ProxyContext proxyContext)
	{
		return ToUInt32(node, proxyContext);
	}

	internal static void WriteObject_UInt32(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteUInt32(writer, (uint)obj, proxyContext);
	}

	public static long ToInt64(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return 0L;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToInt64(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return 0L;
		}
		return long.Parse(node.InnerText, CultureInfo.InvariantCulture);
	}

	public static void WriteInt64(JsonWriter writer, long value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	public static void WriteInt64(JsonWriter writer, long? value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value.HasValue)
		{
			writer.WriteValue(value.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_Int64(XmlNode node, ProxyContext proxyContext)
	{
		return ToInt64(node, proxyContext);
	}

	internal static void WriteAsJson_Int64(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		writer.WriteValue((long)obj);
	}

	public static ulong ToUInt64(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return 0uL;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return 0uL;
		}
		return ulong.Parse(node.InnerText, CultureInfo.InvariantCulture);
	}

	public static void WriteUInt64(JsonWriter writer, ulong value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	public static void WriteUInt64(JsonWriter writer, ulong? value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value.HasValue)
		{
			writer.WriteValue(value.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_UInt64(XmlNode node, ProxyContext proxyContext)
	{
		return ToUInt64(node, proxyContext);
	}

	internal static void WriteObject_UInt64(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteUInt64(writer, (ulong)obj, proxyContext);
	}

	public static double ToDouble(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return 0.0;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return 0.0;
		}
		string text = node.InnerText.Trim();
		if (text == MinDoubleValueAsString)
		{
			return double.MinValue;
		}
		if (text == MaxDoubleValueAsString)
		{
			return double.MaxValue;
		}
		return double.Parse(node.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	public static void WriteDouble(JsonWriter writer, double value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	public static void WriteDouble(JsonWriter writer, double? value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value.HasValue)
		{
			writer.WriteValue(value.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_Double(XmlNode node, ProxyContext proxyContext)
	{
		return ToDouble(node, proxyContext);
	}

	internal static void WriteObject_Double(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteDouble(writer, (double)obj, proxyContext);
	}

	public static float ToSingle(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return 0f;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToSingle(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return 0f;
		}
		return float.Parse(node.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	public static void WriteSingle(JsonWriter writer, float value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue((double)value);
	}

	public static void WriteSingle(JsonWriter writer, float? value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value.HasValue)
		{
			writer.WriteValue((double)value.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_Single(XmlNode node, ProxyContext proxyContext)
	{
		return ToSingle(node, proxyContext);
	}

	internal static void WriteObject_Single(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteDouble(writer, (float)obj, proxyContext);
	}

	public static decimal ToDecimal(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return 0.0m;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return 0.0m;
		}
		return decimal.Parse(node.InnerText, CultureInfo.InvariantCulture);
	}

	public static void WriteDecimal(JsonWriter writer, decimal value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	public static void WriteDecimal(JsonWriter writer, decimal? value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value.HasValue)
		{
			writer.WriteValue(value.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_Decimal(XmlNode node, ProxyContext proxyContext)
	{
		return ToDecimal(node, proxyContext);
	}

	internal static void WriteObject_Decimal(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteDecimal(writer, (decimal)obj, proxyContext);
	}

	public static TimeSpan ToTimeSpan(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return default(TimeSpan);
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return (TimeSpan)value;
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return default(TimeSpan);
		}
		return XmlConvert.ToTimeSpan(node.InnerText);
	}

	public static void WriteTimeSpan(JsonWriter writer, TimeSpan value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	public static void WriteTimeSpan(JsonWriter writer, TimeSpan? value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value.HasValue)
		{
			writer.WriteValue(value.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_TimeSpan(XmlNode node, ProxyContext proxyContext)
	{
		return ToTimeSpan(node, proxyContext);
	}

	internal static void WriteObject_TimeSpan(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteTimeSpan(writer, (TimeSpan)obj, proxyContext);
	}

	internal static object GetObject_Uri(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as Uri;
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return null;
		}
		return new Uri(node.InnerText, UriKind.RelativeOrAbsolute);
	}

	internal static void WriteObject_Uri(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		writer.WriteValue(((Uri)obj).OriginalString);
	}

	public static DateTime ToDateTime(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return DateTime.MinValue;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return Convert.ToDateTime(value, CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return DateTime.MinValue;
		}
		return DateTime.Parse(node.InnerText, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
	}

	public static void WriteDateTime(JsonWriter writer, DateTime value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	public static void WriteDateTime(JsonWriter writer, DateTime? value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value.HasValue)
		{
			writer.WriteValue(value.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_DateTime(XmlNode node, ProxyContext proxyContext)
	{
		return ToDateTime(node, proxyContext);
	}

	internal static void WriteObject_DateTime(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteDateTime(writer, (DateTime)obj, proxyContext);
	}

	public static Guid ToGuid(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return Guid.Empty;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value) && value is Guid)
		{
			return (Guid)value;
		}
		if (string.IsNullOrEmpty(node.InnerText))
		{
			return Guid.Empty;
		}
		return new Guid(node.InnerText);
	}

	public static void WriteGuid(JsonWriter writer, Guid value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	public static void WriteGuid(JsonWriter writer, Guid? value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value.HasValue)
		{
			writer.WriteValue(value.GetValueOrDefault());
		}
		else
		{
			writer.WriteNullValue();
		}
	}

	internal static object GetObject_Guid(XmlNode node, ProxyContext proxyContext)
	{
		return ToGuid(node, proxyContext);
	}

	internal static void WriteObject_Guid(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteGuid(writer, (Guid)obj, proxyContext);
	}

	public static string ToString(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as string;
		}
		return node.InnerText;
	}

	public static void WriteString(JsonWriter writer, string value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	internal static object GetObject_String(XmlNode node, ProxyContext proxyContext)
	{
		return ToString(node, proxyContext);
	}

	internal static void WriteObject_String(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteString(writer, (string)obj, proxyContext);
	}

	public static byte[] ToByteArray(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as byte[];
		}
		return Convert.FromBase64String(node.InnerText);
	}

	public static void WriteByteArray(JsonWriter writer, byte[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteValue(value);
	}

	internal static object GetObject_ByteArray(XmlNode node, ProxyContext proxyContext)
	{
		return ToByteArray(node, proxyContext);
	}

	internal static void WriteObject_ByteArray(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteByteArray(writer, (byte[])obj, proxyContext);
	}

	public static Stream ToStream(XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as Stream;
		}
		XmlNode childElement = Utility.GetChildElement((XmlElement)node, 0);
		if (childElement == null)
		{
			return null;
		}
		string attributeValue = Utility.GetAttributeValue(childElement, MtomGlobals.XopIncludeHrefLocalName);
		if (string.IsNullOrEmpty(attributeValue) || proxyContext == null)
		{
			return null;
		}
		return proxyContext.GetInputAttachmentStream(attributeValue);
	}

	public static void WriteStream(JsonWriter writer, Stream stream, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (stream == null)
		{
			writer.WriteNullValue();
			return;
		}
		string streamId = proxyContext.AddOutputAttachmentStream(stream);
		writer.WriteAttachmentStreamLink(streamId);
	}

	internal static object GetObject_Stream(XmlNode node, ProxyContext proxyContext)
	{
		return ToByteArray(node, proxyContext);
	}

	internal static void WriteObject_Stream(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteStream(writer, (Stream)obj, proxyContext);
	}

	public static bool[] ToBooleanArray(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as bool[];
		}
		List<bool> list = new List<bool>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			bool item = ToBoolean(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteBooleanArray(JsonWriter writer, bool[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (bool value2 in value)
		{
			writer.WriteValue(value2);
		}
		writer.EndScope();
	}

	internal static object GetObject_BooleanArray(XmlNode node, ProxyContext proxyContext)
	{
		return ToBooleanArray(node, proxyContext);
	}

	internal static void WriteObject_BooleanArray(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteBooleanArray(writer, (bool[])obj, proxyContext);
	}

	public static short[] ToInt16Array(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as short[];
		}
		List<short> list = new List<short>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			short item = ToInt16(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteInt16Array(JsonWriter writer, short[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (short value2 in value)
		{
			writer.WriteValue(value2);
		}
		writer.EndScope();
	}

	internal static object GetObject_Int16Array(XmlNode node, ProxyContext proxyContext)
	{
		return ToInt16Array(node, proxyContext);
	}

	internal static void WriteObject_Int16Array(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteInt16Array(writer, (short[])obj, proxyContext);
	}

	public static ushort[] ToUInt16Array(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as ushort[];
		}
		List<ushort> list = new List<ushort>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			ushort item = ToUInt16(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteUInt16Array(JsonWriter writer, ushort[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (ushort value2 in value)
		{
			writer.WriteValue(value2);
		}
		writer.EndScope();
	}

	internal static object GetObject_UInt16Array(XmlNode node, ProxyContext proxyContext)
	{
		return ToUInt16Array(node, proxyContext);
	}

	internal static void WriteObject_UInt16Array(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteUInt16Array(writer, (ushort[])obj, proxyContext);
	}

	public static int[] ToInt32Array(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as int[];
		}
		List<int> list = new List<int>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			int item = ToInt32(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteInt32Array(JsonWriter writer, int[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (int value2 in value)
		{
			writer.WriteValue(value2);
		}
		writer.EndScope();
	}

	internal static object GetObject_Int32Array(XmlNode node, ProxyContext proxyContext)
	{
		return ToInt32Array(node, proxyContext);
	}

	internal static void WriteObject_Int32Array(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteInt32Array(writer, (int[])obj, proxyContext);
	}

	public static uint[] ToUInt32Array(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as uint[];
		}
		List<uint> list = new List<uint>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			uint item = ToUInt32(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteUInt32Array(JsonWriter writer, uint[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (uint value2 in value)
		{
			writer.WriteValue(value2);
		}
		writer.EndScope();
	}

	internal static object GetObject_UInt32Array(XmlNode node, ProxyContext proxyContext)
	{
		return ToUInt32Array(node, proxyContext);
	}

	internal static void WriteObject_UInt32Array(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteUInt32Array(writer, (uint[])obj, proxyContext);
	}

	public static long[] ToInt64Array(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as long[];
		}
		List<long> list = new List<long>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			long item = ToInt64(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteInt64Array(JsonWriter writer, long[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (long value2 in value)
		{
			writer.WriteValue(value2);
		}
		writer.EndScope();
	}

	internal static object GetObject_Int64Array(XmlNode node, ProxyContext proxyContext)
	{
		return ToInt64Array(node, proxyContext);
	}

	internal static void WriteObject_Int64Array(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteInt64Array(writer, (long[])obj, proxyContext);
	}

	public static ulong[] ToUInt64Array(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as ulong[];
		}
		List<ulong> list = new List<ulong>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			ulong item = ToUInt64(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteUInt64Array(JsonWriter writer, ulong[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (ulong value2 in value)
		{
			writer.WriteValue(value2);
		}
		writer.EndScope();
	}

	internal static object GetObject_UInt64Array(XmlNode node, ProxyContext proxyContext)
	{
		return ToUInt64Array(node, proxyContext);
	}

	internal static void WriteObject_UInt64Array(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteUInt64Array(writer, (ulong[])obj, proxyContext);
	}

	public static float[] ToSingleArray(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as float[];
		}
		List<float> list = new List<float>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			float item = ToSingle(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteSingleArray(JsonWriter writer, float[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (float value2 in value)
		{
			writer.WriteValue(value2);
		}
		writer.EndScope();
	}

	internal static object GetObject_SingleArray(XmlNode node, ProxyContext proxyContext)
	{
		return ToSingleArray(node, proxyContext);
	}

	internal static void WriteObject_SingleArray(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteSingleArray(writer, (float[])obj, proxyContext);
	}

	public static double[] ToDoubleArray(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as double[];
		}
		List<double> list = new List<double>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			double item = ToDouble(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteDoubleArray(JsonWriter writer, double[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (double value2 in value)
		{
			writer.WriteValue(value2);
		}
		writer.EndScope();
	}

	internal static object GetObject_DoubleArray(XmlNode node, ProxyContext proxyContext)
	{
		return ToDoubleArray(node, proxyContext);
	}

	internal static void WriteObject_DoubleArray(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteDoubleArray(writer, (double[])obj, proxyContext);
	}

	public static decimal[] ToDecimalArray(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as decimal[];
		}
		List<decimal> list = new List<decimal>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			decimal item = ToDecimal(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteDecimalArray(JsonWriter writer, decimal[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (decimal value2 in value)
		{
			writer.WriteValue(value2);
		}
		writer.EndScope();
	}

	internal static object GetObject_DecimalArray(XmlNode node, ProxyContext proxyContext)
	{
		return ToDecimalArray(node, proxyContext);
	}

	internal static void WriteObject_DecimalArray(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteDecimalArray(writer, (decimal[])obj, proxyContext);
	}

	internal static object GetObject_TimeSpanArray(XmlNode node, ProxyContext proxyContext)
	{
		return GetObjectArray<TimeSpan>(node, proxyContext);
	}

	internal static void WriteObject_TimeSpanArray(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteAsJsonArray(writer, (TimeSpan[])obj, proxyContext);
	}

	public static DateTime[] ToDateTimeArray(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as DateTime[];
		}
		List<DateTime> list = new List<DateTime>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			DateTime item = ToDateTime(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteDateTimeArray(JsonWriter writer, DateTime[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (DateTime dateTime in value)
		{
			writer.WriteValue(dateTime);
		}
		writer.EndScope();
	}

	internal static object GetObject_DateTimeArray(XmlNode node, ProxyContext proxyContext)
	{
		return ToDateTimeArray(node, proxyContext);
	}

	internal static void WriteObject_DateTimeArray(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteDateTimeArray(writer, (DateTime[])obj, proxyContext);
	}

	public static Guid[] ToGuidArray(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as Guid[];
		}
		List<Guid> list = new List<Guid>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			Guid item = ToGuid(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteGuidArray(JsonWriter writer, Guid[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (Guid guid in value)
		{
			writer.WriteValue(guid);
		}
		writer.EndScope();
	}

	internal static object GetObject_GuidArray(XmlNode node, ProxyContext proxyContext)
	{
		return ToGuidArray(node, proxyContext);
	}

	internal static void WriteObject_GuidArray(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteGuidArray(writer, (Guid[])obj, proxyContext);
	}

	public static string[] ToStringArray(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as string[];
		}
		List<string> list = new List<string>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			list.Add(childNode.InnerText);
		}
		return list.ToArray();
	}

	public static void WriteStringArray(JsonWriter writer, string[] value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (string s in value)
		{
			writer.WriteValue(s);
		}
		writer.EndScope();
	}

	internal static object GetObject_StringArray(XmlNode node, ProxyContext proxyContext)
	{
		return ToStringArray(node, proxyContext);
	}

	internal static void WriteObject_StringArray(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		string[] array = (string[])obj;
		writer.StartArrayScope();
		string[] array2 = array;
		foreach (string s in array2)
		{
			writer.WriteValue(s);
		}
		writer.EndScope();
	}

	public static StringCollection ToStringCollection(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as StringCollection;
		}
		StringCollection stringCollection = new StringCollection();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			stringCollection.Add(childNode.InnerText);
		}
		return stringCollection;
	}

	public static void WriteStringCollection(JsonWriter writer, StringCollection value, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		StringEnumerator enumerator = value.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				writer.WriteValue(current);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		writer.EndScope();
	}

	internal static object GetObject_StringCollection(XmlNode node, ProxyContext proxyContext)
	{
		return ToStringCollection(node, proxyContext);
	}

	internal static void WriteObject_StringCollection(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteStringCollection(writer, (StringCollection)obj, proxyContext);
	}

	internal static object GetObject_Null(XmlNode node, ProxyContext proxyContext)
	{
		return null;
	}

	internal static object GetObject_Dictionary(XmlNode node, ProxyContext proxyContext)
	{
		return ToDictionary(node, proxyContext);
	}

	internal static object GetObject_Array(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value;
		}
		List<object> list = new List<object>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			object item = ToObject(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	internal static object GetObject_Number(XmlNode node, ProxyContext proxyContext)
	{
		object result = 0;
		string innerText = node.InnerText;
		int result2 = 0;
		long result3 = 0L;
		double result4 = 0.0;
		if (int.TryParse(innerText, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
		{
			result = result2;
		}
		else if (long.TryParse(innerText, NumberStyles.Integer, CultureInfo.InvariantCulture, out result3))
		{
			result = result3;
		}
		else if (double.TryParse(innerText, NumberStyles.Float, CultureInfo.InvariantCulture, out result4))
		{
			result = result4;
		}
		return result;
	}

	internal static object GetObject_Unspecified(XmlNode node, ProxyContext proxyContext)
	{
		return node.InnerText;
	}

	internal static object GetObject_Enum(XmlNode node, ProxyContext proxyContext)
	{
		if (int.TryParse(node.InnerText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		if (long.TryParse(node.InnerText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
		{
			return result2;
		}
		return 0;
	}

	internal static object GetObject_XmlElement(XmlNode node, ProxyContext proxyContext)
	{
		throw new NotSupportedException();
	}

	internal static void WriteObject_XmlElement(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteXmlElement(writer, (XmlElement)obj, proxyContext, "SP.ClientXElement");
	}

	internal static object GetObject_XmlDocument(XmlNode node, ProxyContext proxyContext)
	{
		throw new NotSupportedException();
	}

	internal static void WriteObject_XmlDocument(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		XmlDocument xmlDocument = (XmlDocument)obj;
		WriteXmlElement(writer, xmlDocument.DocumentElement, proxyContext, "SP.ClientXDocument");
	}

	internal static object GetObject_XElement(XmlNode node, ProxyContext proxyContext)
	{
		throw new NotSupportedException();
	}

	internal static void WriteObject_XElement(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteXElement(writer, (XElement)obj, proxyContext, "SP.ClientXElement");
	}

	internal static object GetObject_XDocument(XmlNode node, ProxyContext proxyContext)
	{
		throw new NotSupportedException();
	}

	internal static void WriteObject_XDocument(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		XDocument xDocument = (XDocument)obj;
		WriteXElement(writer, xDocument.Root, proxyContext, "SP.ClientXDocument");
	}

	private static void WriteXmlElement(JsonWriter writer, XmlElement elem, ProxyContext proxyContext, string type)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (elem == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartObjectScope();
		if (type != null)
		{
			writer.WriteName("_ObjectType_");
			writer.WriteValue(type);
		}
		writer.WriteName("Name");
		writer.WriteValue(elem.Name);
		if (elem.Attributes.Count > 0)
		{
			writer.WriteName("Attributes");
			writer.StartObjectScope();
			foreach (XmlAttribute attribute in elem.Attributes)
			{
				writer.WriteName(attribute.Name);
				writer.WriteValue(attribute.Value);
			}
			writer.EndScope();
		}
		if (elem.ChildNodes.Count > 0)
		{
			writer.WriteName("Children");
			writer.StartArrayScope();
			foreach (XmlNode childNode in elem.ChildNodes)
			{
				if (childNode.NodeType == XmlNodeType.Element)
				{
					WriteXmlElement(writer, (XmlElement)childNode, proxyContext, null);
				}
				else if (childNode.NodeType == XmlNodeType.Text)
				{
					writer.WriteValue(childNode.Value);
				}
			}
			writer.EndScope();
		}
		writer.EndScope();
	}

	private static void WriteXElement(JsonWriter writer, XElement elem, ProxyContext proxyContext, string type)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (elem == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartObjectScope();
		if (type != null)
		{
			writer.WriteName("_ObjectType_");
			writer.WriteValue(type);
		}
		writer.WriteName("Name");
		writer.WriteValue(elem.Name.ToString());
		bool flag = false;
		foreach (XAttribute item in elem.Attributes())
		{
			if (!flag)
			{
				writer.WriteName("Attributes");
				writer.StartObjectScope();
				flag = true;
			}
			writer.WriteName(item.Name.ToString());
			writer.WriteValue(item.Value);
		}
		if (flag)
		{
			writer.EndScope();
		}
		bool flag2 = false;
		foreach (XNode item2 in elem.DescendantNodes())
		{
			if (!flag2)
			{
				writer.WriteName("Children");
				writer.StartArrayScope();
				flag2 = true;
			}
			if (item2.NodeType == XmlNodeType.Element)
			{
				WriteXElement(writer, (XElement)item2, proxyContext, null);
			}
			else if (item2.NodeType == XmlNodeType.Text)
			{
				writer.WriteValue(((XText)item2).Value);
			}
		}
		if (flag2)
		{
			writer.EndScope();
		}
		writer.EndScope();
	}

	internal static object GetObject_DataRow(XmlNode node, ProxyContext proxyContext)
	{
		throw new NotSupportedException();
	}

	internal static object GetObject_DataRowCollection(XmlNode node, ProxyContext proxyContext)
	{
		throw new NotSupportedException();
	}

	internal static object GetObject_DataTable(XmlNode node, ProxyContext proxyContext)
	{
		throw new NotSupportedException();
	}

	internal static void WriteObject_DataRow(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		DataRow row = (DataRow)obj;
		WriteDataRow(writer, row, proxyContext);
	}

	internal static void WriteObject_DataRowCollection(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		DataRowCollection dataRowCollection = (DataRowCollection)obj;
		if (dataRowCollection == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (DataRow item in dataRowCollection)
		{
			WriteDataRow(writer, item, proxyContext);
		}
		writer.EndScope();
	}

	internal static void WriteObject_DataTable(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		if (obj == null)
		{
			writer.WriteNullValue();
			return;
		}
		DataTable dataTable = (DataTable)obj;
		writer.StartObjectScope();
		writer.WriteName("_ObjectType_");
		writer.WriteValue("SP.SimpleDataTable");
		writer.WriteName("Rows");
		writer.StartArrayScope();
		foreach (DataRow row in dataTable.Rows)
		{
			WriteDataRow(writer, row, proxyContext);
		}
		writer.EndScope();
		writer.EndScope();
	}

	private static void WriteDataRow(JsonWriter writer, DataRow row, ProxyContext proxyContext)
	{
		if (row == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartObjectScope();
		foreach (DataColumn column in row.Table.Columns)
		{
			writer.WriteName(column.ColumnName);
			object obj = row[column];
			if (obj == DBNull.Value)
			{
				writer.WriteNullValue();
			}
			else
			{
				WriteAsJson(writer, obj, proxyContext);
			}
		}
		writer.EndScope();
	}

	public static Dictionary<string, T> ToDictionary<T>(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as Dictionary<string, T>;
		}
		Dictionary<string, T> dictionary = new Dictionary<string, T>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Element)
			{
				XmlAttribute xmlAttribute = childNode.Attributes["Name"];
				if (xmlAttribute != null)
				{
					string value2 = xmlAttribute.Value;
					T value3 = GetObject<T>(childNode, proxyContext);
					dictionary[value2] = value3;
				}
			}
		}
		return dictionary;
	}

	public static Dictionary<string, object> ToDictionary(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as Dictionary<string, object>;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Element)
			{
				XmlAttribute xmlAttribute = childNode.Attributes["Name"];
				if (xmlAttribute != null)
				{
					string value2 = xmlAttribute.Value;
					object value3 = ToObject(childNode, proxyContext);
					dictionary[value2] = value3;
				}
			}
		}
		return dictionary;
	}

	public static void WriteDictionary<T>(JsonWriter writer, IDictionary<string, T> dict, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (dict == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartObjectScope();
		foreach (KeyValuePair<string, T> item in dict)
		{
			if (!string.IsNullOrEmpty(item.Key))
			{
				writer.WriteName(item.Key);
				WriteAsJson(writer, item.Value, proxyContext);
			}
		}
		writer.EndScope();
	}

	public static void WriteDictionary(JsonWriter writer, IDictionary dict, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (dict == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartObjectScope();
		IDictionaryEnumerator enumerator = dict.GetEnumerator();
		while (enumerator.MoveNext())
		{
			string text = enumerator.Key as string;
			if (!string.IsNullOrEmpty(text))
			{
				writer.WriteName(text);
				WriteAsJson(writer, enumerator.Value, proxyContext);
			}
		}
		writer.EndScope();
	}

	public static object ToObject(XmlNode node, ProxyContext proxyContext)
	{
		object value = null;
		if (node == null)
		{
			return value;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out value))
		{
			return value;
		}
		XmlAttribute xmlAttribute = node.Attributes["ObjectPathId"];
		if (xmlAttribute != null)
		{
			string value2 = node.Attributes["ObjectPathId"].Value;
			return proxyContext.GetObjectFromObjectPathId(value2);
		}
		xmlAttribute = node.Attributes["TypeId"];
		if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value))
		{
			string value3 = xmlAttribute.Value;
			Guid typeId = new Guid(value3);
			ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(typeId, proxyContext.ServiceHost);
			if (valueTypeConverter != null)
			{
				value = valueTypeConverter.CustomCreateFromXml(node, proxyContext);
				if (value == null)
				{
					value = valueTypeConverter.CreateFromXml(node, proxyContext);
				}
				return value;
			}
		}
		xmlAttribute = node.Attributes["Type"];
		if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value))
		{
			string value4 = xmlAttribute.Value;
			GetObjectHandler value5 = null;
			if (WellknownTypeBehavior.s_wellknownTypeGetObjectHandler.TryGetValue(value4, out value5))
			{
				return value5(node, proxyContext);
			}
		}
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
	}

	public static T ToEnum<T>(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return default(T);
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return (T)value;
		}
		string innerText = node.InnerText;
		if (string.IsNullOrEmpty(innerText))
		{
			return default(T);
		}
		Type underlyingType = Enum.GetUnderlyingType(typeof(T));
		object obj = Convert.ChangeType(innerText, underlyingType);
		return (T)obj;
	}

	public static T[] ToEnumArray<T>(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as T[];
		}
		List<T> list = new List<T>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			T item = ToEnum<T>(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static void WriteEnum<T>(JsonWriter writer, T value, ProxyContext proxyContext) where T : struct
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (!typeof(T).IsEnum)
		{
			writer.WriteValue(0);
		}
		writer.WriteValue((Enum)(object)value);
	}

	public static void WriteEnumArray<T>(JsonWriter writer, T[] values, ProxyContext proxyContext) where T : struct
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (values == null || !typeof(T).IsEnum)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (T val in values)
		{
			writer.WriteValue((Enum)(object)val);
		}
		writer.EndScope();
	}

	public static List<T> ToList<T>(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as List<T>;
		}
		List<T> list = new List<T>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			T item = GetObject<T>(childNode, proxyContext);
			list.Add(item);
		}
		return list;
	}

	public static void WriteList<T>(JsonWriter writer, IList<T> values, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (values == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (T value in values)
		{
			WriteAsJson(writer, value, proxyContext);
		}
		writer.EndScope();
	}

	public static Collection<T> ToCollection<T>(XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as Collection<T>;
		}
		List<T> list = new List<T>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			T item = GetObject<T>(childNode, proxyContext);
			list.Add(item);
		}
		return new Collection<T>(list);
	}

	public static ReadOnlyCollection<T> ToReadOnlyCollection<T>(XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as ReadOnlyCollection<T>;
		}
		List<T> list = new List<T>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			T item = GetObject<T>(childNode, proxyContext);
			list.Add(item);
		}
		return new ReadOnlyCollection<T>(list);
	}

	public static T[] GetObjectArray<T>(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return null;
		}
		if (Utility.IsNullValue(node))
		{
			return null;
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			return value as T[];
		}
		List<T> list = new List<T>();
		foreach (XmlNode childNode in node.ChildNodes)
		{
			T item = GetObject<T>(childNode, proxyContext);
			list.Add(item);
		}
		return list.ToArray();
	}

	public static T GetObject<T>(XmlNode node, ProxyContext proxyContext)
	{
		if (node == null)
		{
			return default(T);
		}
		if (Utility.IsNullValue(node))
		{
			return default(T);
		}
		if (proxyContext != null && proxyContext.TryEvaluateExpression(node, out var value))
		{
			if (value is T)
			{
				return (T)value;
			}
			return default(T);
		}
		if (typeof(T).IsEnum)
		{
			string innerText = node.InnerText;
			Type underlyingType = Enum.GetUnderlyingType(typeof(T));
			object obj = Convert.ChangeType(innerText, underlyingType);
			return (T)obj;
		}
		if (typeof(T).IsArray)
		{
			MethodInfo method = typeof(DataConverter).GetMethod("GetObjectArray");
			MethodInfo methodInfo = method.MakeGenericMethod(typeof(T).GetElementType());
			object obj2 = methodInfo.Invoke(null, new object[2] { node, proxyContext });
			return (T)obj2;
		}
		GetObjectHandler getObjectHandler = null;
		WellknownTypeBehavior value2 = null;
		if (WellknownTypeBehavior.s_wellknownTypeBehaviors.TryGetValue(typeof(T), out value2))
		{
			getObjectHandler = value2.GetObjectFromXmlNodeFunc;
		}
		if (getObjectHandler != null)
		{
			object obj3 = getObjectHandler(node, proxyContext);
			return (T)obj3;
		}
		if (typeof(T) == typeof(object))
		{
			return (T)ToObject(node, proxyContext);
		}
		if (ProxyMap.GetServerStub(typeof(T), proxyContext.ServiceHost) != null)
		{
			if (node.Attributes["ObjectPathId"] == null)
			{
				throw new InvalidClientQueryException();
			}
			string value3 = node.Attributes["ObjectPathId"].Value;
			return (T)proxyContext.GetObjectFromObjectPathId(value3);
		}
		ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(typeof(T), proxyContext.ServiceHost);
		if (valueTypeConverter == null)
		{
			throw new InvalidClientQueryException();
		}
		object obj4 = valueTypeConverter.CustomCreateFromXml(node, proxyContext);
		if (obj4 == null)
		{
			obj4 = valueTypeConverter.CreateFromXml(node, proxyContext);
		}
		return (T)obj4;
	}

	public static void WriteAsJson<T>(JsonWriter writer, T obj, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		WriteAsJson(writer, (object)obj, proxyContext);
	}

	public static void WriteAsJsonArray<T>(JsonWriter writer, IEnumerable<T> objs, ProxyContext proxyContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (objs == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.StartArrayScope();
		foreach (T obj in objs)
		{
			WriteAsJson(writer, obj, proxyContext);
		}
		writer.EndScope();
	}

	internal static void WriteAsJson(JsonWriter writer, object obj, ProxyContext proxyContext)
	{
		WriteAsJson(writer, obj, proxyContext, null);
	}

	internal static void WriteAsJson(JsonWriter writer, object obj, ProxyContext proxyContext, JsonSerializationOptions options)
	{
		if (obj == null || obj == DBNull.Value)
		{
			writer.WriteNullValue();
			return;
		}
		Type type = obj.GetType();
		WellknownTypeBehavior wellknownTypeBehavior = null;
		if ((wellknownTypeBehavior = GetWellKnownTypeBehavior(type)) != null)
		{
			wellknownTypeBehavior.WriteObjectAsJsonFunc(writer, obj, proxyContext);
		}
		else if (type.IsEnum)
		{
			writer.WriteValue((Enum)obj);
		}
		else if (type.IsArray)
		{
			writer.StartArrayScope();
			JsonSerializationOptions options2 = JsonSerializationOptions.ToChildItemOptions(options);
			foreach (object item in (Array)obj)
			{
				WriteAsJson(writer, item, proxyContext, options2);
			}
			writer.EndScope();
		}
		else if (type.IsClass)
		{
			ServerStub serverStub = ProxyMap.GetServerStub(type, proxyContext.ServiceHost);
			ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(type, proxyContext.ServiceHost);
			IEnumerable enumerable = obj as IEnumerable;
			if (serverStub != null)
			{
				ClientObjectQuery objectQuery = CreateClientObjectQueryFromSerializeToJsonOptions(options, enumerable);
				serverStub.WriteAsJsonWithMonitoredScope(writer, obj, objectQuery, proxyContext, MonitoredScopeType.Api);
			}
			else if (valueTypeConverter != null)
			{
				valueTypeConverter.WriteAsJson(writer, obj, proxyContext);
			}
			else if (obj is IDictionary dict)
			{
				WriteDictionary(writer, dict, proxyContext);
			}
			else if (enumerable != null)
			{
				JsonSerializationOptions options3 = JsonSerializationOptions.ToChildItemOptions(options);
				writer.StartArrayScope();
				foreach (object item2 in enumerable)
				{
					WriteAsJson(writer, item2, proxyContext, options3);
				}
				writer.EndScope();
			}
			else
			{
				writer.WriteValue(obj.ToString());
			}
		}
		else
		{
			if (!type.IsValueType)
			{
				throw new ClientServiceException(Resources.GetString("ClientRequestCannotSerializeToJson"));
			}
			ValueTypeConverter valueTypeConverter2 = ProxyMap.GetValueTypeConverter(type, proxyContext.ServiceHost);
			if (valueTypeConverter2 != null)
			{
				valueTypeConverter2.WriteAsJson(writer, obj, proxyContext);
			}
			else
			{
				writer.WriteValue(obj.ToString());
			}
		}
	}

	private static ClientObjectQuery CreateClientObjectQueryFromSerializeToJsonOptions(JsonSerializationOptions options, IEnumerable enumerable)
	{
		if (options == null)
		{
			return new ClientObjectQuery(selectAll: true, null, null);
		}
		ClientQuery clientQuery = new ClientQuery(options.IncludeDefaultProperties);
		foreach (string property in options.Properties)
		{
			ClientQueryProperty clientQueryProperty = new ClientQueryProperty();
			clientQueryProperty.Name = property;
			clientQueryProperty.ObjectQuery = new ClientObjectQuery(selectAll: true, null, null);
			clientQuery.Properties.Add(clientQueryProperty);
		}
		ClientQuery clientQuery2 = null;
		if (enumerable != null)
		{
			clientQuery2 = new ClientQuery(options.ChildItemIncludeDefaultProperties);
			foreach (string childItemProperty in options.ChildItemProperties)
			{
				ClientQueryProperty clientQueryProperty2 = new ClientQueryProperty();
				clientQueryProperty2.Name = childItemProperty;
				clientQueryProperty2.ObjectQuery = new ClientObjectQuery(selectAll: true, null, null);
				clientQuery2.Properties.Add(clientQueryProperty2);
			}
		}
		return new ClientObjectQuery(selectAll: false, clientQuery, clientQuery2);
	}
}
