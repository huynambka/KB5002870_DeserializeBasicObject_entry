using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02000C07 RID: 3079
	internal sealed class SPBulkUsageEntryReader : IDataReader, IDisposable, IDataRecord
	{
		// Token: 0x06008485 RID: 33925 RVA: 0x003B2B78 File Offset: 0x003B0D78
		public SPBulkUsageEntryReader(short partitionId, IList<SPColumnDefinition> columns, IList<SPUsageEntry> entries, DateTime rowCreatedTime)
		{
			this.m_PartitionId = partitionId;
			this.m_Columns = columns;
			this.m_Data = entries;
			this.m_RowCreatedTime = rowCreatedTime;
		}

		// Token: 0x1700276B RID: 10091
		// (get) Token: 0x06008486 RID: 33926 RVA: 0x003B2BA4 File Offset: 0x003B0DA4
		public int FieldCount
		{
			get
			{
				return this.m_Columns.Count;
			}
		}

		// Token: 0x06008487 RID: 33927 RVA: 0x003B2BB4 File Offset: 0x003B0DB4
		public Type GetFieldType(int i)
		{
			return SPBulkUsageDBProcessor.SqlDbTypeToCLRType(this.m_Columns[i].Type);
		}

		// Token: 0x06008488 RID: 33928 RVA: 0x003B2BDC File Offset: 0x003B0DDC
		public string GetDataTypeName(int i)
		{
			return this.m_Columns[i].TypeName;
		}

		// Token: 0x06008489 RID: 33929 RVA: 0x003B2C00 File Offset: 0x003B0E00
		public string GetName(int i)
		{
			return this.m_Columns[i].Name;
		}

		// Token: 0x0600848A RID: 33930 RVA: 0x003B2C24 File Offset: 0x003B0E24
		public object GetValue(int i)
		{
			switch (i)
			{
			case 0:
				return this.m_PartitionId;
			case 1:
				return this.m_Data[this.m_Index].TimestampUtc;
			case 2:
				return SPUsageDatabaseSchema.GetTrimmedValue(this.m_Data[this.m_Index].MachineName, 128);
			case 3:
				return this.m_Data[this.m_Index].FarmId;
			case 4:
				return this.m_Data[this.m_Index].SiteSubscriptionId;
			case 5:
				return SPUsageDatabaseSchema.GetTrimmedValue(this.m_Data[this.m_Index].User, 300);
			case 6:
				return this.m_Data[this.m_Index].CorrelationId;
			default:
			{
				if (i == this.m_Columns.Count - 1)
				{
					return this.m_RowCreatedTime;
				}
				SPColumnDefinition spcolumnDefinition = this.m_Columns[i];
				object rawValue = this.m_CurrentInfo.GetRawValue(spcolumnDefinition.Name);
				if (spcolumnDefinition.Type == SqlDbType.NVarChar)
				{
					return SPUsageDatabaseSchema.GetTrimmedValue(rawValue as string, spcolumnDefinition.Size);
				}
				return rawValue;
			}
			}
		}

		// Token: 0x0600848B RID: 33931 RVA: 0x003B2D74 File Offset: 0x003B0F74
		public int GetValues(object[] values)
		{
			int num = 0;
			while (num < values.Length && num < this.m_Columns.Count)
			{
				values[num] = this.GetValue(num);
				num++;
			}
			return num;
		}

		// Token: 0x0600848C RID: 33932 RVA: 0x003B2DAA File Offset: 0x003B0FAA
		public bool IsDBNull(int i)
		{
			return null == this.GetValue(i);
		}

		// Token: 0x0600848D RID: 33933 RVA: 0x003B2DB6 File Offset: 0x003B0FB6
		public bool GetBoolean(int i)
		{
			return (bool)this.GetValue(i);
		}

		// Token: 0x0600848E RID: 33934 RVA: 0x003B2DC4 File Offset: 0x003B0FC4
		public byte GetByte(int i)
		{
			return (byte)this.GetValue(i);
		}

		// Token: 0x0600848F RID: 33935 RVA: 0x003B2DD4 File Offset: 0x003B0FD4
		public int GetOrdinal(string name)
		{
			int num = -1;
			for (int i = 0; i < this.m_Columns.Count; i++)
			{
				if (this.m_Columns[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
				{
					num = i;
					break;
				}
			}
			return num;
		}

		// Token: 0x06008490 RID: 33936 RVA: 0x003B2E1C File Offset: 0x003B101C
		public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
		{
			byte[] array = (byte[])this.GetValue(i);
			long num = (long)((array.Length > length) ? length : array.Length);
			Array.Copy(array, 0L, buffer, (long)bufferoffset, num);
			return num;
		}

		// Token: 0x06008491 RID: 33937 RVA: 0x003B2E54 File Offset: 0x003B1054
		public char GetChar(int i)
		{
			return (char)this.GetValue(i);
		}

		// Token: 0x06008492 RID: 33938 RVA: 0x003B2E64 File Offset: 0x003B1064
		public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
		{
			char[] array = (char[])this.GetValue(i);
			long num = (long)((array.Length > length) ? length : array.Length);
			Array.Copy(array, 0L, buffer, (long)bufferoffset, num);
			return num;
		}

		// Token: 0x06008493 RID: 33939 RVA: 0x003B2E9C File Offset: 0x003B109C
		public Guid GetGuid(int i)
		{
			return (Guid)this.GetValue(i);
		}

		// Token: 0x06008494 RID: 33940 RVA: 0x003B2EAA File Offset: 0x003B10AA
		public short GetInt16(int i)
		{
			return (short)this.GetValue(i);
		}

		// Token: 0x06008495 RID: 33941 RVA: 0x003B2EB8 File Offset: 0x003B10B8
		public int GetInt32(int i)
		{
			return (int)this.GetValue(i);
		}

		// Token: 0x06008496 RID: 33942 RVA: 0x003B2EC6 File Offset: 0x003B10C6
		public long GetInt64(int i)
		{
			return (long)this.GetValue(i);
		}

		// Token: 0x06008497 RID: 33943 RVA: 0x003B2ED4 File Offset: 0x003B10D4
		public float GetFloat(int i)
		{
			return (float)this.GetValue(i);
		}

		// Token: 0x06008498 RID: 33944 RVA: 0x003B2EE2 File Offset: 0x003B10E2
		public double GetDouble(int i)
		{
			return (double)this.GetValue(i);
		}

		// Token: 0x06008499 RID: 33945 RVA: 0x003B2EF0 File Offset: 0x003B10F0
		public string GetString(int i)
		{
			return (string)this.GetValue(i);
		}

		// Token: 0x0600849A RID: 33946 RVA: 0x003B2EFE File Offset: 0x003B10FE
		public decimal GetDecimal(int i)
		{
			return (decimal)this.GetValue(i);
		}

		// Token: 0x0600849B RID: 33947 RVA: 0x003B2F0C File Offset: 0x003B110C
		public DateTime GetDateTime(int i)
		{
			return (DateTime)this.GetValue(i);
		}

		// Token: 0x0600849C RID: 33948 RVA: 0x003B2F1A File Offset: 0x003B111A
		public IDataReader GetData(int i)
		{
			return this;
		}

		// Token: 0x1700276C RID: 10092
		public object this[int i]
		{
			get
			{
				return this.GetValue(i);
			}
		}

		// Token: 0x1700276D RID: 10093
		public object this[string name]
		{
			get
			{
				return this.GetValue(this.GetOrdinal(name));
			}
		}

		// Token: 0x0600849F RID: 33951 RVA: 0x003B2F38 File Offset: 0x003B1138
		public bool Read()
		{
			bool flag = false;
			if (++this.m_Index < this.m_Data.Count)
			{
				ISerializableUsageEntry serializableUsageEntry = this.m_Data[this.m_Index] as ISerializableUsageEntry;
				if (serializableUsageEntry == null)
				{
					this.m_CurrentInfo = null;
				}
				else
				{
					this.m_CurrentInfo = new SPKeyValuePairSerializationInfo();
					serializableUsageEntry.GetObjectData(this.m_CurrentInfo);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060084A0 RID: 33952 RVA: 0x003B2FA2 File Offset: 0x003B11A2
		public void Close()
		{
			if (this.m_Data != null)
			{
				this.m_Data.Clear();
			}
			this.m_HasClosed = true;
		}

		// Token: 0x060084A1 RID: 33953 RVA: 0x003B2FBE File Offset: 0x003B11BE
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x060084A2 RID: 33954 RVA: 0x003B2FC6 File Offset: 0x003B11C6
		public bool NextResult()
		{
			return false;
		}

		// Token: 0x1700276E RID: 10094
		// (get) Token: 0x060084A3 RID: 33955 RVA: 0x003B2FC9 File Offset: 0x003B11C9
		public bool IsClosed
		{
			get
			{
				return this.m_HasClosed;
			}
		}

		// Token: 0x1700276F RID: 10095
		// (get) Token: 0x060084A4 RID: 33956 RVA: 0x003B2FD1 File Offset: 0x003B11D1
		public int Depth
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060084A5 RID: 33957 RVA: 0x003B2FD4 File Offset: 0x003B11D4
		public DataTable GetSchemaTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			for (int i = 0; i < this.m_Columns.Count; i++)
			{
				dataTable.Columns.Add(new DataColumn(this.m_Columns[i].Name, SPBulkUsageDBProcessor.SqlDbTypeToCLRType(this.m_Columns[i].Type)));
			}
			return dataTable;
		}

		// Token: 0x17002770 RID: 10096
		// (get) Token: 0x060084A6 RID: 33958 RVA: 0x003B3046 File Offset: 0x003B1246
		public int RecordsAffected
		{
			get
			{
				if (this.m_Index == this.m_Data.Count)
				{
					return this.m_Data.Count;
				}
				return 0;
			}
		}

		// Token: 0x04004A71 RID: 19057
		private short m_PartitionId;

		// Token: 0x04004A72 RID: 19058
		private IList<SPColumnDefinition> m_Columns;

		// Token: 0x04004A73 RID: 19059
		private IList<SPUsageEntry> m_Data;

		// Token: 0x04004A74 RID: 19060
		private int m_Index = -1;

		// Token: 0x04004A75 RID: 19061
		private SPKeyValuePairSerializationInfo m_CurrentInfo;

		// Token: 0x04004A76 RID: 19062
		private DateTime m_RowCreatedTime;

		// Token: 0x04004A77 RID: 19063
		private bool m_HasClosed;
	}
}
