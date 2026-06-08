using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices;

public class AmoDataReader : IDataReader, IDisposable, IDataRecord, IEnumerable
{
	internal XmlaDataReader XmlaDataReader { get; private set; }

	public string RowsetName => XmlaDataReader.RowsetName;

	public XmlaResultCollection Results => XmlaDataReader.Results;

	public Dictionary<XName, string> TopLevelAttributes => XmlaDataReader.TopLevelAttributes;

	public int Depth => XmlaDataReader.Depth;

	public int FieldCount => XmlaDataReader.FieldCount;

	public bool IsClosed => XmlaDataReader.IsClosed;

	public int RecordsAffected => -1;

	public object this[int index] => XmlaDataReader[index];

	public object this[string columnName] => XmlaDataReader[columnName];

	internal AmoDataReader(XmlReader xmlReader)
	{
		XmlaDataReader = new XmlaDataReader(xmlReader, CommandBehavior.Default, isXmlReaderAtRoot: false, null);
	}

	public void Dispose()
	{
		Close();
	}

	public void Close()
	{
		XmlaDataReader.Close();
	}

	public DataTable GetSchemaTable()
	{
		return XmlaDataReader.GetSchemaTable();
	}

	public bool NextResult()
	{
		return XmlaDataReader.NextResult();
	}

	public bool Read()
	{
		return XmlaDataReader.Read();
	}

	public IDataReader GetData(int ordinal)
	{
		return XmlaDataReader.GetData(ordinal);
	}

	public bool GetBoolean(int ordinal)
	{
		return XmlaDataReader.GetBoolean(ordinal);
	}

	public byte GetByte(int ordinal)
	{
		return XmlaDataReader.GetByte(ordinal);
	}

	public long GetBytes(int ordinal, long dataIndex, byte[] buffer, int bufferIndex, int length)
	{
		return XmlaDataReader.GetBytes(ordinal, dataIndex, buffer, bufferIndex, length);
	}

	public char GetChar(int ordinal)
	{
		return XmlaDataReader.GetChar(ordinal);
	}

	public long GetChars(int ordinal, long dataIndex, char[] buffer, int bufferIndex, int length)
	{
		return XmlaDataReader.GetChars(ordinal, dataIndex, buffer, bufferIndex, length);
	}

	public string GetDataTypeName(int index)
	{
		return XmlaDataReader.GetDataTypeName(index);
	}

	public DateTime GetDateTime(int ordinal)
	{
		return XmlaDataReader.GetDateTime(ordinal);
	}

	public decimal GetDecimal(int ordinal)
	{
		return XmlaDataReader.GetDecimal(ordinal);
	}

	public double GetDouble(int ordinal)
	{
		return XmlaDataReader.GetDouble(ordinal);
	}

	public Type GetFieldType(int ordinal)
	{
		return XmlaDataReader.GetFieldType(ordinal);
	}

	public float GetFloat(int ordinal)
	{
		return XmlaDataReader.GetFloat(ordinal);
	}

	public Guid GetGuid(int ordinal)
	{
		return XmlaDataReader.GetGuid(ordinal);
	}

	public short GetInt16(int ordinal)
	{
		return XmlaDataReader.GetInt16(ordinal);
	}

	public int GetInt32(int ordinal)
	{
		return XmlaDataReader.GetInt32(ordinal);
	}

	public long GetInt64(int ordinal)
	{
		return XmlaDataReader.GetInt64(ordinal);
	}

	public string GetName(int ordinal)
	{
		return XmlaDataReader.GetName(ordinal);
	}

	public int GetOrdinal(string name)
	{
		return XmlaDataReader.GetOrdinal(name);
	}

	public string GetString(int ordinal)
	{
		return XmlaDataReader.GetString(ordinal);
	}

	public TimeSpan GetTimeSpan(int ordinal)
	{
		return XmlaDataReader.GetTimeSpan(ordinal);
	}

	public object GetValue(int ordinal)
	{
		return XmlaDataReader.GetValue(ordinal);
	}

	public int GetValues(object[] values)
	{
		return XmlaDataReader.GetValues(values);
	}

	public bool IsDBNull(int ordinal)
	{
		return XmlaDataReader.IsDBNull(ordinal);
	}

	public IEnumerator GetEnumerator()
	{
		return XmlaDataReader.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
