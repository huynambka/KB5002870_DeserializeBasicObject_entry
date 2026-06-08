using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Runtime.Remoting;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200270B RID: 9995
	internal sealed class SPSqlDataReader : DbDataReader, IDataReader, IDisposable, IDataRecord
	{
		// Token: 0x06018175 RID: 98677 RVA: 0x0091AD0E File Offset: 0x00918F0E
		internal SPSqlDataReader(SqlDataReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.m_SqlDataReader = reader;
		}

		// Token: 0x1700743E RID: 29758
		// (get) Token: 0x06018176 RID: 98678 RVA: 0x0091AD2B File Offset: 0x00918F2B
		public override int Depth
		{
			get
			{
				return this.m_SqlDataReader.Depth;
			}
		}

		// Token: 0x1700743F RID: 29759
		// (get) Token: 0x06018177 RID: 98679 RVA: 0x0091AD38 File Offset: 0x00918F38
		public override int FieldCount
		{
			get
			{
				return this.m_SqlDataReader.FieldCount;
			}
		}

		// Token: 0x17007440 RID: 29760
		// (get) Token: 0x06018178 RID: 98680 RVA: 0x0091AD45 File Offset: 0x00918F45
		public override bool HasRows
		{
			get
			{
				return this.m_SqlDataReader.HasRows;
			}
		}

		// Token: 0x17007441 RID: 29761
		// (get) Token: 0x06018179 RID: 98681 RVA: 0x0091AD52 File Offset: 0x00918F52
		public override bool IsClosed
		{
			get
			{
				return this.m_SqlDataReader.IsClosed;
			}
		}

		// Token: 0x17007442 RID: 29762
		// (get) Token: 0x0601817A RID: 98682 RVA: 0x0091AD5F File Offset: 0x00918F5F
		public override int RecordsAffected
		{
			get
			{
				return this.m_SqlDataReader.RecordsAffected;
			}
		}

		// Token: 0x17007443 RID: 29763
		public override object this[int i]
		{
			get
			{
				return this.m_SqlDataReader[i];
			}
		}

		// Token: 0x17007444 RID: 29764
		public override object this[string name]
		{
			get
			{
				return this.m_SqlDataReader[name];
			}
		}

		// Token: 0x0601817D RID: 98685 RVA: 0x0091AD88 File Offset: 0x00918F88
		public override ObjRef CreateObjRef(Type requestedType)
		{
			return this.m_SqlDataReader.CreateObjRef(requestedType);
		}

		// Token: 0x0601817E RID: 98686 RVA: 0x0091AD96 File Offset: 0x00918F96
		public override bool Equals(object obj)
		{
			return this.m_SqlDataReader.Equals(obj);
		}

		// Token: 0x0601817F RID: 98687 RVA: 0x0091ADA4 File Offset: 0x00918FA4
		public override bool GetBoolean(int i)
		{
			return this.m_SqlDataReader.GetBoolean(i);
		}

		// Token: 0x06018180 RID: 98688 RVA: 0x0091ADB2 File Offset: 0x00918FB2
		public override long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length)
		{
			return this.m_SqlDataReader.GetBytes(i, dataIndex, buffer, bufferIndex, length);
		}

		// Token: 0x06018181 RID: 98689 RVA: 0x0091ADC8 File Offset: 0x00918FC8
		public override void Close()
		{
			while (!this.m_SqlDataReader.IsClosed && this.m_SqlDataReader.NextResult())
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
				ULS.SendTraceTag(1075200U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Could not SQL get IO stats: {0}", new object[] { ex.Message });
			}
			if (!this.m_SqlDataReader.IsClosed)
			{
				this.m_SqlDataReader.Close();
			}
		}

		// Token: 0x06018182 RID: 98690 RVA: 0x0091AE54 File Offset: 0x00919054
		public override byte GetByte(int i)
		{
			return this.m_SqlDataReader.GetByte(i);
		}

		// Token: 0x06018183 RID: 98691 RVA: 0x0091AE62 File Offset: 0x00919062
		public override char GetChar(int i)
		{
			return this.m_SqlDataReader.GetChar(i);
		}

		// Token: 0x06018184 RID: 98692 RVA: 0x0091AE70 File Offset: 0x00919070
		public override long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length)
		{
			return this.m_SqlDataReader.GetChars(i, dataIndex, buffer, bufferIndex, length);
		}

		// Token: 0x06018185 RID: 98693 RVA: 0x0091AE84 File Offset: 0x00919084
		public override string GetDataTypeName(int i)
		{
			return this.m_SqlDataReader.GetDataTypeName(i);
		}

		// Token: 0x06018186 RID: 98694 RVA: 0x0091AE92 File Offset: 0x00919092
		public override DateTime GetDateTime(int i)
		{
			return this.m_SqlDataReader.GetDateTime(i);
		}

		// Token: 0x06018187 RID: 98695 RVA: 0x0091AEA0 File Offset: 0x009190A0
		public DateTimeOffset GetDateTimeOffset(int i)
		{
			return this.m_SqlDataReader.GetDateTimeOffset(i);
		}

		// Token: 0x06018188 RID: 98696 RVA: 0x0091AEAE File Offset: 0x009190AE
		public override decimal GetDecimal(int i)
		{
			return this.m_SqlDataReader.GetDecimal(i);
		}

		// Token: 0x06018189 RID: 98697 RVA: 0x0091AEBC File Offset: 0x009190BC
		public override double GetDouble(int i)
		{
			return this.m_SqlDataReader.GetDouble(i);
		}

		// Token: 0x0601818A RID: 98698 RVA: 0x0091AECA File Offset: 0x009190CA
		public override IEnumerator GetEnumerator()
		{
			return this.m_SqlDataReader.GetEnumerator();
		}

		// Token: 0x0601818B RID: 98699 RVA: 0x0091AED7 File Offset: 0x009190D7
		public override Type GetFieldType(int i)
		{
			return this.m_SqlDataReader.GetFieldType(i);
		}

		// Token: 0x0601818C RID: 98700 RVA: 0x0091AEE5 File Offset: 0x009190E5
		public override float GetFloat(int i)
		{
			return this.m_SqlDataReader.GetFloat(i);
		}

		// Token: 0x0601818D RID: 98701 RVA: 0x0091AEF3 File Offset: 0x009190F3
		public override Guid GetGuid(int i)
		{
			return this.m_SqlDataReader.GetGuid(i);
		}

		// Token: 0x0601818E RID: 98702 RVA: 0x0091AF01 File Offset: 0x00919101
		public override int GetHashCode()
		{
			return this.m_SqlDataReader.GetHashCode();
		}

		// Token: 0x0601818F RID: 98703 RVA: 0x0091AF0E File Offset: 0x0091910E
		public override short GetInt16(int i)
		{
			return this.m_SqlDataReader.GetInt16(i);
		}

		// Token: 0x06018190 RID: 98704 RVA: 0x0091AF1C File Offset: 0x0091911C
		public override int GetInt32(int i)
		{
			return this.m_SqlDataReader.GetInt32(i);
		}

		// Token: 0x06018191 RID: 98705 RVA: 0x0091AF2A File Offset: 0x0091912A
		public override long GetInt64(int i)
		{
			return this.m_SqlDataReader.GetInt64(i);
		}

		// Token: 0x06018192 RID: 98706 RVA: 0x0091AF38 File Offset: 0x00919138
		public override string GetName(int i)
		{
			return this.m_SqlDataReader.GetName(i);
		}

		// Token: 0x06018193 RID: 98707 RVA: 0x0091AF46 File Offset: 0x00919146
		public override int GetOrdinal(string name)
		{
			return this.m_SqlDataReader.GetOrdinal(name);
		}

		// Token: 0x06018194 RID: 98708 RVA: 0x0091AF54 File Offset: 0x00919154
		public override Type GetProviderSpecificFieldType(int i)
		{
			return this.m_SqlDataReader.GetProviderSpecificFieldType(i);
		}

		// Token: 0x06018195 RID: 98709 RVA: 0x0091AF62 File Offset: 0x00919162
		public override object GetProviderSpecificValue(int i)
		{
			return this.m_SqlDataReader.GetProviderSpecificValue(i);
		}

		// Token: 0x06018196 RID: 98710 RVA: 0x0091AF70 File Offset: 0x00919170
		public override int GetProviderSpecificValues(object[] values)
		{
			return this.m_SqlDataReader.GetProviderSpecificValues(values);
		}

		// Token: 0x06018197 RID: 98711 RVA: 0x0091AF7E File Offset: 0x0091917E
		public override DataTable GetSchemaTable()
		{
			return this.m_SqlDataReader.GetSchemaTable();
		}

		// Token: 0x06018198 RID: 98712 RVA: 0x0091AF8B File Offset: 0x0091918B
		public SqlBinary GetSqlBinary(int i)
		{
			return this.m_SqlDataReader.GetSqlBinary(i);
		}

		// Token: 0x06018199 RID: 98713 RVA: 0x0091AF99 File Offset: 0x00919199
		public SqlBoolean GetSqlBoolean(int i)
		{
			return this.m_SqlDataReader.GetSqlBoolean(i);
		}

		// Token: 0x0601819A RID: 98714 RVA: 0x0091AFA7 File Offset: 0x009191A7
		public SqlByte GetSqlByte(int i)
		{
			return this.m_SqlDataReader.GetSqlByte(i);
		}

		// Token: 0x0601819B RID: 98715 RVA: 0x0091AFB5 File Offset: 0x009191B5
		public SqlBytes GetSqlBytes(int i)
		{
			return this.m_SqlDataReader.GetSqlBytes(i);
		}

		// Token: 0x0601819C RID: 98716 RVA: 0x0091AFC3 File Offset: 0x009191C3
		public SqlChars GetSqlChars(int i)
		{
			return this.m_SqlDataReader.GetSqlChars(i);
		}

		// Token: 0x0601819D RID: 98717 RVA: 0x0091AFD1 File Offset: 0x009191D1
		public SqlDateTime GetSqlDateTime(int i)
		{
			return this.m_SqlDataReader.GetSqlDateTime(i);
		}

		// Token: 0x0601819E RID: 98718 RVA: 0x0091AFDF File Offset: 0x009191DF
		public SqlDecimal GetSqlDecimal(int i)
		{
			return this.m_SqlDataReader.GetSqlDecimal(i);
		}

		// Token: 0x0601819F RID: 98719 RVA: 0x0091AFED File Offset: 0x009191ED
		public SqlDouble GetSqlDouble(int i)
		{
			return this.m_SqlDataReader.GetSqlDouble(i);
		}

		// Token: 0x060181A0 RID: 98720 RVA: 0x0091AFFB File Offset: 0x009191FB
		public SqlGuid GetSqlGuid(int i)
		{
			return this.m_SqlDataReader.GetSqlGuid(i);
		}

		// Token: 0x060181A1 RID: 98721 RVA: 0x0091B009 File Offset: 0x00919209
		public SqlInt16 GetSqlInt16(int i)
		{
			return this.m_SqlDataReader.GetSqlInt16(i);
		}

		// Token: 0x060181A2 RID: 98722 RVA: 0x0091B017 File Offset: 0x00919217
		public SqlInt32 GetSqlInt32(int i)
		{
			return this.m_SqlDataReader.GetSqlInt32(i);
		}

		// Token: 0x060181A3 RID: 98723 RVA: 0x0091B025 File Offset: 0x00919225
		public SqlInt64 GetSqlInt64(int i)
		{
			return this.m_SqlDataReader.GetSqlInt64(i);
		}

		// Token: 0x060181A4 RID: 98724 RVA: 0x0091B033 File Offset: 0x00919233
		public SqlMoney GetSqlMoney(int i)
		{
			return this.m_SqlDataReader.GetSqlMoney(i);
		}

		// Token: 0x060181A5 RID: 98725 RVA: 0x0091B041 File Offset: 0x00919241
		public SqlSingle GetSqlSingle(int i)
		{
			return this.m_SqlDataReader.GetSqlSingle(i);
		}

		// Token: 0x060181A6 RID: 98726 RVA: 0x0091B04F File Offset: 0x0091924F
		public SqlString GetSqlString(int i)
		{
			return this.m_SqlDataReader.GetSqlString(i);
		}

		// Token: 0x060181A7 RID: 98727 RVA: 0x0091B05D File Offset: 0x0091925D
		public object GetSqlValue(int i)
		{
			return this.m_SqlDataReader.GetSqlValue(i);
		}

		// Token: 0x060181A8 RID: 98728 RVA: 0x0091B06B File Offset: 0x0091926B
		public int GetSqlValues(object[] values)
		{
			return this.m_SqlDataReader.GetSqlValues(values);
		}

		// Token: 0x060181A9 RID: 98729 RVA: 0x0091B079 File Offset: 0x00919279
		public SqlXml GetSqlXml(int i)
		{
			return this.m_SqlDataReader.GetSqlXml(i);
		}

		// Token: 0x060181AA RID: 98730 RVA: 0x0091B087 File Offset: 0x00919287
		public override string GetString(int i)
		{
			return this.m_SqlDataReader.GetString(i);
		}

		// Token: 0x060181AB RID: 98731 RVA: 0x0091B095 File Offset: 0x00919295
		public TimeSpan GetTimeSpan(int i)
		{
			return this.m_SqlDataReader.GetTimeSpan(i);
		}

		// Token: 0x060181AC RID: 98732 RVA: 0x0091B0A3 File Offset: 0x009192A3
		public override object GetValue(int i)
		{
			return this.m_SqlDataReader.GetValue(i);
		}

		// Token: 0x060181AD RID: 98733 RVA: 0x0091B0B1 File Offset: 0x009192B1
		public override int GetValues(object[] values)
		{
			return this.m_SqlDataReader.GetValues(values);
		}

		// Token: 0x060181AE RID: 98734 RVA: 0x0091B0BF File Offset: 0x009192BF
		public override object InitializeLifetimeService()
		{
			return this.m_SqlDataReader.InitializeLifetimeService();
		}

		// Token: 0x060181AF RID: 98735 RVA: 0x0091B0CC File Offset: 0x009192CC
		public override bool IsDBNull(int i)
		{
			return this.m_SqlDataReader.IsDBNull(i);
		}

		// Token: 0x060181B0 RID: 98736 RVA: 0x0091B0DA File Offset: 0x009192DA
		public override bool NextResult()
		{
			return this.m_SqlDataReader.NextResult();
		}

		// Token: 0x060181B1 RID: 98737 RVA: 0x0091B0E7 File Offset: 0x009192E7
		public override bool Read()
		{
			return this.m_SqlDataReader.Read();
		}

		// Token: 0x060181B2 RID: 98738 RVA: 0x0091B0F4 File Offset: 0x009192F4
		public override string ToString()
		{
			return this.m_SqlDataReader.ToString();
		}

		// Token: 0x17007445 RID: 29765
		// (get) Token: 0x060181B3 RID: 98739 RVA: 0x0091B101 File Offset: 0x00919301
		public override int VisibleFieldCount
		{
			get
			{
				return this.m_SqlDataReader.VisibleFieldCount;
			}
		}

		// Token: 0x0400F548 RID: 62792
		private SqlDataReader m_SqlDataReader;
	}
}
