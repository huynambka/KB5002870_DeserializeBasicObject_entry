using System;
using System.Data;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

internal class ThrottledIDataReader : IDataReader, IDataRecord, IDisposable
{
	private IDataReader dataReader;

	private int dataRead;

	private int throttleLevel;

	private bool throttle;

	private bool disposed;

	public IDataReader UnderlyingDataReader => dataReader;

	public int Depth => dataReader.Depth;

	public bool IsClosed => dataReader.IsClosed;

	public int RecordsAffected => dataReader.RecordsAffected;

	public int FieldCount => dataReader.FieldCount;

	public object this[string name] => dataReader[name];

	public object this[int i] => dataReader[i];

	public ThrottledIDataReader(IDataReader reader, ILoadController loadController)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		dataReader = reader;
		throttle = loadController.IsThrottleRuleEnabled((ThrottleScope)1, (ThrottleType)1);
		if (throttle)
		{
			throttleLevel = loadController.GetThrottleRuleDefault((ThrottleScope)1, (ThrottleType)1);
		}
	}

	~ThrottledIDataReader()
	{
		Dispose(disposing: false);
	}

	public virtual void Close()
	{
		dataReader.Close();
	}

	public DataTable GetSchemaTable()
	{
		return dataReader.GetSchemaTable();
	}

	public bool NextResult()
	{
		return dataReader.NextResult();
	}

	public bool Read()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (throttle && dataRead > throttleLevel)
		{
			ULS.SendTraceTag(1651079221u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Database response throttled. Maximum number of rows that can be read through the database system utility is {0}.", throttleLevel);
			bool flag = false;
			string format = (SPGlobal.IsSPO ? Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingDbResponseForSPO") : Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingDbResponse"));
			throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, format, new object[1] { throttleLevel }));
		}
		dataRead++;
		return dataReader.Read();
	}

	public bool GetBoolean(int i)
	{
		return dataReader.GetBoolean(i);
	}

	public byte GetByte(int i)
	{
		return dataReader.GetByte(i);
	}

	public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
	{
		return dataReader.GetBytes(i, fieldOffset, buffer, bufferoffset, length);
	}

	public char GetChar(int i)
	{
		return dataReader.GetChar(i);
	}

	public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
	{
		return dataReader.GetChars(i, fieldoffset, buffer, bufferoffset, length);
	}

	public IDataReader GetData(int i)
	{
		return dataReader.GetData(i);
	}

	public string GetDataTypeName(int i)
	{
		return dataReader.GetDataTypeName(i);
	}

	public DateTime GetDateTime(int i)
	{
		return dataReader.GetDateTime(i);
	}

	public decimal GetDecimal(int i)
	{
		return dataReader.GetDecimal(i);
	}

	public double GetDouble(int i)
	{
		return dataReader.GetDouble(i);
	}

	public Type GetFieldType(int i)
	{
		return dataReader.GetFieldType(i);
	}

	public float GetFloat(int i)
	{
		return dataReader.GetFloat(i);
	}

	public Guid GetGuid(int i)
	{
		return dataReader.GetGuid(i);
	}

	public short GetInt16(int i)
	{
		return dataReader.GetInt16(i);
	}

	public int GetInt32(int i)
	{
		return dataReader.GetInt32(i);
	}

	public long GetInt64(int i)
	{
		return dataReader.GetInt64(i);
	}

	public string GetName(int i)
	{
		return dataReader.GetName(i);
	}

	public int GetOrdinal(string name)
	{
		return dataReader.GetOrdinal(name);
	}

	public string GetString(int i)
	{
		return dataReader.GetString(i);
	}

	public object GetValue(int i)
	{
		return dataReader.GetValue(i);
	}

	public int GetValues(object[] values)
	{
		return dataReader.GetValues(values);
	}

	public bool IsDBNull(int i)
	{
		return dataReader.IsDBNull(i);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				dataReader.Dispose();
				dataReader.Close();
			}
			disposed = true;
		}
	}
}
