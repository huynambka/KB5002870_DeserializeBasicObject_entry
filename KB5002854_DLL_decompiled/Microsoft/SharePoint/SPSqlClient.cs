using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint;

[ClassInterface(ClassInterfaceType.None)]
[Guid("BDEADF22-C265-11d0-BCED-00A0C90AB50F")]
internal class SPSqlClient : ISqlClient
{
	private const int EstimatedNumberRowsets = 10;

	private int m_nCurrentRowset;

	private SqlCommand m_SqlCommand = new SqlCommand();

	private SqlQueryData m_MonitoringData;

	private SqlSession m_SqlSession;

	private SPDatabase m_database;

	private bool m_KeepConnAlive;

	private bool m_Disposed;

	internal bool m_ReadOnlyIntent;

	private Exception m_lastEx;

	protected bool m_bChunkResults = true;

	private List<StoredProcedureParameterInfo> m_storedProcedureParameters;

	private List<SPRowset> m_MultiRowsets = new List<SPRowset>(10);

	private static readonly uint SizeOfGuid = (uint)Marshal.SizeOf(typeof(Guid));

	private SPSqlClientFlags m_flags;

	private SPRowData m_rowdata;

	private static Guid s_POPPROV_EnsureTSStoredProcs = new Guid("6c89557f-b1c4-4903-a403-846c35525428");

	private static SqlDbType OleTypeToSqlType(OleDbType t)
	{
		return t switch
		{
			OleDbType.Boolean => SqlDbType.Bit, 
			OleDbType.TinyInt => SqlDbType.TinyInt, 
			OleDbType.UnsignedTinyInt => SqlDbType.TinyInt, 
			OleDbType.SmallInt => SqlDbType.SmallInt, 
			OleDbType.UnsignedSmallInt => SqlDbType.SmallInt, 
			OleDbType.Integer => SqlDbType.Int, 
			OleDbType.UnsignedInt => SqlDbType.Int, 
			OleDbType.BigInt => SqlDbType.BigInt, 
			OleDbType.UnsignedBigInt => SqlDbType.BigInt, 
			OleDbType.Single => SqlDbType.Real, 
			OleDbType.Double => SqlDbType.Float, 
			OleDbType.Guid => SqlDbType.UniqueIdentifier, 
			OleDbType.Binary => SqlDbType.VarBinary, 
			OleDbType.WChar => SqlDbType.NVarChar, 
			OleDbType.Char => SqlDbType.VarChar, 
			OleDbType.Date => SqlDbType.DateTime, 
			OleDbType.DBTimeStamp => SqlDbType.DateTime, 
			OleDbType.Variant => SqlDbType.Variant, 
			_ => SqlDbType.Udt, 
		};
	}

	private static OleDbType SystemTypeToOleType(Type t)
	{
		if (t == typeof(string))
		{
			return OleDbType.WChar;
		}
		if (t == typeof(int))
		{
			return OleDbType.Integer;
		}
		if (t == typeof(byte[]))
		{
			return OleDbType.Binary;
		}
		if (t == typeof(DateTime))
		{
			return OleDbType.DBTimeStamp;
		}
		if (t == typeof(bool))
		{
			return OleDbType.Boolean;
		}
		if (t == typeof(long))
		{
			return OleDbType.BigInt;
		}
		if (t == typeof(short))
		{
			return OleDbType.SmallInt;
		}
		if (t == typeof(byte))
		{
			return OleDbType.UnsignedTinyInt;
		}
		if (t == typeof(Guid))
		{
			return OleDbType.Guid;
		}
		if (t == typeof(double))
		{
			return OleDbType.Double;
		}
		if (t == typeof(float))
		{
			return OleDbType.Single;
		}
		if (t == typeof(object))
		{
			return OleDbType.Variant;
		}
		if (t == typeof(DBNull))
		{
			return OleDbType.Variant;
		}
		return OleDbType.Error;
	}

	public virtual void Reset()
	{
		Reset(disposing: false);
	}

	protected virtual SPRowset CreateNewRowset()
	{
		return new SPRowset();
	}

	public virtual void Reset(bool disposing)
	{
		ResetForRowSet(disposing);
		m_SqlCommand.Dispose();
		m_SqlCommand = null;
		m_lastEx = null;
		if (!disposing)
		{
			m_SqlCommand = new SqlCommand();
		}
		if (m_MonitoringData != null)
		{
			m_MonitoringData.Dispose();
			m_MonitoringData = null;
		}
		m_rowdata = null;
	}

	private void ResetForRowSet(bool disposing)
	{
		m_storedProcedureParameters = null;
		m_MultiRowsets.Clear();
		if (disposing)
		{
			m_MultiRowsets = null;
		}
		m_nCurrentRowset = 0;
	}

	public void Dispose()
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.Dispose"))
		{
			if (m_Disposed)
			{
				return;
			}
			try
			{
				if (m_KeepConnAlive)
				{
					PersistentSqlSession persistentSqlSession = m_SqlSession as PersistentSqlSession;
					persistentSqlSession.Dispose();
				}
				m_SqlSession = null;
				m_database = null;
				Reset(disposing: true);
				m_Disposed = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1869899640u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", ex);
			}
		}
	}

	public void SetFlags(int spsqlFlags)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		m_flags = (SPSqlClientFlags)spsqlFlags;
	}

	public void SetDatabaseSession(Guid databaseId, Guid siteId, bool keepConnAlive, bool readOnlyIntent)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.SetDatabaseSession"))
		{
			try
			{
				m_KeepConnAlive = keepConnAlive;
				m_ReadOnlyIntent = readOnlyIntent;
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1953195362u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Setting database session for {0} and site {1}.", databaseId, siteId);
				}
				Hashtable hashtable = SPThreadContext.Get("unattachedDatabases") as Hashtable;
				SPContentDatabase sPContentDatabase = null;
				if (hashtable != null)
				{
					sPContentDatabase = (SPContentDatabase)hashtable[databaseId];
				}
				if (sPContentDatabase != null)
				{
					m_database = sPContentDatabase;
				}
				else
				{
					SPFarm local = SPFarm.Local;
					if (local == null)
					{
						throw new InvalidOperationException("farm");
					}
					m_database = (SPDatabase)local.GetObject(databaseId);
				}
				if (m_database == null)
				{
					throw new ArgumentException("invalid session ID");
				}
				if (siteId == Guid.Empty)
				{
					if (m_KeepConnAlive)
					{
						m_SqlSession = m_database.CreatePersistentSqlSession(readOnlyIntent);
					}
					else if (readOnlyIntent)
					{
						m_SqlSession = m_database.ReadOnlyIntentSqlSession;
					}
					else
					{
						m_SqlSession = m_database.SqlSession;
					}
				}
				else
				{
					SqlPartitionKey sqlPartitionKey = new SqlPartitionKey(siteId);
					sqlPartitionKey.PartitionType = SqlPartitionType.SiteId;
					if (m_KeepConnAlive)
					{
						m_SqlSession = m_database.CreatePersistentSessionForPartitionKey(sqlPartitionKey, readOnlyIntent);
					}
					else
					{
						m_SqlSession = m_database.CreateSqlSessionForPartitionKey(sqlPartitionKey, m_database.ConnectToUpgradeSnapshot, readOnlyIntent);
					}
				}
				if (m_database is SPContentDatabase)
				{
					m_SqlSession.LogIOStatistics = true;
				}
				else
				{
					m_SqlSession.LogIOStatistics = false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1768513895u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error setting database session with Id={0} and Site={2}. {1}", databaseId, ex, siteId);
				throw;
			}
		}
	}

	public void SetCommand(IntPtr queryText, uint lenQueryText, bool isStoredProc)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.SetCommand"))
		{
			m_MonitoringData = new SqlQueryData();
			m_SqlCommand.CommandText = Marshal.PtrToStringUni(queryText, (int)lenQueryText);
			if (isStoredProc)
			{
				SPStoredProceduresConfig.Ensure();
				SPStoredProceduresContent.Ensure();
				SPStoredProceduresSiteMap.Ensure();
				if (!SPKillSwitch.IsActivated(s_POPPROV_EnsureTSStoredProcs, "10/3/2017", "EnsureTSStoredProcs"))
				{
					SPStoredProceduresTimerService.Ensure();
				}
				m_SqlCommand.CommandType = CommandType.StoredProcedure;
				m_storedProcedureParameters = SPStoredProcedures.GetParameters(m_SqlCommand.CommandText, out var _);
			}
			else
			{
				m_SqlCommand.CommandType = CommandType.Text;
			}
		}
	}

	public int BindInt64InputParam(string strParamName, long iVal)
	{
		int count = m_SqlCommand.Parameters.Count;
		SqlParameter sqlParameter = m_SqlCommand.Parameters.Add(strParamName, SqlDbType.BigInt);
		sqlParameter.Value = iVal;
		return count;
	}

	public int BindIntInputParam(string strParamName, int iVal)
	{
		int count = m_SqlCommand.Parameters.Count;
		SqlParameter sqlParameter = m_SqlCommand.Parameters.Add(strParamName, SqlDbType.Int);
		sqlParameter.Value = iVal;
		return count;
	}

	public int BindGuidInputParam(string strParamName, Guid guid)
	{
		int count = m_SqlCommand.Parameters.Count;
		SqlParameter sqlParameter = m_SqlCommand.Parameters.Add(strParamName, SqlDbType.UniqueIdentifier);
		sqlParameter.Value = guid;
		return count;
	}

	public int BindDateTimeInputParam(string strParamName, ulong ullTicks)
	{
		int count = m_SqlCommand.Parameters.Count;
		SqlParameter sqlParameter = m_SqlCommand.Parameters.Add(strParamName, SqlDbType.DateTime);
		sqlParameter.Value = new SqlDateTime((int)(ullTicks >> 32), (int)(ullTicks & 0xFFFFFFFFu));
		return count;
	}

	public int BindStringInputParam(string strParamName, string str, uint nMaxLength)
	{
		int count = m_SqlCommand.Parameters.Count;
		SqlParameter sqlParameter = m_SqlCommand.Parameters.Add(strParamName, SqlDbType.NVarChar);
		sqlParameter.Value = str;
		sqlParameter.Size = ((nMaxLength < 4000) ? 4000 : (-1));
		return count;
	}

	public int BindImageInputParam(string strParamName, IntPtr data, uint cbLength)
	{
		int count = m_SqlCommand.Parameters.Count;
		SqlParameter sqlParameter = m_SqlCommand.Parameters.Add(strParamName, SqlDbType.VarBinary);
		if (data == IntPtr.Zero)
		{
			sqlParameter.Value = DBNull.Value;
		}
		else
		{
			byte[] array = new byte[cbLength];
			Marshal.Copy(data, array, 0, (int)cbLength);
			sqlParameter.Value = array;
		}
		sqlParameter.Size = ((cbLength < 8000) ? 8000 : (-1));
		return count;
	}

	private string GetPlaceholderParamName(int index)
	{
		return string.Format(CultureInfo.InvariantCulture, "@wssp{0}", new object[1] { index });
	}

	private int PlaceholderBind(SqlDbType dbType, ParameterDirection direction)
	{
		int count = m_SqlCommand.Parameters.Count;
		if (m_SqlCommand.CommandType == CommandType.StoredProcedure)
		{
			StoredProcedureParameterInfo storedProcedureParameterInfo = m_storedProcedureParameters[count];
			_ = storedProcedureParameterInfo.Output;
			SqlParameter sqlParameter = m_SqlCommand.Parameters.Add(storedProcedureParameterInfo.Name, storedProcedureParameterInfo.DbType);
			if (storedProcedureParameterInfo.Size > 0)
			{
				sqlParameter.Size = storedProcedureParameterInfo.Size;
			}
			sqlParameter.Direction = direction;
		}
		else
		{
			string placeholderParamName = GetPlaceholderParamName(count);
			SqlParameter sqlParameter2 = m_SqlCommand.Parameters.Add(placeholderParamName, dbType);
			sqlParameter2.Direction = direction;
		}
		return count;
	}

	private int PlaceholderBindInput(SqlDbType dbType, object value)
	{
		return PlaceholderBindWithData(ParameterDirection.Input, dbType, value);
	}

	public void PlaceholderBindInputTVPR8(int tvpParam, int rowOrd, int colOrd, double value)
	{
		PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
	}

	public void PlaceholderBindInputTVPDATE(int tvpParam, int rowOrd, int colOrd, DateTime value)
	{
		PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
	}

	public void PlaceholderBindInputTVPGUID(int tvpParam, int rowOrd, int colOrd, Guid value)
	{
		PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
	}

	public void PlaceholderBindInputTVPBOOL(int tvpParam, int rowOrd, int colOrd, bool value)
	{
		PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
	}

	public void PlaceholderBindInputTVPI4(int tvpParam, int rowOrd, int colOrd, int value)
	{
		PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
	}

	public void PlaceholderBindInputTVPUI1(int tvpParam, int rowOrd, int colOrd, byte value)
	{
		PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
	}

	public void PlaceholderBindInputTVPI8(int tvpParam, int rowOrd, int colOrd, long value)
	{
		PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
	}

	public void PlaceholderBindInputTVPWSTR(int tvpParam, int rowOrd, int colOrd, IntPtr ptr, uint len)
	{
		if (ptr == IntPtr.Zero)
		{
			PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, null);
			return;
		}
		string value = ((len != 0) ? Marshal.PtrToStringUni(ptr, (int)len) : string.Empty);
		PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
	}

	public void PlaceholderBindInputTVPBYTES(int tvpParam, int rowOrd, int colOrd, IntPtr ptr, uint len)
	{
		if (ptr == IntPtr.Zero)
		{
			PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, null);
			return;
		}
		byte[] array = new byte[len];
		Marshal.Copy(ptr, array, 0, (int)len);
		PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, array);
	}

	public void PlaceholderBindInputTVPParam(int tvpParam, int rowOrd, int colOrd, object value)
	{
		DataTable dataTable = (DataTable)m_SqlCommand.Parameters[tvpParam].Value;
		while (dataTable.Rows.Count <= rowOrd)
		{
			dataTable.Rows.Add(dataTable.NewRow());
		}
		dataTable.Rows[rowOrd][colOrd] = value;
	}

	public int PlaceholderBindInputTVPForAdHoc(string typeName)
	{
		int num = PlaceholderBind(SqlDbType.Structured, ParameterDirection.Input);
		SqlParameter param = m_SqlCommand.Parameters[num];
		SPSqlSchema.SchemaLatest.TVPs[typeName].BindToSqlParameter(param);
		return num;
	}

	public int PlaceholderBindInputTVPForSproc()
	{
		int num = PlaceholderBind(SqlDbType.Structured, ParameterDirection.Input);
		StoredProcedureParameterInfo storedProcedureParameterInfo = m_storedProcedureParameters[num];
		SqlParameter param = m_SqlCommand.Parameters[num];
		SPSqlSchema.SchemaLatest.TVPs[storedProcedureParameterInfo.TypeName].BindToSqlParameter(param);
		return num;
	}

	public int PlaceholderBindInputBOOL(bool value)
	{
		return PlaceholderBindInput(SqlDbType.Bit, value);
	}

	public int PlaceholderBindInputUI1(byte value)
	{
		return PlaceholderBindInput(SqlDbType.TinyInt, value);
	}

	public int PlaceholderBindInputI1(sbyte value)
	{
		return PlaceholderBindInput(SqlDbType.TinyInt, (byte)value);
	}

	public int PlaceholderBindInputI2(short value)
	{
		return PlaceholderBindInput(SqlDbType.SmallInt, value);
	}

	public int PlaceholderBindInputUI2(ushort value)
	{
		return PlaceholderBindInput(SqlDbType.SmallInt, (short)value);
	}

	public int PlaceholderBindInputI4(int value)
	{
		return PlaceholderBindInput(SqlDbType.Int, value);
	}

	public int PlaceholderBindInputUI4(uint value)
	{
		return PlaceholderBindInput(SqlDbType.Int, (int)value);
	}

	public int PlaceholderBindInputR4(float value)
	{
		return PlaceholderBindInput(SqlDbType.Real, value);
	}

	public int PlaceholderBindInputR8(double value)
	{
		return PlaceholderBindInput(SqlDbType.Float, value);
	}

	public int PlaceholderBindInputI8(long value)
	{
		return PlaceholderBindInput(SqlDbType.BigInt, value);
	}

	public int PlaceholderBindInputUI8(ulong value)
	{
		return PlaceholderBindInput(SqlDbType.BigInt, (long)value);
	}

	public int PlaceholderBindInputDATE(DateTime value)
	{
		return PlaceholderBindInput(SqlDbType.DateTime, value);
	}

	public int PlaceholderBindInputDBTIMESTAMP(ulong ticks)
	{
		SqlDateTime sqlDateTime = new SqlDateTime((int)(ticks >> 32), (int)(ticks & 0xFFFFFFFFu));
		return PlaceholderBindInput(SqlDbType.DateTime, sqlDateTime);
	}

	public int PlaceholderBindInputGUID(Guid value)
	{
		return PlaceholderBindInput(SqlDbType.UniqueIdentifier, value);
	}

	public int PlaceholderBindInputSTR(IntPtr ptr, uint len)
	{
		if (ptr == IntPtr.Zero)
		{
			return PlaceholderBindInputNULL(129);
		}
		string value = ((len != 0) ? SPStringCallback.ConvertNativeUTF8String(ptr, (int)len) : string.Empty);
		return PlaceholderBindInput(SqlDbType.VarChar, value);
	}

	public int PlaceholderBindInputWSTR(IntPtr ptr, uint len)
	{
		if (ptr == IntPtr.Zero)
		{
			return PlaceholderBindInputNULL(130);
		}
		string value = ((len != 0) ? Marshal.PtrToStringUni(ptr, (int)len) : string.Empty);
		return PlaceholderBindInput(SqlDbType.NVarChar, value);
	}

	public int PlaceholderBindInputBYTES(IntPtr ptr, uint len)
	{
		if (ptr == IntPtr.Zero)
		{
			return PlaceholderBindInputNULL(128);
		}
		byte[] array = new byte[len];
		Marshal.Copy(ptr, array, 0, (int)len);
		return PlaceholderBindInput(SqlDbType.VarBinary, array);
	}

	public int PlaceholderBindInputNULL(ushort dbtype, bool isSqlMax = false)
	{
		SqlDbType dbType = OleTypeToSqlType((OleDbType)dbtype);
		int num = PlaceholderBindInput(dbType, DBNull.Value);
		if (isSqlMax)
		{
			SqlParameter sqlParameter = m_SqlCommand.Parameters[num];
			sqlParameter.Size = -1;
		}
		return num;
	}

	private int PlaceholderBindInputOutput(SqlDbType dbType, object value)
	{
		return PlaceholderBindWithData(ParameterDirection.InputOutput, dbType, value);
	}

	private int PlaceholderBindWithData(ParameterDirection dir, SqlDbType dbType, object value)
	{
		int num = PlaceholderBind(dbType, dir);
		SqlParameter sqlParameter = m_SqlCommand.Parameters[num];
		sqlParameter.Value = value;
		if (value is byte[])
		{
			byte[] array = (byte[])value;
			if (array.Length < 8000)
			{
				sqlParameter.Size = 8000;
			}
			else
			{
				sqlParameter.Size = -1;
			}
		}
		else if (value is string text)
		{
			if (text.Length < 4000)
			{
				sqlParameter.Size = 4000;
			}
			else
			{
				sqlParameter.Size = -1;
			}
		}
		return num;
	}

	public int PlaceholderBindOutput(ushort dbtype, uint cbMax)
	{
		SqlDbType sqlDbType = OleTypeToSqlType((OleDbType)dbtype);
		int num = PlaceholderBind(sqlDbType, ParameterDirection.Output);
		SqlParameter sqlParameter = m_SqlCommand.Parameters[num];
		if (m_SqlCommand.CommandType != CommandType.StoredProcedure && (sqlDbType == SqlDbType.VarBinary || sqlDbType == SqlDbType.VarChar || sqlDbType == SqlDbType.NVarChar))
		{
			sqlParameter.Size = (int)cbMax;
		}
		return num;
	}

	public int PlaceholderBindInputOutputBOOL(bool value)
	{
		return PlaceholderBindInputOutput(SqlDbType.Bit, value);
	}

	public int PlaceholderBindInputOutputUI1(byte value)
	{
		return PlaceholderBindInputOutput(SqlDbType.TinyInt, value);
	}

	public int PlaceholderBindInputOutputI4(int value)
	{
		return PlaceholderBindInputOutput(SqlDbType.Int, value);
	}

	public int PlaceholderBindInputOutputWSTR(string value)
	{
		return PlaceholderBindInputOutput(SqlDbType.NVarChar, value);
	}

	public int PlaceholderBindReturnValue()
	{
		return PlaceholderBind(SqlDbType.Int, ParameterDirection.ReturnValue);
	}

	public void GetPlaceholderOutput(int ordinal, ref IntPtr dataPtr, uint maxLen, IntPtr lengthPtr)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.GetPlaceholderOutput"))
		{
			try
			{
				if (m_lastEx != null)
				{
					throw new InvalidOperationException();
				}
				SqlParameter sqlParameter = m_SqlCommand.Parameters[ordinal];
				object value = sqlParameter.Value;
				CopyOutputParam(dataPtr, maxLen, value, sqlParameter.SqlDbType, out var bytesCopied);
				if (!(lengthPtr != IntPtr.Zero))
				{
					return;
				}
				switch (sqlParameter.SqlDbType)
				{
				case SqlDbType.NChar:
				case SqlDbType.NText:
				case SqlDbType.NVarChar:
					if (bytesCopied < 2)
					{
						Marshal.WriteInt64(lengthPtr, 0L);
					}
					else
					{
						Marshal.WriteInt64(lengthPtr, (int)(bytesCopied / 2 - 1));
					}
					break;
				case SqlDbType.Char:
				case SqlDbType.Text:
				case SqlDbType.VarChar:
					if (bytesCopied < 1)
					{
						Marshal.WriteInt64(lengthPtr, 0L);
					}
					else
					{
						Marshal.WriteInt64(lengthPtr, (int)(bytesCopied - 1));
					}
					break;
				default:
					Marshal.WriteInt64(lengthPtr, (int)bytesCopied);
					break;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1768513903u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", ex);
				throw;
			}
		}
	}

	public unsafe void CopyOutputParam(IntPtr dataPtr, uint maxBytes, object value, SqlDbType dbType, out uint bytesCopied)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.CopyOutputParam"))
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value is DBNull)
			{
				SPKernel32.ZeroMemory(dataPtr, maxBytes);
				bytesCopied = 0u;
				return;
			}
			switch (dbType)
			{
			case SqlDbType.BigInt:
				Marshal.WriteInt64(dataPtr, (long)value);
				bytesCopied = 8u;
				break;
			case SqlDbType.Int:
				Marshal.WriteInt32(dataPtr, (int)value);
				bytesCopied = 4u;
				break;
			case SqlDbType.SmallInt:
				Marshal.WriteInt16(dataPtr, (short)value);
				bytesCopied = 2u;
				break;
			case SqlDbType.Bit:
				Marshal.WriteByte(dataPtr, Convert.ToByte((bool)value));
				bytesCopied = 1u;
				break;
			case SqlDbType.TinyInt:
				Marshal.WriteByte(dataPtr, (byte)value);
				bytesCopied = 1u;
				break;
			case SqlDbType.Real:
			{
				float[] source3 = new float[1] { (float)value };
				Marshal.Copy(source3, 0, dataPtr, 1);
				bytesCopied = 4u;
				break;
			}
			case SqlDbType.Float:
			{
				double[] source2 = new double[1] { (double)value };
				Marshal.Copy(source2, 0, dataPtr, 1);
				bytesCopied = 8u;
				break;
			}
			case SqlDbType.UniqueIdentifier:
			{
				byte[] array3 = ((Guid)value).ToByteArray();
				Marshal.Copy(array3, 0, dataPtr, array3.Length);
				bytesCopied = Math.Min(maxBytes, (uint)array3.Length);
				break;
			}
			case SqlDbType.Binary:
			case SqlDbType.Image:
			case SqlDbType.VarBinary:
			{
				byte[] array2 = (byte[])value;
				if (maxBytes < array2.Length)
				{
					throw new InternalBufferOverflowException();
				}
				bytesCopied = Math.Min(maxBytes, (uint)array2.Length);
				Marshal.Copy(array2, 0, dataPtr, (int)bytesCopied);
				break;
			}
			case SqlDbType.Char:
			case SqlDbType.Text:
			case SqlDbType.VarChar:
			{
				byte[] array = Encoding.Convert(Encoding.Unicode, Encoding.UTF8, Encoding.Unicode.GetBytes((string)value));
				if (maxBytes < 1 + array.Length)
				{
					throw new InternalBufferOverflowException();
				}
				Marshal.Copy(array, 0, dataPtr, array.Length);
				Marshal.WriteByte(dataPtr, array.Length, 0);
				bytesCopied = Math.Min(maxBytes, (uint)(array.Length + 1));
				break;
			}
			case SqlDbType.NChar:
			case SqlDbType.NText:
			case SqlDbType.NVarChar:
			{
				string text = (string)value;
				if (maxBytes < 2 * (1 + text.Length))
				{
					throw new InternalBufferOverflowException();
				}
				fixed (char* src = text)
				{
					SPChunkedStringBuffer.Vmemcpystr((char*)(void*)dataPtr, src, text.Length);
				}
				Marshal.WriteByte(dataPtr, text.Length * 2, 0);
				Marshal.WriteByte(dataPtr, text.Length * 2 + 1, 0);
				bytesCopied = Math.Min(maxBytes, (uint)(2 * (text.Length + 1)));
				break;
			}
			case SqlDbType.DateTime:
			{
				double[] source = new double[1] { ((DateTime)value).ToOADate() };
				Marshal.Copy(source, 0, dataPtr, 1);
				bytesCopied = 8u;
				break;
			}
			default:
				bytesCopied = 0u;
				break;
			}
		}
	}

	private static void BuildCommandTextForExecution(SqlCommand cmd, List<StoredProcedureParameterInfo> storedProcedureParameters)
	{
		string text = cmd.CommandText.ToLower(CultureInfo.InvariantCulture) + " ";
		text = text.Replace("n'", "N'");
		string text2 = string.Empty;
		string text3 = null;
		if (cmd.CommandType == CommandType.StoredProcedure)
		{
			text = "EXEC " + text;
			for (int i = 0; i < storedProcedureParameters.Count; i++)
			{
				if (i != 0 && !string.IsNullOrEmpty(text3))
				{
					text += ", ";
				}
				StoredProcedureParameterInfo storedProcedureParameterInfo = storedProcedureParameters[i];
				SqlParameter sqlParameter = null;
				if (cmd.Parameters.Contains(storedProcedureParameterInfo.Name))
				{
					sqlParameter = cmd.Parameters[storedProcedureParameterInfo.Name];
				}
				if (sqlParameter == null)
				{
					text += storedProcedureParameterInfo.Name;
					if (storedProcedureParameterInfo.Output)
					{
						text += " OUTPUT";
					}
					continue;
				}
				string text4 = sqlParameter.ParameterName.ToLower(CultureInfo.InvariantCulture);
				if (sqlParameter.Size < 100)
				{
					if (sqlParameter.Value == null || sqlParameter.Value is DBNull)
					{
						text3 = "NULL";
					}
					else
					{
						switch (sqlParameter.SqlDbType)
						{
						case SqlDbType.Binary:
						case SqlDbType.Image:
						case SqlDbType.VarBinary:
							text3 = SPUtility.HexStringFromBytes((byte[])sqlParameter.Value);
							break;
						case SqlDbType.Bit:
							text3 = (((bool)sqlParameter.Value) ? "1" : "0");
							break;
						case SqlDbType.NChar:
						case SqlDbType.NText:
						case SqlDbType.NVarChar:
							text3 = "N'" + sqlParameter.Value.ToString() + "'";
							break;
						case SqlDbType.Char:
						case SqlDbType.DateTime:
						case SqlDbType.UniqueIdentifier:
						case SqlDbType.Text:
						case SqlDbType.VarChar:
							text3 = "'" + sqlParameter.Value.ToString() + "'";
							break;
						default:
							text3 = sqlParameter.Value.ToString();
							break;
						}
					}
				}
				else
				{
					text3 = text4;
				}
				switch (sqlParameter.Direction)
				{
				case ParameterDirection.Output:
				case ParameterDirection.InputOutput:
					text3 = text4 + " OUTPUT";
					text2 = "DECLARE " + text4 + " " + sqlParameter.SqlDbType.ToString() + "; ";
					break;
				case ParameterDirection.ReturnValue:
					text3 = string.Empty;
					break;
				}
				text += text3;
			}
		}
		else
		{
			foreach (SqlParameter parameter in cmd.Parameters)
			{
				string text5 = parameter.ParameterName.ToLower(CultureInfo.InvariantCulture);
				if (parameter.Size < 100)
				{
					if (parameter.Value == null || parameter.Value is DBNull)
					{
						text3 = "NULL";
					}
					else
					{
						switch (parameter.SqlDbType)
						{
						case SqlDbType.Binary:
						case SqlDbType.Image:
						case SqlDbType.VarBinary:
							text3 = SPUtility.HexStringFromBytes((byte[])parameter.Value);
							break;
						case SqlDbType.Bit:
							text3 = (((bool)parameter.Value) ? "1" : "0");
							break;
						case SqlDbType.NChar:
						case SqlDbType.NText:
						case SqlDbType.NVarChar:
							text3 = "N'" + parameter.Value.ToString() + "'";
							break;
						case SqlDbType.Char:
						case SqlDbType.DateTime:
						case SqlDbType.UniqueIdentifier:
						case SqlDbType.Text:
						case SqlDbType.VarChar:
							text3 = "'" + parameter.Value.ToString() + "'";
							break;
						default:
							text3 = parameter.Value.ToString();
							break;
						}
					}
				}
				else
				{
					text3 = text5;
				}
				switch (parameter.Direction)
				{
				case ParameterDirection.Output:
				case ParameterDirection.InputOutput:
					text3 = text5 + " OUTPUT";
					text2 = "DECLARE " + text5 + " " + parameter.SqlDbType.ToString() + "; ";
					break;
				}
				text = text.Replace(text5, text3);
			}
		}
		ULS.SendTraceTag(1647734836u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "SqlCommand: {0}; {1}", text2, SqlSession.SanitizeCommandText(text));
	}

	public void ExecuteQuery(bool canRetryForDeadlock, bool bDontBindRequestGuid)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.ExecuteQuery"))
		{
			SPContentDatabase sPContentDatabase = m_database as SPContentDatabase;
			try
			{
				if (sPContentDatabase != null)
				{
					SPWebApplication webApplication = sPContentDatabase.WebApplication;
					SPLargeListThrottleSettings sPLargeListThrottleSettings = ((webApplication != null) ? webApplication.LargeListThrottleSettings : null);
					if (sPLargeListThrottleSettings == null || sPLargeListThrottleSettings.IsInUnthrottledWindowNow())
					{
						m_SqlCommand.CommandTimeout = 0;
					}
					if (canRetryForDeadlock)
					{
						SPFarm farm = sPContentDatabase.Farm;
						if (farm == null || !farm.ServerDebugFlags.Contains(16))
						{
							canRetryForDeadlock = false;
						}
					}
				}
				else
				{
					m_SqlCommand.CommandTimeout = 0;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17848522u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", ex);
				throw;
			}
			try
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx))
				{
					BuildCommandTextForExecution(m_SqlCommand, m_storedProcedureParameters);
				}
			}
			catch
			{
			}
			bool bindRequestGuid = m_SqlSession != null && m_SqlSession.BindRequestGuid;
			try
			{
				if (bDontBindRequestGuid && m_SqlSession != null)
				{
					m_SqlSession.BindRequestGuid = false;
				}
				ExecuteQueryInternal(canRetryForDeadlock);
			}
			catch (SqlException ex2)
			{
				if (ex2.Number != 266 || !(m_SqlSession is PersistentSqlSession))
				{
					ULS.SendTraceTag(1680892982u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", ex2);
					m_lastEx = ex2;
					throw;
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1651798328u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", ex3);
				m_lastEx = ex3;
				throw;
			}
			finally
			{
				if (bDontBindRequestGuid && m_SqlSession != null)
				{
					m_SqlSession.BindRequestGuid = bindRequestGuid;
				}
			}
			try
			{
				ProcessQueryResults();
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(1768514169u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", ex4);
				m_lastEx = ex4;
				throw;
			}
		}
	}

	public void GetSqlErrorFromLastError(out int errorCode, out string errorMessage)
	{
		if (m_lastEx is SqlException ex)
		{
			errorCode = ex.Number;
			errorMessage = ex.Message;
		}
		else
		{
			errorCode = 0;
			errorMessage = null;
		}
	}

	internal static SPChunkedArray<byte> FillChunkedByteArrayFromReader(SqlDataReader reader, int i)
	{
		long bytes = reader.GetBytes(i, 0L, null, 0, int.MaxValue);
		SPChunkedArray<byte> sPChunkedArray = new SPChunkedArray<byte>(bytes);
		long num = 0L;
		foreach (SPArrayChunk<byte> chunk in sPChunkedArray.Chunks)
		{
			int num2 = (int)reader.GetBytes(i, num, chunk.ArrayChunk, 0, chunk.Length);
			num += num2;
		}
		return sPChunkedArray;
	}

	private void setMappedOleDBTypes(ref object[] row, ushort[] columnTypes, SqlDataReader reader)
	{
		for (int i = 0; i < row.Length; i++)
		{
			if (!reader.IsDBNull(i))
			{
				switch ((OleDbType)columnTypes[i])
				{
				case OleDbType.Binary:
				{
					long bytes = reader.GetBytes(i, 0L, null, 0, int.MaxValue);
					SPChunkedArray<byte> sPChunkedArray = new SPChunkedArray<byte>(bytes);
					long num3 = 0L;
					foreach (SPArrayChunk<byte> chunk in sPChunkedArray.Chunks)
					{
						int num4 = (int)reader.GetBytes(i, num3, chunk.ArrayChunk, 0, chunk.Length);
						num3 += num4;
					}
					row[i] = sPChunkedArray;
					break;
				}
				case OleDbType.WChar:
				{
					long chars = reader.GetChars(i, 0L, null, 0, int.MaxValue);
					SPChunkedCharArray sPChunkedCharArray = new SPChunkedCharArray(chars);
					int num = 0;
					foreach (SPArrayChunk<char> chunk2 in sPChunkedCharArray.Chunks)
					{
						int num2 = (int)reader.GetChars(i, num, chunk2.ArrayChunk, 0, chunk2.Length);
						num += num2;
					}
					row[i] = sPChunkedCharArray;
					break;
				}
				default:
					row[i] = reader.GetValue(i);
					break;
				}
			}
			else
			{
				row[i] = DBNull.Value;
			}
		}
	}

	private void ProcessRowData(SPRowData rowData)
	{
		for (int i = 0; i < rowData.ColumnCount; i++)
		{
			object obj = rowData.Row[i];
			DBNull dBNull = obj as DBNull;
			if (rowData.ColumnTypes[i] == 12 && dBNull == null)
			{
				rowData.DataTypes[i] = (ushort)SystemTypeToOleType(obj.GetType());
			}
			else
			{
				rowData.DataTypes[i] = rowData.ColumnTypes[i];
			}
			if (dBNull != null)
			{
				rowData.DataLengths[i] = -1;
			}
			else
			{
				rowData.DataLengths[i] = calculateOleDbTypeLength(obj, (OleDbType)rowData.DataTypes[i]);
			}
		}
	}

	private int calculateOleDbTypeLength(object val, OleDbType dataType)
	{
		switch (dataType)
		{
		case OleDbType.Char:
		case OleDbType.WChar:
			if (!(val is SPChunkedCharArray { Length: var length2 }))
			{
				string text = (string)val;
				return text.Length;
			}
			return length2;
		case OleDbType.Binary:
			if (!(val is SPChunkedArray<byte> { Length: var length }))
			{
				byte[] array = (byte[])val;
				return array.Length;
			}
			return length;
		case OleDbType.Guid:
			return (int)SizeOfGuid;
		case OleDbType.Double:
			return 8;
		case OleDbType.Single:
			return 4;
		case OleDbType.BigInt:
			return 8;
		case OleDbType.DBTimeStamp:
			return 8;
		case OleDbType.Integer:
			return 4;
		case OleDbType.SmallInt:
			return 2;
		case OleDbType.UnsignedTinyInt:
			return 1;
		case OleDbType.Boolean:
			return 1;
		default:
			return 0;
		}
	}

	private void ExecuteQueryInternal(bool retryfordeadlock)
	{
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
		{
			using (SPMonitoredScopeFactory.Create((m_SqlCommand.CommandType != CommandType.Text) ? TaggingUtilities.ReserveTag(6136917u) : TaggingUtilities.ReserveTag(6136918u), ULSCat.msoulscat_WSS_Database, (!string.IsNullOrEmpty(m_SqlCommand.CommandText) && m_SqlCommand.CommandText.Equals("proc_FetchDocForHttpGet")) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, (m_SqlCommand.CommandType != CommandType.Text) ? string.Format(CultureInfo.InvariantCulture, "SPSqlClient({0})", new object[1] { m_SqlCommand.CommandText }) : "SPSqlClient(RawSql)", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new SPExecutionTimeCounter(150u), new SPSqlQueryCounter(1)))
			{
				using SqlDataReader sqlDataReader = m_SqlSession.ExecuteReader(m_SqlCommand, CommandBehavior.SequentialAccess, m_MonitoringData, retryfordeadlock);
				do
				{
					SPRowset sPRowset = CreateNewRowset();
					uint fieldCount = (uint)sqlDataReader.FieldCount;
					sPRowset.ColumnNames = new string[fieldCount];
					sPRowset.ColumnTypes = new ushort[fieldCount];
					if (sPRowset.ColumnCount == 0)
					{
						continue;
					}
					for (int i = 0; i < fieldCount; i++)
					{
						sPRowset.ColumnNames[i] = sqlDataReader.GetName(i);
						Type fieldType = sqlDataReader.GetFieldType(i);
						sPRowset.ColumnTypes[i] = (ushort)SystemTypeToOleType(fieldType);
					}
					while (sqlDataReader.Read())
					{
						object[] row = new object[sPRowset.ColumnCount];
						sPRowset.Rows.Add(row);
						if (!m_bChunkResults)
						{
							sqlDataReader.GetValues(row);
						}
						else
						{
							setMappedOleDBTypes(ref row, sPRowset.ColumnTypes, sqlDataReader);
						}
					}
					m_MultiRowsets.Add(sPRowset);
				}
				while (sqlDataReader.NextResult());
			}
		}
	}

	private void ProcessQueryResults()
	{
		for (int i = 0; i < m_MultiRowsets.Count; i++)
		{
			SPRowset sPRowset = m_MultiRowsets[i];
			sPRowset.DataLengths = new int[sPRowset.RowCount * sPRowset.ColumnCount];
			sPRowset.DataTypes = new ushort[sPRowset.RowCount * sPRowset.ColumnCount];
			for (int j = 0; j < sPRowset.RowCount; j++)
			{
				for (int k = 0; k < sPRowset.ColumnCount; k++)
				{
					object obj = sPRowset.Rows[j][k];
					if (sPRowset.ColumnTypes[k] == 12 && !(obj is DBNull))
					{
						sPRowset.DataTypes[j * sPRowset.ColumnCount + k] = (ushort)SystemTypeToOleType(obj.GetType());
					}
					else
					{
						sPRowset.DataTypes[j * sPRowset.ColumnCount + k] = sPRowset.ColumnTypes[k];
					}
					if (obj is DBNull)
					{
						sPRowset.DataLengths[j * sPRowset.ColumnCount + k] = -1;
					}
					else
					{
						sPRowset.DataLengths[j * sPRowset.ColumnCount + k] = calculateOleDbTypeLength(obj, (OleDbType)sPRowset.DataTypes[j * sPRowset.ColumnCount + k]);
					}
				}
			}
		}
	}

	public bool GetRowInfo(out uint rows, out uint cols, out string[] columnNames, out ushort[] columnTypes, out ushort[] dataTypes, out int[] dataLengths)
	{
		if (m_rowdata != null && m_rowdata.ColumnCount != 0)
		{
			rows = 1u;
			cols = m_rowdata.ColumnCount;
			columnNames = m_rowdata.ColumnNames;
			columnTypes = m_rowdata.ColumnTypes;
			dataTypes = m_rowdata.DataTypes;
			dataLengths = m_rowdata.DataLengths;
			return true;
		}
		rows = 0u;
		cols = 0u;
		columnNames = null;
		columnTypes = null;
		dataTypes = null;
		dataLengths = null;
		return false;
	}

	public bool GetNextRowsetInfo(out uint rows, out uint cols, out string[] columnNames, out ushort[] columnTypes, out ushort[] dataTypes, out int[] dataLengths)
	{
		if (m_nCurrentRowset < m_MultiRowsets.Count)
		{
			SPRowset sPRowset = m_MultiRowsets[m_nCurrentRowset];
			rows = sPRowset.RowCount;
			cols = sPRowset.ColumnCount;
			columnNames = sPRowset.ColumnNames;
			columnTypes = sPRowset.ColumnTypes;
			dataTypes = sPRowset.DataTypes;
			dataLengths = sPRowset.DataLengths;
			return true;
		}
		rows = 0u;
		cols = 0u;
		columnNames = null;
		columnTypes = null;
		dataTypes = null;
		dataLengths = null;
		return false;
	}

	public unsafe void GetNextRowsetData(uint rows, uint cols, IntPtr pvOWSVariants, IntPtr pvBlobBuffer, IntPtr pvcBlobBuffer)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.GetNextRowsetData"))
		{
			SPOWSVariant* ptr = (SPOWSVariant*)(void*)pvOWSVariants;
			byte** ptr2 = (byte**)(void*)pvBlobBuffer;
			_ = (void*)pvcBlobBuffer;
			SPRowset sPRowset = null;
			sPRowset = AdvanceRowset();
			for (int i = 0; i < rows; i++)
			{
				byte* ptr3 = ptr2[i];
				for (int j = 0; j < cols; j++)
				{
					try
					{
						object obj = null;
						SPOWSVariant* ptr4 = null;
						SqlDbType sqlDbType = OleTypeToSqlType((OleDbType)sPRowset.DataTypes[i * sPRowset.ColumnCount + j]);
						ptr4 = ptr + (i * cols + j);
						if (sPRowset.DataLengths[i * sPRowset.ColumnCount + j] == -1)
						{
							ptr4->int64Val = 0L;
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)1);
							continue;
						}
						obj = sPRowset.Rows[i][j];
						switch (sqlDbType)
						{
						case SqlDbType.BigInt:
							ptr4->int64Val = (long)obj;
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)14);
							break;
						case SqlDbType.Int:
							ptr4->int32Val = (int)obj;
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)7);
							break;
						case SqlDbType.SmallInt:
							ptr4->int16Val = (short)obj;
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)8);
							break;
						case SqlDbType.Bit:
							ptr4->boolVal = Convert.ToByte((bool)obj);
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)6);
							break;
						case SqlDbType.TinyInt:
							ptr4->uint8Val = (byte)obj;
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)9);
							break;
						case SqlDbType.Float:
							ptr4->doubleVal = (double)obj;
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)10);
							break;
						case SqlDbType.UniqueIdentifier:
						{
							Guid* ptr5 = (Guid*)ptr3;
							*ptr5 = (Guid)obj;
							ptr4->guidVal = ptr5;
							ptr4->len = (uint)sizeof(Guid);
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)11);
							ptr3 += sizeof(Guid);
							break;
						}
						case SqlDbType.Binary:
						case SqlDbType.Image:
						case SqlDbType.VarBinary:
						{
							SPChunkedArray<byte> sPChunkedArray = obj as SPChunkedArray<byte>;
							ptr4->pbVal = ptr3;
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)4);
							if (sPChunkedArray != null)
							{
								ptr4->len = (uint)sPChunkedArray.Length;
								int num3 = 0;
								foreach (SPArrayChunk<byte> chunk in sPChunkedArray.Chunks)
								{
									Marshal.Copy(chunk.ArrayChunk, 0, (IntPtr)ptr3, chunk.Length);
									num3 += chunk.Length;
									ptr3 += chunk.Length;
								}
							}
							else
							{
								byte[] array = (byte[])obj;
								ptr4->len = (uint)array.Length;
								Marshal.Copy(array, 0, (IntPtr)ptr3, array.Length);
								ptr3 += array.Length;
							}
							break;
						}
						case SqlDbType.Char:
						case SqlDbType.Text:
						case SqlDbType.VarChar:
						{
							byte[] array2 = Encoding.Convert(Encoding.Unicode, Encoding.ASCII, Encoding.Unicode.GetBytes((string)obj));
							ptr4->pszVal = (sbyte*)ptr3;
							ptr4->len = (uint)array2.Length;
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)2);
							Marshal.Copy(array2, 0, (IntPtr)ptr3, array2.Length);
							ptr3 += array2.Length;
							Marshal.WriteByte((IntPtr)ptr3, 0, 0);
							ptr3++;
							break;
						}
						case SqlDbType.NChar:
						case SqlDbType.NText:
						case SqlDbType.NVarChar:
						{
							SPChunkedCharArray sPChunkedCharArray = obj as SPChunkedCharArray;
							if (((ulong)ptr3 & 1uL) == 1)
							{
								ptr3++;
							}
							ptr4->pwzVal = (char*)ptr3;
							int length;
							if (sPChunkedCharArray != null)
							{
								length = sPChunkedCharArray.Length;
								foreach (SPArrayChunk<char> chunk2 in sPChunkedCharArray.Chunks)
								{
									fixed (char* arrayChunk = chunk2.ArrayChunk)
									{
										SPChunkedStringBuffer.Vmemcpystr((char*)ptr3, arrayChunk, chunk2.Length);
									}
									ptr3 += (nint)2 * (nint)chunk2.Length;
								}
							}
							else
							{
								string text = (string)obj;
								length = text.Length;
								fixed (char* src = text)
								{
									SPChunkedStringBuffer.Vmemcpystr((char*)ptr3, src, length);
								}
								ptr3 += (nint)2 * (nint)length;
							}
							ptr4->len = (uint)length;
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)3);
							*(short*)ptr3 = 0;
							ptr3 += 2;
							break;
						}
						case SqlDbType.DateTime:
							if ((m_flags & 1) != 0)
							{
								SqlDateTime sqlDateTime = new SqlDateTime((DateTime)obj);
								ulong num = (ulong)sqlDateTime.TimeTicks;
								ulong num2 = (ulong)sqlDateTime.DayTicks;
								ptr4->int64Val = (long)(num | (num2 << 32));
							}
							else
							{
								ptr4->timeVal = ((DateTime)obj).ToOADate();
							}
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)5);
							break;
						default:
							System.Runtime.CompilerServices.Unsafe.Write(&ptr4->type, (OWSDBTYPE)15);
							break;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(947351600u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", ex);
						throw;
					}
				}
			}
		}
	}

	public void BindToFileStreamManager(object ospFileStmMgr)
	{
		((ISPFileStreamWriter)ospFileStmMgr).BindSqlCommand(m_SqlCommand, new SqlSession(m_SqlSession));
	}

	public void GetDocumentContentRow(int rowOrd, object ospFileStmMgr, ref SPDocumentBindRequest dbreq, ref SPDocumentBindResults dbres)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.GetDocumentContentRow"))
		{
			try
			{
				ISPFileStreamReader spfstm = (ISPFileStreamReader)ospFileStmMgr;
				SPRowset sPRowset;
				SPRowset contentRowset;
				if (rowOrd == 0)
				{
					sPRowset = AdvanceRowset();
					contentRowset = AdvanceRowset();
				}
				else
				{
					sPRowset = m_MultiRowsets[m_nCurrentRowset - 2];
					contentRowset = m_MultiRowsets[m_nCurrentRowset - 1];
				}
				if (sPRowset.RowCount == 0 || sPRowset.RowCount <= rowOrd)
				{
					throw new Win32Exception(1003);
				}
				SPCoordinatedStreamBufferFactory.CreateFromDocumentRowset(m_database.Id, m_SqlSession, spfstm, sPRowset.Rows[rowOrd], contentRowset, ref dbreq, ref dbres);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(372771u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to get document content data. {0}", ex);
				throw;
			}
		}
	}

	public void SkipResults()
	{
		while (m_nCurrentRowset < m_MultiRowsets.Count)
		{
			m_nCurrentRowset++;
		}
	}

	protected SPRowset AdvanceRowset()
	{
		SPRowset result = m_MultiRowsets[m_nCurrentRowset];
		m_nCurrentRowset++;
		return result;
	}
}
