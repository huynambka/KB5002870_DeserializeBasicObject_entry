using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Turtle;

internal static class XmlaConstants
{
	internal const string XsdString = "xsd:string";

	internal const string XsdBoolean = "xsd:boolean";

	internal const string XsdDecimal = "xsd:decimal";

	internal const string XsdFloat = "xsd:float";

	internal const string XsdDouble = "xsd:double";

	internal const string XsdByte = "xsd:byte";

	internal const string XsdUnsignedByte = "xsd:unsignedByte";

	internal const string XsdShort = "xsd:short";

	internal const string XsdUnsignedShort = "xsd:unsignedShort";

	internal const string XsdInt = "xsd:int";

	internal const string XsdUnsignedInt = "xsd:unsignedInt";

	internal const string XsdLong = "xsd:long";

	internal const string XsdUnsignedLong = "xsd:unsignedLong";

	internal const string XsdDateTime = "xsd:dateTime";

	internal const string XsdBase64Binary = "xsd:base64Binary";

	internal const string DdlNamespace = "http://schemas.microsoft.com/analysisservices/2003/engine";

	internal const string DdlNamespace2 = "http://schemas.microsoft.com/analysisservices/2003/engine/2";

	internal const string DdlNamespace2_2 = "http://schemas.microsoft.com/analysisservices/2003/engine/2/2";

	internal const string DdlNamespace100 = "http://schemas.microsoft.com/analysisservices/2008/engine/100";

	internal const string DdlNamespace100_100 = "http://schemas.microsoft.com/analysisservices/2008/engine/100/100";

	internal const string DdlNamespace200_200 = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200";

	internal const string EnvelopeNamespace = "http://schemas.xmlsoap.org/soap/envelope/";

	internal const string XmlaNamespace = "urn:schemas-microsoft-com:xml-analysis";

	internal const string RowsetNamespace = "urn:schemas-microsoft-com:xml-analysis:rowset";

	internal const string SqlNamespace = "urn:schemas-microsoft-com:xml-sql";

	internal const string xsdSchema = "http://www.w3.org/2001/XMLSchema";

	internal const string xsdSchemaInstance = "http://www.w3.org/2001/XMLSchema-instance";

	internal const string XmlnsPrefix = "xmlns";

	internal const string XsdPrefix = "xsd";

	internal const string XsiPrefix = "xsi";

	internal const string SqlPrefix = "sql";

	internal const string ErrorElement = "Error";

	internal const string ErrorCode = "ErrorCode";

	internal const string ErrorDescription = "Description";

	internal const string ReturnAffectedObjectsProp = "ReturnAffectedObjects";

	internal const string CommitTransaction = "CommitTransaction";

	private static readonly Dictionary<Type, string> xmlTypes;

	static XmlaConstants()
	{
		xmlTypes = new Dictionary<Type, string>();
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
	}

	internal static string GetXmlType(Type type)
	{
		xmlTypes.TryGetValue(type, out var value);
		return value;
	}
}
