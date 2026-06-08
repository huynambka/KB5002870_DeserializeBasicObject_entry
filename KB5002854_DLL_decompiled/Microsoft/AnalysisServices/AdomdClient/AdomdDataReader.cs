using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Xml;

namespace Microsoft.AnalysisServices.AdomdClient;

public class AdomdDataReader : MarshalByRefObject, IDataReader, IDisposable, IDataRecord, IEnumerable, IXmlaDataReaderOwner
{
	public struct Enumerator : IEnumerator
	{
		private DbEnumerator enumerator;

		public IDataRecord Current => (IDataRecord)enumerator.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(AdomdDataReader dataReader, CommandBehavior commandBehavior)
		{
			bool closeReader = (CommandBehavior.CloseConnection & commandBehavior) != 0;
			enumerator = new DbEnumerator(dataReader, closeReader);
		}

		public bool MoveNext()
		{
			return enumerator.MoveNext();
		}

		public void Reset()
		{
			enumerator.Reset();
		}
	}

	private AdomdConnection connection;

	private AdomdDataReader[] embeddedReaders;

	internal XmlaDataReader XmlaDataReader { get; private set; }

	public string RowsetName => XmlaDataReader.RowsetName;

	public int Depth => XmlaDataReader.Depth;

	public int FieldCount => XmlaDataReader.FieldCount;

	public bool IsClosed => XmlaDataReader.IsClosed;

	public int RecordsAffected => -1;

	public object this[int index] => GetValue(index);

	public object this[string columnName] => XmlaDataReader[columnName];

	internal static AdomdDataReader CreateInstance(XmlReader xmlReader, CommandBehavior commandBehavior, AdomdConnection connection)
	{
		if (connection == null)
		{
			throw new ArgumentNullException("connection");
		}
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		XmlaClient.ReadUptoRoot(xmlReader);
		if (XmlaClient.IsAffectedObjectsResponseS(xmlReader))
		{
			return new AdomdAffectedObjectsReader(xmlReader, commandBehavior, connection);
		}
		return new AdomdDataReader(xmlReader, commandBehavior, connection, readerAtRoot: true);
	}

	protected AdomdDataReader(XmlReader xmlReader, CommandBehavior commandBehavior, AdomdConnection connection, bool readerAtRoot)
	{
		if (connection == null)
		{
			throw new ArgumentNullException("connection");
		}
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		this.connection = connection;
		XmlaDataReader = new XmlaDataReader(xmlReader, commandBehavior, readerAtRoot, this);
	}

	private AdomdDataReader(XmlaDataReader xmlaDataReader)
	{
		XmlaDataReader = xmlaDataReader;
	}

	public void Dispose()
	{
		Close();
	}

	public void Close()
	{
		XmlaDataReader.Close();
		if (connection != null && (XmlaDataReader.CommandBehavior & CommandBehavior.CloseConnection) != CommandBehavior.Default)
		{
			connection.OpenedReader = null;
			connection.Close();
		}
		connection = null;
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
		return GetDataReader(ordinal);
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
		object obj = XmlaDataReader.GetValue(ordinal);
		if (obj is XmlaDataReader)
		{
			obj = GetDataReader(ordinal);
		}
		return obj;
	}

	public AdomdDataReader GetDataReader(int ordinal)
	{
		if (embeddedReaders == null)
		{
			embeddedReaders = new AdomdDataReader[FieldCount];
		}
		if (embeddedReaders[ordinal] == null)
		{
			XmlaDataReader dataReader = XmlaDataReader.GetDataReader(ordinal);
			embeddedReaders[ordinal] = new AdomdDataReader(dataReader);
		}
		return embeddedReaders[ordinal];
	}

	public int GetValues(object[] values)
	{
		return XmlaDataReader.GetValues(values);
	}

	public bool IsDBNull(int ordinal)
	{
		return XmlaDataReader.IsDBNull(ordinal);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this, XmlaDataReader.CommandBehavior);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	void IXmlaDataReaderOwner.CloseConnection(bool endSession)
	{
		if (connection != null)
		{
			connection.Close(endSession);
			connection = null;
		}
	}
}
