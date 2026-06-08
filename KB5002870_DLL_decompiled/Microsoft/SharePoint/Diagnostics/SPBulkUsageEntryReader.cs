using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class SPBulkUsageEntryReader : IDataReader, IDisposable, IDataRecord
{
	private short m_PartitionId;

	private IList<SPColumnDefinition> m_Columns;

	private IList<SPUsageEntry> m_Data;

	private int m_Index = -1;

	private SPKeyValuePairSerializationInfo m_CurrentInfo;

	private DateTime m_RowCreatedTime;

	private bool m_HasClosed;

	public int FieldCount => m_Columns.Count;

	public object this[int i] => GetValue(i);

	public object this[string name] => GetValue(GetOrdinal(name));

	public bool IsClosed => m_HasClosed;

	public int Depth => 0;

	public int RecordsAffected
	{
		get
		{
			if (m_Index == m_Data.Count)
			{
				return m_Data.Count;
			}
			return 0;
		}
	}

	public SPBulkUsageEntryReader(short partitionId, IList<SPColumnDefinition> columns, IList<SPUsageEntry> entries, DateTime rowCreatedTime)
	{
		m_PartitionId = partitionId;
		m_Columns = columns;
		m_Data = entries;
		m_RowCreatedTime = rowCreatedTime;
	}

	public Type GetFieldType(int i)
	{
		return SPBulkUsageDBProcessor.SqlDbTypeToCLRType(m_Columns[i].Type);
	}

	public string GetDataTypeName(int i)
	{
		return m_Columns[i].TypeName;
	}

	public string GetName(int i)
	{
		return m_Columns[i].Name;
	}

	public object GetValue(int i)
	{
		switch (i)
		{
		case 0:
			return m_PartitionId;
		case 1:
			return m_Data[m_Index].TimestampUtc;
		case 2:
			return SPUsageDatabaseSchema.GetTrimmedValue(m_Data[m_Index].MachineName, 128);
		case 3:
			return m_Data[m_Index].FarmId;
		case 4:
			return m_Data[m_Index].SiteSubscriptionId;
		case 5:
			return SPUsageDatabaseSchema.GetTrimmedValue(m_Data[m_Index].User, 300);
		case 6:
			return m_Data[m_Index].CorrelationId;
		default:
		{
			if (i == m_Columns.Count - 1)
			{
				return m_RowCreatedTime;
			}
			SPColumnDefinition sPColumnDefinition = m_Columns[i];
			object rawValue = m_CurrentInfo.GetRawValue(sPColumnDefinition.Name);
			if (sPColumnDefinition.Type == SqlDbType.NVarChar)
			{
				return SPUsageDatabaseSchema.GetTrimmedValue(rawValue as string, sPColumnDefinition.Size);
			}
			return rawValue;
		}
		}
	}

	public int GetValues(object[] values)
	{
		int num = 0;
		for (num = 0; num < values.Length && num < m_Columns.Count; num++)
		{
			values[num] = GetValue(num);
		}
		return num;
	}

	public bool IsDBNull(int i)
	{
		return null == GetValue(i);
	}

	public bool GetBoolean(int i)
	{
		return (bool)GetValue(i);
	}

	public byte GetByte(int i)
	{
		return (byte)GetValue(i);
	}

	public int GetOrdinal(string name)
	{
		int result = -1;
		for (int i = 0; i < m_Columns.Count; i++)
		{
			if (m_Columns[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
	{
		byte[] array = (byte[])GetValue(i);
		long num = ((array.Length > length) ? length : array.Length);
		Array.Copy(array, 0L, buffer, bufferoffset, num);
		return num;
	}

	public char GetChar(int i)
	{
		return (char)GetValue(i);
	}

	public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
	{
		char[] array = (char[])GetValue(i);
		long num = ((array.Length > length) ? length : array.Length);
		Array.Copy(array, 0L, buffer, bufferoffset, num);
		return num;
	}

	public Guid GetGuid(int i)
	{
		return (Guid)GetValue(i);
	}

	public short GetInt16(int i)
	{
		return (short)GetValue(i);
	}

	public int GetInt32(int i)
	{
		return (int)GetValue(i);
	}

	public long GetInt64(int i)
	{
		return (long)GetValue(i);
	}

	public float GetFloat(int i)
	{
		return (float)GetValue(i);
	}

	public double GetDouble(int i)
	{
		return (double)GetValue(i);
	}

	public string GetString(int i)
	{
		return (string)GetValue(i);
	}

	public decimal GetDecimal(int i)
	{
		return (decimal)GetValue(i);
	}

	public DateTime GetDateTime(int i)
	{
		return (DateTime)GetValue(i);
	}

	public IDataReader GetData(int i)
	{
		return this;
	}

	public bool Read()
	{
		bool result = false;
		if (++m_Index < m_Data.Count)
		{
			if (!(m_Data[m_Index] is ISerializableUsageEntry serializableUsageEntry))
			{
				m_CurrentInfo = null;
			}
			else
			{
				m_CurrentInfo = new SPKeyValuePairSerializationInfo();
				serializableUsageEntry.GetObjectData(m_CurrentInfo);
				result = true;
			}
		}
		return result;
	}

	public void Close()
	{
		if (m_Data != null)
		{
			m_Data.Clear();
		}
		m_HasClosed = true;
	}

	public void Dispose()
	{
		Close();
	}

	public bool NextResult()
	{
		return false;
	}

	public DataTable GetSchemaTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		for (int i = 0; i < m_Columns.Count; i++)
		{
			dataTable.Columns.Add(new DataColumn(m_Columns[i].Name, SPBulkUsageDBProcessor.SqlDbTypeToCLRType(m_Columns[i].Type)));
		}
		return dataTable;
	}
}
