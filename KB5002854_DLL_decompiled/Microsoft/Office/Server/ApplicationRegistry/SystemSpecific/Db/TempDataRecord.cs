using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class TempDataRecord : IDataRecord
{
	private IList<object> fields = new List<object>();

	private IList<string> fieldNames = new List<string>();

	public int FieldCount => fieldNames.Count;

	public object this[string key]
	{
		get
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return fields[GetOrdinal(key)];
		}
		set
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (fieldNames.Contains(key))
			{
				fields[GetOrdinal(key)] = value;
				return;
			}
			fieldNames.Add(key);
			fields.Add(value);
		}
	}

	public object this[int ordinal]
	{
		get
		{
			if (ordinal < 0 || ordinal > checked(fieldNames.Count - 1))
			{
				throw new ArgumentOutOfRangeException("ordinal");
			}
			return fields[ordinal];
		}
		set
		{
			if (ordinal < 0 || ordinal > checked(fieldNames.Count - 1))
			{
				throw new ArgumentOutOfRangeException("ordinal");
			}
			fields[ordinal] = value;
		}
	}

	internal TempDataRecord()
	{
	}

	public int GetOrdinal(string key)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		for (int i = 0; i < fieldNames.Count; i = checked(i + 1))
		{
			if (key.Equals(fieldNames[i]))
			{
				return i;
			}
		}
		throw new InvalidOperationException();
	}

	public bool GetBoolean(int ordinal)
	{
		return Convert.ToBoolean(this[ordinal], CultureInfo.InvariantCulture);
	}

	public byte GetByte(int ordinal)
	{
		return Convert.ToByte(this[ordinal], CultureInfo.InvariantCulture);
	}

	public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferOffset, int length)
	{
		throw new NotImplementedException();
	}

	public char GetChar(int ordinal)
	{
		return Convert.ToChar(this[ordinal], CultureInfo.InvariantCulture);
	}

	public long GetChars(int i, long fieldOffset, char[] buffer, int bufferOffset, int length)
	{
		throw new NotImplementedException();
	}

	public IDataReader GetData(int ordinal)
	{
		throw new NotImplementedException();
	}

	public string GetDataTypeName(int ordinal)
	{
		return this[ordinal].GetType().FullName;
	}

	public DateTime GetDateTime(int ordinal)
	{
		return Convert.ToDateTime(this[ordinal], CultureInfo.InvariantCulture);
	}

	public decimal GetDecimal(int ordinal)
	{
		return Convert.ToDecimal(this[ordinal], CultureInfo.InvariantCulture);
	}

	public double GetDouble(int ordinal)
	{
		return Convert.ToDouble(this[ordinal], CultureInfo.InvariantCulture);
	}

	public Type GetFieldType(int ordinal)
	{
		return this[ordinal].GetType();
	}

	public float GetFloat(int ordinal)
	{
		return (float)this[ordinal];
	}

	public Guid GetGuid(int ordinal)
	{
		return (Guid)this[ordinal];
	}

	public short GetInt16(int ordinal)
	{
		return Convert.ToInt16(this[ordinal], CultureInfo.InvariantCulture);
	}

	public int GetInt32(int ordinal)
	{
		return Convert.ToInt32(this[ordinal], CultureInfo.InvariantCulture);
	}

	public long GetInt64(int ordinal)
	{
		return Convert.ToInt64(this[ordinal], CultureInfo.InvariantCulture);
	}

	public string GetName(int ordinal)
	{
		return fieldNames[ordinal];
	}

	public string GetString(int ordinal)
	{
		return this[ordinal].ToString();
	}

	public object GetValue(int ordinal)
	{
		return this[ordinal];
	}

	public int GetValues(object[] o)
	{
		throw new NotImplementedException();
	}

	public bool IsDBNull(int ordinal)
	{
		return this[ordinal].Equals(DBNull.Value);
	}
}
