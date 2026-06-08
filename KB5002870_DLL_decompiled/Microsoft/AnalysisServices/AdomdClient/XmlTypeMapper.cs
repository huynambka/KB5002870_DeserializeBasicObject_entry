using System;
using System.Collections;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class XmlTypeMapper
{
	private static readonly Hashtable xmlTypes;

	private XmlTypeMapper()
	{
	}

	static XmlTypeMapper()
	{
		xmlTypes = new Hashtable();
		IncludeStandardTypes();
	}

	private static void IncludeStandardTypes()
	{
		xmlTypes.Add(typeof(string), "xsd:string");
		xmlTypes.Add(typeof(bool), "xsd:boolean");
		xmlTypes.Add(typeof(decimal), "xsd:decimal");
		xmlTypes.Add(typeof(float), "xsd:float");
		xmlTypes.Add(typeof(double), "xsd:double");
		xmlTypes.Add(typeof(sbyte), "xsd:byte");
		xmlTypes.Add(typeof(byte), "xsd:unsignedByte");
		xmlTypes.Add(typeof(short), "xsd:short");
		xmlTypes.Add(typeof(ushort), "xsd:unsignedShort");
		xmlTypes.Add(typeof(int), "xsd:int");
		xmlTypes.Add(typeof(uint), "xsd:unsignedInt");
		xmlTypes.Add(typeof(long), "xsd:long");
		xmlTypes.Add(typeof(ulong), "xsd:unsignedLong");
		xmlTypes.Add(typeof(DateTime), "xsd:dateTime");
		xmlTypes.Add(typeof(Guid), "uuid");
		xmlTypes.Add(typeof(byte[]), "xsd:base64Binary");
		xmlTypes.Add(typeof(DBNull), string.Empty);
	}

	public static bool IsTypeSupported(Type type)
	{
		return xmlTypes.ContainsKey(type);
	}

	public static string GetXmlType(Type type)
	{
		return xmlTypes[type].ToString();
	}
}
