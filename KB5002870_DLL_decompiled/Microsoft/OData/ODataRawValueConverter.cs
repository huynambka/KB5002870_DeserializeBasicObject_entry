using System;
using System.Xml;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal static class ODataRawValueConverter
{
	private const string RawValueTrueLiteral = "true";

	private const string RawValueFalseLiteral = "false";

	internal static string ToString(bool b)
	{
		if (!b)
		{
			return "false";
		}
		return "true";
	}

	internal static string ToString(byte b)
	{
		return XmlConvert.ToString((short)b);
	}

	internal static string ToString(decimal d)
	{
		return XmlConvert.ToString(d);
	}

	internal static string ToString(DateTimeOffset dateTime)
	{
		return XmlConvert.ToString(dateTime);
	}

	internal static string ToString(this TimeSpan ts)
	{
		return EdmValueWriter.DurationAsXml(ts);
	}

	internal static string ToString(this double d)
	{
		return XmlConvert.ToString(d);
	}

	internal static string ToString(this short i)
	{
		return XmlConvert.ToString(i);
	}

	internal static string ToString(this int i)
	{
		return XmlConvert.ToString(i);
	}

	internal static string ToString(this long i)
	{
		return XmlConvert.ToString(i);
	}

	internal static string ToString(this sbyte sb)
	{
		return XmlConvert.ToString(sb);
	}

	internal static string ToString(this byte[] bytes)
	{
		return Convert.ToBase64String(bytes);
	}

	internal static string ToString(this float s)
	{
		return XmlConvert.ToString(s);
	}

	internal static string ToString(this Guid guid)
	{
		return XmlConvert.ToString(guid);
	}

	internal unsafe static string ToString(Date date)
	{
		return ((object)(*(Date*)(&date))/*cast due to .constrained prefix*/).ToString();
	}

	internal unsafe static string ToString(TimeOfDay time)
	{
		return ((object)(*(TimeOfDay*)(&time))/*cast due to .constrained prefix*/).ToString();
	}
}
