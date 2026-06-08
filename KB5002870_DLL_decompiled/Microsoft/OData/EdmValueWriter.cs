using System;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal static class EdmValueWriter
{
	private static char[] Hex = new char[16]
	{
		'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
		'A', 'B', 'C', 'D', 'E', 'F'
	};

	internal static string StringAsXml(string s)
	{
		return s;
	}

	internal static string BinaryAsXml(byte[] binary)
	{
		char[] array = new char[binary.Length * 2];
		for (int i = 0; i < binary.Length; i++)
		{
			array[i << 1] = Hex[binary[i] >> 4];
			array[(i << 1) | 1] = Hex[binary[i] & 0xF];
		}
		return new string(array);
	}

	internal static string BooleanAsXml(bool b)
	{
		return XmlConvert.ToString(b);
	}

	internal static string BooleanAsXml(bool? b)
	{
		return BooleanAsXml(b.Value);
	}

	internal static string IntAsXml(int i)
	{
		return XmlConvert.ToString(i);
	}

	internal static string IntAsXml(int? i)
	{
		return IntAsXml(i.Value);
	}

	internal static string LongAsXml(long l)
	{
		return XmlConvert.ToString(l);
	}

	internal static string FloatAsXml(double f)
	{
		return XmlConvert.ToString(f);
	}

	internal static string DecimalAsXml(decimal d)
	{
		return XmlConvert.ToString(d);
	}

	internal static string DurationAsXml(TimeSpan d)
	{
		return XmlConvert.ToString(d);
	}

	internal static string DateTimeOffsetAsXml(DateTimeOffset d)
	{
		return XmlConvert.ToString(d);
	}

	internal unsafe static string DateAsXml(Date d)
	{
		return ((object)(*(Date*)(&d))/*cast due to .constrained prefix*/).ToString();
	}

	internal unsafe static string TimeOfDayAsXml(TimeOfDay time)
	{
		return ((object)(*(TimeOfDay*)(&time))/*cast due to .constrained prefix*/).ToString();
	}

	internal static string GuidAsXml(Guid g)
	{
		return XmlConvert.ToString(g);
	}

	[SuppressMessage("DataWeb.Usage", "AC0010", Justification = "Usage of OriginalString is safe in this context")]
	internal static string UriAsXml(Uri uri)
	{
		return uri.OriginalString;
	}
}
