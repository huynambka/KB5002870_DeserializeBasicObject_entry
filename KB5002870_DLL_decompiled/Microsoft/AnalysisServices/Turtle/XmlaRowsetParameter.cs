using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public class XmlaRowsetParameter : IXmlaParameter
{
	private DataTable dataTable;

	private string rows;

	private Type[] columnDataTypes;

	private IEnumerable<object[]> data;

	private string[] columnNames;

	private string[] columnFieldNames;

	private string[] columnTypes;

	public XmlaRowsetParameter(string name, DataTable dataTable)
		: base(name)
	{
		Util.Verify(dataTable != null);
		this.dataTable = dataTable;
		columnNames = new string[dataTable.Columns.Count];
		columnFieldNames = new string[dataTable.Columns.Count];
		columnTypes = new string[dataTable.Columns.Count];
		int num = 0;
		foreach (DataColumn column in dataTable.Columns)
		{
			columnNames[num] = column.ColumnName;
			columnFieldNames[num] = XmlConvert.EncodeLocalName(column.ColumnName);
			string xmlType = XmlaConstants.GetXmlType(column.DataType);
			Util.Verify(!string.IsNullOrEmpty(xmlType), "Unsupported data type '{0}'", column.DataType);
			columnTypes[num] = xmlType;
			num++;
		}
	}

	public XmlaRowsetParameter(string name, IList<string> columnNames, IList<Type> columnTypes, IEnumerable<object[]> rows)
		: base(name)
	{
		data = rows;
		int count = columnNames.Count;
		Util.Verify(count == columnTypes.Count);
		this.columnNames = columnNames.ToArray();
		columnFieldNames = new string[this.columnNames.Length];
		columnDataTypes = columnTypes.ToArray();
		this.columnTypes = new string[count];
		for (int i = 0; i < count; i++)
		{
			columnFieldNames[i] = XmlConvert.EncodeLocalName(this.columnNames[i]);
			string xmlType = XmlaConstants.GetXmlType(GetRowsetColumnType(columnTypes[i]));
			Util.Verify(!string.IsNullOrEmpty(xmlType), "Unsupported data type '{0}'", columnTypes[i]);
			this.columnTypes[i] = xmlType;
		}
	}

	public XmlaRowsetParameter(string name, IEnumerable<string> columnNames, IEnumerable<string> columnTypes, string rows)
		: base(name)
	{
		this.columnNames = columnNames.ToArray();
		columnFieldNames = this.columnNames;
		this.columnTypes = columnTypes.ToArray();
		this.rows = rows;
		Util.Verify(this.columnNames.Length == this.columnTypes.Length);
	}

	private static Type GetRowsetColumnType(Type valueType)
	{
		if (valueType == typeof(Guid))
		{
			return typeof(string);
		}
		return valueType;
	}

	public override XElement ValueAsXElement()
	{
		throw new OopsException("ValueAsXElement should not be used for rowsets");
	}

	public override void WriteValue(XmlWriter xmlWriter)
	{
		xmlWriter.WriteStartElement("Value");
		xmlWriter.WriteAttributeString("xmlns", "urn:schemas-microsoft-com:xml-analysis:rowset");
		xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
		xmlWriter.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
		WriteSchema(xmlWriter);
		WriteRows(xmlWriter);
		xmlWriter.WriteEndElement();
	}

	private void WriteSchema(XmlWriter xmlWriter)
	{
		xmlWriter.WriteStartElement("xsd", "schema", null);
		xmlWriter.WriteAttributeString("targetNamespace", "urn:schemas-microsoft-com:xml-analysis:rowset");
		xmlWriter.WriteAttributeString("xmlns", "sql", null, "urn:schemas-microsoft-com:xml-sql");
		xmlWriter.WriteAttributeString("elementFormDefault", "qualified");
		xmlWriter.WriteStartElement("xsd", "element", null);
		xmlWriter.WriteAttributeString("name", "root");
		xmlWriter.WriteStartElement("xsd", "complexType", null);
		xmlWriter.WriteStartElement("xsd", "sequence", null);
		xmlWriter.WriteAttributeString("minOccurs", "0");
		xmlWriter.WriteAttributeString("maxOccurs", "unbounded");
		xmlWriter.WriteStartElement("xsd", "element", null);
		xmlWriter.WriteAttributeString("name", "row");
		xmlWriter.WriteAttributeString("type", "row");
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("xsd", "simpleType", null);
		xmlWriter.WriteAttributeString("name", "uuid");
		xmlWriter.WriteStartElement("xsd", "restriction", null);
		xmlWriter.WriteAttributeString("base", "xsd:string");
		xmlWriter.WriteStartElement("xsd", "pattern", null);
		xmlWriter.WriteAttributeString("value", "[0-9a-zA-Z]{8}-[0-9a-zA-Z]{4}-[0-9a-zA-Z]{4}-[0-9a-zA-Z]{4}-[0-9a-zA-Z]{12}");
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("xsd", "complexType", null);
		xmlWriter.WriteAttributeString("name", "xmlDocument");
		xmlWriter.WriteStartElement("xsd", "sequence", null);
		xmlWriter.WriteElementString("xsd", "any", null, null);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("xsd", "complexType", null);
		xmlWriter.WriteAttributeString("name", "row");
		WriteXsdSequence(xmlWriter);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
	}

	private void WriteXsdSequence(XmlWriter xmlWriter)
	{
		xmlWriter.WriteStartElement("xsd", "sequence", null);
		for (int i = 0; i < columnNames.Length; i++)
		{
			xmlWriter.WriteStartElement("xsd", "element", null);
			xmlWriter.WriteAttributeString("sql", "field", null, columnNames[i]);
			xmlWriter.WriteAttributeString("name", columnFieldNames[i]);
			xmlWriter.WriteAttributeString("type", columnTypes[i]);
			xmlWriter.WriteAttributeString("minOccurs", "0");
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	private void WriteRows(XmlWriter xmlWriter)
	{
		if (rows != null)
		{
			xmlWriter.WriteRaw(rows);
		}
		else if (dataTable != null)
		{
			WriteRowsFromTable(xmlWriter);
		}
		else if (data != null)
		{
			WriteRows(xmlWriter, data);
		}
	}

	private void WriteRowsFromTable(XmlWriter xmlWriter)
	{
		int count = dataTable.Columns.Count;
		foreach (DataRow row in dataTable.Rows)
		{
			xmlWriter.WriteStartElement("row");
			for (int i = 0; i < count; i++)
			{
				object obj = row[i];
				if (obj != null && !(obj is DBNull))
				{
					WriteColValue(xmlWriter, i, obj, obj.GetType());
				}
			}
			xmlWriter.WriteEndElement();
		}
	}

	private static string UnicodeToUTF8(string unicodeString)
	{
		if (string.IsNullOrEmpty(unicodeString))
		{
			return string.Empty;
		}
		byte[] bytes = Encoding.Unicode.GetBytes(unicodeString);
		byte[] array = Encoding.Convert(Encoding.Unicode, Encoding.UTF8, bytes);
		char[] array2 = new char[Encoding.UTF8.GetCharCount(array, 0, array.Length)];
		Encoding.UTF8.GetChars(array, 0, array.Length, array2, 0);
		return new string(array2);
	}

	private string ConvertValueToXmlString(object value)
	{
		if (value == null || value is DBNull)
		{
			return null;
		}
		return ConvertValueToXmlString(value, value.GetType());
	}

	private static string ConvertValueToXmlString(object value, Type type)
	{
		if (value == null || value is DBNull)
		{
			return null;
		}
		if (type == typeof(DateTime))
		{
			return XmlConvert.ToString((DateTime)value, XmlDateTimeSerializationMode.Utc);
		}
		if (type == typeof(DateTimeOffset))
		{
			return XmlConvert.ToString((DateTimeOffset)value);
		}
		if (type == typeof(bool))
		{
			return XmlConvert.ToString((bool)value);
		}
		if (type == typeof(string))
		{
			return (string)value;
		}
		if (type == typeof(Guid))
		{
			return XmlConvert.ToString((Guid)value);
		}
		if (type == typeof(byte[]))
		{
			return Convert.ToBase64String((byte[])value);
		}
		if (type == typeof(sbyte))
		{
			return XmlConvert.ToString((sbyte)value);
		}
		if (type == typeof(short))
		{
			return XmlConvert.ToString((short)value);
		}
		if (type == typeof(int))
		{
			return XmlConvert.ToString((int)value);
		}
		if (type == typeof(long))
		{
			return XmlConvert.ToString((long)value);
		}
		if (type == typeof(byte))
		{
			return XmlConvert.ToString((byte)value);
		}
		if (type == typeof(ushort))
		{
			return XmlConvert.ToString((ushort)value);
		}
		if (type == typeof(uint))
		{
			return XmlConvert.ToString((uint)value);
		}
		if (type == typeof(ulong))
		{
			return XmlConvert.ToString((ulong)value);
		}
		if (type == typeof(float))
		{
			return XmlConvert.ToString((float)value);
		}
		if (type == typeof(double))
		{
			return XmlConvert.ToString((double)value);
		}
		if (type == typeof(decimal))
		{
			return XmlConvert.ToString((decimal)value);
		}
		throw new NotSupportedException(string.Format("Unsupported data type", type));
	}

	private void WriteRows(XmlWriter xmlWriter, IEnumerable<object[]> data)
	{
		foreach (object[] datum in data)
		{
			Util.DebugVerify(datum != null && datum.Length <= columnNames.Length);
			xmlWriter.WriteStartElement("row");
			for (int i = 0; i < datum.Length; i++)
			{
				object obj = datum[i];
				if (obj != null && !(obj is DBNull))
				{
					WriteColValue(xmlWriter, i, obj, columnDataTypes[i]);
				}
			}
			xmlWriter.WriteEndElement();
		}
	}

	private void WriteColValue(XmlWriter xmlWriter, int colIndex, object value, Type colType)
	{
		Util.DebugVerify(value != null && !(value is DBNull));
		string text = ConvertValueToXmlString(value, colType);
		Util.DebugVerify(text != null);
		xmlWriter.WriteStartElement(columnFieldNames[colIndex]);
		xmlWriter.WriteValue(UnicodeToUTF8(text));
		xmlWriter.WriteEndElement();
	}
}
