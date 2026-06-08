using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Runtime.Remoting;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Data;

internal sealed class SPSqlDataReader : DbDataReader, IDataReader, IDisposable, IDataRecord
{
	private SqlDataReader m_SqlDataReader;

	public override int Depth => m_SqlDataReader.Depth;

	public override int FieldCount => m_SqlDataReader.FieldCount;

	public override bool HasRows => m_SqlDataReader.HasRows;

	public override bool IsClosed => m_SqlDataReader.IsClosed;

	public override int RecordsAffected => m_SqlDataReader.RecordsAffected;

	public override object this[int i] => m_SqlDataReader[i];

	public override object this[string name] => m_SqlDataReader[name];

	public override int VisibleFieldCount => m_SqlDataReader.VisibleFieldCount;

	internal SPSqlDataReader(SqlDataReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		m_SqlDataReader = reader;
	}

	public override ObjRef CreateObjRef(Type requestedType)
	{
		return m_SqlDataReader.CreateObjRef(requestedType);
	}

	public override bool Equals(object obj)
	{
		return m_SqlDataReader.Equals(obj);
	}

	public override bool GetBoolean(int i)
	{
		return m_SqlDataReader.GetBoolean(i);
	}

	public override long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length)
	{
		return m_SqlDataReader.GetBytes(i, dataIndex, buffer, bufferIndex, length);
	}

	public override void Close()
	{
		while (!m_SqlDataReader.IsClosed && m_SqlDataReader.NextResult())
		{
		}
		SqlQueryData fromThreadContext = SqlQueryData.GetFromThreadContext();
		try
		{
			if (fromThreadContext != null)
			{
				fromThreadContext.RefreshIOStatistics();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1075200u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Could not SQL get IO stats: {0}", ex.Message);
		}
		if (!m_SqlDataReader.IsClosed)
		{
			m_SqlDataReader.Close();
		}
	}

	public override byte GetByte(int i)
	{
		return m_SqlDataReader.GetByte(i);
	}

	public override char GetChar(int i)
	{
		return m_SqlDataReader.GetChar(i);
	}

	public override long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length)
	{
		return m_SqlDataReader.GetChars(i, dataIndex, buffer, bufferIndex, length);
	}

	public override string GetDataTypeName(int i)
	{
		return m_SqlDataReader.GetDataTypeName(i);
	}

	public override DateTime GetDateTime(int i)
	{
		return m_SqlDataReader.GetDateTime(i);
	}

	public DateTimeOffset GetDateTimeOffset(int i)
	{
		return m_SqlDataReader.GetDateTimeOffset(i);
	}

	public override decimal GetDecimal(int i)
	{
		return m_SqlDataReader.GetDecimal(i);
	}

	public override double GetDouble(int i)
	{
		return m_SqlDataReader.GetDouble(i);
	}

	public override IEnumerator GetEnumerator()
	{
		return m_SqlDataReader.GetEnumerator();
	}

	public override Type GetFieldType(int i)
	{
		return m_SqlDataReader.GetFieldType(i);
	}

	public override float GetFloat(int i)
	{
		return m_SqlDataReader.GetFloat(i);
	}

	public override Guid GetGuid(int i)
	{
		return m_SqlDataReader.GetGuid(i);
	}

	public override int GetHashCode()
	{
		return m_SqlDataReader.GetHashCode();
	}

	public override short GetInt16(int i)
	{
		return m_SqlDataReader.GetInt16(i);
	}

	public override int GetInt32(int i)
	{
		return m_SqlDataReader.GetInt32(i);
	}

	public override long GetInt64(int i)
	{
		return m_SqlDataReader.GetInt64(i);
	}

	public override string GetName(int i)
	{
		return m_SqlDataReader.GetName(i);
	}

	public override int GetOrdinal(string name)
	{
		return m_SqlDataReader.GetOrdinal(name);
	}

	public override Type GetProviderSpecificFieldType(int i)
	{
		return m_SqlDataReader.GetProviderSpecificFieldType(i);
	}

	public override object GetProviderSpecificValue(int i)
	{
		return m_SqlDataReader.GetProviderSpecificValue(i);
	}

	public override int GetProviderSpecificValues(object[] values)
	{
		return m_SqlDataReader.GetProviderSpecificValues(values);
	}

	public override DataTable GetSchemaTable()
	{
		return m_SqlDataReader.GetSchemaTable();
	}

	public SqlBinary GetSqlBinary(int i)
	{
		return m_SqlDataReader.GetSqlBinary(i);
	}

	public SqlBoolean GetSqlBoolean(int i)
	{
		return m_SqlDataReader.GetSqlBoolean(i);
	}

	public SqlByte GetSqlByte(int i)
	{
		return m_SqlDataReader.GetSqlByte(i);
	}

	public SqlBytes GetSqlBytes(int i)
	{
		return m_SqlDataReader.GetSqlBytes(i);
	}

	public SqlChars GetSqlChars(int i)
	{
		return m_SqlDataReader.GetSqlChars(i);
	}

	public SqlDateTime GetSqlDateTime(int i)
	{
		return m_SqlDataReader.GetSqlDateTime(i);
	}

	public SqlDecimal GetSqlDecimal(int i)
	{
		return m_SqlDataReader.GetSqlDecimal(i);
	}

	public SqlDouble GetSqlDouble(int i)
	{
		return m_SqlDataReader.GetSqlDouble(i);
	}

	public SqlGuid GetSqlGuid(int i)
	{
		return m_SqlDataReader.GetSqlGuid(i);
	}

	public SqlInt16 GetSqlInt16(int i)
	{
		return m_SqlDataReader.GetSqlInt16(i);
	}

	public SqlInt32 GetSqlInt32(int i)
	{
		return m_SqlDataReader.GetSqlInt32(i);
	}

	public SqlInt64 GetSqlInt64(int i)
	{
		return m_SqlDataReader.GetSqlInt64(i);
	}

	public SqlMoney GetSqlMoney(int i)
	{
		return m_SqlDataReader.GetSqlMoney(i);
	}

	public SqlSingle GetSqlSingle(int i)
	{
		return m_SqlDataReader.GetSqlSingle(i);
	}

	public SqlString GetSqlString(int i)
	{
		return m_SqlDataReader.GetSqlString(i);
	}

	public object GetSqlValue(int i)
	{
		return m_SqlDataReader.GetSqlValue(i);
	}

	public int GetSqlValues(object[] values)
	{
		return m_SqlDataReader.GetSqlValues(values);
	}

	public SqlXml GetSqlXml(int i)
	{
		return m_SqlDataReader.GetSqlXml(i);
	}

	public override string GetString(int i)
	{
		return m_SqlDataReader.GetString(i);
	}

	public TimeSpan GetTimeSpan(int i)
	{
		return m_SqlDataReader.GetTimeSpan(i);
	}

	public override object GetValue(int i)
	{
		return m_SqlDataReader.GetValue(i);
	}

	public override int GetValues(object[] values)
	{
		return m_SqlDataReader.GetValues(values);
	}

	public override object InitializeLifetimeService()
	{
		return m_SqlDataReader.InitializeLifetimeService();
	}

	public override bool IsDBNull(int i)
	{
		return m_SqlDataReader.IsDBNull(i);
	}

	public override bool NextResult()
	{
		return m_SqlDataReader.NextResult();
	}

	public override bool Read()
	{
		return m_SqlDataReader.Read();
	}

	public override string ToString()
	{
		return m_SqlDataReader.ToString();
	}
}
