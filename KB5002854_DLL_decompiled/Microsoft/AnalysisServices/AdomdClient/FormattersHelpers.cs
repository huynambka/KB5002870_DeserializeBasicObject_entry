using System;
using System.Collections;
using System.Data;
using System.Text;
using System.Xml;
using System.Xml.Schema;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class FormattersHelpers
{
	private delegate object GetValueDelegate(string s);

	private delegate string CovertToStringDelegate(object val);

	public delegate object ColumnDefinitionDelegate(int ordinal, string name, string theNamespace, string caption, Type type, bool isNested, object parent, string strColumnXsdType);

	private class EmptyRestorer : IDisposable
	{
		public void Dispose()
		{
		}
	}

	internal const string GuidColumnType = "uuid";

	internal const string XmlDocumentColumnType = "xmlDocument";

	internal const string XmlDocumentColumnDataset = "urn:schemas-microsoft-com:xml-analysis:xmlDocumentDataset";

	internal const string BinaryDataTypeName = "base64Binary";

	private const string typeKeyStr = "type";

	private const string namespaceKeyStr = "namespace";

	private const string xsdTypeNameKeyStr = "xsdTypeName";

	private const string convertTolocalTimeStr = "convertTolocalTime";

	private const string typeAttribute = "type";

	private const string occurenceUnbounded = "unbounded";

	private const string fieldAttributeName = "field";

	private const string nilAttributeName = "nil";

	private const string trueConstant = "true";

	public const int PreFirstColumn = -1;

	public const int PostLastColumn = -2;

	internal static string RowElement;

	internal static string RowElementNamespace;

	private static readonly EmptyRestorer emptyRestorer;

	private static Hashtable typeConvertersHash;

	private static Hashtable stringConvertersHash;

	private static readonly Type dateTimeType;

	static FormattersHelpers()
	{
		RowElement = "row";
		RowElementNamespace = "urn:schemas-microsoft-com:xml-analysis:rowset";
		emptyRestorer = new EmptyRestorer();
		typeConvertersHash = null;
		stringConvertersHash = null;
		dateTimeType = typeof(DateTime);
		FillInTypeConvertersHash();
		FillInStringConvertersHash();
	}

	private static object ConvertToBoolean(string s)
	{
		return XmlConvert.ToBoolean(s);
	}

	private static object ConvertToByte(string s)
	{
		return XmlConvert.ToByte(s);
	}

	private static object ConvertToChar(string s)
	{
		return XmlConvert.ToChar(s);
	}

	private static object ConvertToDateTime(string s)
	{
		return XmlConvert.ToDateTime(s, XmlDateTimeSerializationMode.RoundtripKind);
	}

	private static object ConvertToDecimal(string s)
	{
		return XmlConvert.ToDecimal(s);
	}

	private static object ConvertToDouble(string s)
	{
		return XmlConvert.ToDouble(s);
	}

	private static object ConvertToGuid(string s)
	{
		return XmlConvert.ToGuid(s);
	}

	private static object ConvertToInt16(string s)
	{
		return XmlConvert.ToInt16(s);
	}

	private static object ConvertToInt32(string s)
	{
		return XmlConvert.ToInt32(s);
	}

	private static object ConvertToInt64(string s)
	{
		return XmlConvert.ToInt64(s);
	}

	private static object ConvertToSByte(string s)
	{
		return XmlConvert.ToSByte(s);
	}

	private static object ConvertToSingle(string s)
	{
		return XmlConvert.ToSingle(s);
	}

	private static object ConvertToString(string s)
	{
		return s;
	}

	private static object ConvertToTimeSpan(string s)
	{
		return XmlConvert.ToTimeSpan(s);
	}

	private static object ConvertToUInt16(string s)
	{
		return XmlConvert.ToUInt16(s);
	}

	private static object ConvertToUInt32(string s)
	{
		return XmlConvert.ToUInt32(s);
	}

	private static object ConvertToUInt64(string s)
	{
		return XmlConvert.ToUInt64(s);
	}

	private static object ConvertToBase64(string s)
	{
		return Convert.FromBase64String(s);
	}

	private static object ConvertToObject(string s)
	{
		return s;
	}

	private static string ConvertFromBoolean(object val)
	{
		return XmlConvert.ToString((bool)val);
	}

	private static string ConvertFromByte(object val)
	{
		return XmlConvert.ToString((byte)val);
	}

	private static string ConvertFromChar(object val)
	{
		return XmlConvert.ToString((char)val);
	}

	private static string ConvertFromDateTime(object val)
	{
		return XmlConvert.ToString((DateTime)val, XmlDateTimeSerializationMode.RoundtripKind);
	}

	private static string ConvertFromDecimal(object val)
	{
		return XmlConvert.ToString((decimal)val);
	}

	private static string ConvertFromDouble(object val)
	{
		return XmlConvert.ToString((double)val);
	}

	private static string ConvertFromGuid(object val)
	{
		return XmlConvert.ToString((Guid)val);
	}

	private static string ConvertFromInt16(object val)
	{
		return XmlConvert.ToString((short)val);
	}

	private static string ConvertFromInt32(object val)
	{
		return XmlConvert.ToString((int)val);
	}

	private static string ConvertFromInt64(object val)
	{
		return XmlConvert.ToString((long)val);
	}

	private static string ConvertFromSByte(object val)
	{
		return XmlConvert.ToString((sbyte)val);
	}

	private static string ConvertFromSingle(object val)
	{
		return XmlConvert.ToString((float)val);
	}

	private static string ConvertFromTimeSpan(object val)
	{
		return XmlConvert.ToString((TimeSpan)val);
	}

	private static string ConvertFromUInt16(object val)
	{
		return XmlConvert.ToString((ushort)val);
	}

	private static string ConvertFromUInt32(object val)
	{
		return XmlConvert.ToString((uint)val);
	}

	private static string ConvertFromUInt64(object val)
	{
		return XmlConvert.ToString((ulong)val);
	}

	private static string ConvertFromBase64(object val)
	{
		return Convert.ToBase64String((byte[])val);
	}

	private FormattersHelpers()
	{
	}

	private static object ConvertFromXml(string xmlValue, Type targetType, bool convertLocalTime)
	{
		try
		{
			if (!convertLocalTime || targetType != dateTimeType)
			{
				return ((GetValueDelegate)typeConvertersHash[targetType])(xmlValue);
			}
			return ((DateTime)((GetValueDelegate)typeConvertersHash[targetType])(xmlValue)).ToLocalTime();
		}
		catch (ArgumentException result)
		{
			return result;
		}
		catch (ArithmeticException result2)
		{
			return result2;
		}
		catch (FormatException result3)
		{
			return result3;
		}
	}

	public static string ConvertToXml(object objVal)
	{
		if (stringConvertersHash[objVal.GetType()] is CovertToStringDelegate covertToStringDelegate)
		{
			return covertToStringDelegate(objVal);
		}
		return objVal.ToString();
	}

	public static bool IsNullContentElement(XmlReader reader)
	{
		return reader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance") == "true";
	}

	public static object ReadRowsetProperty(XmlReader reader, string elementName, string elementNamespace, Type type, bool throwOnInlineError, bool isArray, bool convertToLocalTime)
	{
		object result = null;
		if (isArray)
		{
			ArrayList arrayList = new ArrayList();
			Type elementType = type.GetElementType();
			object obj = null;
			while (reader.IsStartElement(elementName, elementNamespace))
			{
				obj = ReadRowsetProperty(reader, elementName, elementNamespace, elementType, throwOnInlineError, isArray: false, convertToLocalTime);
				if (obj is XmlaError)
				{
					if (throwOnInlineError)
					{
						XmlaResult xmlaResult = new XmlaResult();
						xmlaResult.Messages.Add((XmlaError)obj);
						throw XmlaResultCollection.ExceptionOnError(xmlaResult);
					}
					while (reader.IsStartElement(elementName, elementNamespace))
					{
						reader.Skip();
					}
					result = obj;
					break;
				}
				arrayList.Add(obj);
			}
			Array array = Array.CreateInstance(elementType, arrayList.Count);
			arrayList.CopyTo(array);
			result = array;
		}
		else if (!reader.IsEmptyElement)
		{
			using (GetWhitespaceHandlingRestorer(reader, WhitespaceHandling.All))
			{
				reader.ReadStartElement(elementName, elementNamespace);
				if (reader.NodeType == XmlNodeType.Text)
				{
					result = ConvertFromXml(reader.ReadString(), type, convertToLocalTime);
				}
				else
				{
					string text = ReadWhiteSpace(reader);
					if (reader.NodeType == XmlNodeType.EndElement)
					{
						result = text;
					}
					else
					{
						bool flag = false;
						bool skipElements = false;
						if (type == typeof(object) || type == typeof(string))
						{
							flag = true;
							skipElements = ((XmlaReader)reader).SkipElements;
							((XmlaReader)reader).SkipElements = false;
						}
						try
						{
							if ((result = XmlaClient.CheckAndGetRowsetError(reader, throwOnInlineError)) == null)
							{
								CheckException(reader);
								if (flag)
								{
									result = ReadPropertyXml(reader);
								}
							}
						}
						finally
						{
							if (flag)
							{
								((XmlaReader)reader).SkipElements = skipElements;
							}
						}
					}
				}
				reader.ReadEndElement();
			}
		}
		else
		{
			reader.Skip();
			result = ConvertFromXml(string.Empty, type, convertToLocalTime);
		}
		return result;
	}

	public static void CheckException(XmlReader reader)
	{
		XmlaClient.CheckForException(reader, null, throwIfError: true);
	}

	public static object ReadDataSetProperty(XmlReader reader, Type type)
	{
		object result = null;
		if (!reader.IsEmptyElement)
		{
			using (GetWhitespaceHandlingRestorer(reader, WhitespaceHandling.All))
			{
				reader.ReadStartElement();
				if (reader.NodeType == XmlNodeType.Text)
				{
					result = ((GetValueDelegate)typeConvertersHash[type])(reader.ReadString());
				}
				else
				{
					string text = ReadWhiteSpace(reader);
					if (reader.NodeType == XmlNodeType.EndElement)
					{
						result = text;
					}
					else if ((result = XmlaClient.CheckAndGetDatasetError(reader)) == null)
					{
						CheckException(reader);
						if (type == typeof(object))
						{
							result = ReadPropertyXml(reader);
						}
					}
				}
				reader.ReadEndElement();
			}
		}
		else
		{
			reader.Read();
			result = ((GetValueDelegate)typeConvertersHash[type])(string.Empty);
		}
		return result;
	}

	public static Type GetElementType(XmlReader reader)
	{
		return GetElementType(reader, null, typeof(object));
	}

	public static Type GetElementType(XmlReader reader, string theNamespace, Type typeIfNotSpecified)
	{
		Type type = GetElementTypeInternal(reader, theNamespace);
		if (type == null)
		{
			type = typeIfNotSpecified;
		}
		return type;
	}

	public static Type GetElementType(XmlReader reader, string theNamespace, DataColumn column)
	{
		Type type = GetElementTypeInternal(reader, theNamespace);
		if (type == null)
		{
			type = GetColumnType(column);
		}
		return type;
	}

	public static Type GetColumnType(DataColumn column)
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		Type type = column.ExtendedProperties["type"] as Type;
		if (type == null)
		{
			type = column.DataType;
		}
		return type;
	}

	public static void SetColumnType(DataColumn column, Type type)
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		if (type != null)
		{
			column.ExtendedProperties["type"] = type;
		}
	}

	public static string GetColumnNamespace(DataColumn column)
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		return column.ExtendedProperties["namespace"] as string;
	}

	public static void SetColumnNamespace(DataColumn column, string theNamespace)
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		column.ExtendedProperties["namespace"] = theNamespace;
	}

	public static string GetColumnXsdTypeName(DataColumn column)
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		return column.ExtendedProperties["xsdTypeName"] as string;
	}

	public static void SetColumnXsdTypeName(DataColumn column, string theXsdTypeName)
	{
		if (column == null)
		{
			throw new ArgumentNullException("column");
		}
		column.ExtendedProperties["xsdTypeName"] = theXsdTypeName;
	}

	public static string GetColumnCaptionFromSchemaElement(XmlSchemaElement element)
	{
		XmlAttribute unhandledAttributeByName = GetUnhandledAttributeByName(element, "field");
		if (unhandledAttributeByName != null)
		{
			return unhandledAttributeByName.Value;
		}
		return element.Name;
	}

	internal static bool GetConvertToLocalTime(DataColumn column)
	{
		if (column != null && column.ExtendedProperties.ContainsKey("convertTolocalTime"))
		{
			return (bool)column.ExtendedProperties["convertTolocalTime"];
		}
		return false;
	}

	internal static void SetConvertToLocalTime(DataColumn column, bool convert)
	{
		if (column != null)
		{
			column.ExtendedProperties["convertTolocalTime"] = convert;
		}
	}

	public static void GetSchemaElementTypeAndName(XmlSchemaElement element, out Type valueType, out string typeName)
	{
		valueType = typeof(object);
		typeName = string.Empty;
		if (element.SchemaTypeName.IsEmpty || !(element.MaxOccurs > 0m))
		{
			return;
		}
		XmlSchemaDatatype xmlSchemaDatatype = ((!(element.SchemaTypeName.Namespace == "http://www.w3.org/2001/XMLSchema")) ? null : element.ElementSchemaType.Datatype);
		XmlSchemaType elementSchemaType = element.ElementSchemaType;
		if (xmlSchemaDatatype != null)
		{
			valueType = xmlSchemaDatatype.ValueType;
			typeName = element.SchemaTypeName.Name;
		}
		else if (elementSchemaType != null)
		{
			if (elementSchemaType is XmlSchemaSimpleType)
			{
				XmlSchemaSimpleType xmlSchemaSimpleType = (XmlSchemaSimpleType)elementSchemaType;
				if (xmlSchemaSimpleType.Name == "uuid")
				{
					valueType = typeof(Guid);
					typeName = xmlSchemaSimpleType.Name;
				}
			}
			else if (elementSchemaType is XmlSchemaComplexType)
			{
				XmlSchemaComplexType xmlSchemaComplexType = (XmlSchemaComplexType)elementSchemaType;
				if (xmlSchemaComplexType.Name == "xmlDocument")
				{
					valueType = typeof(string);
					typeName = xmlSchemaComplexType.Name;
				}
			}
		}
		if (element.MaxOccursString == "unbounded")
		{
			valueType = Array.CreateInstance(valueType, 0).GetType();
			typeName = valueType.ToString();
		}
	}

	public static bool IsNestedRowsetColumn(XmlSchemaElement xmlSchemaElement)
	{
		if (xmlSchemaElement != null && xmlSchemaElement.SchemaType is XmlSchemaComplexType && ((XmlSchemaComplexType)xmlSchemaElement.SchemaType).Particle is XmlSchemaSequence)
		{
			XmlSchemaSequence xmlSchemaSequence = ((XmlSchemaComplexType)xmlSchemaElement.SchemaType).Particle as XmlSchemaSequence;
			foreach (XmlSchemaObject item in xmlSchemaSequence.Items)
			{
				if (!(item is XmlSchemaElement))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public static void LoadSchema(XmlReader xmlReader, ColumnDefinitionDelegate definitionDelegate)
	{
		LoadSchema(xmlReader, definitionDelegate, requirePrePostInit: false);
	}

	public static void LoadSchema(XmlReader xmlReader, ColumnDefinitionDelegate definitionDelegate, bool requirePrePostInit)
	{
		try
		{
			xmlReader.MoveToContent();
			XmlSchema xmlSchema;
			if (xmlReader is XmlaReader)
			{
				xmlSchema = ((XmlaReader)xmlReader).ReadSchema();
			}
			else
			{
				xmlSchema = XmlSchema.Read(xmlReader, null);
				xmlReader.ReadEndElement();
			}
			xmlReader.MoveToContent();
			XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
			xmlSchemaSet.Add(xmlSchema);
			xmlSchemaSet.Compile();
			foreach (XmlSchemaObject item in xmlSchema.Items)
			{
				if (item is XmlSchemaComplexType)
				{
					XmlSchemaComplexType xmlSchemaComplexType = (XmlSchemaComplexType)item;
					if (xmlSchemaComplexType.Name == RowElement)
					{
						LoadComplexType(xmlSchemaComplexType, definitionDelegate, null, 0, requirePrePostInit);
						break;
					}
				}
			}
		}
		catch (XmlSchemaException innerException)
		{
			throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, innerException);
		}
	}

	private static void LoadComplexType(XmlSchemaComplexType complexType, ColumnDefinitionDelegate definitionDelegate, object parent, int ordinal, bool requirePrePostInit)
	{
		int num = ordinal;
		XmlSchemaSequence xmlSchemaSequence = (XmlSchemaSequence)complexType.Particle;
		if (requirePrePostInit)
		{
			definitionDelegate(-1, null, null, null, null, isNested: false, xmlSchemaSequence.Items.Count, null);
		}
		foreach (XmlSchemaElement item in xmlSchemaSequence.Items)
		{
			string name = ((item.Name != null) ? item.Name : item.QualifiedName.Name);
			string columnCaptionFromSchemaElement = GetColumnCaptionFromSchemaElement(item);
			string theNamespace = item.QualifiedName.Namespace;
			if (IsNestedRowsetColumn(item))
			{
				object obj = definitionDelegate(num, name, theNamespace, columnCaptionFromSchemaElement, null, isNested: true, parent, null);
				ColumnDefinitionDelegate columnDefinitionDelegate = obj as ColumnDefinitionDelegate;
				if (columnDefinitionDelegate == null)
				{
					columnDefinitionDelegate = definitionDelegate;
				}
				else
				{
					obj = parent;
				}
				LoadComplexType((XmlSchemaComplexType)item.ElementSchemaType, columnDefinitionDelegate, obj, 0, requirePrePostInit);
			}
			else
			{
				Type valueType = null;
				string typeName = null;
				GetSchemaElementTypeAndName(item, out valueType, out typeName);
				definitionDelegate(num, name, theNamespace, columnCaptionFromSchemaElement, valueType, isNested: false, parent, typeName);
			}
			num++;
		}
		if (requirePrePostInit)
		{
			definitionDelegate(-2, null, null, null, null, isNested: false, xmlSchemaSequence.Items.Count, null);
		}
	}

	private static Type GetElementTypeInternal(XmlReader reader, string theNamespace)
	{
		Type type = null;
		string attribute = reader.GetAttribute("type", theNamespace);
		if (attribute != null)
		{
			string[] array = attribute.Split(':');
			if (array.Length == 2)
			{
				if (!(reader.LookupNamespace(array[0]) == "http://www.w3.org/2001/XMLSchema"))
				{
					throw new AdomdUnknownResponseException(XmlaSR.UnexpectedXsiType(attribute), "");
				}
				type = NetTypeMapper.GetNetType(array[1]);
			}
			else
			{
				type = NetTypeMapper.GetNetType(attribute);
			}
			if (type == null)
			{
				throw new AdomdUnknownResponseException(XmlaSR.UnexpectedXsiType(attribute), "");
			}
		}
		return type;
	}

	private static XmlAttribute GetUnhandledAttributeByName(XmlSchemaElement element, string name)
	{
		for (int i = 0; i < element.UnhandledAttributes.Length; i++)
		{
			if (element.UnhandledAttributes[i].LocalName == name)
			{
				return element.UnhandledAttributes[i];
			}
		}
		return null;
	}

	private static void FillInTypeConvertersHash()
	{
		typeConvertersHash = new Hashtable(19);
		typeConvertersHash[typeof(bool)] = new GetValueDelegate(ConvertToBoolean);
		typeConvertersHash[typeof(byte)] = new GetValueDelegate(ConvertToByte);
		typeConvertersHash[typeof(char)] = new GetValueDelegate(ConvertToChar);
		typeConvertersHash[typeof(DateTime)] = new GetValueDelegate(ConvertToDateTime);
		typeConvertersHash[typeof(decimal)] = new GetValueDelegate(ConvertToDecimal);
		typeConvertersHash[typeof(double)] = new GetValueDelegate(ConvertToDouble);
		typeConvertersHash[typeof(Guid)] = new GetValueDelegate(ConvertToGuid);
		typeConvertersHash[typeof(short)] = new GetValueDelegate(ConvertToInt16);
		typeConvertersHash[typeof(int)] = new GetValueDelegate(ConvertToInt32);
		typeConvertersHash[typeof(long)] = new GetValueDelegate(ConvertToInt64);
		typeConvertersHash[typeof(sbyte)] = new GetValueDelegate(ConvertToSByte);
		typeConvertersHash[typeof(float)] = new GetValueDelegate(ConvertToSingle);
		typeConvertersHash[typeof(string)] = new GetValueDelegate(ConvertToString);
		typeConvertersHash[typeof(TimeSpan)] = new GetValueDelegate(ConvertToTimeSpan);
		typeConvertersHash[typeof(ushort)] = new GetValueDelegate(ConvertToUInt16);
		typeConvertersHash[typeof(uint)] = new GetValueDelegate(ConvertToUInt32);
		typeConvertersHash[typeof(ulong)] = new GetValueDelegate(ConvertToUInt64);
		typeConvertersHash[typeof(byte[])] = new GetValueDelegate(ConvertToBase64);
		typeConvertersHash[typeof(object)] = new GetValueDelegate(ConvertToObject);
	}

	private static void FillInStringConvertersHash()
	{
		stringConvertersHash = new Hashtable(17);
		stringConvertersHash[typeof(bool)] = new CovertToStringDelegate(ConvertFromBoolean);
		stringConvertersHash[typeof(byte)] = new CovertToStringDelegate(ConvertFromByte);
		stringConvertersHash[typeof(char)] = new CovertToStringDelegate(ConvertFromChar);
		stringConvertersHash[typeof(DateTime)] = new CovertToStringDelegate(ConvertFromDateTime);
		stringConvertersHash[typeof(decimal)] = new CovertToStringDelegate(ConvertFromDecimal);
		stringConvertersHash[typeof(double)] = new CovertToStringDelegate(ConvertFromDouble);
		stringConvertersHash[typeof(Guid)] = new CovertToStringDelegate(ConvertFromGuid);
		stringConvertersHash[typeof(short)] = new CovertToStringDelegate(ConvertFromInt16);
		stringConvertersHash[typeof(int)] = new CovertToStringDelegate(ConvertFromInt32);
		stringConvertersHash[typeof(long)] = new CovertToStringDelegate(ConvertFromInt64);
		stringConvertersHash[typeof(sbyte)] = new CovertToStringDelegate(ConvertFromSByte);
		stringConvertersHash[typeof(float)] = new CovertToStringDelegate(ConvertFromSingle);
		stringConvertersHash[typeof(TimeSpan)] = new CovertToStringDelegate(ConvertFromTimeSpan);
		stringConvertersHash[typeof(ushort)] = new CovertToStringDelegate(ConvertFromUInt16);
		stringConvertersHash[typeof(uint)] = new CovertToStringDelegate(ConvertFromUInt32);
		stringConvertersHash[typeof(ulong)] = new CovertToStringDelegate(ConvertFromUInt64);
		stringConvertersHash[typeof(byte[])] = new CovertToStringDelegate(ConvertFromBase64);
	}

	private static string ReadPropertyXml(XmlReader reader)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlaReader xmlaReader = reader as XmlaReader;
		bool skipElements = true;
		try
		{
			if (xmlaReader != null)
			{
				skipElements = xmlaReader.SkipElements;
				xmlaReader.SkipElements = false;
			}
			while (reader.IsStartElement())
			{
				stringBuilder.Append(reader.ReadOuterXml());
			}
		}
		finally
		{
			if (xmlaReader != null)
			{
				xmlaReader.SkipElements = skipElements;
			}
		}
		return stringBuilder.ToString();
	}

	private static IDisposable GetWhitespaceHandlingRestorer(XmlReader reader, WhitespaceHandling handling)
	{
		if (reader is XmlaReader)
		{
			return ((XmlaReader)reader).GetWhitespaceHandlingRestorer(handling);
		}
		return emptyRestorer;
	}

	private static string ReadWhiteSpace(XmlReader reader)
	{
		string text = string.Empty;
		while (reader.NodeType == XmlNodeType.Whitespace || reader.NodeType == XmlNodeType.SignificantWhitespace)
		{
			text += reader.Value;
			reader.Read();
		}
		return text;
	}
}
