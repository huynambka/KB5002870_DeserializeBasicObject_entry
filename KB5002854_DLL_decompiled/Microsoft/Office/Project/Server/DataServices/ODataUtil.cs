using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.Office.Project.Server.DataServices;

internal static class ODataUtil
{
	internal static XNamespace atomNamespace = "http://www.w3.org/2005/Atom";

	internal static XName xnContent = atomNamespace + "content";

	internal static XNamespace propertiesNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata";

	internal static XName xnProperties = propertiesNamespace + "properties";

	internal static XNamespace valuesNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices";

	internal static XName xnValues = valuesNamespace + "d";

	internal static XName xnPropType = propertiesNamespace + "type";

	internal static XName xnNullValue = propertiesNamespace + "null";

	private static string EDM_BOOLEAN = "Edm.Boolean";

	private static string EDM_BYTE = "Edm.Byte";

	private static string EDM_DATETIME = "Edm.DateTime";

	private static string EDM_DECIMAL = "Edm.Decimal";

	private static string EDM_DOUBLE = "Edm.Double";

	private static string EDM_GUID = "Edm.Guid";

	private static string EDM_INT16 = "Edm.Int16";

	private static string EDM_INT32 = "Edm.Int32";

	private static string EDM_INT64 = "Edm.Int64";

	private static string EDM_STRING = "Edm.String";

	private static string BOOLEAN = "Boolean";

	private static string BYTE = "Byte";

	private static string DATETIME = "DateTime";

	private static string DECIMAL = "Decimal";

	private static string DOUBLE = "Double";

	private static string GUID = "Guid";

	private static string INT16 = "Int16";

	private static string INT32 = "Int32";

	private static string INT64 = "Int64";

	private static string STRING = "String";

	private static Dictionary<string, string> _edmToClrTypeNames = new Dictionary<string, string>
	{
		{ EDM_BOOLEAN, BOOLEAN },
		{ EDM_BYTE, BYTE },
		{ EDM_DATETIME, DATETIME },
		{ EDM_DECIMAL, DECIMAL },
		{ EDM_DOUBLE, DOUBLE },
		{ EDM_GUID, GUID },
		{ EDM_INT16, INT16 },
		{ EDM_INT32, INT32 },
		{ EDM_INT64, INT64 },
		{ EDM_STRING, STRING }
	};

	internal static bool IsNullValue(XElement elemNode)
	{
		XAttribute xAttribute = elemNode.Attribute(xnNullValue);
		if (xAttribute == null || !XmlConvert.ToBoolean(xAttribute.Value))
		{
			return false;
		}
		return true;
	}

	internal static string GetBasicPropertyTypeName(XElement elemNode)
	{
		XAttribute xAttribute = elemNode.Attribute(xnPropType);
		if (xAttribute == null)
		{
			return STRING;
		}
		if (!_edmToClrTypeNames.TryGetValue(xAttribute.Value, out var value))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid property Type name {0}", new object[1] { xAttribute.Value }));
		}
		return value;
	}

	internal static object ConvertFromString(string xmlValue, string clrType)
	{
		if (string.IsNullOrWhiteSpace(xmlValue))
		{
			return null;
		}
		if (string.CompareOrdinal(clrType, BOOLEAN) == 0)
		{
			return XmlConvert.ToBoolean(xmlValue);
		}
		if (string.CompareOrdinal(clrType, BYTE) == 0)
		{
			return XmlConvert.ToByte(xmlValue);
		}
		if (string.CompareOrdinal(clrType, DATETIME) == 0)
		{
			return XmlConvert.ToDateTime(xmlValue, XmlDateTimeSerializationMode.RoundtripKind);
		}
		if (string.CompareOrdinal(clrType, DECIMAL) == 0)
		{
			return XmlConvert.ToDecimal(xmlValue);
		}
		if (string.CompareOrdinal(clrType, DOUBLE) == 0)
		{
			return XmlConvert.ToDouble(xmlValue);
		}
		if (string.CompareOrdinal(clrType, GUID) == 0)
		{
			return XmlConvert.ToGuid(xmlValue);
		}
		if (string.CompareOrdinal(clrType, INT16) == 0)
		{
			return XmlConvert.ToInt16(xmlValue);
		}
		if (string.CompareOrdinal(clrType, INT32) == 0)
		{
			return XmlConvert.ToInt32(xmlValue);
		}
		if (string.CompareOrdinal(clrType, INT64) == 0)
		{
			return XmlConvert.ToInt64(xmlValue);
		}
		if (string.CompareOrdinal(clrType, STRING) == 0)
		{
			return xmlValue;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid CLR Type {0}", new object[1] { clrType }));
	}
}
