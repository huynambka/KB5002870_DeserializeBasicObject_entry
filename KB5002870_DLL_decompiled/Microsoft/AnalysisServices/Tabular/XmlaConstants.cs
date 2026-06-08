using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Tabular;

internal static class XmlaConstants
{
	internal static class NS
	{
		public const string xsd = "http://www.w3.org/2001/XMLSchema";

		public const string xsi = "http://www.w3.org/2001/XMLSchema-instance";

		public const string sql = "urn:schemas-microsoft-com:xml-sql";

		public const string ana = "urn:schemas-microsoft-com:xml-analysis";

		public const string rst = "urn:schemas-microsoft-com:xml-analysis:rowset";

		public const string empty = "urn:schemas-microsoft-com:xml-analysis:empty";

		public const string exc = "urn:schemas-microsoft-com:xml-analysis:exception";

		public const string soap = "http://schemas.xmlsoap.org/soap/envelope/";

		public const string mrs = "http://schemas.microsoft.com/analysisservices/2003/xmla-multipleresults";

		public const string ddl = "http://schemas.microsoft.com/analysisservices/2003/engine";

		public const string ddl2 = "http://schemas.microsoft.com/analysisservices/2003/engine/2";

		public const string ddl2_2 = "http://schemas.microsoft.com/analysisservices/2003/engine/2/2";

		public const string ddl100_100 = "http://schemas.microsoft.com/analysisservices/2008/engine/100/100";

		public const string ddl200 = "http://schemas.microsoft.com/analysisservices/2010/engine/200";

		public const string ddl200_200 = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200";

		public const string ddl300 = "http://schemas.microsoft.com/analysisservices/2011/engine/300";

		public const string ddl300_300 = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300";

		public const string ddl400 = "http://schemas.microsoft.com/analysisservices/2012/engine/400";

		public const string ddl400_400 = "http://schemas.microsoft.com/analysisservices/2012/engine/400/400";

		public const string ddl500 = "http://schemas.microsoft.com/analysisservices/2013/engine/500";

		public const string ddl500_500 = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500";

		public const string tmddl = "http://schemas.microsoft.com/analysisservices/2014/engine";
	}

	internal static class XNS
	{
		public static XNamespace xsd = "http://www.w3.org/2001/XMLSchema";

		public static XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";

		public static XNamespace sql = "urn:schemas-microsoft-com:xml-sql";

		public static XNamespace ana = "urn:schemas-microsoft-com:xml-analysis";

		public static XNamespace rst = "urn:schemas-microsoft-com:xml-analysis:rowset";

		public static XNamespace empty = "urn:schemas-microsoft-com:xml-analysis:empty";

		public static XNamespace exc = "urn:schemas-microsoft-com:xml-analysis:exception";

		public static XNamespace soap = "http://schemas.xmlsoap.org/soap/envelope/";

		public static XNamespace mrs = "http://schemas.microsoft.com/analysisservices/2003/xmla-multipleresults";

		public static XNamespace ddl = "http://schemas.microsoft.com/analysisservices/2003/engine";

		public static XNamespace ddl2 = "http://schemas.microsoft.com/analysisservices/2003/engine/2";

		public static XNamespace ddl2_2 = "http://schemas.microsoft.com/analysisservices/2003/engine/2/2";

		public static XNamespace ddl100_100 = "http://schemas.microsoft.com/analysisservices/2008/engine/100/100";

		public static XNamespace ddl200 = "http://schemas.microsoft.com/analysisservices/2010/engine/200";

		public static XNamespace ddl200_200 = "http://schemas.microsoft.com/analysisservices/2010/engine/200/200";

		public static XNamespace ddl300 = "http://schemas.microsoft.com/analysisservices/2011/engine/300";

		public static XNamespace ddl300_300 = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300";

		public static XNamespace ddl400 = "http://schemas.microsoft.com/analysisservices/2012/engine/400";

		public static XNamespace ddl400_400 = "http://schemas.microsoft.com/analysisservices/2012/engine/400/400";

		public static XNamespace ddl500 = "http://schemas.microsoft.com/analysisservices/2013/engine/500";

		public static XNamespace ddl500_500 = "http://schemas.microsoft.com/analysisservices/2013/engine/500/500";

		public static XNamespace tmddl = "http://schemas.microsoft.com/analysisservices/2014/engine";
	}

	internal static class DDLConstants
	{
		public static XName Create = XNS.tmddl + "Create";

		public static XName Alter = XNS.tmddl + "Alter";

		public static XName Delete = XNS.tmddl + "Delete";

		public static XName Refresh = XNS.tmddl + "Refresh";

		public static XName Rename = XNS.tmddl + "Rename";

		public static XName SequencePoint = XNS.tmddl + "SequencePoint";

		public static XName Upgrade = XNS.tmddl + "Upgrade";

		public static XName MergePartitions = XNS.tmddl + "MergePartitions";
	}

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

	internal const string XmlnsPrefix = "xmlns";

	internal const string XsdPrefix = "xsd";

	internal const string XsiPrefix = "xsi";

	internal const string SqlPrefix = "sql";

	internal const string EnvelopeNamespace = "http://schemas.xmlsoap.org/soap/envelope/";

	internal const string XmlaNamespace = "urn:schemas-microsoft-com:xml-analysis";

	internal const string RowsetNamespace = "urn:schemas-microsoft-com:xml-analysis:rowset";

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
