using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.Office.Server.Data.Sql;

internal abstract class BulkDataReader : IDataReader, IDisposable, IDataRecord
{
	protected DataTable schemaTable = new DataTable();

	protected List<SqlBulkCopyColumnMapping> columnMappings = new List<SqlBulkCopyColumnMapping>();

	private bool isOpen = true;

	private bool disposed;

	public SqlBulkCopyColumnMapping[] ColumnMappings
	{
		get
		{
			if (columnMappings.Count == 0)
			{
				BuildSchemaTable();
				if (columnMappings.Count == 0)
				{
					throw new InvalidOperationException("BuildSchemaTable did not add columnMappings.");
				}
				if (columnMappings.Count != FieldCount)
				{
					throw new InvalidOperationException("BuildSchemaTable did not set correct columnMappings.");
				}
			}
			return columnMappings.ToArray();
		}
	}

	protected abstract string SchemaName { get; }

	protected abstract string TableName { get; }

	public int Depth => 0;

	public int FieldCount => GetSchemaTable().Columns.Count;

	public bool IsClosed => !isOpen;

	public object this[int i] => GetValue(i);

	public object this[string name] => GetValue(GetOrdinal(name));

	public int RecordsAffected => -1;

	protected abstract void BuildSchemaTable();

	protected BulkDataReader()
	{
		schemaTable.Locale = CultureInfo.InvariantCulture;
	}

	public void Close()
	{
		isOpen = false;
	}

	public bool GetBoolean(int i)
	{
		return (bool)GetValue(i);
	}

	public byte GetByte(int i)
	{
		return (byte)GetValue(i);
	}

	public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
	{
		byte[] array = (byte[])GetValue(i);
		if (buffer != null)
		{
			Array.Copy(array, fieldOffset, buffer, bufferoffset, length);
		}
		return array.LongLength;
	}

	public char GetChar(int i)
	{
		object value = GetValue(i);
		char? c = value as char?;
		char[] array = value as char[];
		string text = value as string;
		if (c.HasValue)
		{
			return c.Value;
		}
		if (array != null && array.Length == 1)
		{
			return array[0];
		}
		if (text != null && text.Length == 1)
		{
			return text[0];
		}
		throw new InvalidOperationException("GetValue did not return a Char compatible type.");
	}

	public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
	{
		object value = GetValue(i);
		string text = value as string;
		char[] array = value as char[];
		if (text != null)
		{
			array = text.ToCharArray((int)fieldoffset, length);
		}
		else if (array == null)
		{
			throw new InvalidOperationException("GetValue did not return either a Char array or a String.");
		}
		if (buffer != null)
		{
			Array.Copy(array, fieldoffset, buffer, bufferoffset, length);
		}
		return array.LongLength;
	}

	public IDataReader GetData(int i)
	{
		if (i < 0 || i >= FieldCount)
		{
			throw new ArgumentOutOfRangeException("i");
		}
		return null;
	}

	public string GetDataTypeName(int i)
	{
		return GetFieldType(i).Name;
	}

	public DateTime GetDateTime(int i)
	{
		return (DateTime)GetValue(i);
	}

	public DateTimeOffset GetDateTimeOffset(int i)
	{
		return (DateTimeOffset)GetValue(i);
	}

	public decimal GetDecimal(int i)
	{
		return (decimal)GetValue(i);
	}

	public double GetDouble(int i)
	{
		return (double)GetValue(i);
	}

	public Type GetFieldType(int i)
	{
		return GetSchemaTable().Columns[i].DataType;
	}

	public float GetFloat(int i)
	{
		return (float)this[i];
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

	public string GetName(int i)
	{
		return GetSchemaTable().Columns[i].ColumnName;
	}

	public int GetOrdinal(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		DataColumnCollection columns = GetSchemaTable().Columns;
		return columns[name].Ordinal;
	}

	public DataTable GetSchemaTable()
	{
		if (IsClosed)
		{
			throw new InvalidOperationException("The IDataReader is closed.");
		}
		if (schemaTable.Columns.Count == 0)
		{
			BuildSchemaTable();
			if (schemaTable.Columns.Count == 0)
			{
				throw new InvalidOperationException("BuildSchemaTable did not add columns' schema.");
			}
		}
		return schemaTable;
	}

	public string GetString(int i)
	{
		return (string)GetValue(i);
	}

	public TimeSpan GetTimeSpan(int i)
	{
		return (TimeSpan)GetValue(i);
	}

	public abstract object GetValue(int i);

	public int GetValues(object[] values)
	{
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		int num = Math.Min(FieldCount, values.Length);
		for (int i = 0; i < num; i++)
		{
			values[i] = GetValue(i);
		}
		return num;
	}

	public bool IsDBNull(int i)
	{
		object value = GetValue(i);
		if (value != null)
		{
			return Convert.IsDBNull(value);
		}
		return true;
	}

	public bool NextResult()
	{
		return false;
	}

	public abstract bool Read();

	protected virtual void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		disposed = true;
		if (disposing)
		{
			if (schemaTable != null)
			{
				schemaTable.Dispose();
				schemaTable = null;
			}
			columnMappings = null;
			isOpen = false;
			GC.SuppressFinalize(this);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	~BulkDataReader()
	{
		Dispose(disposing: false);
	}
}
