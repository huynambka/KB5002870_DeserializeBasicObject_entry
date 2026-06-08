using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ProjectServerDataReaderAdapter : IProjectServerDataReader, IDataReader, IDataRecord, IDisposable
{
	private readonly SqlDataReader _reader;

	public SqlDataReader SqlDataReader => _reader;

	public bool HasRows => _reader.HasRows;

	public int VisibleFieldCount => _reader.VisibleFieldCount;

	public int Depth => _reader.Depth;

	public bool IsClosed => _reader.IsClosed;

	public int RecordsAffected => _reader.RecordsAffected;

	public int FieldCount => _reader.FieldCount;

	public object this[string name] => _reader[name];

	public object this[int i] => _reader[i];

	public ProjectServerDataReaderAdapter(SqlDataReader readerToAdapt)
	{
		_reader = readerToAdapt;
	}

	public DateTimeOffset GetDateTimeOffset(int i)
	{
		return _reader.GetDateTimeOffset(i);
	}

	public IEnumerator GetEnumerator()
	{
		return _reader.GetEnumerator();
	}

	public Type GetProviderSpecificFieldType(int i)
	{
		return _reader.GetProviderSpecificFieldType(i);
	}

	public object GetProviderSpecificValue(int i)
	{
		return _reader.GetProviderSpecificValue(i);
	}

	public int GetProviderSpecificValues(object[] values)
	{
		return _reader.GetProviderSpecificValues(values);
	}

	public SqlBinary GetSqlBinary(int i)
	{
		return _reader.GetSqlBinary(i);
	}

	public SqlBoolean GetSqlBoolean(int i)
	{
		return _reader.GetSqlBoolean(i);
	}

	public SqlByte GetSqlByte(int i)
	{
		return _reader.GetSqlByte(i);
	}

	public SqlBytes GetSqlBytes(int i)
	{
		return _reader.GetSqlBytes(i);
	}

	public SqlChars GetSqlChars(int i)
	{
		return _reader.GetSqlChars(i);
	}

	public SqlDateTime GetSqlDateTime(int i)
	{
		return _reader.GetSqlDateTime(i);
	}

	public SqlDecimal GetSqlDecimal(int i)
	{
		return _reader.GetSqlDecimal(i);
	}

	public SqlDouble GetSqlDouble(int i)
	{
		return _reader.GetSqlDouble(i);
	}

	public SqlGuid GetSqlGuid(int i)
	{
		return _reader.GetSqlGuid(i);
	}

	public SqlInt16 GetSqlInt16(int i)
	{
		return _reader.GetSqlInt16(i);
	}

	public SqlInt32 GetSqlInt32(int i)
	{
		return _reader.GetSqlInt32(i);
	}

	public SqlInt64 GetSqlInt64(int i)
	{
		return _reader.GetSqlInt64(i);
	}

	public SqlMoney GetSqlMoney(int i)
	{
		return _reader.GetSqlMoney(i);
	}

	public SqlSingle GetSqlSingle(int i)
	{
		return _reader.GetSqlSingle(i);
	}

	public SqlString GetSqlString(int i)
	{
		return _reader.GetSqlString(i);
	}

	public object GetSqlValue(int i)
	{
		return _reader.GetSqlValue(i);
	}

	public int GetSqlValues(object[] values)
	{
		return _reader.GetSqlValues(values);
	}

	public SqlXml GetSqlXml(int i)
	{
		return _reader.GetSqlXml(i);
	}

	public TimeSpan GetTimeSpan(int i)
	{
		return _reader.GetTimeSpan(i);
	}

	public void Close()
	{
		_reader.Close();
	}

	public DataTable GetSchemaTable()
	{
		return _reader.GetSchemaTable();
	}

	public bool NextResult()
	{
		return _reader.NextResult();
	}

	public bool Read()
	{
		return _reader.Read();
	}

	public bool GetBoolean(int i)
	{
		return _reader.GetBoolean(i);
	}

	public byte GetByte(int i)
	{
		return _reader.GetByte(i);
	}

	public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
	{
		return _reader.GetBytes(i, fieldOffset, buffer, bufferoffset, length);
	}

	public char GetChar(int i)
	{
		return _reader.GetChar(i);
	}

	public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
	{
		return _reader.GetChars(i, fieldoffset, buffer, bufferoffset, length);
	}

	public IDataReader GetData(int i)
	{
		return _reader.GetData(i);
	}

	public string GetDataTypeName(int i)
	{
		return _reader.GetDataTypeName(i);
	}

	public DateTime GetDateTime(int i)
	{
		return _reader.GetDateTime(i);
	}

	public decimal GetDecimal(int i)
	{
		return _reader.GetDecimal(i);
	}

	public double GetDouble(int i)
	{
		return _reader.GetDouble(i);
	}

	public Type GetFieldType(int i)
	{
		return _reader.GetFieldType(i);
	}

	public float GetFloat(int i)
	{
		return _reader.GetFloat(i);
	}

	public Guid GetGuid(int i)
	{
		return _reader.GetGuid(i);
	}

	public short GetInt16(int i)
	{
		return _reader.GetInt16(i);
	}

	public int GetInt32(int i)
	{
		return _reader.GetInt32(i);
	}

	public long GetInt64(int i)
	{
		return _reader.GetInt64(i);
	}

	public string GetName(int i)
	{
		return _reader.GetName(i);
	}

	public int GetOrdinal(string name)
	{
		return _reader.GetOrdinal(name);
	}

	public string GetString(int i)
	{
		return _reader.GetString(i);
	}

	public object GetValue(int i)
	{
		return _reader.GetValue(i);
	}

	public int GetValues(object[] values)
	{
		return _reader.GetValues(values);
	}

	public bool IsDBNull(int i)
	{
		return _reader.IsDBNull(i);
	}

	public void Dispose()
	{
		_reader.Dispose();
	}
}
