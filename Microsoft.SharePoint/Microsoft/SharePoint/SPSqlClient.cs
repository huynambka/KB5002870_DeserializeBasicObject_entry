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

namespace Microsoft.SharePoint
{
	// Token: 0x0200151D RID: 5405
	[Guid("BDEADF22-C265-11d0-BCED-00A0C90AB50F")]
	[ClassInterface(ClassInterfaceType.None)]
	internal class SPSqlClient : ISqlClient
	{
		// Token: 0x0600DCDE RID: 56542 RVA: 0x0056F1C0 File Offset: 0x0056D3C0
		private static SqlDbType OleTypeToSqlType(OleDbType t)
		{
			if (t <= OleDbType.Guid)
			{
				switch (t)
				{
				case OleDbType.SmallInt:
					return SqlDbType.SmallInt;
				case OleDbType.Integer:
					return SqlDbType.Int;
				case OleDbType.Single:
					return SqlDbType.Real;
				case OleDbType.Double:
					return SqlDbType.Float;
				case OleDbType.Currency:
				case OleDbType.BSTR:
				case OleDbType.IDispatch:
				case OleDbType.Error:
				case OleDbType.IUnknown:
				case OleDbType.Decimal:
				case (OleDbType)15:
					break;
				case OleDbType.Date:
					return SqlDbType.DateTime;
				case OleDbType.Boolean:
					return SqlDbType.Bit;
				case OleDbType.Variant:
					return SqlDbType.Variant;
				case OleDbType.TinyInt:
					return SqlDbType.TinyInt;
				case OleDbType.UnsignedTinyInt:
					return SqlDbType.TinyInt;
				case OleDbType.UnsignedSmallInt:
					return SqlDbType.SmallInt;
				case OleDbType.UnsignedInt:
					return SqlDbType.Int;
				case OleDbType.BigInt:
					return SqlDbType.BigInt;
				case OleDbType.UnsignedBigInt:
					return SqlDbType.BigInt;
				default:
					if (t == OleDbType.Guid)
					{
						return SqlDbType.UniqueIdentifier;
					}
					break;
				}
			}
			else
			{
				switch (t)
				{
				case OleDbType.Binary:
					return SqlDbType.VarBinary;
				case OleDbType.Char:
					return SqlDbType.VarChar;
				case OleDbType.WChar:
					return SqlDbType.NVarChar;
				default:
					if (t == OleDbType.DBTimeStamp)
					{
						return SqlDbType.DateTime;
					}
					break;
				}
			}
			return SqlDbType.Udt;
		}

		// Token: 0x0600DCDF RID: 56543 RVA: 0x0056F2AC File Offset: 0x0056D4AC
		private static OleDbType SystemTypeToOleType(Type t)
		{
			OleDbType oleDbType;
			if (t == typeof(string))
			{
				oleDbType = OleDbType.WChar;
			}
			else if (t == typeof(int))
			{
				oleDbType = OleDbType.Integer;
			}
			else if (t == typeof(byte[]))
			{
				oleDbType = OleDbType.Binary;
			}
			else if (t == typeof(DateTime))
			{
				oleDbType = OleDbType.DBTimeStamp;
			}
			else if (t == typeof(bool))
			{
				oleDbType = OleDbType.Boolean;
			}
			else if (t == typeof(long))
			{
				oleDbType = OleDbType.BigInt;
			}
			else if (t == typeof(short))
			{
				oleDbType = OleDbType.SmallInt;
			}
			else if (t == typeof(byte))
			{
				oleDbType = OleDbType.UnsignedTinyInt;
			}
			else if (t == typeof(Guid))
			{
				oleDbType = OleDbType.Guid;
			}
			else if (t == typeof(double))
			{
				oleDbType = OleDbType.Double;
			}
			else if (t == typeof(float))
			{
				oleDbType = OleDbType.Single;
			}
			else if (t == typeof(object))
			{
				oleDbType = OleDbType.Variant;
			}
			else if (t == typeof(DBNull))
			{
				oleDbType = OleDbType.Variant;
			}
			else
			{
				oleDbType = OleDbType.Error;
			}
			return oleDbType;
		}

		// Token: 0x0600DCE0 RID: 56544 RVA: 0x0056F402 File Offset: 0x0056D602
		public virtual void Reset()
		{
			this.Reset(false);
		}

		// Token: 0x0600DCE1 RID: 56545 RVA: 0x0056F40B File Offset: 0x0056D60B
		protected virtual SPRowset CreateNewRowset()
		{
			return new SPRowset();
		}

		// Token: 0x0600DCE2 RID: 56546 RVA: 0x0056F414 File Offset: 0x0056D614
		public virtual void Reset(bool disposing)
		{
			this.ResetForRowSet(disposing);
			this.m_SqlCommand.Dispose();
			this.m_SqlCommand = null;
			this.m_lastEx = null;
			if (!disposing)
			{
				this.m_SqlCommand = new SqlCommand();
			}
			if (this.m_MonitoringData != null)
			{
				this.m_MonitoringData.Dispose();
				this.m_MonitoringData = null;
			}
			this.m_rowdata = null;
		}

		// Token: 0x0600DCE3 RID: 56547 RVA: 0x0056F470 File Offset: 0x0056D670
		private void ResetForRowSet(bool disposing)
		{
			this.m_storedProcedureParameters = null;
			this.m_MultiRowsets.Clear();
			if (disposing)
			{
				this.m_MultiRowsets = null;
			}
			this.m_nCurrentRowset = 0;
		}

		// Token: 0x0600DCE4 RID: 56548 RVA: 0x0056F498 File Offset: 0x0056D698
		public void Dispose()
		{
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.Dispose", new object[0]))
			{
				if (!this.m_Disposed)
				{
					try
					{
						if (this.m_KeepConnAlive)
						{
							PersistentSqlSession persistentSqlSession = this.m_SqlSession as PersistentSqlSession;
							persistentSqlSession.Dispose();
						}
						this.m_SqlSession = null;
						this.m_database = null;
						this.Reset(true);
						this.m_Disposed = true;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1869899640U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { ex });
					}
				}
			}
		}

		// Token: 0x0600DCE5 RID: 56549 RVA: 0x0056F54C File Offset: 0x0056D74C
		public void SetFlags(int spsqlFlags)
		{
			this.m_flags = (SPSqlClientFlags)spsqlFlags;
		}

		// Token: 0x0600DCE6 RID: 56550 RVA: 0x0056F558 File Offset: 0x0056D758
		public void SetDatabaseSession(Guid databaseId, Guid siteId, bool keepConnAlive, bool readOnlyIntent)
		{
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.SetDatabaseSession", new object[0]))
			{
				try
				{
					this.m_KeepConnAlive = keepConnAlive;
					this.m_ReadOnlyIntent = readOnlyIntent;
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(1953195362U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Setting database session for {0} and site {1}.", new object[] { databaseId, siteId });
					}
					Hashtable hashtable = SPThreadContext.Get("unattachedDatabases") as Hashtable;
					SPContentDatabase spcontentDatabase = null;
					if (hashtable != null)
					{
						spcontentDatabase = (SPContentDatabase)hashtable[databaseId];
					}
					if (spcontentDatabase != null)
					{
						this.m_database = spcontentDatabase;
					}
					else
					{
						SPFarm local = SPFarm.Local;
						if (local == null)
						{
							throw new InvalidOperationException("farm");
						}
						this.m_database = (SPDatabase)local.GetObject(databaseId);
					}
					if (this.m_database == null)
					{
						throw new ArgumentException("invalid session ID");
					}
					if (siteId == Guid.Empty)
					{
						if (this.m_KeepConnAlive)
						{
							this.m_SqlSession = this.m_database.CreatePersistentSqlSession(readOnlyIntent);
						}
						else if (readOnlyIntent)
						{
							this.m_SqlSession = this.m_database.ReadOnlyIntentSqlSession;
						}
						else
						{
							this.m_SqlSession = this.m_database.SqlSession;
						}
					}
					else
					{
						SqlPartitionKey sqlPartitionKey = new SqlPartitionKey(siteId);
						sqlPartitionKey.PartitionType = SqlPartitionType.SiteId;
						if (this.m_KeepConnAlive)
						{
							this.m_SqlSession = this.m_database.CreatePersistentSessionForPartitionKey(sqlPartitionKey, readOnlyIntent);
						}
						else
						{
							this.m_SqlSession = this.m_database.CreateSqlSessionForPartitionKey(sqlPartitionKey, this.m_database.ConnectToUpgradeSnapshot, readOnlyIntent);
						}
					}
					if (this.m_database is SPContentDatabase)
					{
						this.m_SqlSession.LogIOStatistics = true;
					}
					else
					{
						this.m_SqlSession.LogIOStatistics = false;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1768513895U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error setting database session with Id={0} and Site={2}. {1}", new object[] { databaseId, ex, siteId });
					throw;
				}
			}
		}

		// Token: 0x0600DCE7 RID: 56551 RVA: 0x0056F794 File Offset: 0x0056D994
		public void SetCommand(IntPtr queryText, uint lenQueryText, bool isStoredProc)
		{
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.SetCommand", new object[0]))
			{
				this.m_MonitoringData = new SqlQueryData();
				this.m_SqlCommand.CommandText = Marshal.PtrToStringUni(queryText, (int)lenQueryText);
				if (isStoredProc)
				{
					SPStoredProceduresConfig.Ensure();
					SPStoredProceduresContent.Ensure();
					SPStoredProceduresSiteMap.Ensure();
					if (!SPKillSwitch.IsActivated(SPSqlClient.s_POPPROV_EnsureTSStoredProcs, "10/3/2017", "EnsureTSStoredProcs"))
					{
						SPStoredProceduresTimerService.Ensure();
					}
					this.m_SqlCommand.CommandType = CommandType.StoredProcedure;
					bool flag;
					this.m_storedProcedureParameters = SPStoredProcedures.GetParameters(this.m_SqlCommand.CommandText, out flag);
				}
				else
				{
					this.m_SqlCommand.CommandType = CommandType.Text;
				}
			}
		}

		// Token: 0x0600DCE8 RID: 56552 RVA: 0x0056F850 File Offset: 0x0056DA50
		public int BindInt64InputParam(string strParamName, long iVal)
		{
			int count = this.m_SqlCommand.Parameters.Count;
			SqlParameter sqlParameter = this.m_SqlCommand.Parameters.Add(strParamName, SqlDbType.BigInt);
			sqlParameter.Value = iVal;
			return count;
		}

		// Token: 0x0600DCE9 RID: 56553 RVA: 0x0056F890 File Offset: 0x0056DA90
		public int BindIntInputParam(string strParamName, int iVal)
		{
			int count = this.m_SqlCommand.Parameters.Count;
			SqlParameter sqlParameter = this.m_SqlCommand.Parameters.Add(strParamName, SqlDbType.Int);
			sqlParameter.Value = iVal;
			return count;
		}

		// Token: 0x0600DCEA RID: 56554 RVA: 0x0056F8D0 File Offset: 0x0056DAD0
		public int BindGuidInputParam(string strParamName, Guid guid)
		{
			int count = this.m_SqlCommand.Parameters.Count;
			SqlParameter sqlParameter = this.m_SqlCommand.Parameters.Add(strParamName, SqlDbType.UniqueIdentifier);
			sqlParameter.Value = guid;
			return count;
		}

		// Token: 0x0600DCEB RID: 56555 RVA: 0x0056F910 File Offset: 0x0056DB10
		public int BindDateTimeInputParam(string strParamName, ulong ullTicks)
		{
			int count = this.m_SqlCommand.Parameters.Count;
			SqlParameter sqlParameter = this.m_SqlCommand.Parameters.Add(strParamName, SqlDbType.DateTime);
			sqlParameter.Value = new SqlDateTime((int)(ullTicks >> 32), (int)(ullTicks & (ulong)(-1)));
			return count;
		}

		// Token: 0x0600DCEC RID: 56556 RVA: 0x0056F95C File Offset: 0x0056DB5C
		public int BindStringInputParam(string strParamName, string str, uint nMaxLength)
		{
			int count = this.m_SqlCommand.Parameters.Count;
			SqlParameter sqlParameter = this.m_SqlCommand.Parameters.Add(strParamName, SqlDbType.NVarChar);
			sqlParameter.Value = str;
			sqlParameter.Size = ((nMaxLength < 4000U) ? 4000 : (-1));
			return count;
		}

		// Token: 0x0600DCED RID: 56557 RVA: 0x0056F9AC File Offset: 0x0056DBAC
		public int BindImageInputParam(string strParamName, IntPtr data, uint cbLength)
		{
			int count = this.m_SqlCommand.Parameters.Count;
			SqlParameter sqlParameter = this.m_SqlCommand.Parameters.Add(strParamName, SqlDbType.VarBinary);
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
			sqlParameter.Size = ((cbLength < 8000U) ? 8000 : (-1));
			return count;
		}

		// Token: 0x0600DCEE RID: 56558 RVA: 0x0056FA28 File Offset: 0x0056DC28
		private string GetPlaceholderParamName(int index)
		{
			return string.Format(CultureInfo.InvariantCulture, "@wssp{0}", new object[] { index });
		}

		// Token: 0x0600DCEF RID: 56559 RVA: 0x0056FA58 File Offset: 0x0056DC58
		private int PlaceholderBind(SqlDbType dbType, ParameterDirection direction)
		{
			int count = this.m_SqlCommand.Parameters.Count;
			if (this.m_SqlCommand.CommandType == CommandType.StoredProcedure)
			{
				StoredProcedureParameterInfo storedProcedureParameterInfo = this.m_storedProcedureParameters[count];
				bool output = storedProcedureParameterInfo.Output;
				SqlParameter sqlParameter = this.m_SqlCommand.Parameters.Add(storedProcedureParameterInfo.Name, storedProcedureParameterInfo.DbType);
				if (storedProcedureParameterInfo.Size > 0)
				{
					sqlParameter.Size = storedProcedureParameterInfo.Size;
				}
				sqlParameter.Direction = direction;
			}
			else
			{
				string placeholderParamName = this.GetPlaceholderParamName(count);
				SqlParameter sqlParameter2 = this.m_SqlCommand.Parameters.Add(placeholderParamName, dbType);
				sqlParameter2.Direction = direction;
			}
			return count;
		}

		// Token: 0x0600DCF0 RID: 56560 RVA: 0x0056FAF8 File Offset: 0x0056DCF8
		private int PlaceholderBindInput(SqlDbType dbType, object value)
		{
			return this.PlaceholderBindWithData(ParameterDirection.Input, dbType, value);
		}

		// Token: 0x0600DCF1 RID: 56561 RVA: 0x0056FB03 File Offset: 0x0056DD03
		public void PlaceholderBindInputTVPR8(int tvpParam, int rowOrd, int colOrd, double value)
		{
			this.PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
		}

		// Token: 0x0600DCF2 RID: 56562 RVA: 0x0056FB15 File Offset: 0x0056DD15
		public void PlaceholderBindInputTVPDATE(int tvpParam, int rowOrd, int colOrd, DateTime value)
		{
			this.PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
		}

		// Token: 0x0600DCF3 RID: 56563 RVA: 0x0056FB27 File Offset: 0x0056DD27
		public void PlaceholderBindInputTVPGUID(int tvpParam, int rowOrd, int colOrd, Guid value)
		{
			this.PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
		}

		// Token: 0x0600DCF4 RID: 56564 RVA: 0x0056FB39 File Offset: 0x0056DD39
		public void PlaceholderBindInputTVPBOOL(int tvpParam, int rowOrd, int colOrd, bool value)
		{
			this.PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
		}

		// Token: 0x0600DCF5 RID: 56565 RVA: 0x0056FB4B File Offset: 0x0056DD4B
		public void PlaceholderBindInputTVPI4(int tvpParam, int rowOrd, int colOrd, int value)
		{
			this.PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
		}

		// Token: 0x0600DCF6 RID: 56566 RVA: 0x0056FB5D File Offset: 0x0056DD5D
		public void PlaceholderBindInputTVPUI1(int tvpParam, int rowOrd, int colOrd, byte value)
		{
			this.PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
		}

		// Token: 0x0600DCF7 RID: 56567 RVA: 0x0056FB6F File Offset: 0x0056DD6F
		public void PlaceholderBindInputTVPI8(int tvpParam, int rowOrd, int colOrd, long value)
		{
			this.PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, value);
		}

		// Token: 0x0600DCF8 RID: 56568 RVA: 0x0056FB84 File Offset: 0x0056DD84
		public void PlaceholderBindInputTVPWSTR(int tvpParam, int rowOrd, int colOrd, IntPtr ptr, uint len)
		{
			if (ptr == IntPtr.Zero)
			{
				this.PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, null);
				return;
			}
			string text;
			if (len == 0U)
			{
				text = string.Empty;
			}
			else
			{
				text = Marshal.PtrToStringUni(ptr, (int)len);
			}
			this.PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, text);
		}

		// Token: 0x0600DCF9 RID: 56569 RVA: 0x0056FBCC File Offset: 0x0056DDCC
		public void PlaceholderBindInputTVPBYTES(int tvpParam, int rowOrd, int colOrd, IntPtr ptr, uint len)
		{
			if (ptr == IntPtr.Zero)
			{
				this.PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, null);
				return;
			}
			byte[] array = new byte[len];
			Marshal.Copy(ptr, array, 0, (int)len);
			this.PlaceholderBindInputTVPParam(tvpParam, rowOrd, colOrd, array);
		}

		// Token: 0x0600DCFA RID: 56570 RVA: 0x0056FC10 File Offset: 0x0056DE10
		public void PlaceholderBindInputTVPParam(int tvpParam, int rowOrd, int colOrd, object value)
		{
			DataTable dataTable = (DataTable)this.m_SqlCommand.Parameters[tvpParam].Value;
			while (dataTable.Rows.Count <= rowOrd)
			{
				dataTable.Rows.Add(dataTable.NewRow());
			}
			dataTable.Rows[rowOrd][colOrd] = value;
		}

		// Token: 0x0600DCFB RID: 56571 RVA: 0x0056FC70 File Offset: 0x0056DE70
		public int PlaceholderBindInputTVPForAdHoc(string typeName)
		{
			int num = this.PlaceholderBind(SqlDbType.Structured, ParameterDirection.Input);
			SqlParameter sqlParameter = this.m_SqlCommand.Parameters[num];
			SPSqlSchema.SchemaLatest.TVPs[typeName].BindToSqlParameter(sqlParameter);
			return num;
		}

		// Token: 0x0600DCFC RID: 56572 RVA: 0x0056FCB0 File Offset: 0x0056DEB0
		public int PlaceholderBindInputTVPForSproc()
		{
			int num = this.PlaceholderBind(SqlDbType.Structured, ParameterDirection.Input);
			StoredProcedureParameterInfo storedProcedureParameterInfo = this.m_storedProcedureParameters[num];
			SqlParameter sqlParameter = this.m_SqlCommand.Parameters[num];
			SPSqlSchema.SchemaLatest.TVPs[storedProcedureParameterInfo.TypeName].BindToSqlParameter(sqlParameter);
			return num;
		}

		// Token: 0x0600DCFD RID: 56573 RVA: 0x0056FD02 File Offset: 0x0056DF02
		public int PlaceholderBindInputBOOL(bool value)
		{
			return this.PlaceholderBindInput(SqlDbType.Bit, value);
		}

		// Token: 0x0600DCFE RID: 56574 RVA: 0x0056FD11 File Offset: 0x0056DF11
		public int PlaceholderBindInputUI1(byte value)
		{
			return this.PlaceholderBindInput(SqlDbType.TinyInt, value);
		}

		// Token: 0x0600DCFF RID: 56575 RVA: 0x0056FD21 File Offset: 0x0056DF21
		public int PlaceholderBindInputI1(sbyte value)
		{
			return this.PlaceholderBindInput(SqlDbType.TinyInt, (byte)value);
		}

		// Token: 0x0600DD00 RID: 56576 RVA: 0x0056FD32 File Offset: 0x0056DF32
		public int PlaceholderBindInputI2(short value)
		{
			return this.PlaceholderBindInput(SqlDbType.SmallInt, value);
		}

		// Token: 0x0600DD01 RID: 56577 RVA: 0x0056FD42 File Offset: 0x0056DF42
		public int PlaceholderBindInputUI2(ushort value)
		{
			return this.PlaceholderBindInput(SqlDbType.SmallInt, (short)value);
		}

		// Token: 0x0600DD02 RID: 56578 RVA: 0x0056FD53 File Offset: 0x0056DF53
		public int PlaceholderBindInputI4(int value)
		{
			return this.PlaceholderBindInput(SqlDbType.Int, value);
		}

		// Token: 0x0600DD03 RID: 56579 RVA: 0x0056FD62 File Offset: 0x0056DF62
		public int PlaceholderBindInputUI4(uint value)
		{
			return this.PlaceholderBindInput(SqlDbType.Int, (int)value);
		}

		// Token: 0x0600DD04 RID: 56580 RVA: 0x0056FD71 File Offset: 0x0056DF71
		public int PlaceholderBindInputR4(float value)
		{
			return this.PlaceholderBindInput(SqlDbType.Real, value);
		}

		// Token: 0x0600DD05 RID: 56581 RVA: 0x0056FD81 File Offset: 0x0056DF81
		public int PlaceholderBindInputR8(double value)
		{
			return this.PlaceholderBindInput(SqlDbType.Float, value);
		}

		// Token: 0x0600DD06 RID: 56582 RVA: 0x0056FD90 File Offset: 0x0056DF90
		public int PlaceholderBindInputI8(long value)
		{
			return this.PlaceholderBindInput(SqlDbType.BigInt, value);
		}

		// Token: 0x0600DD07 RID: 56583 RVA: 0x0056FD9F File Offset: 0x0056DF9F
		public int PlaceholderBindInputUI8(ulong value)
		{
			return this.PlaceholderBindInput(SqlDbType.BigInt, (long)value);
		}

		// Token: 0x0600DD08 RID: 56584 RVA: 0x0056FDAE File Offset: 0x0056DFAE
		public int PlaceholderBindInputDATE(DateTime value)
		{
			return this.PlaceholderBindInput(SqlDbType.DateTime, value);
		}

		// Token: 0x0600DD09 RID: 56585 RVA: 0x0056FDC0 File Offset: 0x0056DFC0
		public int PlaceholderBindInputDBTIMESTAMP(ulong ticks)
		{
			SqlDateTime sqlDateTime = new SqlDateTime((int)(ticks >> 32), (int)(ticks & (ulong)(-1)));
			return this.PlaceholderBindInput(SqlDbType.DateTime, sqlDateTime);
		}

		// Token: 0x0600DD0A RID: 56586 RVA: 0x0056FDEB File Offset: 0x0056DFEB
		public int PlaceholderBindInputGUID(Guid value)
		{
			return this.PlaceholderBindInput(SqlDbType.UniqueIdentifier, value);
		}

		// Token: 0x0600DD0B RID: 56587 RVA: 0x0056FDFC File Offset: 0x0056DFFC
		public int PlaceholderBindInputSTR(IntPtr ptr, uint len)
		{
			int num;
			if (ptr == IntPtr.Zero)
			{
				num = this.PlaceholderBindInputNULL(129, false);
			}
			else
			{
				string text;
				if (len == 0U)
				{
					text = string.Empty;
				}
				else
				{
					text = SPStringCallback.ConvertNativeUTF8String(ptr, (int)len);
				}
				num = this.PlaceholderBindInput(SqlDbType.VarChar, text);
			}
			return num;
		}

		// Token: 0x0600DD0C RID: 56588 RVA: 0x0056FE44 File Offset: 0x0056E044
		public int PlaceholderBindInputWSTR(IntPtr ptr, uint len)
		{
			int num;
			if (ptr == IntPtr.Zero)
			{
				num = this.PlaceholderBindInputNULL(130, false);
			}
			else
			{
				string text;
				if (len == 0U)
				{
					text = string.Empty;
				}
				else
				{
					text = Marshal.PtrToStringUni(ptr, (int)len);
				}
				num = this.PlaceholderBindInput(SqlDbType.NVarChar, text);
			}
			return num;
		}

		// Token: 0x0600DD0D RID: 56589 RVA: 0x0056FE8C File Offset: 0x0056E08C
		public int PlaceholderBindInputBYTES(IntPtr ptr, uint len)
		{
			int num;
			if (ptr == IntPtr.Zero)
			{
				num = this.PlaceholderBindInputNULL(128, false);
			}
			else
			{
				byte[] array = new byte[len];
				Marshal.Copy(ptr, array, 0, (int)len);
				num = this.PlaceholderBindInput(SqlDbType.VarBinary, array);
			}
			return num;
		}

		// Token: 0x0600DD0E RID: 56590 RVA: 0x0056FED4 File Offset: 0x0056E0D4
		public int PlaceholderBindInputNULL(ushort dbtype, bool isSqlMax = false)
		{
			SqlDbType sqlDbType = SPSqlClient.OleTypeToSqlType((OleDbType)dbtype);
			int num = this.PlaceholderBindInput(sqlDbType, DBNull.Value);
			if (isSqlMax)
			{
				SqlParameter sqlParameter = this.m_SqlCommand.Parameters[num];
				sqlParameter.Size = -1;
			}
			return num;
		}

		// Token: 0x0600DD0F RID: 56591 RVA: 0x0056FF12 File Offset: 0x0056E112
		private int PlaceholderBindInputOutput(SqlDbType dbType, object value)
		{
			return this.PlaceholderBindWithData(ParameterDirection.InputOutput, dbType, value);
		}

		// Token: 0x0600DD10 RID: 56592 RVA: 0x0056FF20 File Offset: 0x0056E120
		private int PlaceholderBindWithData(ParameterDirection dir, SqlDbType dbType, object value)
		{
			int num = this.PlaceholderBind(dbType, dir);
			SqlParameter sqlParameter = this.m_SqlCommand.Parameters[num];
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
			else
			{
				string text = value as string;
				if (text != null)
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
			}
			return num;
		}

		// Token: 0x0600DD11 RID: 56593 RVA: 0x0056FFAC File Offset: 0x0056E1AC
		public int PlaceholderBindOutput(ushort dbtype, uint cbMax)
		{
			SqlDbType sqlDbType = SPSqlClient.OleTypeToSqlType((OleDbType)dbtype);
			int num = this.PlaceholderBind(sqlDbType, ParameterDirection.Output);
			SqlParameter sqlParameter = this.m_SqlCommand.Parameters[num];
			if (this.m_SqlCommand.CommandType != CommandType.StoredProcedure && (sqlDbType == SqlDbType.VarBinary || sqlDbType == SqlDbType.VarChar || sqlDbType == SqlDbType.NVarChar))
			{
				sqlParameter.Size = (int)cbMax;
			}
			return num;
		}

		// Token: 0x0600DD12 RID: 56594 RVA: 0x00570000 File Offset: 0x0056E200
		public int PlaceholderBindInputOutputBOOL(bool value)
		{
			return this.PlaceholderBindInputOutput(SqlDbType.Bit, value);
		}

		// Token: 0x0600DD13 RID: 56595 RVA: 0x0057000F File Offset: 0x0056E20F
		public int PlaceholderBindInputOutputUI1(byte value)
		{
			return this.PlaceholderBindInputOutput(SqlDbType.TinyInt, value);
		}

		// Token: 0x0600DD14 RID: 56596 RVA: 0x0057001F File Offset: 0x0056E21F
		public int PlaceholderBindInputOutputI4(int value)
		{
			return this.PlaceholderBindInputOutput(SqlDbType.Int, value);
		}

		// Token: 0x0600DD15 RID: 56597 RVA: 0x0057002E File Offset: 0x0056E22E
		public int PlaceholderBindInputOutputWSTR(string value)
		{
			return this.PlaceholderBindInputOutput(SqlDbType.NVarChar, value);
		}

		// Token: 0x0600DD16 RID: 56598 RVA: 0x0057003C File Offset: 0x0056E23C
		public int PlaceholderBindReturnValue()
		{
			return this.PlaceholderBind(SqlDbType.Int, ParameterDirection.ReturnValue);
		}

		// Token: 0x0600DD17 RID: 56599 RVA: 0x00570054 File Offset: 0x0056E254
		public void GetPlaceholderOutput(int ordinal, ref IntPtr dataPtr, uint maxLen, IntPtr lengthPtr)
		{
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.GetPlaceholderOutput", new object[0]))
			{
				try
				{
					if (this.m_lastEx != null)
					{
						throw new InvalidOperationException();
					}
					SqlParameter sqlParameter = this.m_SqlCommand.Parameters[ordinal];
					object value = sqlParameter.Value;
					uint num;
					this.CopyOutputParam(dataPtr, maxLen, value, sqlParameter.SqlDbType, out num);
					if (lengthPtr != IntPtr.Zero)
					{
						SqlDbType sqlDbType = sqlParameter.SqlDbType;
						if (sqlDbType <= SqlDbType.NVarChar)
						{
							if (sqlDbType != SqlDbType.Char)
							{
								switch (sqlDbType)
								{
								case SqlDbType.NChar:
								case SqlDbType.NText:
								case SqlDbType.NVarChar:
									if (num < 2U)
									{
										Marshal.WriteInt64(lengthPtr, 0L);
										goto IL_00DE;
									}
									Marshal.WriteInt64(lengthPtr, (long)(num / 2U - 1U));
									goto IL_00DE;
								default:
									goto IL_00D5;
								}
							}
						}
						else if (sqlDbType != SqlDbType.Text && sqlDbType != SqlDbType.VarChar)
						{
							goto IL_00D5;
						}
						if (num < 1U)
						{
							Marshal.WriteInt64(lengthPtr, 0L);
							goto IL_00DE;
						}
						Marshal.WriteInt64(lengthPtr, (long)(num - 1U));
						goto IL_00DE;
						IL_00D5:
						Marshal.WriteInt64(lengthPtr, (long)num);
					}
					IL_00DE:;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1768513903U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", new object[] { ex });
					throw;
				}
			}
		}

		// Token: 0x0600DD18 RID: 56600 RVA: 0x00570194 File Offset: 0x0056E394
		public unsafe void CopyOutputParam(IntPtr dataPtr, uint maxBytes, object value, SqlDbType dbType, out uint bytesCopied)
		{
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.CopyOutputParam", new object[0]))
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value is DBNull)
				{
					SPKernel32.ZeroMemory(dataPtr, maxBytes);
					bytesCopied = 0U;
				}
				else
				{
					switch (dbType)
					{
					case SqlDbType.BigInt:
						Marshal.WriteInt64(dataPtr, (long)value);
						bytesCopied = 8U;
						goto IL_02D5;
					case SqlDbType.Binary:
					case SqlDbType.Image:
					case SqlDbType.VarBinary:
					{
						byte[] array = (byte[])value;
						if ((ulong)maxBytes < (ulong)((long)array.Length))
						{
							throw new InternalBufferOverflowException();
						}
						bytesCopied = Math.Min(maxBytes, (uint)array.Length);
						Marshal.Copy(array, 0, dataPtr, (int)bytesCopied);
						goto IL_02D5;
					}
					case SqlDbType.Bit:
						Marshal.WriteByte(dataPtr, Convert.ToByte((bool)value));
						bytesCopied = 1U;
						goto IL_02D5;
					case SqlDbType.Char:
					case SqlDbType.Text:
					case SqlDbType.VarChar:
					{
						byte[] array2 = Encoding.Convert(Encoding.Unicode, Encoding.UTF8, Encoding.Unicode.GetBytes((string)value));
						if ((ulong)maxBytes < (ulong)((long)(1 + array2.Length)))
						{
							throw new InternalBufferOverflowException();
						}
						Marshal.Copy(array2, 0, dataPtr, array2.Length);
						Marshal.WriteByte(dataPtr, array2.Length, 0);
						bytesCopied = Math.Min(maxBytes, (uint)(array2.Length + 1));
						goto IL_02D5;
					}
					case SqlDbType.DateTime:
					{
						double[] array3 = new double[] { ((DateTime)value).ToOADate() };
						Marshal.Copy(array3, 0, dataPtr, 1);
						bytesCopied = 8U;
						goto IL_02D5;
					}
					case SqlDbType.Float:
					{
						double[] array4 = new double[] { (double)value };
						Marshal.Copy(array4, 0, dataPtr, 1);
						bytesCopied = 8U;
						goto IL_02D5;
					}
					case SqlDbType.Int:
						Marshal.WriteInt32(dataPtr, (int)value);
						bytesCopied = 4U;
						goto IL_02D5;
					case SqlDbType.NChar:
					case SqlDbType.NText:
					case SqlDbType.NVarChar:
					{
						string text = (string)value;
						if ((ulong)maxBytes < (ulong)((long)(2 * (1 + text.Length))))
						{
							throw new InternalBufferOverflowException();
						}
						try
						{
							fixed (char* ptr = text)
							{
								SPChunkedStringBuffer.Vmemcpystr((char*)(void*)dataPtr, ptr, text.Length);
							}
						}
						finally
						{
							string text2 = null;
						}
						Marshal.WriteByte(dataPtr, text.Length * 2, 0);
						Marshal.WriteByte(dataPtr, text.Length * 2 + 1, 0);
						bytesCopied = Math.Min(maxBytes, (uint)(2 * (text.Length + 1)));
						goto IL_02D5;
					}
					case SqlDbType.Real:
					{
						float[] array5 = new float[] { (float)value };
						Marshal.Copy(array5, 0, dataPtr, 1);
						bytesCopied = 4U;
						goto IL_02D5;
					}
					case SqlDbType.UniqueIdentifier:
					{
						byte[] array6 = ((Guid)value).ToByteArray();
						Marshal.Copy(array6, 0, dataPtr, array6.Length);
						bytesCopied = Math.Min(maxBytes, (uint)array6.Length);
						goto IL_02D5;
					}
					case SqlDbType.SmallInt:
						Marshal.WriteInt16(dataPtr, (short)value);
						bytesCopied = 2U;
						goto IL_02D5;
					case SqlDbType.TinyInt:
						Marshal.WriteByte(dataPtr, (byte)value);
						bytesCopied = 1U;
						goto IL_02D5;
					}
					bytesCopied = 0U;
				}
				IL_02D5:;
			}
		}

		// Token: 0x0600DD19 RID: 56601 RVA: 0x005704B8 File Offset: 0x0056E6B8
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
					}
					else
					{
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
									goto IL_01FB;
								case SqlDbType.Bit:
									text3 = (((bool)sqlParameter.Value) ? "1" : "0");
									goto IL_01FB;
								case SqlDbType.Char:
								case SqlDbType.DateTime:
								case SqlDbType.UniqueIdentifier:
								case SqlDbType.Text:
								case SqlDbType.VarChar:
									text3 = "'" + sqlParameter.Value.ToString() + "'";
									goto IL_01FB;
								case SqlDbType.NChar:
								case SqlDbType.NText:
								case SqlDbType.NVarChar:
									text3 = "N'" + sqlParameter.Value.ToString() + "'";
									goto IL_01FB;
								}
								text3 = sqlParameter.Value.ToString();
							}
						}
						else
						{
							text3 = text4;
						}
						IL_01FB:
						switch (sqlParameter.Direction)
						{
						case ParameterDirection.Output:
						case ParameterDirection.InputOutput:
							text3 = text4 + " OUTPUT";
							text2 = string.Concat(new string[]
							{
								"DECLARE ",
								text4,
								" ",
								sqlParameter.SqlDbType.ToString(),
								"; "
							});
							break;
						case ParameterDirection.ReturnValue:
							text3 = string.Empty;
							break;
						}
						text += text3;
					}
				}
			}
			else
			{
				foreach (object obj in cmd.Parameters)
				{
					SqlParameter sqlParameter2 = (SqlParameter)obj;
					string text5 = sqlParameter2.ParameterName.ToLower(CultureInfo.InvariantCulture);
					if (sqlParameter2.Size < 100)
					{
						if (sqlParameter2.Value == null || sqlParameter2.Value is DBNull)
						{
							text3 = "NULL";
						}
						else
						{
							switch (sqlParameter2.SqlDbType)
							{
							case SqlDbType.Binary:
							case SqlDbType.Image:
							case SqlDbType.VarBinary:
								text3 = SPUtility.HexStringFromBytes((byte[])sqlParameter2.Value);
								goto IL_03ED;
							case SqlDbType.Bit:
								text3 = (((bool)sqlParameter2.Value) ? "1" : "0");
								goto IL_03ED;
							case SqlDbType.Char:
							case SqlDbType.DateTime:
							case SqlDbType.UniqueIdentifier:
							case SqlDbType.Text:
							case SqlDbType.VarChar:
								text3 = "'" + sqlParameter2.Value.ToString() + "'";
								goto IL_03ED;
							case SqlDbType.NChar:
							case SqlDbType.NText:
							case SqlDbType.NVarChar:
								text3 = "N'" + sqlParameter2.Value.ToString() + "'";
								goto IL_03ED;
							}
							text3 = sqlParameter2.Value.ToString();
						}
					}
					else
					{
						text3 = text5;
					}
					IL_03ED:
					switch (sqlParameter2.Direction)
					{
					case ParameterDirection.Output:
					case ParameterDirection.InputOutput:
						text3 = text5 + " OUTPUT";
						text2 = string.Concat(new string[]
						{
							"DECLARE ",
							text5,
							" ",
							sqlParameter2.SqlDbType.ToString(),
							"; "
						});
						break;
					}
					text = text.Replace(text5, text3);
				}
			}
			ULS.SendTraceTag(1647734836U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "SqlCommand: {0}; {1}", new object[]
			{
				text2,
				SqlSession.SanitizeCommandText(text)
			});
		}

		// Token: 0x0600DD1A RID: 56602 RVA: 0x005709AC File Offset: 0x0056EBAC
		public void ExecuteQuery(bool canRetryForDeadlock, bool bDontBindRequestGuid)
		{
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.ExecuteQuery", new object[0]))
			{
				SPContentDatabase spcontentDatabase = this.m_database as SPContentDatabase;
				try
				{
					if (spcontentDatabase != null)
					{
						SPWebApplication webApplication = spcontentDatabase.WebApplication;
						SPLargeListThrottleSettings splargeListThrottleSettings = ((webApplication != null) ? webApplication.LargeListThrottleSettings : null);
						if (splargeListThrottleSettings == null || splargeListThrottleSettings.IsInUnthrottledWindowNow())
						{
							this.m_SqlCommand.CommandTimeout = 0;
						}
						if (canRetryForDeadlock)
						{
							SPFarm farm = spcontentDatabase.Farm;
							if (farm == null || !farm.ServerDebugFlags.Contains(16))
							{
								canRetryForDeadlock = false;
							}
						}
					}
					else
					{
						this.m_SqlCommand.CommandTimeout = 0;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17848522U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { ex });
					throw;
				}
				try
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx))
					{
						SPSqlClient.BuildCommandTextForExecution(this.m_SqlCommand, this.m_storedProcedureParameters);
					}
				}
				catch
				{
				}
				bool flag = this.m_SqlSession != null && this.m_SqlSession.BindRequestGuid;
				try
				{
					if (bDontBindRequestGuid && this.m_SqlSession != null)
					{
						this.m_SqlSession.BindRequestGuid = false;
					}
					this.ExecuteQueryInternal(canRetryForDeadlock);
				}
				catch (SqlException ex2)
				{
					if (ex2.Number != 266 || !(this.m_SqlSession is PersistentSqlSession))
					{
						ULS.SendTraceTag(1680892982U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { ex2 });
						this.m_lastEx = ex2;
						throw;
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(1651798328U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { ex3 });
					this.m_lastEx = ex3;
					throw;
				}
				finally
				{
					if (bDontBindRequestGuid && this.m_SqlSession != null)
					{
						this.m_SqlSession.BindRequestGuid = flag;
					}
				}
				try
				{
					this.ProcessQueryResults();
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(1768514169U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { ex4 });
					this.m_lastEx = ex4;
					throw;
				}
			}
		}

		// Token: 0x0600DD1B RID: 56603 RVA: 0x00570C70 File Offset: 0x0056EE70
		public void GetSqlErrorFromLastError(out int errorCode, out string errorMessage)
		{
			SqlException ex = this.m_lastEx as SqlException;
			if (ex != null)
			{
				errorCode = ex.Number;
				errorMessage = ex.Message;
				return;
			}
			errorCode = 0;
			errorMessage = null;
		}

		// Token: 0x0600DD1C RID: 56604 RVA: 0x00570CA4 File Offset: 0x0056EEA4
		internal static SPChunkedArray<byte> FillChunkedByteArrayFromReader(SqlDataReader reader, int i)
		{
			long bytes = reader.GetBytes(i, 0L, null, 0, int.MaxValue);
			SPChunkedArray<byte> spchunkedArray = new SPChunkedArray<byte>(bytes);
			long num = 0L;
			foreach (SPArrayChunk<byte> sparrayChunk in spchunkedArray.Chunks)
			{
				int num2 = (int)reader.GetBytes(i, num, sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
				num += (long)num2;
			}
			return spchunkedArray;
		}

		// Token: 0x0600DD1D RID: 56605 RVA: 0x00570D2C File Offset: 0x0056EF2C
		private void setMappedOleDBTypes(ref object[] row, ushort[] columnTypes, SqlDataReader reader)
		{
			for (int i = 0; i < row.Length; i++)
			{
				if (!reader.IsDBNull(i))
				{
					switch (columnTypes[i])
					{
					case 128:
					{
						long bytes = reader.GetBytes(i, 0L, null, 0, int.MaxValue);
						SPChunkedArray<byte> spchunkedArray = new SPChunkedArray<byte>(bytes);
						long num = 0L;
						foreach (SPArrayChunk<byte> sparrayChunk in spchunkedArray.Chunks)
						{
							int num2 = (int)reader.GetBytes(i, num, sparrayChunk.ArrayChunk, 0, sparrayChunk.Length);
							num += (long)num2;
						}
						row[i] = spchunkedArray;
						goto IL_0139;
					}
					case 130:
					{
						long chars = reader.GetChars(i, 0L, null, 0, int.MaxValue);
						SPChunkedCharArray spchunkedCharArray = new SPChunkedCharArray(chars);
						int num3 = 0;
						foreach (SPArrayChunk<char> sparrayChunk2 in spchunkedCharArray.Chunks)
						{
							int num4 = (int)reader.GetChars(i, (long)num3, sparrayChunk2.ArrayChunk, 0, sparrayChunk2.Length);
							num3 += num4;
						}
						row[i] = spchunkedCharArray;
						goto IL_0139;
					}
					}
					row[i] = reader.GetValue(i);
				}
				else
				{
					row[i] = DBNull.Value;
				}
				IL_0139:;
			}
		}

		// Token: 0x0600DD1E RID: 56606 RVA: 0x00570E9C File Offset: 0x0056F09C
		private void ProcessRowData(SPRowData rowData)
		{
			int num = 0;
			while ((long)num < (long)((ulong)rowData.ColumnCount))
			{
				object obj = rowData.Row[num];
				DBNull dbnull = obj as DBNull;
				if (rowData.ColumnTypes[num] == 12 && dbnull == null)
				{
					rowData.DataTypes[num] = (ushort)SPSqlClient.SystemTypeToOleType(obj.GetType());
				}
				else
				{
					rowData.DataTypes[num] = rowData.ColumnTypes[num];
				}
				if (dbnull != null)
				{
					rowData.DataLengths[num] = -1;
				}
				else
				{
					rowData.DataLengths[num] = this.calculateOleDbTypeLength(obj, (OleDbType)rowData.DataTypes[num]);
				}
				num++;
			}
		}

		// Token: 0x0600DD1F RID: 56607 RVA: 0x00570F28 File Offset: 0x0056F128
		private int calculateOleDbTypeLength(object val, OleDbType dataType)
		{
			if (dataType <= OleDbType.UnsignedTinyInt)
			{
				switch (dataType)
				{
				case OleDbType.SmallInt:
					return 2;
				case OleDbType.Integer:
					return 4;
				case OleDbType.Single:
					return 4;
				case OleDbType.Double:
					return 8;
				default:
					if (dataType == OleDbType.Boolean)
					{
						return 1;
					}
					if (dataType == OleDbType.UnsignedTinyInt)
					{
						return 1;
					}
					break;
				}
			}
			else if (dataType <= OleDbType.Guid)
			{
				if (dataType == OleDbType.BigInt)
				{
					return 8;
				}
				if (dataType == OleDbType.Guid)
				{
					return (int)SPSqlClient.SizeOfGuid;
				}
			}
			else
			{
				switch (dataType)
				{
				case OleDbType.Binary:
				{
					SPChunkedArray<byte> spchunkedArray = val as SPChunkedArray<byte>;
					if (spchunkedArray != null)
					{
						return spchunkedArray.Length;
					}
					byte[] array = (byte[])val;
					return array.Length;
				}
				case OleDbType.Char:
				case OleDbType.WChar:
				{
					SPChunkedCharArray spchunkedCharArray = val as SPChunkedCharArray;
					if (spchunkedCharArray != null)
					{
						return spchunkedCharArray.Length;
					}
					string text = (string)val;
					return text.Length;
				}
				default:
					if (dataType == OleDbType.DBTimeStamp)
					{
						return 8;
					}
					break;
				}
			}
			return 0;
		}

		// Token: 0x0600DD20 RID: 56608 RVA: 0x0057101C File Offset: 0x0056F21C
		private void ExecuteQueryInternal(bool retryfordeadlock)
		{
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
			{
				using (SPMonitoredScopeFactory.Create((this.m_SqlCommand.CommandType != CommandType.Text) ? TaggingUtilities.ReserveTag(6136917U) : TaggingUtilities.ReserveTag(6136918U), ULSCat.msoulscat_WSS_Database, (!string.IsNullOrEmpty(this.m_SqlCommand.CommandText) && this.m_SqlCommand.CommandText.Equals("proc_FetchDocForHttpGet")) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, (this.m_SqlCommand.CommandType != CommandType.Text) ? string.Format(CultureInfo.InvariantCulture, "SPSqlClient({0})", new object[] { this.m_SqlCommand.CommandText }) : "SPSqlClient(RawSql)", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(150U),
					new SPSqlQueryCounter(1)
				}))
				{
					using (SqlDataReader sqlDataReader = this.m_SqlSession.ExecuteReader(this.m_SqlCommand, CommandBehavior.SequentialAccess, this.m_MonitoringData, retryfordeadlock))
					{
						do
						{
							SPRowset sprowset = this.CreateNewRowset();
							uint fieldCount = (uint)sqlDataReader.FieldCount;
							sprowset.ColumnNames = new string[fieldCount];
							sprowset.ColumnTypes = new ushort[fieldCount];
							if (sprowset.ColumnCount > 0U)
							{
								int num = 0;
								while ((long)num < (long)((ulong)fieldCount))
								{
									sprowset.ColumnNames[num] = sqlDataReader.GetName(num);
									Type fieldType = sqlDataReader.GetFieldType(num);
									sprowset.ColumnTypes[num] = (ushort)SPSqlClient.SystemTypeToOleType(fieldType);
									num++;
								}
								while (sqlDataReader.Read())
								{
									object[] array = new object[sprowset.ColumnCount];
									sprowset.Rows.Add(array);
									if (!this.m_bChunkResults)
									{
										sqlDataReader.GetValues(array);
									}
									else
									{
										this.setMappedOleDBTypes(ref array, sprowset.ColumnTypes, sqlDataReader);
									}
								}
								this.m_MultiRowsets.Add(sprowset);
							}
						}
						while (sqlDataReader.NextResult());
					}
				}
			}
		}

		// Token: 0x0600DD21 RID: 56609 RVA: 0x00571250 File Offset: 0x0056F450
		private void ProcessQueryResults()
		{
			for (int i = 0; i < this.m_MultiRowsets.Count; i++)
			{
				SPRowset sprowset = this.m_MultiRowsets[i];
				sprowset.DataLengths = new int[sprowset.RowCount * sprowset.ColumnCount];
				sprowset.DataTypes = new ushort[sprowset.RowCount * sprowset.ColumnCount];
				int num = 0;
				while ((long)num < (long)((ulong)sprowset.RowCount))
				{
					int num2 = 0;
					while ((long)num2 < (long)((ulong)sprowset.ColumnCount))
					{
						object obj = sprowset.Rows[num][num2];
						checked
						{
							if (sprowset.ColumnTypes[num2] == 12 && !(obj is DBNull))
							{
								sprowset.DataTypes[(int)((IntPtr)(unchecked((long)num * (long)((ulong)sprowset.ColumnCount) + (long)num2)))] = unchecked((ushort)SPSqlClient.SystemTypeToOleType(obj.GetType()));
							}
							else
							{
								sprowset.DataTypes[(int)((IntPtr)(unchecked((long)num * (long)((ulong)sprowset.ColumnCount) + (long)num2)))] = sprowset.ColumnTypes[num2];
							}
							if (obj is DBNull)
							{
								sprowset.DataLengths[(int)((IntPtr)(unchecked((long)num * (long)((ulong)sprowset.ColumnCount) + (long)num2)))] = -1;
							}
							else
							{
								sprowset.DataLengths[(int)((IntPtr)(unchecked((long)num * (long)((ulong)sprowset.ColumnCount) + (long)num2)))] = this.calculateOleDbTypeLength(obj, (OleDbType)sprowset.DataTypes[(int)((IntPtr)(unchecked((long)num * (long)((ulong)sprowset.ColumnCount) + (long)num2)))]);
							}
						}
						num2++;
					}
					num++;
				}
			}
		}

		// Token: 0x0600DD22 RID: 56610 RVA: 0x005713A4 File Offset: 0x0056F5A4
		public bool GetRowInfo(out uint rows, out uint cols, out string[] columnNames, out ushort[] columnTypes, out ushort[] dataTypes, out int[] dataLengths)
		{
			bool flag;
			if (this.m_rowdata != null && this.m_rowdata.ColumnCount > 0U)
			{
				rows = 1U;
				cols = this.m_rowdata.ColumnCount;
				columnNames = this.m_rowdata.ColumnNames;
				columnTypes = this.m_rowdata.ColumnTypes;
				dataTypes = this.m_rowdata.DataTypes;
				dataLengths = this.m_rowdata.DataLengths;
				flag = true;
			}
			else
			{
				rows = 0U;
				cols = 0U;
				columnNames = null;
				columnTypes = null;
				dataTypes = null;
				dataLengths = null;
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600DD23 RID: 56611 RVA: 0x0057142C File Offset: 0x0056F62C
		public bool GetNextRowsetInfo(out uint rows, out uint cols, out string[] columnNames, out ushort[] columnTypes, out ushort[] dataTypes, out int[] dataLengths)
		{
			bool flag;
			if (this.m_nCurrentRowset < this.m_MultiRowsets.Count)
			{
				SPRowset sprowset = this.m_MultiRowsets[this.m_nCurrentRowset];
				rows = sprowset.RowCount;
				cols = sprowset.ColumnCount;
				columnNames = sprowset.ColumnNames;
				columnTypes = sprowset.ColumnTypes;
				dataTypes = sprowset.DataTypes;
				dataLengths = sprowset.DataLengths;
				flag = true;
			}
			else
			{
				rows = 0U;
				cols = 0U;
				columnNames = null;
				columnTypes = null;
				dataTypes = null;
				dataLengths = null;
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600DD24 RID: 56612 RVA: 0x005714B0 File Offset: 0x0056F6B0
		public unsafe void GetNextRowsetData(uint rows, uint cols, IntPtr pvOWSVariants, IntPtr pvBlobBuffer, IntPtr pvcBlobBuffer)
		{
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.GetNextRowsetData", new object[0]))
			{
				SPOWSVariant* ptr = (SPOWSVariant*)(void*)pvOWSVariants;
				byte** ptr2 = (byte**)(void*)pvBlobBuffer;
				(void*)pvcBlobBuffer;
				SPRowset sprowset = null;
				sprowset = this.AdvanceRowset();
				int num = 0;
				while ((long)num < (long)((ulong)rows))
				{
					byte* ptr3 = *(IntPtr*)(ptr2 + (IntPtr)num * (IntPtr)sizeof(byte*) / (IntPtr)sizeof(byte*));
					int num2 = 0;
					while ((long)num2 < (long)((ulong)cols))
					{
						try
						{
							SPOWSVariant* ptr4 = null;
							SqlDbType sqlDbType;
							checked
							{
								sqlDbType = SPSqlClient.OleTypeToSqlType((OleDbType)sprowset.DataTypes[(int)((IntPtr)(unchecked((long)num * (long)((ulong)sprowset.ColumnCount) + (long)num2)))]);
							}
							ptr4 = ptr + ((long)num * (long)((ulong)cols) + (long)num2) * (long)sizeof(SPOWSVariant) / (long)sizeof(SPOWSVariant);
							if (sprowset.DataLengths[(int)(checked((IntPtr)(unchecked((long)num * (long)((ulong)sprowset.ColumnCount) + (long)num2))))] == -1)
							{
								ptr4->int64Val = 0L;
								ptr4->type = OWSDBTYPE.OWSDBTYPE_NULL;
							}
							else
							{
								object obj = sprowset.Rows[num][num2];
								switch (sqlDbType)
								{
								case SqlDbType.BigInt:
									ptr4->int64Val = (long)obj;
									ptr4->type = OWSDBTYPE.OWSDBTYPE_INT64;
									goto IL_04D5;
								case SqlDbType.Binary:
								case SqlDbType.Image:
								case SqlDbType.VarBinary:
								{
									SPChunkedArray<byte> spchunkedArray = obj as SPChunkedArray<byte>;
									ptr4->pbVal = ptr3;
									ptr4->type = OWSDBTYPE.OWSDBTYPE_BYTES;
									if (spchunkedArray != null)
									{
										ptr4->len = (uint)spchunkedArray.Length;
										int num3 = 0;
										using (IEnumerator<SPArrayChunk<byte>> enumerator = spchunkedArray.Chunks.GetEnumerator())
										{
											while (enumerator.MoveNext())
											{
												SPArrayChunk<byte> sparrayChunk = enumerator.Current;
												Marshal.Copy(sparrayChunk.ArrayChunk, 0, (IntPtr)((void*)ptr3), sparrayChunk.Length);
												num3 += sparrayChunk.Length;
												ptr3 += sparrayChunk.Length;
											}
											goto IL_04D5;
										}
									}
									byte[] array = (byte[])obj;
									ptr4->len = (uint)array.Length;
									Marshal.Copy(array, 0, (IntPtr)((void*)ptr3), array.Length);
									ptr3 += array.Length;
									goto IL_04D5;
								}
								case SqlDbType.Bit:
									ptr4->boolVal = Convert.ToByte((bool)obj);
									ptr4->type = OWSDBTYPE.OWSDBTYPE_BOOL;
									goto IL_04D5;
								case SqlDbType.Char:
								case SqlDbType.Text:
								case SqlDbType.VarChar:
								{
									byte[] array2 = Encoding.Convert(Encoding.Unicode, Encoding.ASCII, Encoding.Unicode.GetBytes((string)obj));
									ptr4->pszVal = (sbyte*)ptr3;
									ptr4->len = (uint)array2.Length;
									ptr4->type = OWSDBTYPE.OWSDBTYPE_ASTR;
									Marshal.Copy(array2, 0, (IntPtr)((void*)ptr3), array2.Length);
									ptr3 += array2.Length;
									Marshal.WriteByte((IntPtr)((void*)ptr3), 0, 0);
									ptr3++;
									goto IL_04D5;
								}
								case SqlDbType.DateTime:
									if ((this.m_flags & SPSqlClientFlags.fsqlReadDateTimeAsSql) != SPSqlClientFlags.fsqlNone)
									{
										SqlDateTime sqlDateTime = new SqlDateTime((DateTime)obj);
										ulong num4 = (ulong)((long)sqlDateTime.TimeTicks);
										ulong num5 = (ulong)((long)sqlDateTime.DayTicks);
										ptr4->int64Val = (long)(num4 | (num5 << 32));
									}
									else
									{
										ptr4->timeVal = ((DateTime)obj).ToOADate();
									}
									ptr4->type = OWSDBTYPE.OWSDBTYPE_TIME;
									goto IL_04D5;
								case SqlDbType.Float:
									ptr4->doubleVal = (double)obj;
									ptr4->type = OWSDBTYPE.OWSDBTYPE_DOUBLE;
									goto IL_04D5;
								case SqlDbType.Int:
									ptr4->int32Val = (int)obj;
									ptr4->type = OWSDBTYPE.OWSDBTYPE_INT32;
									goto IL_04D5;
								case SqlDbType.NChar:
								case SqlDbType.NText:
								case SqlDbType.NVarChar:
								{
									SPChunkedCharArray spchunkedCharArray = obj as SPChunkedCharArray;
									if ((ptr3 & 1L) == 1L)
									{
										ptr3++;
									}
									ptr4->pwzVal = (char*)ptr3;
									int num6;
									if (spchunkedCharArray != null)
									{
										num6 = spchunkedCharArray.Length;
										using (IEnumerator<SPArrayChunk<char>> enumerator2 = spchunkedCharArray.Chunks.GetEnumerator())
										{
											while (enumerator2.MoveNext())
											{
												SPArrayChunk<char> sparrayChunk2 = enumerator2.Current;
												try
												{
													fixed (char* ptr5 = sparrayChunk2.ArrayChunk)
													{
														SPChunkedStringBuffer.Vmemcpystr((char*)ptr3, ptr5, sparrayChunk2.Length);
													}
												}
												finally
												{
													char* ptr5 = null;
												}
												ptr3 += (IntPtr)2 * (IntPtr)sparrayChunk2.Length;
											}
											goto IL_044F;
										}
									}
									string text = (string)obj;
									num6 = text.Length;
									try
									{
										fixed (char* ptr6 = text)
										{
											SPChunkedStringBuffer.Vmemcpystr((char*)ptr3, ptr6, num6);
										}
									}
									finally
									{
										string text2 = null;
									}
									ptr3 += (IntPtr)2 * (IntPtr)num6;
									IL_044F:
									ptr4->len = (uint)num6;
									ptr4->type = OWSDBTYPE.OWSDBTYPE_WSTR;
									*(short*)ptr3 = 0;
									ptr3 += 2;
									goto IL_04D5;
								}
								case SqlDbType.UniqueIdentifier:
								{
									Guid* ptr7 = (Guid*)ptr3;
									*ptr7 = (Guid)obj;
									ptr4->guidVal = ptr7;
									ptr4->len = (uint)sizeof(Guid);
									ptr4->type = OWSDBTYPE.OWSDBTYPE_GUID;
									ptr3 += sizeof(Guid);
									goto IL_04D5;
								}
								case SqlDbType.SmallInt:
									ptr4->int16Val = (short)obj;
									ptr4->type = OWSDBTYPE.OWSDBTYPE_INT16;
									goto IL_04D5;
								case SqlDbType.TinyInt:
									ptr4->uint8Val = (byte)obj;
									ptr4->type = OWSDBTYPE.OWSDBTYPE_UINT8;
									goto IL_04D5;
								}
								ptr4->type = OWSDBTYPE.OWSDBTYPE_ERROR;
								IL_04D5:;
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(947351600U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { ex });
							throw;
						}
						num2++;
					}
					num++;
				}
			}
		}

		// Token: 0x0600DD25 RID: 56613 RVA: 0x00571A80 File Offset: 0x0056FC80
		public void BindToFileStreamManager(object ospFileStmMgr)
		{
			((ISPFileStreamWriter)ospFileStmMgr).BindSqlCommand(this.m_SqlCommand, new SqlSession(this.m_SqlSession));
		}

		// Token: 0x0600DD26 RID: 56614 RVA: 0x00571AA0 File Offset: 0x0056FCA0
		public void GetDocumentContentRow(int rowOrd, object ospFileStmMgr, ref SPDocumentBindRequest dbreq, ref SPDocumentBindResults dbres)
		{
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SPSqlClient, "SPSqlClient.GetDocumentContentRow", new object[0]))
			{
				try
				{
					ISPFileStreamReader ispfileStreamReader = (ISPFileStreamReader)ospFileStmMgr;
					SPRowset sprowset;
					SPRowset sprowset2;
					if (rowOrd == 0)
					{
						sprowset = this.AdvanceRowset();
						sprowset2 = this.AdvanceRowset();
					}
					else
					{
						sprowset = this.m_MultiRowsets[this.m_nCurrentRowset - 2];
						sprowset2 = this.m_MultiRowsets[this.m_nCurrentRowset - 1];
					}
					if (sprowset.RowCount == 0U || (ulong)sprowset.RowCount <= (ulong)((long)rowOrd))
					{
						throw new Win32Exception(1003);
					}
					SPCoordinatedStreamBufferFactory.CreateFromDocumentRowset(this.m_database.Id, this.m_SqlSession, ispfileStreamReader, sprowset.Rows[rowOrd], sprowset2, ref dbreq, ref dbres);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(372771U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to get document content data. {0}", new object[] { ex });
					throw;
				}
			}
		}

		// Token: 0x0600DD27 RID: 56615 RVA: 0x00571BA0 File Offset: 0x0056FDA0
		public void SkipResults()
		{
			while (this.m_nCurrentRowset < this.m_MultiRowsets.Count)
			{
				this.m_nCurrentRowset++;
			}
		}

		// Token: 0x0600DD28 RID: 56616 RVA: 0x00571BC8 File Offset: 0x0056FDC8
		protected SPRowset AdvanceRowset()
		{
			SPRowset sprowset = this.m_MultiRowsets[this.m_nCurrentRowset];
			this.m_nCurrentRowset++;
			return sprowset;
		}

		// Token: 0x04008B44 RID: 35652
		private const int EstimatedNumberRowsets = 10;

		// Token: 0x04008B45 RID: 35653
		private int m_nCurrentRowset;

		// Token: 0x04008B46 RID: 35654
		private SqlCommand m_SqlCommand = new SqlCommand();

		// Token: 0x04008B47 RID: 35655
		private SqlQueryData m_MonitoringData;

		// Token: 0x04008B48 RID: 35656
		private SqlSession m_SqlSession;

		// Token: 0x04008B49 RID: 35657
		private SPDatabase m_database;

		// Token: 0x04008B4A RID: 35658
		private bool m_KeepConnAlive;

		// Token: 0x04008B4B RID: 35659
		private bool m_Disposed;

		// Token: 0x04008B4C RID: 35660
		internal bool m_ReadOnlyIntent;

		// Token: 0x04008B4D RID: 35661
		private Exception m_lastEx;

		// Token: 0x04008B4E RID: 35662
		protected bool m_bChunkResults = true;

		// Token: 0x04008B4F RID: 35663
		private List<StoredProcedureParameterInfo> m_storedProcedureParameters;

		// Token: 0x04008B50 RID: 35664
		private List<SPRowset> m_MultiRowsets = new List<SPRowset>(10);

		// Token: 0x04008B51 RID: 35665
		private static readonly uint SizeOfGuid = (uint)Marshal.SizeOf(typeof(Guid));

		// Token: 0x04008B52 RID: 35666
		private SPSqlClientFlags m_flags;

		// Token: 0x04008B53 RID: 35667
		private SPRowData m_rowdata;

		// Token: 0x04008B54 RID: 35668
		private static Guid s_POPPROV_EnsureTSStoredProcs = new Guid("6c89557f-b1c4-4903-a403-846c35525428");
	}
}
